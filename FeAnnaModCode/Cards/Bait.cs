using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 1 damage. Gain 4 (6) Vantage.
/// </summary>
public class Bait() : FeAnnaModCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 1;
    private const int VantageAmount = 4;
    private const int UpgradedVantageAmount = 6;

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

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Vantage"].UpgradeValueBy(UpgradedVantageAmount - VantageAmount);
    }
}
