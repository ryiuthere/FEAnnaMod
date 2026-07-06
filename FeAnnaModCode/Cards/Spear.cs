using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 14 damage. Spendthrift 1: Apply 1 (2) Weak.
/// </summary>
public class Spear() : FeAnnaModCard(2,
    CardType.Attack, CardRarity.Basic,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 14;
    private const int SpendthriftAmount = 1;
    private const int WeakAmount = 1;
    private const int UpgradedWeakAmount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(DamageAmount, ValueProp.Move),
        new IntVar("Spendthrift", SpendthriftAmount),
        new IntVar("Weak", WeakAmount)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spendthrift), HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
        {
            return;
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "attack", Owner.Character.CastAnimDelay);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).Targeting(play.Target).Execute(choiceContext);

        // Spendthrift 1: with at least 1 Bullion, weaken the target.
        if (HasSpendthrift(SpendthriftAmount))
            await PowerCmd.Apply<WeakPower>(choiceContext, play.Target, DynamicVars["Weak"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Weak"].UpgradeValueBy(UpgradedWeakAmount - WeakAmount);
    }
}
