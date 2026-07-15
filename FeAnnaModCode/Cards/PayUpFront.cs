using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Spend 5 (lose 5 Pocket Change). The next card (two cards when upgraded) you play is played an
/// additional time. Only playable if you have at least 5 Pocket Change.
/// </summary>
public class PayUpFront() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int SpendAmount = 5;
    private const int DuplicateCount = 1;
    private const int UpgradedDuplicateCount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Spend", SpendAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend), HoverTipFactory.FromPower<DuplicationPower>()];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);

        var count = IsUpgraded ? UpgradedDuplicateCount : DuplicateCount;
        await PowerCmd.Apply<DuplicationPower>(choiceContext, Owner.Creature, count, Owner.Creature, this);
    }
}
