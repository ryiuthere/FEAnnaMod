using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Transform 1 card in your hand into a Bullion. Costs 0 when upgraded.
/// </summary>
public class SellWares() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Bullion>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        CardModel? chosen = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1),
            context: choiceContext, player: Owner, filter: null, source: this)).FirstOrDefault();

        if (chosen != null)
        {
            CardModel bullion = CombatState.CreateCard<Bullion>(Owner);
            await CardCmd.Transform(chosen, bullion);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
