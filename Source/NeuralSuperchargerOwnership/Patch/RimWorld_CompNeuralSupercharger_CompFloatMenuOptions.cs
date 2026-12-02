using NeuralSuperchargerOwnership.Comps;
using Verse.AI;

namespace NeuralSuperchargerOwnership.Patch;

[HarmonyPatch(typeof(CompNeuralSupercharger), nameof(CompNeuralSupercharger.CompFloatMenuOptions))]
internal static class RimWorld_CompNeuralSupercharger_CompFloatMenuOptions
{
    private static bool Prefix(
        CompNeuralSupercharger __instance,
        Pawn selPawn,
        ref IEnumerable<FloatMenuOption> __result,
        CompProperties ___props
    )
    {
        if (__instance.parent.SuperchargerMayBeUsedBy(selPawn))
        {
            return true;
        }

        __result = MenuOptions();
        return false;

        IEnumerable<FloatMenuOption> MenuOptions()
        {
            yield return new FloatMenuOption(
                ((CompProperties_NeuralSupercharger)___props).jobString
                    + " ("
                    + "NeuralSuperchargerOwnership.OwnedBySomeoneElse".Translate()
                    + ")",
                null
            );
            yield break;
        }
    }
}

// Every job giver that picks a supercharger for a pawn to use on its own asks CanAutoUse, including
// modded ones.
[HarmonyPatch(typeof(CompNeuralSupercharger), nameof(CompNeuralSupercharger.CanAutoUse))]
internal static class RimWorld_CompNeuralSupercharger_CanAutoUse
{
    private static void Postfix(CompNeuralSupercharger __instance, Pawn pawn, ref bool __result)
    {
        if (__result)
        {
            __result = __instance.parent.SuperchargerMayBeUsedBy(pawn);
        }
    }
}

[HarmonyPatch(typeof(JobDriver_GetNeuralSupercharge), "MakeNewToils")]
internal static class Rimworld_JobDriver_GetNeuralSupercharge_MakeNewToils
{
    private static void Prefix(
        JobDriver_GetNeuralSupercharge __instance,
        Job ___job,
        Pawn ___pawn
    ) =>
        _ = __instance.FailOn(() =>
            !___job.GetTarget(TargetIndex.A).Thing.SuperchargerMayBeUsedBy(___pawn)
        );
}
