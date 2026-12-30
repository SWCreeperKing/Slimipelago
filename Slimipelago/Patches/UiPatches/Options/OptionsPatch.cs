using HarmonyLib;
using Slimipelago.Added;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Slimipelago.Helper;
using static Slimipelago.Archipelago.ApSlimeClient;

namespace Slimipelago.Patches.UiPatches.Options;

[PatchAll]
public static class OptionsPatch
{
    public static DlTlConfig ConfigWindow = new();
    public static GuiUpdaterinator ConfigUpdater;
    
    public static QoLConfig QoLWindow = new();
    public static GuiUpdaterinator QoLUpdater;

    [HarmonyPatch(typeof(OptionsUI), "Awake"), HarmonyPostfix]
    public static void ApInfo(OptionsUI __instance)
    {
        if (SceneManager.GetActiveScene().name is not "MainMenu") return;
        __instance.modsTab.SetActive(true);
        __instance.videoTab.GetComponent<SRToggle>().isOn = false;
        __instance.modsTab.GetComponent<SRToggle>().isOn = true;
        __instance.modsTab.GetChild(1).GetComponent<TextMeshProUGUI>().text = "Archipelago";
        __instance.modsTab.transform.SetSiblingIndex(0);
        __instance.SelectModsTab();
    }

    [HarmonyPatch(typeof(OptionsUI), "SetupMods"), HarmonyPrefix]
    public static bool SetupAp(OptionsUI __instance)
    {
        if (SceneManager.GetActiveScene().name is not "MainMenu") return true;
        ConfigWindow = new DlTlConfig();
        ConfigUpdater = __instance.gameObject.AddComponent<GuiUpdaterinator>();
        ConfigUpdater.GuiToRender = ConfigWindow;
        ConfigWindow.InitUI();

        QoLWindow = new QoLConfig();
        QoLUpdater = __instance.gameObject.AddComponent<GuiUpdaterinator>();
        QoLUpdater.GuiToRender = QoLWindow;
        QoLWindow.InitUI();

        var modPanel = __instance.modsPanel.GetChild(0);
        var panel = new GameObject("Ap menu");
        panel.transform.SetParent(modPanel.transform);

        var layout = panel.AddComponent<GridLayoutGroup>();
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.startAxis = GridLayoutGroup.Axis.Horizontal;
        layout.cellSize = new Vector2(850, 50);
        layout.spacing = new Vector2(15, 45);
        layout.constraintCount = 1;

        var g1 = CreateHorizontalGroup(panel).gameObject;
        CreateText("Address:Port", Color.black, g1);
        var address = CreateInputField("Ap Address", g1);
        address.text = Data.AddressPort;

        var g2 = CreateHorizontalGroup(panel).gameObject;
        CreateText("Password    ", Color.black, g2);
        var password = CreateInputField("Ap Password", g2);
        password.contentType = InputField.ContentType.Password;
        password.text = Data.Password;

        var g3 = CreateHorizontalGroup(panel).gameObject;
        CreateText("Slot name    ", Color.black, g3);
        var slot = CreateInputField("Ap Slot", g3);
        slot.text = Data.SlotName;

        var topRow = CreateHorizontalGroup(panel).gameObject;
        var middleRow = CreateHorizontalGroup(panel).gameObject;

        CreateCheckbox(__instance.modTogglePrefab, topRow, Data.MusicRando, "Music Rando\n ", b => Data.MusicRando = b);
        CreateCheckbox(
            __instance.modTogglePrefab, topRow, Data.MusicRandoRandomizeOnce, "Music Rando:\nRandomize Once",
            b => Data.MusicRandoRandomizeOnce = b
        );

        CreateButton(
            "Link Configs", middleRow, () =>
            {
                ConfigUpdater.WindowOpen = !ConfigUpdater.WindowOpen;
                SaveFile();
            }, out _
        );
        
        CreateButton(
            "QoL Toggles", middleRow, () =>
            {
                QoLUpdater.WindowOpen = !QoLUpdater.WindowOpen;
                SaveFile();
            }, out _
        );
        
        var g6 = CreateHorizontalGroup(panel).gameObject;
        CreateCheckbox(
            __instance.modTogglePrefab, g6, Data.UseCustomAssets,
            "Use Archipelago Utilities\nCustom Assets\n(lags on connect)",
            b => Data.UseCustomAssets = b
        );

        var connectButton = CreateButton(
            Client.IsConnected ? "Disconnect" : "Connect", g6,
            null, out var buttonText
        );
        var errorText = CreateText("", Color.red, panel);

        connectButton.onClick.AddListener(() =>
            {
                Core.Log.Msg("Try Connect");

                Items.Clear();
                ItemCache.Clear();

                try
                {
                    if (!Client.IsConnected)
                    {
                        errorText.text = "";
                        Client.DeathLinkGroups.Clear();
                        Client.DeathLinkGroups.Add(ConfigWindow.DeathLinkGroup);
                        var error = TryConnect(address.text, password.text, slot.text);

                        if (error is null)
                        {
                            buttonText.text = "Disconnect";
                            Data.AddressPort = address.text;
                            Data.Password = password.text;
                            Data.SlotName = slot.text;
                            Data.DeathLinkGroup = ConfigWindow.DeathLinkGroup;
                            SaveFile();
                        }
                        else
                        {
                            errorText.text = string.Join("\n", error);
                            Core.Log.Error(string.Join("\n", error));
                        }
                    }
                    else
                    {
                        Client.TryDisconnect();
                        buttonText.text = "Connect";
                    }
                }
                catch (Exception e) { Core.Log.Error(e); }

                MainMenuPatch.UpdateButtonStatuses();
            }
        );
        panel.transform.localPosition = Vector3.zero;
        return false;
    }
}
