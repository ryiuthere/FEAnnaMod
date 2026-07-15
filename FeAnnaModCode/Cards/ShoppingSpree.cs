using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Innate. Power. At the start of your turn, Spend 1 (2) to draw 1 (2) card(s).
/// </summary>
public class ShoppingSpree() : FeAnnaModCard(1,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    private const int Amount = 1;
    private const int UpgradedAmount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Amount", Amount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<ShoppingSpreePower>(choiceContext, Owner.Creature, DynamicVars["Amount"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Amount"].UpgradeValueBy(UpgradedAmount - Amount);
    }
}
