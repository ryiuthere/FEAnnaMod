using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Power. The first 1 (2) attack or skill you play each turn gains Plan. Draw an additional card from
/// your Plan pile each turn.
/// </summary>
public class MeetingRoom() : FeAnnaModCard(2,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    private const int Count = 1;
    private const int UpgradedCount = 2;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<MeetingRoomPower>(choiceContext, Owner.Creature, IsUpgraded ? UpgradedCount : Count, Owner.Creature, this);
    }
}
