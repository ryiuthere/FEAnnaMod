using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Plan 1 (2) cards from your hand. Gain 1 Energy. Exhaust.
/// </summary>
public class Galeforce() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int PlanCount = 1;
    private const int UpgradedPlanCount = 2;
    private const int Energy = 1;

    // "Draw" is the plan count (referenced as !Draw! in the loc).
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Draw", PlanCount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var count = (int)DynamicVars["Draw"].BaseValue;
        var chosen = await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), count),
            context: choiceContext, player: Owner, filter: null, source: this);

        foreach (var card in chosen.ToList())
            await Plan(choiceContext, card);

        await PlayerCmd.GainEnergy(Energy, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Draw"].UpgradeValueBy(UpgradedPlanCount - PlanCount);
    }
}
