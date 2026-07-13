using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Ethereal. Spend 1 (lose 1 Pocket Change). Gain 6 Vantage. Spendthrift 1: gain 3 more. Loses
/// Ethereal when upgraded. Only playable if you have at least 1 Pocket Change.
/// </summary>
public class HiredHands() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int SpendAmount = 1;
    private const int VantageAmount = 6;
    private const int SpendthriftAmount = 1;
    private const int BonusAmount = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new IntVar("Spend", SpendAmount),
        new IntVar("Vantage", VantageAmount),
        new IntVar("Spendthrift", SpendthriftAmount),
        new IntVar("Bonus", BonusAmount),
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend),
        HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spendthrift),
        HoverTipFactory.FromPower<VantagePower>(),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);

        var vantage = DynamicVars["Vantage"].BaseValue;
        if (HasSpendthrift(SpendthriftAmount))
            vantage += DynamicVars["Bonus"].BaseValue;

        await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, vantage, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
    }
}
