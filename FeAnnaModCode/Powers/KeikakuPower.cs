using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Keikaku (buff): whenever the owner Plans a card, gain this power's amount of Vantage. The trigger
/// is fired from FeAnnaModCard.NotifyPlanned at every place a card enters the Plan pile.
/// </summary>
public class KeikakuPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VantagePower>()];
}
