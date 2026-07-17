using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Ethereal. Spend 2 (lose 2 Pocket Change). Gain 8 Vantage. Loses Ethereal when upgraded.
/// Only playable if you have at least 2 Pocket Change.
/// </summary>
public class HiredHands() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int SpendAmount = 2;
    private const int VantageAmount = 8;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Spend", SpendAmount), new IntVar("Vantage", VantageAmount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend), HoverTipFactory.FromPower<VantagePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);
        await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
    }
}
