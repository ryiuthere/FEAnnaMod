using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace FeAnnaMod.FeAnnaModCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
	public const string ModId = "FeAnnaMod"; //Used for resource filepath
	public const string ResPath = $"res://{ModId}";

	public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
		new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

	public static void Initialize()
	{
		//If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
		//Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(System.Reflection.Assembly.GetExecutingAssembly());

		Harmony harmony = new(ModId);

		harmony.PatchAll();

		// Startup marker: if you don't see this line in the log, you're running a stale DLL
		// (the build's copy-to-mods step failed, usually because the game was open during build).
		Logger.Info("FeAnnaMod Initialize OK (plan-button build).");
	}
}
