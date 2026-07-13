using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// X-cost. Spend X, then gain 8 (10) Block X times (X = energy spent). Unplayable unless you have
/// enough Pocket Change to Spend all the energy it would consume.
/// </summary>
public class Armory() : FeAnnaModCard(-1,
    CardType.Skill, CardRarity.Common,
    TargetType.None)
{
    private const int BlockAmount = 8;
    private const int UpgradedBlockAmount = 10;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(BlockAmount, ValueProp.Move)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend)];

    // X-cost consumes all energy, so X == current energy. Hard-block unless the owner can Spend that
    // much Pocket Change. Outside combat there is no energy to gate on.
    protected override bool IsPlayable =>
        CombatState is null || PocketChange >= (Owner.PlayerCombatState?.Energy ?? 0);

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var x = play.Resources.EnergySpent;
        if (x > 0)
            await Spend(choiceContext, x);

        for (var i = 0; i < x; i++)
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UpgradedBlockAmount - BlockAmount);
    }
}
