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
/// Multiplayer only. Spend 2 (lose 2 Pocket Change). Each ally Plans up to 1 (2) cards from their
/// hand. Only playable if you have at least 2 Pocket Change.
/// </summary>
public class ProfitShare() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int SpendAmount = 2;
    private const int PlanCount = 1;
    private const int UpgradedPlanCount = 2;

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Spend", SpendAmount)];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend), HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);

        var planCount = IsUpgraded ? UpgradedPlanCount : PlanCount;
        var prompt = new LocString("card_selection", "TO_PLAN");

        // Every ally (all players, including the caster) plans up to planCount of their own cards.
        foreach (var ally in CombatState.Allies.ToList())
        {
            if (ally.Player is not { } player)
                continue;

            var selectable = PileType.Hand.GetPile(player).Cards.Where(c => c != this).ToList();
            var max = Math.Min(planCount, selectable.Count);
            if (max <= 0)
                continue;

            var chosen = await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(prompt, 0, max),
                context: choiceContext, player: player, filter: null, source: this);

            foreach (var card in chosen.ToList())
                await PlanForPlayer(choiceContext, player, card, this);
        }
    }
}
