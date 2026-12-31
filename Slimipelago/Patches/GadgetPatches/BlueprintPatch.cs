using HarmonyLib;
using MonomiPark.SlimeRancher.DataModel;
using Slimipelago.Archipelago;
using UnityEngine;
using UnityEngine.Events;

namespace Slimipelago.Patches.GadgetPatches;

[PatchAll]
public static class BlueprintPatch
{
    [HarmonyPatch(typeof(GadgetDirector), "AddBlueprint"), HarmonyPrefix]
    public static bool AddBlueprint(Gadget.Id blueprint)
    {
        if (!ApSlimeClient.GadgetBlueprintNames.TryGetValue(blueprint, out var locName))
        {
            Core.Log.Msg($"UNKNOWN BP: [{blueprint}]");
            return true;
        }

        ApSlimeClient.SendItem("Blueprint Found", locName);
        return false;
    }

    [HarmonyPatch(typeof(GadgetBlueprintUI), "CreatePurchaseUI"), HarmonyPrefix]
    public static bool FixPurchaseUI(GadgetBlueprintUI __instance, ref GameObject __result)
    {
        var gadgetDir = SRSingleton<SceneContext>.Instance.GadgetDirector;
        var purchasableList1 = new List<PurchaseUI.Purchasable>();
        var model = gadgetDir.GetPrivateField<GadgetsModel>("model");
        foreach (var gadgetDefinition in SRSingleton<GameContext>.Instance.LookupDirector.GadgetDefinitions)
        {
            var entry = gadgetDefinition;
            var lowerInvariant = Enum.GetName(typeof(Gadget.Id), entry.id)?.ToLowerInvariant();
            var pediaId = new PediaDirector.Id?(entry.pediaLink);
            var onPurchase = (UnityAction)(() => __instance.BuyBlueprint(entry.id));
            var unlocked = (Func<bool>)(() => gadgetDir.HasBlueprint(entry.id)
                                              || gadgetDir.IsBlueprintUnlocked(entry.id));
            var avail = (Func<bool>)(() =>
            {
                if (!model.availBlueprints.Contains(entry.id) || model.registeredBlueprints.Contains(entry.id))
                    return false;

                if (!ApSlimeClient.GadgetBlueprintNames.TryGetValue(entry.id, out var locName))
                {
                    return !gadgetDir.HasBlueprint(entry.id);
                }

                return ApSlimeClient.Client.IsMissingLocation(locName);
            });

            var purchasable = new PurchaseUI.Purchasable(
                $"m.gadget.name.{lowerInvariant}", entry.icon, entry.icon, $"m.gadget.desc.{lowerInvariant}",
                entry.blueprintCost, pediaId, onPurchase, unlocked, avail
            );
            purchasableList1.Add(purchasable);
        }

        __result = SRSingleton<GameContext>.Instance.UITemplates.CreatePurchaseUI(
            __instance.titleIcon, MessageUtil.Qualify("ui", "t.purchase_blueprint"),
            [.. purchasableList1], false, __instance.Close
        );

        return false;
    }
}