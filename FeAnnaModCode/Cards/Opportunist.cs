using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 7 damage. If the target intends to attack, gain 3 (4) Vantage.
/// </summary>
public class Opportunist() : FeAnnaModCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 7;
    private const int VantageAmount = 3;
    private const int UpgradedVantageAmount = 4;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(DamageAmount, ValueProp.Move), new IntVar("Vantage", VantageAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VantagePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
        {
            return;
        }

        var intendsToAttack = play.Target.Monster?.IntendsToAttack ?? false;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (intendsToAttack)
            await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Vantage"].UpgradeValueBy(UpgradedVantageAmount - VantageAmount);
    }
}
