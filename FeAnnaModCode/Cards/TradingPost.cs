using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Multiplayer only. Select a card in your hand. Put both that card and this card into the targeted
/// ally's hand. Retain when upgraded.
///
/// The only selection is from the caster's own hand (always a local choice), so this avoids the
/// cross-player selection soft lock. The two cards are moved by reassigning owner + adding to the
/// ally's hand -- no prompt is forced on the ally.
/// </summary>
public class TradingPost() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyAlly)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        // The caster targets the recipient ally. Guard against self / no player.
        var ally = play.Target?.Player;
        if (ally is null || play.Target == Owner.Creature)
            return;

        var giveable = PileType.Hand.GetPile(Owner).Cards.Where(c => c != this).ToList();
        if (giveable.Count == 0)
            return;

        var chosen = (await CardSelectCmd.FromHand(
            context: choiceContext, player: Owner,
            prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_GIVE"), 1),
            filter: null, source: this)).FirstOrDefault();
        if (chosen is null)
            return;

        // Hand the selected card to the ally.
        chosen.Owner = ally;
        await CardPileCmd.Add(chosen, PileType.Hand, CardPilePosition.Top, this, false);

        // Hand this card to the ally too. Moving it out of the Play pile here means the post-play
        // routing (which only fires while the card is still in Play) is skipped -- no double move.
        Owner = ally;
        await CardPileCmd.Add(this, PileType.Hand, CardPilePosition.Top, this, false);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
