using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Shopping Spree (buff): at the start of the owner's turn, Spend {Amount} Pocket Change to draw
/// {Amount} cards. Does nothing if the owner can't afford the full Spend.
/// </summary>
public class ShoppingSpreePower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player && Amount > 0 && Owner.GetPowerAmount<PocketChangePower>() >= Amount)
        {
            Flash();
            await PowerCmd.Apply<PocketChangePower>(choiceContext, Owner, -Amount, Owner, null);
            await PowerCmd.Apply<SpendTrackerPower>(choiceContext, Owner, 1, Owner, null);
            await CardPileCmd.Draw(choiceContext, Amount, player);
        }

        await base.AfterPlayerTurnStart(choiceContext, player);
    }
}
