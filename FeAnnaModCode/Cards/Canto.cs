using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Draw X (X+1) cards from your Plan pile (each with its cost reduced by 1 until played).
/// </summary>
public class Canto() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var count = ResolveEnergyXValue() + (IsUpgraded ? 1 : 0);
        await DrawPlanned(choiceContext, count);
    }
}
