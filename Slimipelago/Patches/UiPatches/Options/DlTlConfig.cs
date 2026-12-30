using CreepyUtil.Archipelago;
using Slimipelago.Added;
using Slimipelago.Archipelago;
using static Slimipelago.Archipelago.ApSlimeClient;

namespace Slimipelago.Patches.UiPatches.Options;

public class DlTlConfig : GuiBuilder
{
    public ScrollWindow ConfigBox = new(20, 20, 350, 500, "Death/Trap Link Config");
    public string DeathLinkGroup;

    public DlTlConfig() => DeathLinkGroup = Data.DeathLinkGroup;

    protected override void InitGUI()
    {
        try
        {
            ConfigBox.AddChildren(
                new Label("DeathLink", 20),
                new ButtonGroup(
                    new SetterGetter<int>(() => Data.DeathLinkTrap ? 2 : Data.DeathLink ? 1 : 0, UpdateDeathLink),
                    ["Off", "On", "Get Trapped"], 20
                ),
                new Label("DeathLink Group", 20),
                new TextField(new SetterGetter<string>(() => DeathLinkGroup, s => DeathLinkGroup = s), 20),
                new Spacer(20),
                new Label("TrapLink", 20),
                new ButtonGroup(
                    new SetterGetter<int>(() => Data.TrapLinkRandom ? 2 : Data.TrapLink ? 1 : 0, UpdateTrapLink),
                    ["Off", "On", "+Unsupported"], 20
                ),
                new Spacer(20)
            );

            foreach (var kv in TrapLoader.TrapTypeToName)
            {
                var trapName = kv.Value;
                if (!Data.TrapConfigs.ContainsKey(trapName))
                {
                    Data.TrapConfigs[trapName] = kv.Key is TrapLoader.Trap.Tarr ? 0 : 2;
                }

                ConfigBox.AddChildren(
                    new Label($"{trapName} Trap", 20)
                    , new ButtonGroup(
                        new SetterGetter<int>(
                            () => Data.TrapConfigs[trapName], i =>
                            {
                                if (Data.TrapConfigs[trapName] == i) return;
                                Data.TrapConfigs[trapName] = i;
                                SaveFile();
                                TrapLoader.ReLoadAvailableTraps();
                            }
                        ),
                        ["Off", "Receive Only", "On"], 20
                    )
                );
            }
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    protected override void OnGUI() => ConfigBox.Render();

    public void UpdateTrapLink(int option)
    {
        var nowRandom = option is 2;
        var nowTl = option is not 0;

        if (nowRandom == Data.TrapLinkRandom && nowTl == Data.TrapLink) return;

        Core.Log.Msg("e");
        Data.TrapLinkRandom = option is 2;
        Data.TrapLink = option is not 0;
        if (!Client.IsConnected)
        {
            SaveFile();
            return;
        }

        switch (Client.Tags[ArchipelagoTag.TrapLink])
        {
            case true when !Data.TrapLink: _ = Client.Tags - ArchipelagoTag.TrapLink; break;
            case false when Data.TrapLink: _ = Client.Tags + ArchipelagoTag.TrapLink; break;
        }
        SaveFile();
    }

    public void UpdateDeathLink(int option)
    {
        var nowTrap = option is 2;
        var nowDl = option is not 0;

        if (Data.DeathLinkTrap == nowTrap && Data.DeathLink == nowDl) return;

        Core.Log.Msg("e");
        Data.DeathLinkTrap = option is 2;
        Data.DeathLink = option is not 0;
        if (!Client.IsConnected)
        {
            SaveFile();
            return;
        }

        switch (Client.Tags[ArchipelagoTag.DeathLink])
        {
            case true when !Data.DeathLink: _ = Client.Tags - ArchipelagoTag.DeathLink; break;
            case false when Data.DeathLink:
                Data.DeathLinkGroup = DeathLinkGroup;
                Client.DeathLinkGroups.Clear();
                Client.DeathLinkGroups.Add(Data.DeathLinkGroup);
                _ = Client.Tags + ArchipelagoTag.DeathLink;
                break;
        }
        SaveFile();
    }
}