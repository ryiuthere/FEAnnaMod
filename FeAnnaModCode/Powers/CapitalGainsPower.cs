using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Capital Gains (buff): whenever the owner plays a card carrying the Plan discount (drawn from their
/// Plan pile and not played since), gain 1 Pocket Change. Marker power; the trigger is fired from
/// <see cref="PlanPower"/>, which tracks when that discount is used up.
/// </summary>
public class CapitalGainsPower : FeAnnaModPower
{
    public const int PocketChangePerPlay = 1;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PocketChangePower>(), HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];
}
