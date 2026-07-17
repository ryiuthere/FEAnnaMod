using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Cold Hard Cash (buff, this turn): the owner's cards cost Pocket Change instead of Energy. A card
/// is made free (0 Energy) only when the owner can afford its cost in Pocket Change; that Pocket
/// Change is then spent when the card is played. Cards you cannot afford keep their Energy cost.
/// X-cost cards are unaffected. Wears off at the end of the owner's turn.
/// </summary>
public class ColdHardCashPower : FeAnnaModPower
{
    // Cards whose Energy cost we zeroed, mapped to the Pocket Change owed when they are played.
    private readonly Dictionary<CardModel, int> _pendingCost = new();

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PocketChangePower>()];

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card.Owner.Creature == Owner && originalCost > 0 && !card.EnergyCost.CostsX
            && Owner.GetPowerAmount<PocketChangePower>() >= originalCost)
        {
            modifiedCost = 0m;
            _pendingCost[card] = (int)originalCost;
            return true;
        }

        modifiedCost = originalCost;
        return false;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_pendingCost.TryGetValue(cardPlay.Card, out var cost))
        {
            _pendingCost.Remove(cardPlay.Card);

            var pay = Math.Min(cost, Owner.GetPowerAmount<PocketChangePower>());
            if (pay > 0)
            {
                await PowerCmd.Apply<PocketChangePower>(choiceContext, Owner, -pay, Owner, null);
                await PowerCmd.Apply<SpendTrackerPower>(choiceContext, Owner, 1, Owner, null);
            }
        }

        await base.AfterCardPlayed(choiceContext, cardPlay);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
        {
            _pendingCost.Clear();
            await PowerCmd.Remove(this);
        }

        await base.AfterSideTurnEnd(choiceContext, side, participants);
    }
}
