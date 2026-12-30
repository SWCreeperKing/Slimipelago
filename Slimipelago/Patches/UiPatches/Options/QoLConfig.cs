using System.Reflection;
using MelonLoader;
using Slimipelago.Added;
using static Slimipelago.Archipelago.ApSlimeClient;

namespace Slimipelago.Patches.UiPatches.Options;

public class QoLConfig : GuiBuilder
{
    public ScrollWindow QoLBox = new(20, 20, 350, 500, "Quality of Life Config");

    protected override void InitGUI()
    {
        try
        {
            var toggles = Core.Asm.GetTypes().SelectMany(t => t.GetFields())
                              .Where(f => f.GetCustomAttributes(typeof(QoLAttribute), false).Any())
                              .Where(f => f.FieldType == typeof(bool)).ToArray();
            
            foreach (var field in toggles)
            {
                var name = ((QoLAttribute)field.GetCustomAttribute(typeof(QoLAttribute))).Name;
                if (!Data.QoLConfigs.TryGetValue(name, out var value))
                {
                    Data.QoLConfigs[name] = value = (bool)field.GetValue(null);
                }
                field.SetValue(null, value);
                
                QoLBox.AddChildren(
                    new Toggle(
                        new SetterGetter<bool>(
                            () => (bool)field.GetValue(null),
                            b =>
                            {
                                field.SetValue(null, b);
                                if (Data.QoLConfigs[name] == b) return;
                                Data.QoLConfigs[name] = b;
                                SaveFile();
                            }
                        ), name, 30
                    )
                );
            }
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    protected override void OnGUI() => QoLBox.Render();
}

[AttributeUsage(AttributeTargets.Field)]
public class QoLAttribute(string name) : Attribute
{
    public readonly string Name = name;
}