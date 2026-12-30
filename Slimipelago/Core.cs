using System.Reflection;
using CreepyUtil.Archipelago;
using KaitoKid.ArchipelagoUtilities.AssetDownloader.ItemSprites;
using MelonLoader;
using Newtonsoft.Json;
using Slimipelago;
using Slimipelago.Archipelago;
using Slimipelago.Patches.PlayerPatches;
using Slimipelago.Patches.UiPatches;
using UnityEngine;
using static Slimipelago.GameLoader;
using Logger = Slimipelago.Archipelago.Logger;

[assembly: MelonInfo(typeof(Core), "Slimipelago", Core.VersionNumber, "SW_CreeperKing", null)]
[assembly: MelonGame("Monomi Park", "Slime Rancher")]

namespace Slimipelago;

public class Core : MelonMod
{
    public const string VersionNumber = "0.4.0";
    public const string DataFolder = "Mods/SW_CreeperKing.Slimipelago/Data";

    public static int DebugLevel;
    public static MelonLogger.Instance Log;
    public static string[] NoteLocationHashes = [];

    public static Assembly Asm;
    public static ArchipelagoItemSprites ItemSpritesManager;
    public static string[][] CorporateLocationStrings;
    private static Logger Logger;

    public override void OnInitializeMelon()
    {
        Asm = MelonAssembly.Assembly;
        // AchievementsDirector // for achievements
        // ProgressDirector // for progression

        Log = LoggerInstance;
        if (File.Exists("debug.txt"))
        {
            DebugLevel = int.TryParse(File.ReadAllText("debug.txt"), out var debugLvl) ? debugLvl : 0;
        }

        Logger = new Logger();
        ItemSpritesManager = new ArchipelagoItemSprites(Logger, JsonConvert.DeserializeObject<ItemSpriteAliases>);

        Log.Msg("Starting Shenanigans");

        var locationFileData = File
                              .ReadAllLines($"{DataFolder}/Locations.txt")
                              .Select(s => s.Split(';'))
                              .ToArray();

        foreach (var data in locationFileData)
        {
            if (ApSlimeClient.LocationDictionary.ContainsKey(data[0]))
            {
                Log.Msg($"Duplicate Key: {data[0]}");
                continue;
            }

            ApSlimeClient.LocationDictionary[data[0]] = data[1];
            if (data.Length < 3) continue;
            ApSlimeClient.LocationInfoDictionary[data[0]] = data[2];
        }

        Log.Msg("Loading Shenanigans");

        PlayerTrackerPatch.ZoneTypeToName = File.ReadAllLines($"{DataFolder}/Zones.txt")
                                                .Select(s => s.Split(':'))
                                                .Where(arr => arr[0] is not "-")
                                                .ToDictionary(
                                                     arr => (ZoneDirector.Zone)int.Parse(arr[0]), arr => arr[1]
                                                 );

        ApSlimeClient.UpgradeLocations = File
                                        .ReadAllLines($"{DataFolder}/Upgrades.txt")
                                        .Select(s => s.Split(';'))
                                        .ToDictionary(sArr => (PlayerState.Upgrade)int.Parse(sArr[1]), sArr => sArr[0]);

        var rawConversion = File
                           .ReadAllLines($"{DataFolder}/7Zee.txt")
                           .Where(line => line.Trim() != "")
                           .Select(s =>
                                {
                                    var split = s.Split(';');
                                    return (int.Parse(split[1]), split[0]);
                                }
                            )
                           .GroupBy(t => t.Item1).ToArray();
        ApSlimeClient.CorporateLocations = rawConversion
           .ToDictionary(g => g.Key, g => g.Select(t => t.Item2).ToArray());
        CorporateLocationStrings = [.. rawConversion.OrderBy(g => g.Key).Select(g => g.Select(t => t.Item2).ToArray())];

        ApSlimeClient.GateLocks = File.ReadAllLines($"{DataFolder}/Gates.txt")
                                      .Select(s => s.Split(';')).ToDictionary(
                                           arr => arr[0], arr => arr.Skip(1).ToArray()
                                       );

        ApSlimeClient.GadgetBlueprintNames = File.ReadAllLines($"{DataFolder}/BlueprintIds.txt")
                                                 .Select(s => s.Split('|'))
                                                 .ToDictionary(
                                                      arr =>
                                                      {
                                                          if (Enum.TryParse(arr[0], true, out Gadget.Id id)) return id;
                                                          Log.Error($"Unknown ID: [{arr[0]}]");
                                                          return Gadget.Id.CHICKEN_CLONER;
                                                      },
                                                      arr => arr[1]
                                                  );

        ApSlimeClient.GadgetNameToId = File.ReadAllLines($"{DataFolder}/GadgetNameToId.txt")
                                           .Select(s => s.Split('|'))
                                           .ToDictionary(
                                                arr => arr[0],
                                                arr =>
                                                {
                                                    if (Enum.TryParse(arr[1], true, out Gadget.Id id)) return id;
                                                    Log.Error($"Unknown ID: [{arr[1]}]");
                                                    return Gadget.Id.CHICKEN_CLONER;
                                                }
                                            );

        ApSlimeClient.GadgetIdToName = ApSlimeClient.GadgetNameToId.ToDictionary(kv => kv.Value, kv => kv.Key);

        ApSlimeClient.GadgetBlueprintItems = File.ReadAllLines($"{DataFolder}/BlueprintItemGroups.txt")
                                                 .Select(s => s.Split('|'))
                                                 .ToDictionary(
                                                      arr => arr[0],
                                                      arr =>
                                                      {
                                                          return arr[1].Split(';').Select(s =>
                                                              {
                                                                  if (Enum.TryParse(s, true, out Gadget.Id id))
                                                                      return id;
                                                                  Log.Error($"Unknown ID: [{s}]");
                                                                  return Gadget.Id.CHICKEN_CLONER;
                                                              }
                                                          ).ToArray();
                                                      }
                                                  );

        foreach (var line in File.ReadAllLines($"{DataFolder}/Logic.txt")) LogicHandler.AddLogic(line);
        Log.Msg("Main Logic Loaded");
        foreach (var line in File.ReadAllLines($"{DataFolder}/RegionLogic.txt")) LogicHandler.AddRegion(line);
        Log.Msg("Region Logic Loaded");
        foreach (var line in File.ReadAllLines($"{DataFolder}/PlortLogic.txt")) LogicHandler.AddPlort(line);
        Log.Msg("Plort Logic Loaded");

        ApSlimeClient.NoteLocations = new LoseFlag<string>("None");
        ApSlimeClient.NoteLocations.AddFlags(NoteLocationHashes = File.ReadAllLines($"{DataFolder}/NoteLocations.txt"));
        ApSlimeClient.NoteCount = Convert.ToString((long)ApSlimeClient.NoteLocations.MaxFlag, 2).Count(c => c is '1');
        // ApSlimeClient.GadgetPodLocations = File.ReadAllLines($"{DataFolder}/GadgetPodLocations.txt")
        //                                        .Select(line => line.Split(
        //                                                 [":::"], StringSplitOptions.RemoveEmptyEntries
        //                                             )
        //                                         )
        //                                        .ToDictionary(arr => arr[1], arr => arr[0]);

        Log.Msg("Finalizing Shenanigans");

        ApSlimeClient.Init();

        Log.Msg("Trapping Shenanigans");

        TrapLoader.Init();

        Log.Msg("Shenanigans finished");

        LoadSprites();

        Log.Msg("Assets Loaded");

        var classesToPatch = MelonAssembly.Assembly.GetTypes()
                                          .Where(t => t.GetCustomAttributes<PatchAll>().Any())
                                          .ToArray();

        Log.Msg($"Loading [{classesToPatch.Length}] Class patches");

        foreach (var patch in classesToPatch)
        {
            HarmonyInstance.PatchAll(patch);

            Log.Msg($"Loaded: [{patch.Name}]");
        }

        Log.Msg("Loading Songs");

        MusicPatch.LoadSongs();

        Log.Msg("Initialized.");

        // if (DebugLevel <= 0) return;
        KeyRegistry.AddKey(
            KeyCode.J,
            // () => Log.Msg(TrapLoader.RunRandomTrap() ? "Ran a random trap" : "Failed to run random trap")
            () => Log.Msg(TrapLoader.RunTrap(TrapLoader.Trap.Tarr) ? "Ran a tarr trap" : "Failed to run random trap")
        );

        KeyRegistry.AddKey(
            KeyCode.Backslash, () =>
            {
                var system = typeof(SECTR_AudioSystem).GetPrivateStaticField<SECTR_AudioSystem>("system");
                if (system is null)
                {
                    Log.Msg("Audio System not init");
                    return;
                }

                var globalInstances = typeof(SECTR_AudioSystem).GetPrivateStaticField<object>("activeInstances");
                var globalInstanceCount = globalInstances.CallPublicProperty<int>("Count");

                Log.Msg($"Global Instances Types: [{globalInstanceCount}], max: [{system.MaxInstances}]");
            }
        );

        KeyRegistry.AddKey(
            KeyCode.O, () =>
            {
                if (PlayerStatePatch.PlayerState is null) return;
                PlayerStatePatch.PlayerState.AddCurrency(4206769);
            }
        );
    }

    public override void OnUpdate()
    {
        KeyRegistry.Update();
        ApSlimeClient.Update();
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (DebugLevel == 0) return;
        Log.Msg($"Scene Loaded: [{sceneName}]");
    }
}