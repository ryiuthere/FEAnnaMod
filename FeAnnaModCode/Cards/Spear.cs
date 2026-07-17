using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 4 (7) damage plus your Pocket Change. Damage previews live (Body Slam style):
/// !CalculatedDamage! = base + the owner's current Pocket Change.
/// </summary>
public class Spear() : FeAnnaModCard(2,
    CardType.Attack, CardRarity.Basic,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 4;
    private const int UpgradedDamageAmount = 7;

    // Calculated damage = base + 1 * PocketChange (base shown out of combat, base+PC in combat).
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(DamageAmount),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(
            (CardModel card, Creature? _) => card.Owner.Creature.GetPowerAmount<PocketChangePower>())
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PocketChangePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
        {
            return;
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "attack", Owner.Character.CastAnimDelay);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this).Targeting(play.Target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
    }
}
