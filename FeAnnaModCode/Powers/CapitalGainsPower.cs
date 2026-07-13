using FeAnnaMod.FeAnnaModCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Capital Gains (buff): whenever the owner plays a card that was drawn from their Plan pile this
/// turn, gain 1 Pocket Change.
/// </summary>
public class CapitalGainsPower : FeAnnaModPower
{
    private const int PocketChangePerPlay = 1;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PocketChangePower>(), HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is FeAnnaModCard { WasPlannedThisTurn: true } planned && planned.Owner.Creature == Owner)
        {
            Flash();
            await PowerCmd.Apply<PocketChangePower>(choiceContext, Owner, PocketChangePerPlay, Owner, cardPlay.Card);
        }

        await base.AfterCardPlayed(choiceContext, cardPlay);
    }
}
