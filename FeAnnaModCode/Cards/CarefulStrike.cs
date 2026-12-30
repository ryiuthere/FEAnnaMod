using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Modifiers;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 9 (12) damage. If the target intends to attack, deal 5 more. Plan (routed into the Plan pile).
/// </summary>
public class CarefulStrike() : FeAnnaModCard(2,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 9;
    private const int UpgradedDamageAmount = 12;
    private const int BonusDamage = 5;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(DamageAmount, ValueProp.Move), new IntVar("Bonus", BonusDamage)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    // Plan: after being played, this card is routed into the Plan pile (bottom) rather than discard.
    protected override PileType GetResultPileTypeForCardPlay() => PlanPile.Plan;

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
            await DamageCmd.Attack(DynamicVars["Bonus"].BaseValue).FromCard(this).Targeting(play.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);

        // Routing self into the Plan pile is a Plan; ensure PlanPower and fire the trigger (Keikaku, etc.).
        if (!Owner.Creature.HasPower<PlanPower>())
            await PowerCmd.Apply<PlanPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        PlanModifier.AddFromPlay(this);
        await NotifyPlanned(choiceContext, Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
    }
}
