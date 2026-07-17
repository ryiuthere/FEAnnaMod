using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Bigger Purse (buff): the first Amount times the owner spends Pocket Change each turn, draw a card.
/// </summary>
public class BiggerPursePower : FeAnnaModPower
{
    private int _spentThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PocketChangePower>()];

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        // React to the owner spending Pocket Change (a negative change).
        if (power is PocketChangePower && power.Owner == Owner && amount < 0 && Owner.Player is { } player)
        {
            _spentThisTurn++;
            if (_spentThisTurn <= Amount)
            {
                Flash();
                await CardPileCmd.Draw(choiceContext, 1, player);
            }
        }

        await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
            _spentThisTurn = 0;

        await base.AfterPlayerTurnStart(choiceContext, player);
    }
}
