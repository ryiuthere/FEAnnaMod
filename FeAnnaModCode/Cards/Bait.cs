using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Apply 1 (2) Weak. Gain 4 Vantage.
/// </summary>
public class Bait() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const int WeakAmount = 1;
    private const int UpgradedWeakAmount = 2;
    private const int VantageAmount = 4;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Weak", WeakAmount), new IntVar("Vantage", VantageAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VantagePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
        {
            return;
        }

        await PowerCmd.Apply<WeakPower>(choiceContext, play.Target, DynamicVars["Weak"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Weak"].UpgradeValueBy(UpgradedWeakAmount - WeakAmount);
    }
}
