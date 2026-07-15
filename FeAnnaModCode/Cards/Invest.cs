using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Spend 3 (lose 1 Pocket Change). Gain 5 Block 3 times.
/// Only playable if you have at least 3 Pocket Change.
/// </summary>
public class Invest() : FeAnnaModCard(2,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None)
{
    private const int SpendAmount = 3;
    private const int BlockAmount = 5;
    private const int BlockMultiplier = 3;
    private const int UpgradedBlockAmount = 6;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Spend", SpendAmount), 
            new BlockVar(BlockAmount, ValueProp.Move),
            new IntVar("BlockMultiplier", BlockMultiplier)];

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
        

        for (var i = 0; i < BlockMultiplier; i++)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UpgradedBlockAmount - BlockAmount);
    }
}
