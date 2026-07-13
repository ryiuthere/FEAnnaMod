using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Currency. At the end of combat, gain Gold equal to the stacks (uncapped). While held, the owner
/// has 1 Over-Encumbered for every 5 Pocket Change (each is -1 Block gained), also uncapped.
/// </summary>
public class PocketChangePower : FeAnnaModPower
{
    private const int DexPenaltyPer = 5;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<OverEncumberedPower>()];

    // Gold equal to current stacks, paid out when combat ends.
    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (Amount > 0 && Owner.Player is { } player)
            await PlayerCmd.GainGold(Amount, player, false);

        await base.AfterCombatEnd(room);
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this)
            await SyncOverEncumbered(choiceContext, cardSource);

        await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }

    // Keep Over-Encumbered at floor(stacks / 5) by applying the difference from the current value.
    // Merchant Form makes the owner immune, so desired is 0 while it is active.
    private async Task SyncOverEncumbered(PlayerChoiceContext choiceContext, CardModel? cardSource)
    {
        var desired = Owner.HasPower<MerchantFormPower>() ? 0 : Amount / DexPenaltyPer;
        var delta = desired - Owner.GetPowerAmount<OverEncumberedPower>();
        if (delta != 0)
            await PowerCmd.Apply<OverEncumberedPower>(choiceContext, Owner, delta, Owner, cardSource);
    }
}
