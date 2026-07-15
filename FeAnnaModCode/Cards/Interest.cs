using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 5 Block. Gain 1 (2) Bullion.
/// </summary>
public class Interest() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None)
{
    private const int BlockAmount = 5;
    private const int BullionCount = 1;
    private const int UpgradedBullionCount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(BlockAmount, ValueProp.Move),
        new IntVar("BullionCount", BullionCount)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Bullion>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);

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
