using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// This turn, whenever a card is exhausted, draw 2 (3) cards.
/// </summary>
public class CashFlow() : FeAnnaModCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const int DrawAmount = 2;
    private const int UpgradedDrawAmount = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Draw", DrawAmount)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<CashFlowPower>(choiceContext, Owner.Creature, DynamicVars["Draw"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Draw"].UpgradeValueBy(UpgradedDrawAmount - DrawAmount);
    }
}
