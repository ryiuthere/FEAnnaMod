using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 4 Block. Sell 5 (gain 5 Pocket Change). Exhaust.
/// </summary>
public class Bullion() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Token,
    TargetType.None)
{
    private const int BlockAmount = 3;
    private const int BlockUpgradeAmount = 2;
    private const int SellAmount = 1;

    // Not attainable via random generation
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    
    // Token: render as a colorless card. Only visual/category; keeps it out of the colorless pool.
    public override CardPoolModel VisualCardPool => ModelDb.CardPool<ColorlessCardPool>();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(BlockAmount, ValueProp.Move), new IntVar("Sell", SellAmount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, CardKeyword.Retain];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Sell)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await Sell(choiceContext, DynamicVars["Sell"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(BlockUpgradeAmount);
    }
}
