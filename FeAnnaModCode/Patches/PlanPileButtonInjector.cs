using System;
using FeAnnaMod.FeAnnaModCode.Character;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Screens;

namespace FeAnnaMod.FeAnnaModCode.Patches;

/// <summary>
/// Adds a "Plan" button next to the combat pile buttons and opens the base game's pile grid on click.
///
/// If <see cref="ScenePath"/> exists it is instanced for the visuals (edit the look freely in the
/// Godot editor -- use STANDARD nodes only and attach NO script, so nothing needs registering).
/// The scene's optional child Label named "Count" is kept in sync. If the scene is missing, a plain
/// code-built button (mirroring the Exhaust icon) is used instead.
///
/// Patches <see cref="NCombatUi.Activate(CombatState)"/> (runs once per combat, not inlined).
/// </summary>
[HarmonyPatch(typeof(NCombatUi), "Activate")]
internal static class PlanPileButtonInjector
{
    private const string ButtonName = "PlanPileButton";
    private const string ScenePath = "res://FeAnnaMod/scenes/plan_pile_button.tscn";
    private const string LogFile = @"C:\Users\ralst\Documents\feannamod_debug.txt";

    // Screen center of the Plan button; read by PlanPile.GetTargetPosition so cards animate here.
    internal static Vector2? PlanButtonCenter;

    // Offset from the Exhaust button; tune to taste.
    private static readonly Vector2 Offset = new(0f, -140f);

    [HarmonyPostfix]
    private static void Postfix(NCombatUi __instance, CombatState state)
    {
        try
        {
            var player = LocalContext.GetMe(state);
            if (player == null)
            {
                Log("player is null; skipping.");
                return;
            }

            var exhaust = __instance.ExhaustPile;
            var parent = exhaust.GetParent();

            if (parent.GetNodeOrNull<Button>(ButtonName) != null)
                return;

            var pile = CardPile.Get(PlanPile.Plan, player);

            var button = LoadSceneButton() ?? BuildFallbackButton(exhaust);
            button.Name = ButtonName;
            button.FocusMode = Control.FocusModeEnum.None;
            parent.AddChild(button);
            button.GlobalPosition = exhaust.GlobalPosition + Offset;
            PlanButtonCenter = button.GlobalPosition + button.Size * 0.5f;

            // Hover like the pile buttons: scale ONLY the icon, and show a hover tip.
            var iconNode = button.GetNodeOrNull<Control>("Icon") ?? (Control)button;
            iconNode.PivotOffset = iconNode.Size * 0.5f;

            var tipTitle = new LocString("card_keywords", "FEANNAMOD-PLAN.title");
            var tipDescription = new LocString("card_keywords", "FEANNAMOD-PLAN.description");

            button.MouseEntered += () =>
            {
                iconNode.CreateTween().TweenProperty(iconNode, "scale", Vector2.One * 1.25f, 0.05f);
                var tip = NHoverTipSet.CreateAndShow(button, new HoverTip(tipTitle, tipDescription));
                if (tip != null)
                    tip.GlobalPosition = button.GlobalPosition + new Vector2(-320f, -125f);
            };
            button.MouseExited += () =>
            {
                iconNode.CreateTween().TweenProperty(iconNode, "scale", Vector2.One, 0.05f);
                NHoverTipSet.Remove(button);
            };

            button.Pressed += () =>
            {
                if (pile != null)
                    NCardPileScreen.ShowScreen(pile, Array.Empty<string>());
            };

            // Count: a scene "Count" Label if present, else the button's own text.
            // Hidden until the pile first gets a card, then stays visible for the rest of combat
            // (like the Exhaust pile). A new button is built each combat, so this resets per combat.
            var countLabel = button.GetNodeOrNull<Label>("Count");
            var hasShown = false;
            void Refresh()
            {
                var count = pile?.Cards.Count ?? 0;
                var n = count.ToString();
                if (countLabel != null)
                    countLabel.Text = n;
                else
                    button.Text = n;

                if (count > 0)
                    hasShown = true;
                button.Visible = hasShown;
            }

            if (pile != null)
                pile.ContentsChanged += Refresh;
            Refresh();

            Log($"button ready (scene={(countLabel != null || ResourceLoader.Exists(ScenePath))}) at {button.GlobalPosition}.");
        }
        catch (Exception e)
        {
            Log("FAILED: " + e);
        }
    }

    // Instances the editable scene if it exists and its root is a Button; otherwise null.
    private static Button? LoadSceneButton()
    {
        try
        {
            if (!ResourceLoader.Exists(ScenePath))
                return null;

            var scene = ResourceLoader.Load<PackedScene>(ScenePath);
            var node = scene?.Instantiate();
            if (node is Button button)
                return button;

            Log("scene root is not a Button; using fallback.");
            node?.QueueFree();
            return null;
        }
        catch (Exception e)
        {
            Log("scene load failed: " + e.Message);
            return null;
        }
    }

    // Plain code-built button mirroring the Exhaust icon, with the default box removed.
    private static Button BuildFallbackButton(Control exhaust)
    {
        var button = new Button { Flat = true };

        if (exhaust.Size != Vector2.Zero)
        {
            button.CustomMinimumSize = exhaust.Size;
            button.Size = exhaust.Size;
        }

        var iconTexture = exhaust.GetNodeOrNull("Icon") switch
        {
            TextureRect tr => tr.Texture,
            Sprite2D sp => sp.Texture,
            _ => (Texture2D?)null,
        };
        if (iconTexture != null)
        {
            button.Icon = iconTexture;
            button.IconAlignment = HorizontalAlignment.Center;
            button.ExpandIcon = true;
        }

        var empty = new StyleBoxEmpty();
        button.AddThemeStyleboxOverride("normal", empty);
        button.AddThemeStyleboxOverride("hover", empty);
        button.AddThemeStyleboxOverride("pressed", empty);
        button.AddThemeStyleboxOverride("focus", empty);
        button.AddThemeStyleboxOverride("disabled", empty);

        return button;
    }

    private static void Log(string msg)
    {
        MainFile.Logger.Info("PlanPileButton: " + msg);
        try
        {
            System.IO.File.AppendAllText(LogFile, $"{DateTime.Now:HH:mm:ss} {msg}\n");
        }
        catch
        {
            // ignore file logging failures
        }
    }
}
