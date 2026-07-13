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
/// Multiplayer only. Spend 1 (lose 1 Pocket Change). You and the targeted ally each pick a card in
/// hand and swap them. Costs 0 when upgraded. Only playable if you have at least 1 Pocket Change.
/// </summary>
public class TradingPost() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyAlly)
{
    private const int SpendAmount = 1;

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Spend", SpendAmount)];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);

        // The caster picks the swap partner by targeting an ally (AnyAlly). Guard against self / no player.
        var ally = play.Target?.Player;
        if (ally is null || play.Target == Owner.Creature)
            return;

        var casterHand = PileType.Hand.GetPile(Owner).Cards.Where(c => c != this).ToList();
        var allyHand = PileType.Hand.GetPile(ally).Cards.ToList();
        if (casterHand.Count == 0 || allyHand.Count == 0)
            return;

        var prompt = new LocString("card_selection", "TO_SWAP");

        // Sequential: caster picks, then the ally picks. Nothing is moved yet, so neither selected
        // card can appear in the other player's hand while they are still choosing.
        var casterCard = (await CardSelectCmd.FromHand(
            context: choiceContext, player: Owner, prefs: new CardSelectorPrefs(prompt, 1),
            filter: null, source: this)).FirstOrDefault();
        var allyCard = (await CardSelectCmd.FromHand(
            context: choiceContext, player: ally, prefs: new CardSelectorPrefs(prompt, 1),
            filter: null, source: this)).FirstOrDefault();

        if (casterCard is null || allyCard is null)
            return;

        // Cross-swap: reassign owner, then move each card into the new owner's hand.
        casterCard.Owner = ally;
        await CardPileCmd.Add(casterCard, PileType.Hand, CardPilePosition.Top, this, false);

        allyCard.Owner = Owner;
        await CardPileCmd.Add(allyCard, PileType.Hand, CardPilePosition.Top, this, false);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
