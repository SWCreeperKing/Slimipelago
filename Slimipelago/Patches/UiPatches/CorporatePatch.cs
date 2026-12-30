using Archipelago.MultiClient.Net.Enums;
using HarmonyLib;
using Slimipelago.Archipelago;
using Slimipelago.Patches.PlayerPatches;
using static Slimipelago.Archipelago.ApSlimeClient;
using GoalType = Slimipelago.Archipelago.GoalType;

namespace Slimipelago.Patches.UiPatches;

[PatchAll]
public static class CorporatePatch
{
    [HarmonyPatch(typeof(CorporatePartnerUI), "BuyLevel"), HarmonyPrefix]
    public static void BuyLevel(ProgressDirector progressDir, int level, int cost)
    {
        if (!Is7zeeEnabled) return;
        try
        {
            var progress = progressDir.GetProgress(ProgressDirector.ProgressType.CORPORATE_PARTNER);
            if (progress >= level || progress < level - 1 || PlayerStatePatch.PlayerState.GetCurrency() < cost) return;

            SendItems(
                "Ranked Up!",
                [.. Core.CorporateLocationStrings.Take(level).SelectMany(arr => arr).Where(Client.IsMissingLocation)]
            );

            if (level < 28) return;
            Client.TryGoal(GoalType.Corporate);
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    [HarmonyPatch(typeof(CorporatePartnerUI), "EnableReward"), HarmonyPostfix]
    public static void EnableReward(CorporatePartnerUI __instance, int rank, int rewardIndex)
    {
        if (!Is7zeeEnabled) return;
        try
        {
            if (Core.DebugLevel > 0) Core.Log.Msg($"Loading Location [{rank}]-[{rewardIndex}]");
            if (!CorporateLocations.TryGetValue(rank, out var locations)) return;
            var location = locations[rewardIndex];

            AssetItem item = ScoutedLocations[location];
            __instance.rewardTitles[rewardIndex].text = item.ItemName;

            __instance.rewardIcons[rewardIndex].overrideSprite = ItemHandler.ItemImage(item);

            var toHint = locations.Where(loc => Client.IsMissingLocation(loc) && !HintedLocations.Contains(loc))
                                   .ToArray();

            if (toHint.Length == 0) return;
            foreach (var loc in toHint) HintedLocations.Add(loc);
            Client.ScoutLocations(toHint, HintCreationPolicy.CreateAndAnnounceOnce);
        }
        catch (Exception e) { Core.Log.Error(e); }
    }
}