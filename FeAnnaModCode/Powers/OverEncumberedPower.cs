using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// The "hold too much Pocket Change" tax (kept in sync by <see cref="PocketChangePower"/>). This
/// power does no block math itself; it only keeps the owner's real Dexterity lowered by its stacks
/// (applying/removing an actual <see cref="DexterityPower"/>), so the negative Dexterity buff shows
/// alongside Over-Encumbered.
/// </summary>
public class OverEncumberedPower : FeAnnaModPower
{
    // The (negative) Dexterity this power is currently contributing to the owner. Tracked so we only
    // ever apply our own difference and never clobber Dexterity from other sources.
    private int _appliedDex;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()];

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await SyncDexterity(new ThrowingPlayerChoiceContext());
        await base.AfterApplied(applier, cardSource);
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this)
            await SyncDexterity(choiceContext);

        await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }

    public override async Task AfterRemoved(Creature oldOwner)
    {
        // Give back the Dexterity this power was suppressing.
        if (_appliedDex != 0)
        {
            await PowerCmd.Apply<DexterityPower>(new ThrowingPlayerChoiceContext(), oldOwner, -_appliedDex, oldOwner, null);
            _appliedDex = 0;
        }

        await base.AfterRemoved(oldOwner);
    }

    // Keep this power's Dexterity contribution equal to -Amount by applying only the difference.
    private async Task SyncDexterity(PlayerChoiceContext choiceContext)
    {
        var desired = -(int)Amount;
        var delta = desired - _appliedDex;
        if (delta != 0)
        {
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner, delta, Owner, null);
            _appliedDex = desired;
        }
    }
}
