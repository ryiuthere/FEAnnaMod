using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// A persistent debuff (kept in sync by <see cref="PocketChangePower"/>): reduces powered Block
/// gained by its stacks -- effectively negative Dexterity. This is the "hold too much Pocket Change"
/// tax. Bounded automatically because Pocket Change caps at 10 (so at most 2 stacks at -1 per 5).
/// </summary>
public class OverEncumberedPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Mirror of DexterityPower.ModifyBlockAdditive, negated: subtract Amount from powered Block.
    public override decimal ModifyBlockAdditive(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (cardSource != null)
        {
            if (cardSource.Owner.Creature != Owner)
                return 0m;
        }
        else if (Owner != target)
        {
            return 0m;
        }

        if (!props.IsPoweredCardOrMonsterMoveBlock())
            return 0m;

        return -Amount;
    }
}
