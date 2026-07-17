using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Coin Toss (buff): whenever the owner spends or gains Pocket Change, deal Amount damage to a random
/// enemy.
/// </summary>
public class CoinTossPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PocketChangePower>()];

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        // Any change to the owner's Pocket Change (spend or gain).
        if (power is PocketChangePower && power.Owner == Owner && amount != 0)
        {
            var enemies = CombatState.HittableEnemies;
            if (enemies.Count > 0 && Owner.Player is { } player
                && player.RunState.Rng.CombatTargets.NextItem(enemies) is { } target)
            {
                Flash();
                await CreatureCmd.Damage(choiceContext, target, Amount, ValueProp.Unpowered, Owner, null);
            }
        }

        await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }
}
