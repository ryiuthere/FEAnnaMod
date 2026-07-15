using System.Linq;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Multiplayer only. Spend 2 (lose 2 Pocket Change). Each ally gains a Coordinate (Upgraded when this
/// card is upgraded), which they play on their own turn to Plan cards from their hand.
///
/// Handing out a Token instead of prompting each ally directly avoids the cross-player selection soft
/// lock: forcing a non-actor player into CardSelectCmd.FromHand can collide with their own in-progress
/// selection (the hand-selection UI is a non-reentrant singleton). The ally resolves the Token whenever
/// they like, always as their own local choice.
/// </summary>
public class ProfitShare() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int SpendAmount = 2;

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Spend", SpendAmount)];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend), HoverTipFactory.FromCard<Coordinate>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);

        // Every ally (all players, including the caster) gains a Coordinate token in hand.
        foreach (var ally in CombatState.Allies.ToList())
        {
            if (ally.Player is not { } player)
                continue;

            var token = CombatState.CreateCard<Coordinate>(player);
            if (IsUpgraded)
            {
                token.UpgradeInternal();
                token.FinalizeUpgradeInternal();
            }

            await CardPileCmd.AddGeneratedCardToCombat(token, PileType.Hand, player, CardPilePosition.Top);
        }
    }
}
