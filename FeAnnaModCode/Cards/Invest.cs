using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Spend 1 (lose 1 Pocket Change). Gain 6 (9) Block. Add 2 Bullion to your hand.
/// Only playable if you have at least 1 Pocket Change.
/// </summary>
public class Invest() : FeAnnaModCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None)
{
    private const int SpendAmount = 1;
    private const int BlockAmount = 6;
    private const int UpgradedBlockAmount = 9;
    private const int BullionCount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Spend", SpendAmount), new BlockVar(BlockAmount, ValueProp.Move), new IntVar("Bullion", BullionCount)];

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

        var count = (int)DynamicVars["Bullion"].BaseValue;
        for (var i = 0; i < count; i++)
        {
            var bullion = CombatState.CreateCard<Bullion>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(bullion, PileType.Hand, Owner, CardPilePosition.Top);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UpgradedBlockAmount - BlockAmount);
    }
}
