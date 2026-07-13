using System.Linq;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Deal 45 (55) damage. Plan any number of cards in your hand.
/// </summary>
public class RightfulKing() : FeAnnaModCard(4,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    private const int DamageAmount = 45;
    private const int UpgradedDamageAmount = 55;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(DamageAmount, ValueProp.Move)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null || play.Target is null)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        // Plan any number (0..hand size) of the cards left in hand.
        var max = PileType.Hand.GetPile(Owner).Cards.Count(c => c != this);
        if (max <= 0)
            return;

        var chosen = await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(new LocString("card_selection", "TO_PLAN"), 0, max),
            context: choiceContext, player: Owner, filter: null, source: this);

        foreach (var card in chosen.ToList())
            await Plan(choiceContext, card);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradedDamageAmount - DamageAmount);
    }
}
