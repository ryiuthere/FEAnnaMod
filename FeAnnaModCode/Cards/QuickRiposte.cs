using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 3 (5) Vantage for each card you have Planned.
/// </summary>
public class QuickRiposte() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    private const int VantagePerCard = 3;
    private const int UpgradedVantagePerCard = 5;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Vantage", VantagePerCard)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan), HoverTipFactory.FromPower<VantagePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        var planned = CardPile.Get(PlanPile.Plan, Owner)?.Cards.Count ?? 0;
        if (planned <= 0)
        {
            return;
        }

        var vantage = DynamicVars["Vantage"].BaseValue * planned;
        await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, vantage, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Vantage"].UpgradeValueBy(UpgradedVantagePerCard - VantagePerCard);
    }
}
