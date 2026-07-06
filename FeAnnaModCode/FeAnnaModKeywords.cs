using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace FeAnnaMod.FeAnnaModCode;

/// <summary>
/// Custom card keywords for this mod. BaseLib auto-registers any static <see cref="CardKeyword"/>
/// field tagged with <see cref="CustomEnumAttribute"/>, injecting a new enum value at load and
/// wiring its localization (see card_keywords.json: FEANNAMOD-SPENDTHRIFT.title/description).
/// </summary>
public static class FeAnnaModKeywords
{
    /// <summary>
    /// Spendthrift X: if you have at least X Bullion, an extra effect occurs.
    /// The "X" is per-card, so cards show it with their own DynamicVar in the description
    /// (e.g. "*Spendthrift !Spend!:") and gate the bonus via FeAnnaModCard.HasSpendthrift(x).
    /// This field only registers the styled word + hover tooltip.
    /// </summary>
    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Spendthrift;

    /// <summary>
    /// Sell X: gain X Pocket Change. The "X" is per-card, shown via the card's own DynamicVar
    /// (e.g. "*Sell !Sell!") and resolved by FeAnnaModCard.Sell(x). This field only registers the
    /// styled word + hover tooltip (see card_keywords.json: FEANNAMOD-SELL.title/description).
    /// </summary>
    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Sell;

    /// <summary>
    /// Spend X: lose X Pocket Change; the card is only playable if you have at least X Pocket Change.
    /// The "X" is per-card, shown via the card's own DynamicVar (e.g. "*Spend !Spend!") and wired by
    /// FeAnnaModCard.Spend(x) / CanSpend(x). This field only registers the styled word + hover tooltip
    /// (see card_keywords.json: FEANNAMOD-SPEND.title/description).
    /// </summary>
    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Spend;

    /// <summary>
    /// Plan: move a card to the bottom of your Plan pile. While your Plan pile has cards, at the
    /// start of your turn you draw one from it with its cost reduced by 1 until played. Cards call
    /// FeAnnaModCard.Plan(card) to plan; the turn-start draw is driven by PlanPower.
    /// </summary>
    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Plan;
}
