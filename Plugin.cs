using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using IMHelper;

namespace UncappedPopulation;

[BepInPlugin(Guid, Name, Version)]
[BepInProcess("IXION.exe")]
[BepInDependency("captnced.IMHelper")]
public class Plugin : BasePlugin
{
    private const string Guid = "captnced.UncappedPopulation";
    private const string Name = "UncappedPopulation";
    private const string Version = "1.0.0";
    internal new static ManualLogSource Log;
    internal static bool enabled = true;
    private static Harmony harmony;
    private static SettingsHelper.SettingsSection section;
    internal static SettingsHelper.NumberInputSetting setting;

    public override void Load()
    {
        Log = base.Log;
        harmony = new Harmony(Guid);
        GameStateHelper.addSceneChangedToInGameListener(PopCap.onChangedToInGame);
        if (IL2CPPChainloader.Instance.Plugins.ContainsKey("captnced.IMHelper")) setEnabled();
        if (!enabled)
            Log.LogInfo("Disabled by IMHelper!");
        else
            init();
    }

    private static void setEnabled()
    {
        enabled = ModsMenu.isSelfEnabled();
    }

    private static void init()
    {
        harmony.PatchAll();
        foreach (var patch in harmony.GetPatchedMethods())
            Log.LogInfo("Patched " + patch.DeclaringType + ":" + patch.Name);
        section = new SettingsHelper.SettingsSection(Name);
        SettingsHelper.addTopSection(section); 
        setting = new SettingsHelper.NumberInputSetting("Population Cap", "Changes the max possible population", 6000, false);
        section.addItem(setting);
        Log.LogInfo("Loaded \"" + Name + "\" version " + Version + "!");
    }

    private static void disable()
    {
        harmony.UnpatchSelf();
        section.destroy();
        PopCap.setCap(6000);
        Log.LogInfo("Unloaded \"" + Name + "\" version " + Version + "!");
    }

    public static void enable(bool value)
    {
        enabled = value;
        if (enabled) init();
        else disable();
    }
}
