using System.Reflection;
using Godot;
using HarmonyLib;
using LoneSwordKnight.Code.Patches;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace LoneSwordKnight.Code.Tests;

[ModInitializer(nameof(Initialize))]
public static class TestMainFile
{
    public const string ModId = "LoneSwordKnightTest";
    private const string EnvRunTests = "LONESWORDKNIGHT_RUN_TESTS";
    private const string EnvFilter = "LONESWORDKNIGHT_TEST_FILTER";
    private const string EnvOutput = "LONESWORDKNIGHT_TEST_OUTPUT";

    private static bool _autoRunStarted;

    public static Logger Logger { get; } = new(ModId, LogType.Generic);

    internal static bool IsArmed => System.Environment.GetEnvironmentVariable(EnvRunTests) == "1";

    public static void Initialize()
    {
        if (!IsArmed) return;

        ModPatcher.Create(ModId, Logger)
            .Add(typeof(BootTimingPatch))
            .Add(typeof(ScreenShakeTestModePatch))
            .Add(typeof(FtueTestModePatch))
            .Add(typeof(CombatStateTrackerTestModePatch))
            .PatchAll();
    }

    internal static void OnEssentialReady()
    {
        if (!IsArmed || _autoRunStarted) return;
        _autoRunStarted = true;
        Callable.From(() => { TaskHelper.RunSafely(AutoRunAsync()); }).CallDeferred();
    }

    private static async Task AutoRunAsync()
    {
        var exitCode = 1;
        try
        {
            await WaitForSaveManagerReady();
            var cts = new CancellationTokenSource(TimeSpan.FromMinutes(10));
            var harness = new CardTestRunner();
            var result = await harness.RunAllTestsAsync(
                SeedHelper.GetRandomSeed(),
                cts.Token,
                System.Environment.GetEnvironmentVariable(EnvFilter));

            var output = System.Environment.GetEnvironmentVariable(EnvOutput);
            if (string.IsNullOrEmpty(output))
                output = ProjectSettings.GlobalizePath("user://loneswordknight_tests.json");
            result.WriteJson(output);
            Logger.Info($"Test results written to {output}");
            exitCode = result.Success ? 0 : 1;
        }
        catch (Exception e)
        {
            Logger.Error($"Test run crashed: {e}");
        }
        finally
        {
            var tree = (SceneTree)Engine.GetMainLoop();
            tree.Quit(exitCode);
        }
    }

    private static async Task WaitForSaveManagerReady()
    {
        var tree = (SceneTree)Engine.GetMainLoop();
        var isPrefsLoadedProp = typeof(SaveManager).GetProperty("IsPrefsLoaded", BindingFlags.Public | BindingFlags.Instance);
        for (var i = 0; i < 300; i++)
        {
            var ready = isPrefsLoadedProp != null
                ? (bool)isPrefsLoadedProp.GetValue(SaveManager.Instance)!
                : (object?)SaveManager.Instance.PrefsSave != null;
            if (ready) break;
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }
    }
}

[HarmonyPatch(typeof(OneTimeInitialization), nameof(OneTimeInitialization.ExecuteEssential))]
internal static class BootTimingPatch
{
    private static bool Prepare() => TestMainFile.IsArmed;

    [HarmonyPostfix]
    private static void Postfix() => TestMainFile.OnEssentialReady();
}

[HarmonyPatch(typeof(SaveManager), nameof(SaveManager.SeenFtue))]
internal static class FtueTestModePatch
{
    private static bool Prepare() => TestMainFile.IsArmed;

    [HarmonyPrefix]
    private static bool Prefix(ref bool __result)
    {
        if (TestMode.IsOff) return true;
        __result = true;
        return false;
    }
}

[HarmonyPatch(typeof(NGame))]
internal static class ScreenShakeTestModePatch
{
    private static bool Prepare() => TestMainFile.IsArmed;

    [HarmonyPatch(nameof(NGame.ScreenShake))]
    [HarmonyPrefix]
    private static bool SkipShake() => TestMode.IsOff;

    [HarmonyPatch(nameof(NGame.ScreenRumble))]
    [HarmonyPrefix]
    private static bool SkipRumble() => TestMode.IsOff;

    [HarmonyPatch(nameof(NGame.ScreenShakeTrauma))]
    [HarmonyPrefix]
    private static bool SkipTrauma() => TestMode.IsOff;
}

/// Skip UI-only CombatStateChanged broadcast in headless TestMode so third-party Workshop mods
/// subscribed to CombatStateChanged do not trip STS2's TestMode backend-subscriber assertion.
[HarmonyPatch(typeof(CombatStateTracker), nameof(CombatStateTracker.NotifyCombatStateChanged))]
internal static class CombatStateTrackerTestModePatch
{
    private static bool Prepare() => TestMainFile.IsArmed;

    [HarmonyPrefix]
    private static bool Prefix() => TestMode.IsOff;
}
