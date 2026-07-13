using System.Linq;
using FeAnnaMod.FeAnnaModCode.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Cash Flow (buff, this turn): whenever the owner plays a Bullion, draw a card. Wears off at the
/// end of the owner's turn.
/// </summary>
public class CashFlowPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Bullion>()];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is Bullion && cardPlay.Card.Owner.Creature == Owner && Owner.Player is { } player)
        {
            Flash();
            await CardPileCmd.Draw(choiceContext, 1, player);
        }

        await base.AfterCardPlayed(choiceContext, cardPlay);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);

        await base.AfterSideTurnEnd(choiceContext, side, participants);
    }
}
