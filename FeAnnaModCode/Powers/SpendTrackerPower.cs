using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Hidden per-turn counter: the number of times the owner has spent Pocket Change this turn (one per
/// Spend event, regardless of amount). Incremented at every spend site; cleared at the owner's turn
/// end. Read by cards like Shrewd Strike (per-event scaling) and Feint (spent-any check).
/// </summary>
public class SpendTrackerPower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Bookkeeping only; never shown in the power bar.
    protected override bool IsVisibleInternal => false;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);

        await base.AfterSideTurnEnd(choiceContext, side, participants);
    }
}
