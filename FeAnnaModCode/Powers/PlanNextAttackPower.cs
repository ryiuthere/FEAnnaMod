using System.Linq;
using FeAnnaMod.FeAnnaModCode.Cards;
using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Modifiers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Buff: the next N Attacks the owner plays this turn (N = stacks) are routed into the Plan pile
/// instead of their usual pile. Skips the card that applied it, and wears off at end of turn.
/// </summary>
public class PlanNextAttackPower : FeAnnaModPower
{
    private CardModel? _source;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        _source = cardSource;
        await base.AfterApplied(applier, cardSource);
    }

    private bool ShouldRoute(CardModel card) =>
        Amount > 0 && card != _source && card.Type == CardType.Attack && card.Owner.Creature == Owner;

    public override (PileType, CardPilePosition) ModifyCardPlayResultPileTypeAndPosition(CardModel card, bool isAutoPlay, ResourceInfo resources, PileType pileType, CardPilePosition position)
    {
        return ShouldRoute(card) ? (PlanPile.Plan, CardPilePosition.Bottom) : (pileType, position);
    }

    public override async Task AfterModifyingCardPlayResultPileOrPosition(CardModel card, PileType pileType, CardPilePosition position)
    {
        if (Amount > 0 && pileType == PlanPile.Plan && card != _source && card.Type == CardType.Attack && card.Owner.Creature == Owner)
        {
            if (!Owner.HasPower<PlanPower>())
                await PowerCmd.Apply<PlanPower>(new ThrowingPlayerChoiceContext(), Owner, 1, Owner, null);

            // Routing an attack into the Plan pile is a Plan; fire the trigger (Keikaku, etc.).
            PlanModifier.AddFromPlay(card);
            await FeAnnaModCard.NotifyPlanned(new ThrowingPlayerChoiceContext(), Owner);

            // One attack used up: decrement, removing the power when it runs out.
            if (Amount <= 1)
                await PowerCmd.Remove(this);
            else
                await PowerCmd.Decrement(this);
        }

        await base.AfterModifyingCardPlayResultPileOrPosition(card, pileType, position);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);

        await base.AfterSideTurnEnd(choiceContext, side, participants);
    }
}
