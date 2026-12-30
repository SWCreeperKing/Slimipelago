using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using MonomiPark.SlimeRancher.DataModel;
using Newtonsoft.Json;
using Slimipelago.Patches.Interactables;
using Slimipelago.Patches.PlayerPatches;
using Slimipelago.Patches.UiPatches;
using UnityEngine;
using static Slimipelago.Patches.PlayerPatches.PlayerModelPatch;
using static Slimipelago.Archipelago.ApSlimeClient;
using static Slimipelago.Archipelago.ItemConstants;

namespace Slimipelago.Archipelago;

public static class ItemHandler
{
    public static Dictionary<string, Sprite> ItemSprites = [];
    public static long ItemNumberTracker;

    public static void ProcessItem(ItemInfo item)
    {
        try
        {
            ItemNumberTracker++;
            var firstTime = ItemNumberTracker > CurrentItemIndex;

            var name = item.ItemName;
            if (name is "Casey's Letter")
            {
                McguffinCount++;
                if (McguffinCount >= McguffinCountNeeded) Client.TryGoal(GoalType.Mails);
            }
            else if (name.Contains("Region Unlock: ")) RegionItem(name.Substring(15));
            else UpgradeItem(name, firstTime);

            if (!firstTime) return;

            var sprite = item.Flags is ItemFlags.Trap ? GameLoader.Spritemap["got_trap"]
                : ItemImage(new AssetItem(item.ItemGame, item.ItemName, item.Flags));

            PopupPatch.AddItemToQueue(
                new ApPopup(
                    sprite, "Item Received", item.ItemName,
                    $"from: {item.Player.Name}", () =>
                    {
                        try
                        {
                            if (ItemNumberTracker <= CurrentItemIndex) return;
                            Client.SendToStorage("new_item_index", ItemNumberTracker, Scope.Slot);
                        }
                        catch (Exception e) { Core.Log.Error(e); }
                    }
                )
            );
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    public static void RegionItem(string region)
    {
        try
        {
            if (PlayerTrackerPatch.ZoneTypeToName.ContainsValue(region))
            {
                PlayerTrackerPatch.AllowedZones.Add(region);
                if (region != "Dry Reef") return;
                GameLoader.MakeTeleporterMarker(GameLoader.Reef);
            }
            else
            {
                switch (region)
                {
                    case "The Lab":
                        AccessDoorPatch.LabDoor.CurrState = AccessDoor.State.OPEN;
                        PlayerTrackerPatch.AllowedZones.Add(region);
                        GameLoader.MakeTeleporterMarker(GameLoader.Lab);
                        break;
                    case "The Overgrowth":
                        AccessDoorPatch.OvergrowthDoor.CurrState = AccessDoor.State.OPEN;
                        PlayerTrackerPatch.AllowedZones.Add(region);
                        GameLoader.MakeTeleporterMarker(GameLoader.Overgrowth);
                        break;
                    case "The Grotto":
                        AccessDoorPatch.GrottoDoor.CurrState = AccessDoor.State.OPEN;
                        PlayerTrackerPatch.AllowedZones.Add(region);
                        GameLoader.MakeTeleporterMarker(GameLoader.Grotto);
                        break;
                    case "The Docks":
                        AccessDoorPatch.DocksDoor.CurrState = AccessDoor.State.OPEN;
                        PlayerTrackerPatch.AllowedZones.Add(region);
                        break;
                }
            }
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    public static void UpgradeItem(string name, bool firstReceive)
    {
        if (name.StartsWith("Progressive") || name is TrapSlime) ItemCache.TryAdd(name, 0);

        try
        {
            switch (name)
            {
                case AirBurst:
                    Model.hasAirBurst = true;
                    return;
                case LiquidSlot:
                    Model.ammoDict[PlayerState.AmmoMode.DEFAULT].IncreaseUsableSlots(5);
                    return;
                case SureShot: return;
                case MaxHealth:
                    Model.maxHealth = 150 + 50 * ItemCache[name];
                    if ((double)Model.currHealth >= Model.maxHealth)
                    {
                        ItemCache[name]++;
                        return;
                    }

                    Model.healthBurstAfter =
                        Math.Min(Model.healthBurstAfter, PlayerModelPatch.WorldModel.worldTime + 300.0);
                    ItemCache[name]++;
                    return;
                case MaxAmmo:
                    Model.maxAmmo = PlayerModel.DEFAULT_MAX_AMMO[
                        Math.Min(PlayerModel.DEFAULT_MAX_AMMO.Length - 1, ItemCache[name] + 1)];
                    ItemCache[name]++;
                    return;
                case RunEfficency:
                    Model.runEfficiency = ItemCache[name] == 0 ? 0.667f : .5f;
                    ItemCache[name]++;
                    return;
                case MaxEnergy:
                    Model.maxEnergy = 150 + 50 * ItemCache[name];
                    if ((double)Model.currEnergy >= Model.maxEnergy)
                    {
                        ItemCache[name]++;
                        return;
                    }

                    Model.energyRecoverAfter = Math.Min(
                        Model.energyRecoverAfter,
                        PlayerModelPatch.WorldModel.worldTime + 300.0
                    );
                    ItemCache[name]++;
                    return;
                case ProgJetpack:
                    switch (ItemCache[name])
                    {
                        case 0:
                            EnableJetpack = true;
                            Model?.jetpackEfficiency = 1f;
                            break;
                        case >= 1: Model?.jetpackEfficiency = .8f; break;
                    }

                    ItemCache[name]++;
                    return;
                case ProgTreasure or ProgMarket or TrapSlime: ItemCache[name]++; break;
            }

            if (!firstReceive) return;
            if (name.EndsWith(NewBucksEnding))
            {
                int.TryParse(name.Substring(0, name.IndexOf(NewBucksEnding[0])), out var amount);
                PlayerStatePatch.PlayerState.AddCurrency(amount);
            }
            else if (GadgetNameToId.TryGetValue(name, out var gadgetId)) AddGadget(gadgetId);
            else if (GadgetBlueprintItems.TryGetValue(name, out var gadgetBlueprints))
            {
                var gadgetDir = SRSingleton<SceneContext>.Instance.GadgetDirector;
                var model = gadgetDir.GetPrivateField<GadgetsModel>("model");

                foreach (var blueprint in gadgetBlueprints)
                {
                    if (!SRSingleton<SceneContext>.Instance.GameModeConfig.GetModeSettings().blueprintsEnabled
                        || !model.blueprints.Add(blueprint)) continue;
                }
                gadgetDir.CheckAllBlueprintLockers();
            }
        }
        catch (Exception e)
        {
            Core.Log.Msg(JsonConvert.SerializeObject(ItemCache, Formatting.Indented));
            Core.Log.Msg($"Error with: {name}");
            Core.Log.Error(e);
        }
    }

    public static void AddGadget(Gadget.Id id)
    {
        var def = SRSingleton<GameContext>.Instance.LookupDirector.GetGadgetDefinition(id);

        for (var i = 0; i < (def.buyInPairs ? 2 : 1); i++)
            SRSingleton<SceneContext>.Instance.GadgetDirector?.AddGadget(id);
    }

    public static Sprite ItemImage(AssetItem location)
    {
        var fallback = GameLoader.Spritemap[GameLoader.GetSpriteFromItemFlag(location.ItemFlags)];
        if (!Data.UseCustomAssets) return fallback;
        try
        {
            if (ItemSprites.TryGetValue(location.Uid, out var val)) return val;

            var res = Core.ItemSpritesManager.TryGetCustomAsset(
                location, "Slime Rancher", false, true,
                out var spriteData, false
            );

            if (!res || spriteData is null) return ItemSprites[location.Uid] = fallback;
            var file = spriteData.FilePath;

            var sprite = ItemSprites[location.Uid] = GameLoader.CreateSprite(file);
            sprite.texture.filterMode = FilterMode.Point;
            return sprite;
        }
        catch (Exception e) { Core.Log.Error(e); }
        return fallback;
    }

    public static ScoutedItemInfo ScoutLocation(string locationName)
    {
        if (ScoutedLocations.TryGetValue(locationName, out var itemInfo)) return itemInfo;
        if (Core.DebugLevel > 0) Core.Log.Msg($"Scouting [{locationName}]");
        try
        {
            var loc = Client.ScoutLocation(locationName);
            itemInfo = ScoutedLocations[locationName] = loc;
        }
        catch (Exception e) { itemInfo = ScoutedLocations[locationName] = null; }
        if (Core.DebugLevel > 0) Core.Log.Msg($"Finished Scouting [{locationName}]");
        return itemInfo;
    }
}