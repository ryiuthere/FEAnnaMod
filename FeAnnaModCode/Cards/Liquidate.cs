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
/// Spend all your Pocket Change. Deal damage equal to double the amount spent. Costs 0 when upgraded.
/// Damage previews live (Body Slam style): !CalculatedDamage! = 2 x the owner's current Pocket Change.
/// </summary>
public class Liquidate() : FeAnnaModCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    // Calculated damage = 2 x current Pocket Change (mirrors Body Slam's Block scaling).
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0m),
        new ExtraDamageVar(2m),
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

        var amount = PocketChange;
        if (amount <= 0)
            return;

        // Deal first (while Pocket Change is still present so the calculated value matches), then spend all.
        await CreatureCmd.TriggerAnim(Owner.Creature, "attack", Owner.Character.CastAnimDelay);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this).Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await Spend(choiceContext, amount);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
