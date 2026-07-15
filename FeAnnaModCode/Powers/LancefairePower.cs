using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Lancefaire (buff): whenever the owner gains Vantage, deal that much damage to a random enemy.
/// </summary>
public class LancefairePower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VantagePower>()];

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        // React only to the owner gaining Vantage (a positive change).
        if (power is VantagePower && power.Owner == Owner && amount > 0)
        {
            var enemies = CombatState.HittableEnemies;
            if (enemies.Count > 0 && Owner.Player is { } player
                && player.RunState.Rng.CombatTargets.NextItem(enemies) is { } target)
            {
                Flash();
                await CreatureCmd.Damage(choiceContext, target, amount, ValueProp.Unpowered, Owner, null);
            }
        }

        await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }
}
