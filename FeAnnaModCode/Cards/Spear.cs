using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 4 (7) damage. Deal additional damage equal to your Pocket Change.
/// </summary>
public class Spear() : FeAnnaModCard(2,
    CardType.Attack, CardRarity.Basic,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 4;
    private const int UpgradedDamageAmount = 7;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(DamageAmount, ValueProp.Move)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PocketChangePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
        {
            return;
        }

        var damage = DynamicVars.Damage.BaseValue + PocketChange;

        await CreatureCmd.TriggerAnim(Owner.Creature, "attack", Owner.Character.CastAnimDelay);
        await DamageCmd.Attack(damage).FromCard(this).Targeting(play.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
    }
}
