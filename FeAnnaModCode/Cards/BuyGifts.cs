using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Spend 3 (2 when upgraded). The next card you play this turn costs 1 less. Draw 1 card. Exhaust.
/// Only playable if you have enough Pocket Change.
/// </summary>
public class BuyGifts() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int SpendAmount = 3;
    private const int UpgradedSpendAmount = 2;
    private const int DrawAmount = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Spend", SpendAmount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend((int)DynamicVars["Spend"].BaseValue);

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);
        await PowerCmd.Apply<NextCardDiscountPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        await CardPileCmd.Draw(choiceContext, DrawAmount, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Spend"].UpgradeValueBy(UpgradedSpendAmount - SpendAmount);
    }
}
