using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 8 damage to all enemies. Gain 1 (2) Pocket Change for each enemy hit.
/// </summary>
public class Pickpocket() : FeAnnaModCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.None)
{
    private const int DamageAmount = 8;
    private const int PocketChangePerEnemy = 1;
    private const int UpgradedPocketChangePerEnemy = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(DamageAmount, ValueProp.Move), new IntVar("PocketChange", PocketChangePerEnemy)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<Powers.PocketChangePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var hits = CombatState.HittableEnemies.Count;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (hits > 0)
            await Sell(choiceContext, DynamicVars["PocketChange"].BaseValue * hits);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["PocketChange"].UpgradeValueBy(UpgradedPocketChangePerEnemy - PocketChangePerEnemy);
    }
}
