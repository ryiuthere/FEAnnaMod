using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Power. Whenever you Plan a card, gain 4 (6) Vantage.
/// </summary>
public class Keikaku() : FeAnnaModCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int VantageAmount = 4;
    private const int UpgradedVantageAmount = 6;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Vantage", VantageAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan), HoverTipFactory.FromPower<VantagePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<KeikakuPower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Vantage"].UpgradeValueBy(UpgradedVantageAmount - VantageAmount);
    }
}
