using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 1 Energy. Draw 1 (2) cards. Plan a card in your hand. Exhaust.
/// </summary>
public class Approach() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.None)
{
    private const int EnergyAmount = 1;
    private const int DrawAmount = 1;
    private const int UpgradedDrawAmount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Energy", EnergyAmount), new IntVar("Draw", DrawAmount)];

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

        await PlayerCmd.GainEnergy(DynamicVars["Energy"].BaseValue, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars["Draw"].BaseValue, Owner);

        CardModel? chosen = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), 1),
            context: choiceContext, player: Owner, filter: null, source: this)).FirstOrDefault();

        if (chosen != null)
            await Plan(choiceContext, chosen);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Draw"].UpgradeValueBy(UpgradedDrawAmount - DrawAmount);
    }
}
