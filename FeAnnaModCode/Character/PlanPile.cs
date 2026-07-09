using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace FeAnnaMod.FeAnnaModCode.Character;

/// <summary>
/// A custom card pile used by the Plan mechanic. Cards planned from hand are stored here; at the
/// start of the turn a card is drawn back out (see <see cref="Powers.PlanPower"/>).
///
/// Cards are not shown on the table; the pile is inspected via the Plan pile button injected into
/// the combat UI (see <see cref="NPlanPileButton"/> and its Harmony patch), which opens the standard
/// pile-grid screen.
///
/// BaseLib auto-registers this pile: it finds the <see cref="CustomEnum"/> <see cref="PileType"/>
/// field below, generates the enum value, and instantiates the pile via the public parameterless
/// constructor (which forwards the generated value to the base constructor).
/// </summary>
public class PlanPile : CustomPile
{
    [CustomEnum]
    public static PileType Plan;

    public PlanPile() : base(Plan)
    {
    }

    public override LocString? Name => new LocString("card_keywords", "FEANNAMOD-PLAN.title");

    public override bool CardShouldBeVisible(CardModel card) => false;

    // Planned cards animate to the Plan pile button. Fall back to the draw pile if it isn't up yet.
    public override Vector2 GetTargetPosition(CardModel model, Vector2 size)
    {
        if (Patches.PlanPileButtonInjector.PlanButtonCenter is { } center)
            return center;

        var drawPile = NCombatRoom.Instance!.Ui.DrawPile;
        return drawPile.GlobalPosition + drawPile.Size * 0.5f;
    }
}
