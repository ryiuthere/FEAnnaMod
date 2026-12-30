using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 4 (6) Vantage. Until your next turn, you don't lose Vantage from taking attack damage.
/// </summary>
public class Unsheath() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int VantageAmount = 4;
    private const int UpgradedVantageAmount = 6;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Vantage", VantageAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VantagePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<SteadyVantagePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Vantage"].UpgradeValueBy(UpgradedVantageAmount - VantageAmount);
    }
}
