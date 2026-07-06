using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Spend 1 (lose 1 Pocket Change). Deal 7 (10) damage. Add a copy of this card to your hand. Exhaust.
/// Only playable if you have at least 1 Pocket Change.
/// </summary>
public class GlassLance() : FeAnnaModCard(0,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 7;
    private const int UpgradedDamageAmount = 10;
    private const int SpendAmount = 1;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Spend", SpendAmount), new DamageVar(DamageAmount, ValueProp.Move)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // Spend gates playability: unplayable unless the owner has enough Pocket Change.
    protected override bool IsPlayable => CanSpend(SpendAmount);

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Spend)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null)
        {
            return;
        }

        await Spend(choiceContext, DynamicVars["Spend"].BaseValue);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        // Put a copy (preserving upgrade) into hand.
        CardModel copy = CreateClone();
        await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
    }
}
