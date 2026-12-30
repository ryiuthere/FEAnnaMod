using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Bigger Purse (buff): the first Amount times the owner spends Pocket Change each turn, draw a card.
/// Playing more copies adds to Amount (Counter stacking), raising the per-turn limit.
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

    // Reset at turn end rather than turn start, so start-of-turn spends (Shopping Spree) always count
    // towards the new turn regardless of the order the powers were played in.
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            _spentThisTurn = 0;

        await base.AfterSideTurnEnd(choiceContext, side, participants);
    }
}
