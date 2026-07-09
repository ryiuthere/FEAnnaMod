using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 2 (3) Bullion. Exhaust.
/// </summary>
public class Interest() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None)
{
    private const int BullionCount = 2;
    private const int UpgradedBullionCount = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("BullionCount", BullionCount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Bullion>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var count = (int)DynamicVars["BullionCount"].BaseValue;
        for (var i = 0; i < count; i++)
        {
            var bullion = CombatState.CreateCard<Bullion>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(bullion, PileType.Hand, Owner, CardPilePosition.Top);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BullionCount"].UpgradeValueBy(UpgradedBullionCount - BullionCount);
    }
}
