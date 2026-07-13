using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Vantage (buff): at the end of your turn, deal damage equal to the stacks to each enemy
/// intending to attack. Removed when the owner takes unblocked combat (attack) damage.
/// </summary>
public class VantagePower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // End of the owner's turn: strike every enemy that intends to attack for Amount.
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Amount <= 0 || !participants.Contains(Owner))
        {
            await base.AfterSideTurnEnd(choiceContext, side, participants);
            return;
        }

        var attackers = CombatState.HittableEnemies
            .Where(e => e.Monster?.IntendsToAttack ?? false)
            .ToList();

        if (attackers.Count > 0)
        {
            Flash();
            await CreatureCmd.TriggerAnim(Owner, "attack", Owner.Player?.Character.CastAnimDelay ?? 0f);
            // ValueProp.Move => counts as a normal attack (scales with Strength, amplified by Vulnerable).
            foreach (var enemy in attackers)
                await CreatureCmd.Damage(choiceContext, enemy, Amount, ValueProp.Move, Owner, null);
        }

        await base.AfterSideTurnEnd(choiceContext, side, participants);
    }

    // Remove when the owner takes unblocked attack damage.
    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner && result.UnblockedDamage > 0 && props.IsPoweredAttack()
            && !Owner.HasPower<SteadyVantagePower>())
        {
            Flash();
            await PowerCmd.Remove(this);
        }

        await base.AfterDamageReceived(choiceContext, target, result, props, dealer, cardSource);
    }
}
