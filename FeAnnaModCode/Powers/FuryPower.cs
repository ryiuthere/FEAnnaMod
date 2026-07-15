using MegaCrit.Sts2.Core.Entities.Powers;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Fury (buff): while active, the owner's Vantage strikes every enemy at the end of the turn,
/// not just the ones intending to attack. Marker power read by <see cref="VantagePower"/>.
/// </summary>
public class FuryPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}
