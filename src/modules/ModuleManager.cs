using HydraMenu.modules.host;
using HydraMenu.modules.misc;
using HydraMenu.modules.protections;
using HydraMenu.modules.roles;
using HydraMenu.modules.self;
using HydraMenu.modules.spoofer;
using HydraMenu.modules.troll;
using HydraMenu.modules.visuals;
using System;
using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;

namespace HydraMenu.modules
{
	internal class ModuleManager : MonoBehaviour
	{
		// Host
		public static AssignRoles assignRoles = new AssignRoles();
		public static BanMidGame banMidGame = new BanMidGame();
		public static BlockLowLevels blockLowLevels = new BlockLowLevels();
		public static DisableGameEnd disableGameEnd = new DisableGameEnd();
		public static DisableMeetings disableMeetings = new DisableMeetings();
		public static DisableSporeTriggers disableSporeTriggers = new DisableSporeTriggers();
		public static DisableVentClean disableVentClean = new DisableVentClean();
		public static DisableZipline disableZipline = new DisableZipline();
		public static ExtendLobbyTimer extendLobbyTimer = new ExtendLobbyTimer();
		public static FlipSkeld flipSkeld = new FlipSkeld();
		public static TempBanAll tempBanAll = new TempBanAll();
		public static VoteImmune voteImmune = new VoteImmune();

		// Misc
		public static AutoRejoinGame autoRejoinGame = new AutoRejoinGame();
		public static ChatLogger chatLogger = new ChatLogger();
		public static NPIShim npiShim = new NPIShim();
		public static UnlockFPS unlockFPS = new UnlockFPS();
		public static Whisper whisper = new Whisper();

		// Protections
		public static AntiCrash antiCrash = new AntiCrash();
		public static AntiKick antiKick = new AntiKick();
		public static AntiOverload antiOverload = new AntiOverload();
		public static BlockServerTeleports blockServerTeleports = new BlockServerTeleports();
		public static BlockUnauthorizedUpdates blockUnauthorizedUpdates = new BlockUnauthorizedUpdates();
		public static BypassDisconnectPenalty bypassDisconnectPenalty = new BypassDisconnectPenalty();
		public static BypassShapeshiftRatelimits bypassShapeshiftRatelimits = new BypassShapeshiftRatelimits();
		public static ForceDTLS forceDtls = new ForceDTLS();

		// Roles
		public static FakeShapeshiftBubble fakeShapeshiftBubble = new FakeShapeshiftBubble();
		public static InfiniteInteractionRange infiniteInteractionRange = new InfiniteInteractionRange();
		public static MoveInVents moveInVents = new MoveInVents();
		public static NoKillChecks noKillChecks = new NoKillChecks();
		public static NoPhantomAnimation noPhantomAnimation = new NoPhantomAnimation();
		public static NoSabotageCooldown noSabotageCooldown = new NoSabotageCooldown();
		public static NoShapeshiftAnimation noShapeshiftAnimation = new NoShapeshiftAnimation();
		public static UnlockSabotageButton unlockSabotageButton = new UnlockSabotageButton();
		public static VentAsCrewmate ventAsCrewmate = new VentAsCrewmate();

		// Self
		public static AlwaysShowTaskAnimations alwaysShowTaskAnimations = new AlwaysShowTaskAnimations();
		public static Immortality immortality = new Immortality();
		public static NoLadderCooldown noLadderCooldown = new NoLadderCooldown();
		public static NoZiplineCooldown noZiplineCooldown = new NoZiplineCooldown();
		public static SpeedModifier speedModifier = new SpeedModifier();
		public static UnlimitedMeetings unlimitedMeetings = new UnlimitedMeetings();
		public static UnlockAllCosmetics unlockAllCosmetics = new UnlockAllCosmetics();
		public static UpdateStatsFreeplay updateStatsFreeplay = new UpdateStatsFreeplay();

		// Spoofer
		public static SpoofDevice spoofDevice = new SpoofDevice();
		public static SpoofLevel spoofLevel = new SpoofLevel();
		public static SpoofVersion spoofVersion = new SpoofVersion();

		// Troll
		public static AutoExposeImpostors autoExposeImpostors = new AutoExposeImpostors();
		public static AutoReportBodies autoReportBodies = new AutoReportBodies();
		public static Blackout blackout = new Blackout();
		public static CrashLobby crashLobby = new CrashLobby();
		public static DisableCameras disableCameras = new DisableCameras();
		public static DisableCloseDoors disableCloseDoors = new DisableCloseDoors();
		public static DisableSabotages disableSabotages = new DisableSabotages();
		public static DisableVents disableVents = new DisableVents();

