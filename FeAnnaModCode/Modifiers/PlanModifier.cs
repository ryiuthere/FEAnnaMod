using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace FeAnnaMod.FeAnnaModCode.Modifiers;

/// <summary>
/// "Plan X" on a card: it was Planned and costs X less until played. Works on any card, including
/// base-game ones. Shows a "Plan X" line and tooltip (text in card_modifiers.json) and applies the
/// matching cost reduction. Planning the card again before playing it adds up.
///
/// Removed by <see cref="Powers.PlanPower"/> after the card is played, not in OnPlay: BaseLib 3.3.5
/// iterates the live modifier list there, so removing would throw.
/// </summary>
public class PlanModifier : CardModifier, ICustomModel
{
    // How much of Amount has already been taken off the card's cost.
    private int _applied;

    // Plan gained by the play in progress (e.g. Careful Strike). Kept apart from Amount because that
    // play still has to use up the old Plan, and the game clears "until played" discounts after it.
    private int _queued;

    private int Shown => _queued > 0 ? _queued : Amount;

    /// <summary>Add Plan X to a card that is not being played, and discount it right away.</summary>
    public static void Add(CardModel card, int amount)
    {
        GetOrAdd(card).Amount += amount;
        ApplyDiscount(card);
    }

    /// <summary>
    /// Add Plan X to a card that goes to the Plan pile because it is being played. Its discount is
    /// applied when it is drawn. Safe to call more than once per play (replays, several effects).
    /// </summary>
    public static void AddFromPlay(CardModel card, int amount = 1) => GetOrAdd(card)._queued = amount;

    /// <summary>Take any Plan not yet reflected in the card's cost off it.</summary>
    public static void ApplyDiscount(CardModel card)
    {
        if (card.GetModifier<PlanModifier>() is not { } plan)
            return;

        plan.Amount += plan._queued;
        plan._queued = 0;

        var missing = plan.Amount - plan._applied;
        if (missing <= 0)
            return;

        card.EnergyCost.AddUntilPlayed(-missing);
        plan._applied = plan.Amount;
    }

    /// <summary>
    /// Use up the card's Plan after a play. Returns true if it had any. Plan gained during this play stays.
    /// </summary>
    public static bool Consume(CardModel card)
    {
        if (card.GetModifier<PlanModifier>() is not { } plan)
            return false;

        var hadPlan = plan.Amount > 0;
        plan.Amount = 0;
        plan._applied = 0;

        if (plan._queued == 0)
            RemoveModifier(card, plan);

        return hadPlan;
    }

    public override void ModifyDescription(Creature? target, ref string description)
    {
        if (Shown <= 0)
            return;

        var line = $"[gold]{GetLoc("title").GetFormattedText()}[/gold].";
        description = string.IsNullOrEmpty(description) ? line : description + "\n" + line;
    }

    public override void AddTips(List<IHoverTip> tips)
    {
        if (Shown > 0)
            tips.Add(new HoverTip(GetLoc("title"), GetLoc("description")));
    }

    // Text uses {Plan} rather than the built-in {Amount}, so Plan gained by the current play shows too.
    public override LocString GetLoc(string subKey = "description")
    {
        var loc = base.GetLoc(subKey);
        loc.Add("Plan", (decimal)Shown);
        return loc;
    }

    private static PlanModifier GetOrAdd(CardModel card)
    {
        if (card.GetModifier<PlanModifier>() is { } existing)
            return existing;

        AddModifier<PlanModifier>(card);
        return card.GetModifier<PlanModifier>()!;
    }
}
