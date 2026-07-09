using System.Linq;
using FeAnnaMod.FeAnnaModCode.Character;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Add Replay to a card without Replay in your Plan pile. Exhaust. Loses Exhaust when upgraded.
/// </summary>
public class TwoForOne() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.None)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan), HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var plan = CardPile.Get(PlanPile.Plan, Owner);
        if (plan is null)
        {
            return;
        }

        CardModel? chosen = (await CardSelectCmd.FromCombatPile(
            choiceContext, plan, Owner,
            new CardSelectorPrefs(new LocString("card_selection", "TO_REPLAY"), 1),
            c => c.GetEnchantedReplayCount() < 1)).FirstOrDefault();

        if (chosen != null)
        {
            chosen.BaseReplayCount += 1;
            CardCmd.Preview(chosen);
        }
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
