using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 8 (11) Block. Plan 1 Ambush onto the bottom of your Plan pile.
/// </summary>
public class LayTrap() : FeAnnaModCard(2,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int BlockAmount = 8;
    private const int UpgradeBlockAmount = 4;
    private const int PlanCount = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(BlockAmount, ValueProp.Move), new IntVar("Plan", PlanCount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan), HoverTipFactory.FromCard<Ambush>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);

        var count = (int)DynamicVars["Plan"].BaseValue;
        for (var i = 0; i < count; i++)
        {
            var ambush = CombatState.CreateCard<Ambush>(Owner);
            await PlanGenerated(choiceContext, ambush);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UpgradeBlockAmount);
    }
}
