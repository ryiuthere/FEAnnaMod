using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Power. The first 1 (2) time(s) you spend Pocket Change each turn, draw a card.
/// </summary>
public class BiggerPurse() : FeAnnaModCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int Count = 1;
    private const int UpgradedCount = 2;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PocketChangePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<BiggerPursePower>(choiceContext, Owner.Creature, IsUpgraded ? UpgradedCount : Count, Owner.Creature, this);
    }
}
