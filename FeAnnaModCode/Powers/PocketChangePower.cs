using MegaCrit.Sts2.Core.Entities.Powers;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Currency. Tracked as stacks and gained/spent by various cards and relics (e.g. Wallet). Has no
/// effect on its own -- Over-Encumbered and the block-per-5 offset have both been removed.
/// </summary>
public class PocketChangePower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
