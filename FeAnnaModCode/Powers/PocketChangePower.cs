using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// At the end of combat, gain gold equal to the number of stacks on Pocket Change.
/// In real time, the owner has 1 Over-Encumbered for every 10 Pocket Change: whenever the stacks
/// change, Over-Encumbered is set to match (each Over-Encumbered is -1 Dexterity).
/// </summary>
public class PocketChangePower : FeAnnaModPower
{
    private const int DexPenaltyPer = 10;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Gold equal to current stacks, paid out when combat ends.
    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (Amount > 0 && Owner.Player is { } player)
            await PlayerCmd.GainGold(Amount, player, false);

        await base.AfterCombatEnd(room);
    }

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await SyncOverEncumbered(new ThrowingPlayerChoiceContext(), cardSource);
        await base.AfterApplied(applier, cardSource);
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this)
            await SyncOverEncumbered(choiceContext, cardSource);

        await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }

    // Set Over-Encumbered to floor(stacks / 10) by applying the difference from the current value.
    private async Task SyncOverEncumbered(PlayerChoiceContext choiceContext, CardModel? cardSource)
    {
        var desired = Amount / DexPenaltyPer;
        var delta = desired - Owner.GetPowerAmount<OverEncumberedPower>();
        if (delta != 0)
            await PowerCmd.Apply<OverEncumberedPower>(choiceContext, Owner, delta, Owner, cardSource);
    }
}
