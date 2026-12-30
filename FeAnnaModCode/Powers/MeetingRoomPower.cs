using System.Collections.Generic;
using FeAnnaMod.FeAnnaModCode.Cards;
using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Modifiers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Meeting Room (buff): the first Amount attacks or skills the owner plays each turn are routed into
/// the Plan pile after play (they gain Plan). Additionally, one extra card is drawn from the Plan pile
/// at the start of each turn (on top of PlanPower's normal draw).
/// </summary>
public class MeetingRoomPower : FeAnnaModPower
{
    private CardModel? _source;
    private int _routedThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        _source = cardSource;
        await base.AfterApplied(applier, cardSource);
    }

    private bool ShouldRoute(CardModel card) =>
        _routedThisTurn < Amount && card != _source && card.Owner.Creature == Owner
        && (card.Type == CardType.Attack || card.Type == CardType.Skill);

    public override (PileType, CardPilePosition) ModifyCardPlayResultPileTypeAndPosition(CardModel card, bool isAutoPlay, ResourceInfo resources, PileType pileType, CardPilePosition position)
    {
        return ShouldRoute(card) ? (PlanPile.Plan, CardPilePosition.Bottom) : (pileType, position);
    }

    public override async Task AfterModifyingCardPlayResultPileOrPosition(CardModel card, PileType pileType, CardPilePosition position)
    {
        if (_routedThisTurn < Amount && pileType == PlanPile.Plan && card != _source
            && card.Owner.Creature == Owner && (card.Type == CardType.Attack || card.Type == CardType.Skill))
        {
            if (!Owner.HasPower<PlanPower>())
                await PowerCmd.Apply<PlanPower>(new ThrowingPlayerChoiceContext(), Owner, 1, Owner, null);

            // Routing an attack/skill into the Plan pile is a Plan; fire the trigger (Keikaku, etc.).
            PlanModifier.AddFromPlay(card);
            await FeAnnaModCard.NotifyPlanned(new ThrowingPlayerChoiceContext(), Owner);
            _routedThisTurn++;
        }

        await base.AfterModifyingCardPlayResultPileOrPosition(card, pileType, position);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            _routedThisTurn = 0;

            // One extra Plan-pile draw, on top of PlanPower's turn-start draw.
            var pile = CardPile.Get(PlanPile.Plan, player);
            if (pile is { IsEmpty: false })
            {
                Flash();
                await FeAnnaModCard.PullFromPlan(choiceContext, pile.Cards[0]);
            }
        }

        await base.AfterPlayerTurnStart(choiceContext, player);
    }
}
