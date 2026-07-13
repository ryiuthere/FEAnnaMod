using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Steady (buff, this turn): while active, the owner does not lose Vantage from taking unblocked
/// attack damage (checked in <see cref="VantagePower"/>). Wears off at the end of the owner's turn.
/// </summary>
public class SteadyVantagePower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VantagePower>()];

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);

        await base.AfterSideTurnEnd(choiceContext, side, participants);
    }
}
