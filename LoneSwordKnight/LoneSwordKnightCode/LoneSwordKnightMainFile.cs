using System.Reflection;
using Godot.Bridge;
using LoneSwordKnight.Code.Core;
using LoneSwordKnight.Code.Patches;
using LoneSwordKnight.Code.Powers;
using LoneSwordKnight.Code.Relics;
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

        SharedKeywordRuntime.RegisterCautiousBypass(
            ModId,
            static (owner, _) =>
                owner.Creature.HasPower<PhantomRapierPower>()
                || owner.Creature.HasPower<HighStancePower>()
                || owner.GetRelic<GoldSwordTassel>()?.IsReadyThisCombat == true,
            static (owner, card) =>
                ReferenceEquals(LoneSwordModel.GetTracker(owner).HighStanceBypassCard, card)
                || owner.Creature.HasPower<PhantomRapierPower>()
                || owner.GetRelic<GoldSwordTassel>()?.TryConsumeForManualCautiousPlay() == true);

        ModPatcher.Create(ModId, Logger)
            .Add(typeof(RareMechanicsPatch))
            .Add(typeof(TargetFilterPatch))
            .Add(typeof(SharedKeywordUnifyPatch))
            .PatchAll();

        Logger.Info("LoneSwordKnight mod initialized.");
    }
}
