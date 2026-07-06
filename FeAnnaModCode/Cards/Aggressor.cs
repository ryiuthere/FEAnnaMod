using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Double (Triple) your Vantage. Gain 1 Vulnerable. Exhaust.
/// </summary>
public class Aggressor() : FeAnnaModCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int Multiplier = 2;
    private const int UpgradedMultiplier = 3;
    private const int VulnerableAmount = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Vulnerable", VulnerableAmount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<VantagePower>(), HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // Multiply current Vantage by adding (multiplier - 1) times the current amount.
        var current = Owner.Creature.GetPowerAmount<VantagePower>();
        var multiplier = IsUpgraded ? UpgradedMultiplier : Multiplier;
        var added = current * (multiplier - 1);
        if (added > 0)
            await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, added, Owner.Creature, this);

        await PowerCmd.Apply<VulnerablePower>(choiceContext, Owner.Creature, DynamicVars["Vulnerable"].BaseValue, Owner.Creature, this);
    }
}
