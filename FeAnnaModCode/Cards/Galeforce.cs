using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Draw 2 cards from your Plan pile (each with its cost reduced by 1 until played). Exhaust.
/// Costs 0 when upgraded.
/// </summary>
public class Galeforce() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int DrawAmount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Draw", DrawAmount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DrawPlanned(choiceContext, (int)DynamicVars["Draw"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
