using FeAnnaMod.FeAnnaModCode.Cards;
using FeAnnaMod.FeAnnaModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Drives the Plan mechanic: at the start of the owner's turn, if their Plan pile has cards, draw
/// one from it into hand with its cost reduced by 1 until played. Applied automatically the first
/// time a card is planned (see FeAnnaModCard.Plan).
/// </summary>
public class PlanPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            var pile = CardPile.Get(PlanPile.Plan, player);
            if (pile is { IsEmpty: false })
            {
                var card = pile.Cards[0];
                Flash();
                await FeAnnaModCard.PullFromPlan(choiceContext, card);
            }
        }

        await base.AfterPlayerTurnStart(choiceContext, player);
    }
}
