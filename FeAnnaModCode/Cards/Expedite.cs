using System;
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
/// Plan 1 (2) cards from your hand. Draw 2 cards from your Plan pile.
/// </summary>
public class Expedite() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int PlanCount = 1;
    private const int UpgradedPlanCount = 2;
    private const int DrawFromPlan = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Draw", PlanCount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var selectable = PileType.Hand.GetPile(Owner).Cards.Where(c => c != this).ToList();
        var count = Math.Min((int)DynamicVars["Draw"].BaseValue, selectable.Count);
        if (count > 0)
        {
            var chosen = await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), count),
                context: choiceContext, player: Owner, filter: null, source: this);

            foreach (var card in chosen.ToList())
                await Plan(choiceContext, card);
        }

        await DrawPlanned(choiceContext, DrawFromPlan);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Draw"].UpgradeValueBy(UpgradedPlanCount - PlanCount);
    }
}
