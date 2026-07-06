using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace FeAnnaMod.FeAnnaModCode.Character;

/// <summary>
/// A custom, hidden card pile used by the Plan mechanic. Cards planned from hand are stored here;
/// at the start of the turn a card is drawn back out (see <see cref="Powers.PlanPower"/>).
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

    // Cards in the Plan pile are not shown on the table (like the draw/discard piles).
    public override bool CardShouldBeVisible(CardModel card) => false;

    // Planned cards animate to the draw pile's location before disappearing into the pile.
    public override Vector2 GetTargetPosition(CardModel model, Vector2 size)
    {
        var drawPile = NCombatRoom.Instance!.Ui.DrawPile;
        return drawPile.GlobalPosition + drawPile.Size * 0.5f;
    }
}
