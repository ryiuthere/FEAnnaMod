using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 4 Block. If you already have Vantage, gain 4 (7) Vantage.
/// </summary>
public class Wait() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int BlockAmount = 4;
    private const int VantageAmount = 4;
    private const int UpgradedVantageAmount = 7;

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(BlockAmount, ValueProp.Move), new IntVar("Vantage", VantageAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VantagePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);

        if (Owner.Creature.HasPower<VantagePower>())
            await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Vantage"].UpgradeValueBy(UpgradedVantageAmount - VantageAmount);
    }
}
