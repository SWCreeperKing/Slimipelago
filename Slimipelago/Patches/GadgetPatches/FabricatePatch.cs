using HarmonyLib;
using Slimipelago.Archipelago;

namespace Slimipelago.Patches.GadgetPatches;

[PatchAll]
public static class FabricatePatch
{
    [HarmonyPatch(typeof(FabricateGadgetUI), "Fabricate"), HarmonyPrefix]
    public static void Fabricate(FabricateGadgetUI __instance, Gadget.Id id)
    {
        var gadgetDirector = SRSingleton<SceneContext>.Instance.GadgetDirector;
        var gadgetDefinition = SRSingleton<GameContext>.Instance.LookupDirector.GetGadgetDefinition(id);
        
        if (!gadgetDirector.CanAddGadget(gadgetDefinition)) return;
        if (!gadgetDirector.HasInRefinery(gadgetDefinition.craftCosts)) return;

        if (!ApSlimeClient.GadgetIdToName.TryGetValue(id, out var gadgetName))
        {
            Core.Log.Warning($"Gadget Craft Unknown: [{id}]");
            return;
        }
        
        ApSlimeClient.SendItem("Crafted", $"Craft: {gadgetName}");
    }
}