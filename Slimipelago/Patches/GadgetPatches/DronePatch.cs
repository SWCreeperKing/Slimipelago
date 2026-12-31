using HarmonyLib;
using Slimipelago.Patches.UiPatches.Options;

namespace Slimipelago.Patches.GadgetPatches;

[PatchAll]
public static class DronePatch
{
    [QoL("Removes Water Refill Need For Drones")]
    public static bool NoWaterDrone = true;
    
    [HarmonyPatch(typeof(Drone), "LateUpdate"), HarmonyPostfix]
    public static void Update(Drone __instance)
    {
        if (!NoWaterDrone) return;
        
        var battery = __instance.station.battery;
        if (battery.meter.localScale.y > .9f) return;
        battery.AddLiquid(Identifiable.Id.WATER_LIQUID, 1);
    }
}