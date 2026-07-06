using MegaCrit.Sts2.Core.Entities.Powers;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Meeting Room (buff): a passive marker. Cards drawn out of the Plan pile are upgraded as they are
/// drawn (checked in FeAnnaModCard.PullFromPlan).
/// </summary>
public class MeetingRoomPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}
