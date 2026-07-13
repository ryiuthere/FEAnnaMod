using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Formation (buff): whenever the owner gains Vantage, each ally (other players) gains half that
/// amount (rounded down).
/// </summary>
public class FormationPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        // React only to the owner gaining Vantage (a positive change). Halving with floor means the
        // ally-side chain terminates, so this can't loop with another player's Formation.
        if (power is VantagePower && power.Owner == Owner && amount > 0)
        {
            var half = (int)(amount / 2);
            if (half > 0)
            {
                Flash();
                foreach (var ally in CombatState.Allies)
                {
                    if (ally == Owner)
                        continue;

                    await PowerCmd.Apply<VantagePower>(new ThrowingPlayerChoiceContext(), ally, half, Owner, null);
                }
            }
        }

        await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }
}
