using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Spend 1 (lose 1 Pocket Change). Gain 3 Block. Add a Bullion to your hand.
/// Only playable if you have at least 1 Pocket Change.
/// </summary>
public class Exchange() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Basic,
    TargetType.None)
{
    private const int SpendAmount = 1;
    private const int BlockAmount = 3;
    private const int BullionCount = 1;
    private const int BullionUpgradeCount = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Spend", SpendAmount), new BlockVar(BlockAmount, ValueProp.Move), new IntVar("BullionCount", BullionCount)];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend), HoverTipFactory.FromCard<Bullion>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);

        var bullion = CombatState.CreateCard<Bullion>(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(bullion, PileType.Hand, Owner, CardPilePosition.Top);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BullionCount"].BaseValue += BullionUpgradeCount;
    }
}
