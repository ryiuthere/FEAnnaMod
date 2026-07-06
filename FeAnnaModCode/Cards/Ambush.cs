using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// A token that lives in the Plan pile. When drawn from the Plan pile: deal 8 (12) damage to all
/// enemies, draw 1 card, then exhaust. Does nothing if played normally.
/// </summary>
public class Ambush() : FeAnnaModCard(1,
    CardType.Attack, CardRarity.Token,
    TargetType.None)
{
    private const int DamageAmount = 8;
    private const int UpgradedDamageAmount = 12;

    // Token: render as a colorless card. Only visual/category; keeps it out of the colorless pool.
    public override CardPoolModel VisualCardPool => ModelDb.CardPool<ColorlessCardPool>();

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(DamageAmount, ValueProp.Move)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
    }

    public override async Task OnDrawnFromPlan(PlayerChoiceContext choiceContext)
    {
        if (CombatState is null)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await CardPileCmd.Draw(choiceContext, 1, Owner);
        await CardCmd.Exhaust(choiceContext, this);
    }
}
