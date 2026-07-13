using System;
using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Spendthrift X: Plan X cards in your hand (X = the number of Bullion in your hand; X + 1 when
/// upgraded). Then exhaust all Bullion in your hand.
/// </summary>
public class BuyGifts() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spendthrift),
        HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan),
        HoverTipFactory.FromCard<Bullion>(),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        // X = Bullion in hand (snapshot before planning changes the hand). +1 when upgraded.
        var planCount = BullionInHand + (IsUpgraded ? 1 : 0);

        var selectable = PileType.Hand.GetPile(Owner).Cards.Where(c => c != this).ToList();
        var count = Math.Min(planCount, selectable.Count);
        if (count > 0)
        {
            var chosen = await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), count),
                context: choiceContext, player: Owner, filter: null, source: this);

            foreach (var card in chosen.ToList())
                await Plan(choiceContext, card);
        }

        // Exhaust every Bullion still in hand.
        foreach (var bullion in PileType.Hand.GetPile(Owner).Cards.Where(c => c is Bullion).ToList())
            await CardCmd.Exhaust(choiceContext, bullion);
    }
}
