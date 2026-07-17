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
/// Plan up to 2 cards in your hand. Draw 1 (2) card(s) from your Plan pile.
/// </summary>
public class Convoy() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const int PlanCount = 2;
    private const int DrawAmount = 1;
    private const int UpgradedDrawAmount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Plan", PlanCount), new IntVar("Draw", DrawAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var selectable = PileType.Hand.GetPile(Owner).Cards.Count(c => c != this);
        var max = System.Math.Min((int)DynamicVars["Plan"].BaseValue, selectable);
        if (max > 0)
        {
            var chosen = await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), 0, max),
                context: choiceContext, player: Owner, filter: null, source: this);

            foreach (var card in chosen.ToList())
                await Plan(choiceContext, card);
        }

        await DrawPlanned(choiceContext, (int)DynamicVars["Draw"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Draw"].UpgradeValueBy(UpgradedDrawAmount - DrawAmount);
    }
}
