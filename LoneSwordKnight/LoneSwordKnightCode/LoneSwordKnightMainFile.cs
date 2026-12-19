using System.Reflection;
using Godot.Bridge;
using LoneSwordKnight.Code.Patches;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace LoneSwordKnight.Code;

[ModInitializer(nameof(Initialize))]
public static class LoneSwordKnightMainFile
{
    public const string ModId = "LoneSwordKnight";

    public static Logger Logger { get; } = new(ModId, LogType.Generic);

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();
        ScriptManagerBridge.LookupScriptsInAssembly(assembly);

        ModPatcher.Create(ModId, Logger)
            .Add(typeof(RareMechanicsPatch))
            .Add(typeof(TargetFilterPatch))
            .PatchAll();

        Logger.Info("LoneSwordKnight mod initialized.");
    }
}
