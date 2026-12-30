using System.Linq;
using FeAnnaMod.FeAnnaModCode.Character;
using FeAnnaMod.FeAnnaModCode.Modifiers;
using FeAnnaMod.FeAnnaModCode.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Cards;

/// <summary>
/// Gain 4 (8) Vantage. Exhaust an Attack from your hand and permanently increase this card's Vantage
/// by that Attack's base damage for the rest of the combat. Plan (routed into the Plan pile).
/// The combat bonus lives on this card instance and is reset at the start of each combat.
/// </summary>
public class LevinSword() : FeAnnaModCard(2,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const int BaseVantage = 4;
    private const int UpgradedBaseVantage = 8;

    private int _printedBase = BaseVantage;
    private int _combatBonus;
    private ICombatState? _bonusCombat;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Vantage", BaseVantage)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(FeAnnaModKeywords.Plan), HoverTipFactory.FromPower<VantagePower>()];

    // Plan: after being played, this card is routed into the Plan pile (bottom) rather than discard.
    protected override PileType GetResultPileTypeForCardPlay() => PlanPile.Plan;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null)
        {
            return;
        }

        // New combat -> drop last combat's accumulated bonus.
        ResetIfNewCombat();

        await PowerCmd.Apply<VantagePower>(choiceContext, Owner.Creature, DynamicVars["Vantage"].BaseValue, Owner.Creature, this);

        // Exhaust a chosen Attack from hand and bank its base damage as extra Vantage for this combat.
        var hasAttack = PileType.Hand.GetPile(Owner).Cards.Any(c => c != this && c.Type == CardType.Attack);
        if (hasAttack)
        {
            var chosen = (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
                context: choiceContext, player: Owner,
                filter: c => c.Type == CardType.Attack, source: this)).FirstOrDefault();

            if (chosen != null)
            {
                _combatBonus += GetBaseDamage(chosen);
                DynamicVars["Vantage"].BaseValue = _printedBase + _combatBonus;
                await CardCmd.Exhaust(choiceContext, chosen);
            }
        }

        // Routing self into the Plan pile is a Plan; ensure PlanPower and fire the trigger (Keikaku, etc.).
        if (!Owner.Creature.HasPower<PlanPower>())
            await PowerCmd.Apply<PlanPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        PlanModifier.AddFromPlay(this);
        await NotifyPlanned(choiceContext, Owner.Creature);
    }

    public override Task BeforeCombatStart()
    {
        _combatBonus = 0;
        _bonusCombat = null;
        DynamicVars["Vantage"].BaseValue = _printedBase;
        return base.BeforeCombatStart();
    }

    protected override void OnUpgrade()
    {
        _printedBase = UpgradedBaseVantage;
        DynamicVars["Vantage"].BaseValue = _printedBase + _combatBonus;
    }

    private void ResetIfNewCombat()
    {
        if (ReferenceEquals(CombatState, _bonusCombat))
            return;

        _bonusCombat = CombatState;
        _combatBonus = 0;
        DynamicVars["Vantage"].BaseValue = _printedBase;
    }

    // The exhausted Attack's printed base damage (ignores Strength/buffs). Handles both flat-damage
    // cards ("Damage" var) and calculated-damage cards ("CalculationBase" var, e.g. Spear).
    private static int GetBaseDamage(CardModel card)
    {
        var dv = card.DynamicVars;
        if (dv.ContainsKey("Damage"))
            return (int)dv.Damage.BaseValue;
        if (dv.ContainsKey("CalculationBase"))
            return (int)dv.CalculationBase.BaseValue;
        return 0;
    }
}
