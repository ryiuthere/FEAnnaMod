using FeAnnaMod.FeAnnaModCode.Cards;
using FeAnnaMod.FeAnnaModCode.Character;
using MegaCrit.Sts2.Core.Commands;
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

    // The Plan discount lasts until the card is played. Always use up the mark here, even without
    // Capital Gains, so a later undiscounted play of the same card can't trigger it.
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature == Owner && FeAnnaModCard.ConsumePlanDiscount(cardPlay.Card)
            && Owner.HasPower<CapitalGainsPower>())
        {
            await PowerCmd.Apply<PocketChangePower>(choiceContext, Owner, CapitalGainsPower.PocketChangePerPlay, Owner, cardPlay.Card);
        }

        await base.AfterCardPlayed(choiceContext, cardPlay);
    }
}