		// Visual
		public static AccurateDisconnectReason accurateDisconnectReason = new AccurateDisconnectReason();
		public static AlwaysVisibleChat alwaysVisibleChat = new AlwaysVisibleChat();
		public static Fullbright fullbright = new Fullbright();
		public static NoSeekerAnimation noSeekerAnimation = new NoSeekerAnimation();
		public static RealtimeVotes realtimeVotes = new RealtimeVotes();
		public static ShowAnonymousVotes showAnonymousVotes = new ShowAnonymousVotes();
		public static ShowGhostMessages showGhostMessages = new ShowGhostMessages();
		public static ShowGhosts showGhosts = new ShowGhosts();
		public static ShowProtections showProtections = new ShowProtections();
		public static SkipShhhAnimation skipShhhAnimation = new SkipShhhAnimation();
		public static SpectatePlayer spectatePlayer = new SpectatePlayer();

		public readonly Module[] moduleList;

		public ModuleManager()
		{
			moduleList = [
				assignRoles,
				banMidGame,
				blockLowLevels,
				disableGameEnd,
				disableMeetings,
				disableSporeTriggers,
				disableVentClean,
				disableZipline,
				extendLobbyTimer,
				flipSkeld,
				tempBanAll,
				voteImmune,

				autoRejoinGame,
				chatLogger,
				// npiShim,
				unlockFPS,
				whisper,

				antiCrash,
				antiKick,
				antiOverload,
				blockServerTeleports,
				blockUnauthorizedUpdates,
				bypassDisconnectPenalty,
				bypassShapeshiftRatelimits,
				forceDtls,

				fakeShapeshiftBubble,
				infiniteInteractionRange,
				moveInVents,
				noKillChecks,
				noPhantomAnimation,
				noSabotageCooldown,
				noShapeshiftAnimation,
				unlockSabotageButton,
				ventAsCrewmate,

				alwaysShowTaskAnimations,
				immortality,
				noLadderCooldown,
				noZiplineCooldown,
				speedModifier,
				unlimitedMeetings,
				unlockAllCosmetics,
				updateStatsFreeplay,

				spoofDevice,
				spoofLevel,
				spoofVersion,

				autoExposeImpostors,
				autoReportBodies,
				blackout,
				crashLobby,
				disableCameras,
				disableCloseDoors,
				disableSabotages,
				disableVents,

				accurateDisconnectReason,
				alwaysVisibleChat,
				fullbright,
				noSeekerAnimation,
				realtimeVotes,
				showAnonymousVotes,
				showGhostMessages,
				showGhosts,
				showProtections,
				skipShhhAnimation,
				spectatePlayer
			];
		}

		// Return a dictionary of each module with its name, and another dictionary with names and values of each property
		public Dictionary<string, Dictionary<string, JsonElement>> GetConfigData()
		{
			Dictionary<string, Dictionary<string, JsonElement>> moduleConfig = new Dictionary<string, Dictionary<string, JsonElement>>();

			foreach(Module module in moduleList)
			{
				moduleConfig.Add(module.name, module.GetConfigData());
			}

			return moduleConfig;
		}

		public void LoadConfigData(Dictionary<string, Dictionary<string, JsonElement>> moduleConfig)
		{
			foreach((string moduleName, Dictionary<string, JsonElement> configData) in moduleConfig)
			{
				int moduleIndex = Array.FindIndex(moduleList, r => r.name == moduleName);
				if(moduleIndex == -1)
				{
					Hydra.Log.LogWarning($"Config has entry for module {moduleName} when there is no such module");
					continue;
				}

				Module module = moduleList[moduleIndex];
				module.LoadConfigData(configData);
			}
		}

		// No idea where else to put this
		public void Update()
		{
			// If PlayerControl::Data isn't null, then we know the player has fully loaded into the game
			if(PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null) return;

			if(unlockSabotageButton.SabotageAsCrewmate) HudManager.Instance.SabotageButton.gameObject.SetActive(true);
			if(ventAsCrewmate.Enabled) HudManager.Instance.ImpostorVentButton.gameObject.SetActive(true);
		}

		public void OnDestroy()
		{
			foreach(Module module in moduleList)
			{
				module.Enabled = false;
			}
		}
	}
}