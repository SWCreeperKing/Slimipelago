using HarmonyLib;
using Slimipelago.Archipelago;

namespace Slimipelago.Patches.Interactables;

[PatchAll]
public static class BlueprintPatch
{
    [HarmonyPatch(typeof(GadgetDirector), "AddBlueprint"), HarmonyPrefix]
    public static void AddBlueprint(Gadget.Id blueprint)
    {
        if (!ApSlimeClient.GadgetBlueprintNames.TryGetValue(blueprint, out var locName))
        {
            Core.Log.Msg($"UNKNOWN BP: [{blueprint}]");
            return;
        }

        ApSlimeClient.SendItem("Blueprint Found", locName);
    }
}