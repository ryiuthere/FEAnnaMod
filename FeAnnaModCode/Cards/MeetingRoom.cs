using System.Linq;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Power. Planned cards are upgraded when drawn. When upgraded, also plan a card from your hand on play.
/// </summary>
public class MeetingRoom() : FeAnnaModCard(2,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<MeetingRoomPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

        if (IsUpgraded && CombatState is not null)
        {
            CardModel? chosen = (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), 1),
                context: choiceContext, player: Owner, filter: null, source: this)).FirstOrDefault();

            if (chosen != null)
                await Plan(choiceContext, chosen);
        }
    }
}
