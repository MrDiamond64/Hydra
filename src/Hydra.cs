using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using HydraMenu.modules;
using HydraMenu.network;
using HydraMenu.routines;
using HydraMenu.ui;
using UnityEngine;

namespace HydraMenu;

[BepInPlugin("com.mrd.hydramenu", "Hydra", "2.3.0.0")]
[BepInProcess("Among Us.exe")]
internal class Hydra : BasePlugin
{
	internal static new ManualLogSource Log;
	private static readonly Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
	public static readonly ConfigManager config = new ConfigManager();

	public static MainUI mainUI;
	public static NotificationManager notifications;
	public static ModuleManager modules;
	public static RoutineManager routines;
	public static MessageQueue messageQueue;

	public override void Load()
	{
		Log = base.Log;

		mainUI = AddComponent<MainUI>();
		notifications = AddComponent<NotificationManager>();
		modules = AddComponent<ModuleManager>();
		routines = AddComponent<RoutineManager>();
		messageQueue = AddComponent<MessageQueue>();

		try
		{
			harmony.PatchAll();
		}
		catch
		{
			notifications.Send("Fatal Error", "Harmony patches failed to load, you are likely using an unsupported version. Check https://github.com/MrDiamond64/Hydra for more information.", 9999);
			throw;
		}

		config.Initialize();

		Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} has loaded!");
	}

	public static void Eject()
	{
		harmony.UnpatchSelf();

		Object.Destroy(mainUI);
		Object.Destroy(notifications);
		Object.Destroy(modules);
		Object.Destroy(routines);
		Object.Destroy(messageQueue);

		ModManager.Instance.ModStamp.enabled = false;
		ModManager.Instance.gameObject.SetActive(false);
	}
}