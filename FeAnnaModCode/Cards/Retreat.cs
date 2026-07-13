using System.Linq;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// You and all enemies gain 1 Weak and lose 5 (8) Strength this turn. Exhaust.
/// </summary>
public class Retreat() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None)
{
    private const int WeakAmount = 1;
    private const int StrengthLoss = 5;
    private const int UpgradedStrengthLoss = 8;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Weak", WeakAmount), new IntVar("Strength", StrengthLoss)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        // Owner plus every enemy.
        var all = CombatState.HittableEnemies.Append(Owner.Creature).ToList();

        await PowerCmd.Apply<WeakPower>(choiceContext, all, DynamicVars["Weak"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<RetreatStrengthPower>(choiceContext, all, DynamicVars["Strength"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(UpgradedStrengthLoss - StrengthLoss);
    }
}
