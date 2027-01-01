using HarmonyLib;

namespace Slimipelago.Patches.GadgetPatches;

[PatchAll]
public static class ExtractorPatch
{
    // no qol toggle, required for logic
    public static Gadget.Id[] DoNotDestroy =
    [
        Gadget.Id.EXTRACTOR_DRILL_NOVICE, Gadget.Id.EXTRACTOR_DRILL_ADVANCED, Gadget.Id.EXTRACTOR_DRILL_MASTER,
        Gadget.Id.EXTRACTOR_DRILL_TITAN, Gadget.Id.EXTRACTOR_PUMP_NOVICE, Gadget.Id.EXTRACTOR_PUMP_ADVANCED,
        Gadget.Id.EXTRACTOR_PUMP_MASTER, Gadget.Id.EXTRACTOR_PUMP_ABYSSAL, Gadget.Id.EXTRACTOR_APIARY_NOVICE,
        Gadget.Id.EXTRACTOR_APIARY_ADVANCED, Gadget.Id.EXTRACTOR_APIARY_MASTER, Gadget.Id.EXTRACTOR_APIARY_ROYAL,
    ];
    
    [HarmonyPatch(typeof(Extractor), "StartNewCycleOrDestroy"), HarmonyPrefix]
    public static void Start(Extractor __instance) => __instance.infiniteCycles = true;

    [HarmonyPatch(typeof(Gadget), "DestroysOnRemoval"), HarmonyPrefix]
    public static bool Destroy(Gadget __instance, ref bool __result)
    {
        if (!DoNotDestroy.Contains(__instance.id)) return true;
        __result = false;
        return false;
    }
}