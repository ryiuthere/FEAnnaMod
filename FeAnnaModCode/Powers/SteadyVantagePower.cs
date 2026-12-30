using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace FeAnnaMod.FeAnnaModCode.Powers;

/// <summary>
/// Steady (buff): while active, the owner does not lose Vantage from taking unblocked
/// attack damage (checked in <see cref="VantagePower"/>). Wears off at the start of the
/// owner's next turn, so it covers the enemy turn in between.
/// </summary>
public class SteadyVantagePower : FeAnnaModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VantagePower>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
            await PowerCmd.Remove(this);

        await base.AfterPlayerTurnStart(choiceContext, player);
    }
}
