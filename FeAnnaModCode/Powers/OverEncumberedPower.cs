using BaseLib.Abstracts;
using BaseLib.Extensions;
using FeAnnaMod.FeAnnaModCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// A temporary Dexterity debuff applied by <see cref="PocketChangePower"/>. Works like Shackled
/// but for Dexterity: while active the owner loses Dexterity equal to this power's stacks, and the
/// Dexterity is restored when it wears off at the end of the turn.
/// Inherits <see cref="CustomTemporaryPowerModel"/> (BaseLib's generic Temporary Strength/Dexterity
/// power) rather than <see cref="FeAnnaModPower"/> because both derive from CustomPowerModel and a
/// power can only have one base; the temporary behavior lives in CustomTemporaryPowerModel. The icon
/// path overrides below mirror FeAnnaModPower so images still load from the mod's resources.
/// </summary>
public class OverEncumberedPower : CustomTemporaryPowerModel
{
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    // The model that applies this power, used for hover tips and the description's source.
    public override AbstractModel OriginModel => ModelDb.Power<PocketChangePower>();

    // The real power that gets applied/removed under the hood.
    public override PowerModel InternallyAppliedPower => ModelDb.Power<DexterityPower>();
    protected override Func<PlayerChoiceContext, Creature, decimal, Creature?, CardModel?, bool, Task> ApplyPowerFunc
        => PowerCmd.Apply<DexterityPower>;

    // Stacks are positive, but each stack should remove Dexterity.
    protected override bool InvertInternalPowerAmount => true;

    // CustomTemporaryPowerModel defaults Type to the internal power's type (Dexterity = Buff); force Debuff.
    public override PowerType Type => PowerType.Debuff;
}
