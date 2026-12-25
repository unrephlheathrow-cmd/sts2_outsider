using System.Reflection;
using Godot.Bridge;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using SpearGuard.Code.Patches;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace SpearGuard.Code;

[ModInitializer(nameof(Initialize))]
public static class SpearGuardMainFile
{
    public const string ModId = "SpearGuard";

    public static Logger Logger { get; } = new(ModId, LogType.Generic);

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();
        ScriptManagerBridge.LookupScriptsInAssembly(assembly);

        ModPatcher.Create(ModId, Logger)
            .Add(typeof(UnarmedDamagePatch))
            .Add(typeof(TargetFilterPatch))
            .Add(typeof(GrantedLinkedDrawDescriptionPatch))
            .Add(typeof(BattleTestedPlatingPatch))
            .Add(typeof(SimplifyPatch))
            .Add(typeof(RelicMechanicsPatch))
            .Add(typeof(SharedKeywordUnifyPatch))
            .PatchAll();

        Logger.Info("SpearGuard mod initialized.");
    }
}
