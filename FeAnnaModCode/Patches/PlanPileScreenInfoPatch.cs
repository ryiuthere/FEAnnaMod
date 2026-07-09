using FeAnnaMod.FeAnnaModCode.Character;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Nodes.Screens;

namespace FeAnnaMod.FeAnnaModCode.Patches;

/// <summary>
/// Fills in the bottom info label of the pile-grid screen for the Plan pile. The base game only
/// sets it for Draw/Discard/Exhaust and hides it (default case) for any other pile type.
/// </summary>
[HarmonyPatch(typeof(NCardPileScreen), "_Ready")]
internal static class PlanPileScreenInfoPatch
{
    private const string InfoText =
        "Cards you have [gold]Planned[/gold]. At the start of your turn, draw the top card; it costs 1 less until played.";

    [HarmonyPostfix]
    private static void Postfix(NCardPileScreen __instance)
    {
        if (__instance.Pile.Type != PlanPile.Plan)
            return;

        var label = __instance.GetNodeOrNull<MegaRichTextLabel>("%BottomLabel");
        if (label == null)
            return;

        label.Text = "[center]" + InfoText;
        label.Visible = true;
    }
}
