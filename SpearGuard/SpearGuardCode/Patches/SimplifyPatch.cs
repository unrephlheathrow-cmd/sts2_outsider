using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Patches;

/// <summary>
/// 简化：将卡牌主动打出时的原 OnPlay 跳过（原效果仅在被连携触发时由 SpearGuardCmd 执行）。
/// </summary>
[HarmonyPatch]
public static class SimplifyPatch
{
    private static readonly MethodInfo OnPlayMethod =
        typeof(CardModel).GetMethod("OnPlay", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)!;

    [HarmonyTargetMethod]
    private static MethodBase TargetMethod() =>
        typeof(CardModel)
            .GetNestedTypes(BindingFlags.NonPublic)
            .First(t => t.Name.Contains("<OnPlayWrapper>"))
            .GetMethod("MoveNext", BindingFlags.NonPublic | BindingFlags.Instance)!;

    [HarmonyPriority(Priority.Last)]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
    {
        var list = instructions.ToList();
        var assignMethod = typeof(BranchingPlayerChoiceContext).GetMethod(
            nameof(BranchingPlayerChoiceContext.AssignTaskAndWaitForPauseOrCompletion),
            BindingFlags.Public | BindingFlags.Instance)!;
        var pushMethod = typeof(PlayerChoiceContext).GetMethod(
            nameof(PlayerChoiceContext.PushModel),
            BindingFlags.Public | BindingFlags.Instance)!;
        var isSimplifiedMethod = typeof(SpearGuardModel).GetMethod(
            nameof(SpearGuardModel.IsSimplified),
            BindingFlags.Public | BindingFlags.Static)!;
        var completedTaskGetter = typeof(Task).GetProperty(
            nameof(Task.CompletedTask),
            BindingFlags.Public | BindingFlags.Static)!.GetMethod!;

        var assignIdx = -1;
        for (var i = 0; i < list.Count; i++)
        {
            if (list[i].Calls(assignMethod))
            {
                assignIdx = i;
                break;
            }
        }

        var stlocIdx = -1;
        if (assignIdx >= 0)
        {
            var minStlocIdx = Math.Max(0, assignIdx - 10);
            for (var i = assignIdx - 1; i >= minStlocIdx; i--)
            {
                if (list[i].IsStloc())
                {
                    stlocIdx = i;
                    break;
                }
            }
        }

        var pushIdx = -1;
        if (stlocIdx > 0)
        {
            var minPushIdx = Math.Max(0, stlocIdx - 30);
            for (var i = stlocIdx - 1; i >= minPushIdx; i--)
            {
                if (list[i].Calls(pushMethod))
                {
                    pushIdx = i;
                    break;
                }
            }
        }

        if (assignIdx < 0 || stlocIdx <= 0 || pushIdx <= 0)
        {
            SpearGuardMainFile.Logger.Error(
                $"SimplifyPatch failed to locate OnPlayWrapper anchors (assign={assignIdx}, stloc={stlocIdx}, push={pushIdx}).");
            return list;
        }

        var loadCard = new CodeInstruction(list[pushIdx - 1].opcode, list[pushIdx - 1].operand);
        loadCard.MoveLabelsFrom(list[pushIdx + 1]);

        var normalOnPlayLabel = il.DefineLabel();
        var storeTaskLabel = il.DefineLabel();
        list[pushIdx + 1].labels.Add(normalOnPlayLabel);
        list[stlocIdx].labels.Add(storeTaskLabel);

        list.InsertRange(pushIdx + 1, [
            loadCard,
            new CodeInstruction(OpCodes.Call, isSimplifiedMethod),
            new CodeInstruction(OpCodes.Brfalse, normalOnPlayLabel),
            new CodeInstruction(OpCodes.Call, completedTaskGetter),
            new CodeInstruction(OpCodes.Br, storeTaskLabel)
        ]);

        return list;
    }

    public static Task InvokeOriginalOnPlay(CardModel card, PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        (Task)OnPlayMethod.Invoke(card, [choiceContext, cardPlay])!;
}
