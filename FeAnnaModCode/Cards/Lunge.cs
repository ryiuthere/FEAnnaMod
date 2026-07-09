using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 9 (13) damage. Plan (this card goes to the bottom of your Plan pile instead of the discard).
/// </summary>
public class CarefulStrike() : FeAnnaModCard(2,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 9;
    private const int UpgradedDamageAmount = 12;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(DamageAmount, ValueProp.Move)];

    // Plan: after being played, this card is routed into the Plan pile (bottom) rather than the discard.
    protected override PileType GetResultPileTypeForCardPlay() => PlanPile.Plan;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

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

        // Ensure the Plan draw effect is active so this card is drawn back next turn.
        if (!Owner.Creature.HasPower<PlanPower>())
            await PowerCmd.Apply<PlanPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
    }
}
