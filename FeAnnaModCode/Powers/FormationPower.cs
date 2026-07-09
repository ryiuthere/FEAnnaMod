using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Formation (buff): whenever the owner gains Block, each ally (other players) gains 1 Vantage.
/// </summary>
public class FormationPower : FeAnnaModPower
{
    private const int VantagePerTrigger = 1;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature == Owner && amount > 0)
        {
            Flash();
            foreach (var ally in CombatState.Allies)
            {
                if (ally == Owner)
                    continue;

                await PowerCmd.Apply<VantagePower>(new ThrowingPlayerChoiceContext(), ally, VantagePerTrigger, Owner, null);
            }
        }

        await base.AfterBlockGained(creature, amount, props, cardSource);
    }
}
