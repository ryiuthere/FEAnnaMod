using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 7 (8) damage. If the target intends to attack, deal 3 (5) more damage.
/// </summary>
public class Opportunist() : FeAnnaModCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 7;
    private const int UpgradedDamageAmount = 8;
    private const int BonusAmount = 3;
    private const int UpgradedBonusAmount = 5;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(DamageAmount, ValueProp.Move), new IntVar("Bonus", BonusAmount)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
        {
            return;
        }

        var damage = DynamicVars.Damage.BaseValue;
        if (play.Target.Monster?.IntendsToAttack ?? false)
            damage += DynamicVars["Bonus"].BaseValue;

        await DamageCmd.Attack(damage).FromCard(this).Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
        DynamicVars["Bonus"].UpgradeValueBy(UpgradedBonusAmount - BonusAmount);
    }
}
