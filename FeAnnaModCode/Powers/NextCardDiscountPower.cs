using System;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Next Card Discount (buff, this turn): the next card the owner plays costs 1 less Energy. Consumed
/// when a card other than the one that applied it is played; also wears off at the owner's turn end.
/// </summary>
public class NextCardDiscountPower : FeAnnaModPower
{
    // The card that applied this power; it must not consume its own discount.
    private CardModel? _source;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        _source = cardSource;
        await base.AfterApplied(applier, cardSource);
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card.Owner.Creature == Owner && card != _source && originalCost > 0 && !card.EnergyCost.CostsX)
        {
            modifiedCost = Math.Max(0m, originalCost - 1m);
            return true;
        }

        modifiedCost = originalCost;
        return false;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Consumed by the first card played that isn't the one that applied it.
        if (cardPlay.Card.Owner.Creature == Owner && cardPlay.Card != _source)
            await PowerCmd.Remove(this);

        await base.AfterCardPlayed(choiceContext, cardPlay);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);

        await base.AfterSideTurnEnd(choiceContext, side, participants);
    }
}
