using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Spend 1 (lose 1 Pocket Change). Plan a card from your discard pile. Exhaust. Ethereal.
/// Loses Exhaust when upgraded. Only playable if you have at least 1 Pocket Change.
/// </summary>
public class FlashSale() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None)
{
    private const int SpendAmount = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Spend", SpendAmount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal, CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend), HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);

        var discard = PileType.Discard.GetPile(Owner);
        CardModel? chosen = (await CardSelectCmd.FromCombatPile(
            choiceContext, discard, Owner, new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), 1))).FirstOrDefault();

        if (chosen != null)
            await Plan(choiceContext, chosen);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
