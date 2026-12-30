using HarmonyLib;
using MonomiPark.SlimeRancher.DataModel;
using Slimipelago.Archipelago;

namespace Slimipelago.Patches.PlayerPatches;

[PatchAll]
public static class JetpackPatch
{
    [HarmonyPatch(typeof(EnergyJetpack), "CanStart_Jetpack"), HarmonyPrefix]
    public static bool HasJetpack(EnergyJetpack __instance, ref bool __result, PlayerModel ___model,
        PlayerState ___playerState, float ___jetpackEnergyThreshold)
    {
        __result = ApSlimeClient.EnableJetpack;
        if (!__result) return false;

        if (___playerState.GetCurrEnergy() >= (double)___jetpackEnergyThreshold * ___model.jetpackEfficiency)
        {
            __result = true;
        }
        else
        {
            __instance.jetpackAudio.Cue = __instance.jetpackNoEnergyCue;
            __instance.jetpackAudio.Play();
        }
        return false;
    }
}