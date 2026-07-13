using BaseLib.Abstracts;
using FeAnnaMod.FeAnnaModCode.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// The temporary Strength loss applied by <see cref="Retreat"/>: negative Strength that is restored
/// at the end of the turn (handled by the base <see cref="TemporaryStrengthPower"/>). Marker
/// <see cref="ICustomModel"/> so BaseLib prefixes its model ID.
/// </summary>
public class RetreatStrengthPower : TemporaryStrengthPower, ICustomModel
{
    public override AbstractModel OriginModel => ModelDb.Card<Retreat>();

    protected override bool IsPositive => false;
}
