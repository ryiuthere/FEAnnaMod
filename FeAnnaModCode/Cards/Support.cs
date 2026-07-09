using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Draw 2 (3) cards. Gain 2 Vantage.
/// </summary>
public class Support() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int DrawAmount = 2;
    private const int UpgradedDrawAmount = 3;
    private const int VantageAmount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Draw", DrawAmount), new IntVar("Vantage", VantageAmount)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VantagePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, DynamicVars["Draw"].BaseValue, Owner);
        await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Draw"].UpgradeValueBy(UpgradedDrawAmount - DrawAmount);
    }
}
