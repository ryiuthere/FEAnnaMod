using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 1 Bullion. Plan a card in your hand. Costs 0 when upgraded.
/// </summary>
public class CoinPurse() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Basic,
    TargetType.Self)
{
    private const int BullionCount = 1;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<Bullion>(), HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        for (var i = 0; i < BullionCount; i++)
        {
            var bullion = CombatState.CreateCard<Bullion>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(bullion, PileType.Hand, Owner, CardPilePosition.Top);
        }

        CardModel? chosen = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), 1),
            context: choiceContext, player: Owner, filter: null, source: this)).FirstOrDefault();

        if (chosen != null)
            await Plan(choiceContext, chosen);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
