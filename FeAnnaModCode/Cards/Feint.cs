using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Plan. When drawn from the Plan pile: apply 1 Weak and 1 Vulnerable to all enemies, then discard.
/// Costs 0 when upgraded.
/// </summary>
public class Feint() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None)
{
    private const int WeakAmount = 1;
    private const int VulnerableAmount = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Weak", WeakAmount), new IntVar("Vulnerable", VulnerableAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan),
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>(),
    ];

    // Plan: after being played, this card is routed into the Plan pile (bottom) rather than discard.
    protected override PileType GetResultPileTypeForCardPlay() => PlanPile.Plan;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (!Owner.Creature.HasPower<PlanPower>())
            await PowerCmd.Apply<PlanPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

        // Feint routes itself into the Plan pile (GetResultPileTypeForCardPlay), which is a Plan.
        await NotifyPlanned(choiceContext, Owner.Creature);
    }

    public override async Task OnDrawnFromPlan(PlayerChoiceContext choiceContext)
    {
        if (CombatState is null)
        {
            return;
        }

        var enemies = CombatState.HittableEnemies;
        await PowerCmd.Apply<WeakPower>(choiceContext, enemies, DynamicVars["Weak"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, enemies, DynamicVars["Vulnerable"].BaseValue, Owner.Creature, this);

        await CardCmd.Discard(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
