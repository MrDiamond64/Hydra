using AmongUs.GameOptions;
using Hazel;
using HydraMenu.modules;
using HydraMenu.network;
using HydraMenu.network.rpc;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using InnerNet;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HydraMenu
{
	internal class Utilities
	{
		private static readonly Il2CppReferenceArray<SkinData> allSkins = HatManager.Instance.allSkins;
		private static readonly Il2CppReferenceArray<HatData> allHats = HatManager.Instance.allHats;
		private static readonly Il2CppReferenceArray<VisorData> allVisors = HatManager.Instance.allVisors;
		private static readonly Il2CppReferenceArray<PetData> allPets = HatManager.Instance.allPets;
		private static readonly Il2CppReferenceArray<NamePlateData> allNameplates = HatManager.Instance.allNamePlates;

		private static readonly System.Random rnd = new System.Random();

		public static int GetRandomUnusedColor()
		{
			List<int> colors = Enumerable.Range(0, 18).ToList();

			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				colors.Remove(player.Data.DefaultOutfit.ColorId);
			}

			// Some modded lobbies may have more than 18 players, which means there will not be enough unique colors for everyone
			// so we should take that edge case into account
			return colors.Count != 0 ? colors[rnd.Next(0, colors.Count)] : rnd.Next(0, 18);
		}

		public static void RandomizePlayer(bool inGame = false)
		{
			if(inGame)
			{
				PlayerControl.LocalPlayer.CmdCheckColor((byte)GetRandomUnusedColor());

				PlayerControl.LocalPlayer.RpcSetHat(allHats[rnd.Next(0, allHats.Length)].ProductId);
				PlayerControl.LocalPlayer.RpcSetVisor(allVisors[rnd.Next(0, allVisors.Length)].ProductId);
				PlayerControl.LocalPlayer.RpcSetSkin(allSkins[rnd.Next(0, allSkins.Length)].ProductId);
				PlayerControl.LocalPlayer.RpcSetPet(allPets[rnd.Next(0, allPets.Length)].ProductId);
			}
			else
			{
				AccountManager.Instance.RandomizeName();

				PlayerCustomization.EquipHat(allHats[rnd.Next(0, allHats.Length)]);
				PlayerCustomization.EquipVisor(allVisors[rnd.Next(0, allVisors.Length)]);
				PlayerCustomization.EquipSkin(allSkins[rnd.Next(0, allSkins.Length)]);
				PlayerCustomization.EquipPet(allPets[rnd.Next(0, allPets.Length)]);
				PlayerCustomization.EquipNameplate(allNameplates[rnd.Next(0, allNameplates.Length)]);
			}
		}

		public static PlayerControl GetRandomPlayer(bool excludeHost = false, bool excludeDead = false, bool excludeImposters = false, bool excludeSelf = true)
		{
			List<PlayerControl> validPlayers = new List<PlayerControl>();

			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				if(
					(excludeSelf && AmongUsClient.Instance.ClientId == player.OwnerId) ||
					(excludeHost && AmongUsClient.Instance.HostId == player.OwnerId) ||
					(excludeDead && player.Data.IsDead) ||
					(excludeImposters && RoleManager.IsImpostorRole(player.Data.RoleType))
				) continue;

				validPlayers.Add(player);
			}

			if(validPlayers.Count == 0) return null;

			return validPlayers[rnd.Next(validPlayers.Count)];
		}

		public static void CopyPlayer(PlayerControl player)
		{
			NetworkedPlayerInfo.PlayerOutfit outfit = player.CurrentOutfit;

			bool hasAnticheat = IsAnticheatPresent();

			BatchedMessage batch = new BatchedMessage();

			// We cannot change the name of our player in server-authoritative lobbies, even as the host
			if(!hasAnticheat)
			{
				batch.QueueSetName(PlayerControl.LocalPlayer, outfit.PlayerName);
			}

			if(!hasAnticheat || AmongUsClient.Instance.AmHost)
			{
				batch.QueueSetColor(PlayerControl.LocalPlayer, (byte)outfit.ColorId);
			}

			batch.QueueSetNameplateStr(PlayerControl.LocalPlayer, outfit.NamePlateId);
			batch.QueueSetHatStr(PlayerControl.LocalPlayer, outfit.HatId);
			batch.QueueSetVisorStr(PlayerControl.LocalPlayer, outfit.VisorId);
			batch.QueueSetSkinStr(PlayerControl.LocalPlayer, outfit.SkinId);
			batch.QueueSetPetStr(PlayerControl.LocalPlayer, outfit.PetId);

			batch.FinishBatch();
		}

		public static void AttemptStartMeeting(PlayerControl reporter, NetworkedPlayerInfo target)
		{
			Hydra.Log.LogInfo($"Attempting to start a meeting for {reporter.Data.PlayerName}");

			bool hasAnticheat = IsAnticheatPresent();

			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				Hydra.notifications.Send("Start Meeting", "The game must have started in order for this feature to work.");
				return;
			}

			if(AmongUsClient.Instance.AmHost)
			{
				Hydra.Log.LogInfo($"We are the host so we can directly use the StartMeeting RPC");

				if(ShipStatus.Instance == null)
				{
					Hydra.notifications.Send("Start Meeting", "There must be a valid instance of ShipStatus for this feature to work.");
				}
				else
				{
					OpenMeeting(reporter, target);
				}

				return;
			}

			Hydra.Log.LogInfo("We are not the host so we have to use the ReportDeadBody RPC");

			if(hasAnticheat && reporter != PlayerControl.LocalPlayer)
			{
				Hydra.notifications.Send("Start Meeting", "You must be the host of the lobby to make another player start a meeting.");
				return;
			}

			if(reporter.Data.IsDead)
			{
				Hydra.notifications.Send("Start Meeting", "You can only call meetings or report bodies if you are alive.");
				return;
			}

			if(hasAnticheat && target != null)
			{
				if(!target.IsDead)
				{
					Hydra.notifications.Send("Start Meeting", "You can only report bodies of players who have died in this round.");
					return;
				}

				if(!DoesDeadBodyExist(target.PlayerId))
				{
					Hydra.notifications.Send("Start Meeting", "Unable to find a dead body for this player, you can only report a player's body if they have died this round and their body has not dissolved.");
					return;
				}
			}

			reporter.CmdReportDeadBody(target);
		}

		public static void OpenMeeting(PlayerControl reporter, NetworkedPlayerInfo target)
		{
			MeetingRoomManager.Instance.AssignSelf(reporter, target);
			reporter.RpcStartMeeting(target);
			HudManager.Instance.OpenMeetingRoom(reporter);
		}

		public static bool DoesDeadBodyExist(byte playerId)
		{
			foreach(Collider2D collider in Physics2D.OverlapCircleAll(new Vector2(0, 0), 99999f, Constants.PlayersOnlyMask))
			{
				if(collider.tag != "DeadBody") continue;

				DeadBody bodyComponent = collider.GetComponent<DeadBody>();
				if(bodyComponent && bodyComponent.ParentId == playerId)
				{
					return true;
				}
			}

			return false;
		}

		public static void ShapeshiftPlayer(PlayerControl victim, PlayerControl target, bool shouldAnimate = true)
		{
			bool hasAnticheat = IsAnticheatPresent();
			if(hasAnticheat && !AmongUsClient.Instance.AmHost)
			{
				Hydra.notifications.Send("Shapeshift Player", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				Hydra.notifications.Send("Shapeshift Player", "The game must have started for this option to work.");
				return;
			}

			if(hasAnticheat && ModuleManager.npiShim.Enabled)
			{
				Hydra.notifications.Send("Shapeshift Player", "This feature is unavailable.");
				return;
			}

			BatchedMessage batch = new BatchedMessage();

			// The vanilla anticheat will ban the host if they attempt to send the Shapeshift RPC for a player whose role is not Shapeshifter
			// To get around this, we temporarily change the player's role to Shapeshifter, make them shapeshift, and revert them back to their previous role
			if(hasAnticheat && victim.Data.RoleType != RoleTypes.Shapeshifter)
			{
				RoleTypes currentRole = victim.Data.RoleType;

				// The client that we're attempting to frame shouldn't notice anything as during role selection the SetRole RPC is sent with the canOverrideRole option set to false
				// meaning any future SetRole RPCs will be ignored unless the new role is a ghost role
				// Just in case this ever gets changed in the future, we could broadcast the SetRole RPC to a junk client ID instead of everyone to avoid the client knowing they became a Shapeshifter
				Hydra.messageQueue.Send(new SetRole(victim, RoleTypes.Shapeshifter, true));
				Hydra.messageQueue.Send(new Shapeshift(victim, target, shouldAnimate));
				Hydra.messageQueue.Send(new SetRole(victim, currentRole, true));
			}
			else
			{
				Hydra.messageQueue.Send(new Shapeshift(victim, target, shouldAnimate));
			}

			batch.FinishBatch();
		}

		public static MapNames GetCurrentMap()
		{
			// If Among Us has not fully loaded in yet then default to The Skeld
			if(AmongUsClient.Instance == null) return MapNames.Skeld;

			// Fall back to current map according to game options if ShipStatus does not exist
			if(ShipStatus.Instance == null)
			{
				if(AmongUsClient.Instance.NetworkMode == NetworkModes.FreePlay)
				{
					return (MapNames)AmongUsClient.Instance.TutorialMapId;
				}
				else
				{
					return (MapNames)GameOptionsManager.Instance.CurrentGameOptions.MapId;
				}
			}

			return (SpawnType)ShipStatus.Instance.SpawnId switch
			{
				SpawnType.SkeldShipStatus => MapNames.Skeld,
				SpawnType.DleksShipStatus => MapNames.Dleks,
				SpawnType.MiraShipStatus => MapNames.MiraHQ,
				SpawnType.PolusShipStatus => MapNames.Polus,
				SpawnType.AirshipShipStatus => MapNames.Airship,
				SpawnType.FungleShipStatus => MapNames.Fungle,
				_ => MapNames.Skeld
			};
		}

		public static bool IsAnticheatPresent()
		{
			if(Constants.IsVersionModded() || PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null) return false;

			// On Freeplay, local, and modded lobbies, NetworkedPlayerInfo net objects are owned by the host (-2)
			// On vanilla lobbies, NetworkedPlayerInfo net objects are owned by the backend among us servers (-4)
			// If our NetworkedPlayerInfo net object is owned by the host, we can assume that the lobby has a lax anticheat without server authority
			// which does not require us to use any sort of bypasses
			return PlayerControl.LocalPlayer.Data.OwnerId != (int)OwnerIds.Host;
		}

		public static string GetPlayerColor(NetworkedPlayerInfo player)
		{
			int colorId = player.DefaultOutfit.ColorId;

			if(colorId < 0 || colorId >= Palette.ColorNames.Length)
			{
				return "Fortegreen";
			}

			return player.GetPlayerColorString();
		}

		// This kick method allows a player who is not the host of the lobby to kick someone out of the lobby by making them trigger the Among Us Anticheat
		// There are various RPCs that can only be sent by the host of the lobby, such as MurderPlayer, Shapeshift, ProtectPlayer, etc
		// These RPCs are sent by the host in response to their client-authoritative equivalent, such as CheckMurder, CheckShapeshift, CheckProtect, etc
		// If we are able to make a player send a host-only RPC without being the host of the lobby, we can make the anticheat kick them out of the lobby
		// Most RPC handlers have checks to ensure that the client is the host of the lobby to avoid exactly this exploit
		// however one exception is UpdateSystem RPC for Ventilation System
		// Sending a ventilation system update with an operation of StartCleaning or BootFromVent will result in the host sending a BootFromVent RPC, which is one of these host-only RPCs
		// however nowhere in the callstack from ShipStatus::UpdateSystem to PlayerPhysics::RpcBootFromVent is there a check to ensure that the current client is the host of the lobby
		// If you were to send this system update to someone other than the host, they will send the BootFromVent RPC and get kicked by the Among Us anticheat
		// In my experience this has been incredibly useful to kick out players who are blatantly hacking, calling useless meetings, or causing other mischief even if I am not the host if the lobby
		public static void KickPlayer(PlayerControl player)
		{
			if(AmongUsClient.Instance.AmHost)
			{
				AmongUsClient.Instance.KickPlayer(player.OwnerId, true);
				Hydra.notifications.Send("Kick Player", $"{player.Data.PlayerName} has been kicked from the game.", 5);
				return;
			}

			if(player.OwnerId == AmongUsClient.Instance.HostId)
			{
				Hydra.notifications.Send("Kick Player", "You are not able to kick out the host of the lobby.");
				return;
			}

			if(ShipStatus.Instance == null)
			{
				Hydra.notifications.Send("Kick Player", "The game must have started in order for this feature to work.");
				return;
			}

			if(!IsAnticheatPresent())
			{
				Hydra.notifications.Send("Kick Player", "This feature only works in server-authoritative lobbies.");
				return;
			}

			MessageWriter enterVent = MessageWriter.Get(SendOption.None);
			enterVent.Write((ushort)0);
			enterVent.Write((byte)VentilationSystem.Operation.Enter);
			enterVent.Write((byte)0);

			MessageWriter bootFromVent = MessageWriter.Get(SendOption.None);
			bootFromVent.Write((ushort)1);
			bootFromVent.Write((byte)VentilationSystem.Operation.BootImpostors);
			bootFromVent.Write((byte)0);

			BatchedMessage batch = new BatchedMessage(player.OwnerId);
			batch.QueueUpdateSystem(PlayerControl.LocalPlayer, SystemTypes.Ventilation, enterVent);
			batch.QueueUpdateSystem(PlayerControl.LocalPlayer, SystemTypes.Ventilation, bootFromVent);
			batch.FinishBatch();

			enterVent.Recycle();
			bootFromVent.Recycle();

			Hydra.notifications.Send("Kick Player", $"{player.Data.PlayerName} has been kicked from the game.", 5);
		}

		public static void RevivePlayer(PlayerControl player)
		{
			if(!AmongUsClient.Instance.AmHost)
			{
				Hydra.notifications.Send("Revive", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			if(AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				Hydra.notifications.Send("Revive", "The game must have started in order for this feature to work.");
				return;
			}

			ModuleManager.npiShim.Enabled = true;

			// Use the NPI Hijack exploit to set the player's role to an alive role
			PlayerControl hijackPlayer = Object.Instantiate<PlayerControl>(AmongUsClient.Instance.PlayerPrefab);
			// The core of the NPI Hijack exploit
			// Spawn in a new PlayerControl with the owner ID set to our client ID to be able to send RPCs on its behalf
			// but have the serialized PlayerId set to another player's Player ID, meaning the newly spawned in player will connect with our target's NetworkedPlayerInfo object
			// We can abuse RPCs that interface with the player's NetworkedPlayerInfo object to modify fields belonging to other player's NetworkedPlayerInfo object
			hijackPlayer.PlayerId = player.PlayerId;
			hijackPlayer.DespawnOnDestroy = false;

			BatchedMessage batch = new BatchedMessage();

			batch.QueueSpawn(hijackPlayer, AmongUsClient.Instance.ClientId, SpawnFlags.None);

			// Skip local handling is needed as otherwise the SetRole will affect our UI buttons (since we own the hijacked player's net object)
			batch.skipLocalHandling = true;

			// This is where things get fun
			// Normally, the intro cutscene will send SetRole RPCs for everyone with the canOverride field set to true
			// This means the player's role cannot be changed by any subsequent SetRole RPCs, unless the new role is a ghost role
			// However through the NPI hijack exploit, we spawn in a player that has not yet been assigned a role
			// and through it, we can modify another player's NetworkedPlayerInfo and change their role
			// working around the override limitation

			// Make sure canOverride is set to true, otherwise the intro cutscene will play
			batch.QueueSetRole(hijackPlayer, RoleTypes.Crewmate, true);

			batch.skipLocalHandling = false;

			// The vanilla anticheat flags despawning PlayerControl net objects, so we will have to despawn PlayerPhysics instead
			// Since PlayerControl, PlayerPhysics, and CustomNetworkTransforms are all connected, despawning one will despawn the others
			batch.QueueDespawn(hijackPlayer.MyPhysics);

			batch.FinishBatch();

			// This method isn't a true revive, while the player is no longer a ghost they still retain some ghost elements
			// such as noclip, missing UI buttons, etc
			// If the player that was revived is ourselves, then we can resolve these differences manually
			if(player == PlayerControl.LocalPlayer)
			{
				player.Revive();
			}
			else
			{
				// Manually set the required fields in NetworkedPlayerInfo since we disabled local handling for the SetRole RPC
				player.Data.RoleType = RoleTypes.Crewmate;
				player.Data.IsDead = false;
			}
		}

		public static void GiveNoclip(PlayerControl player)
		{
			if(player == PlayerControl.LocalPlayer)
			{
				player.Collider.enabled = false;
				return;
			}

			if(!AmongUsClient.Instance.AmHost)
			{
				Hydra.notifications.Send("Noclip", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			if(AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				Hydra.notifications.Send("Noclip", "The game must have started in order for this feature to work.");
				return;
			}

			ModuleManager.npiShim.Enabled = true;

			PlayerControl hijackPlayer = Object.Instantiate<PlayerControl>(AmongUsClient.Instance.PlayerPrefab);
			hijackPlayer.PlayerId = player.PlayerId;
			hijackPlayer.DespawnOnDestroy = false;

			BatchedMessage batch = new BatchedMessage(player.OwnerId);
			batch.skipLocalHandling = true;
			// First kill the player
			batch.QueueMurderPlayer(PlayerControl.LocalPlayer, player, MurderResultFlags.Succeeded);
			batch.QueueSpawn(hijackPlayer, AmongUsClient.Instance.ClientId, SpawnFlags.None);
			// Now that the player is dead, we can restore the player to their original role which will give them noclip
			batch.QueueSetRole(hijackPlayer, player.Data.RoleType, true);
			batch.QueueDespawn(hijackPlayer.MyPhysics);
			batch.FinishBatch();

			Object.Destroy(hijackPlayer.gameObject);
		}

		public static void SetPlayerLevel(PlayerControl player, uint level)
		{
			bool hasAnticheat = IsAnticheatPresent();
			if(!hasAnticheat || player == PlayerControl.LocalPlayer)
			{
				player.RpcSetLevel(level);
				return;
			}

			if(!AmongUsClient.Instance.AmHost)
			{
				Hydra.notifications.Send("Set Level", "You must be the host of the lobby in order to use this feature.");
				return;
			}

			if(AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				Hydra.notifications.Send("Set Level", "The game must have started in order for this feature to work.");
				return;
			}

			ModuleManager.npiShim.Enabled = true;

			// Use the NPI Hijack exploit to set the player's level in their NetworkedPlayerInfo to our set level
			// Player level and cosmetic data are all stored in the NetworkPlayerInfo object, however we can only modify the player's level
			// For SetLevel, all it does is modify the PlayerLevel field in the NPI, which means anything that accesses the property will access the modified level
			// For the cosmetic-related RPCs, while the RPC will modify the player's saved cosmetic in their NPI
			// we also need to call PlayerControl::RawSetOutfit on their PlayerControl to apply the modified cosmetic
			// PlayerControl::RawSetOutfit is called in three scenarios:
			// When a player sets a cosmetic, however this is called in the context of the hijack player so the actual player wont have their cosmetics updated
			// When a player shapeshifts, however we can only send Shapeshift RPCs for the hijack player, and shapeshifting the hijack player wont shapeshift the target player
			// When Mushroom Mixup occurs, which would require us to spawn in an instance of FungleShipStatus, call Mushroom Mixup, and wait for the sabotage to end
			// I don't think I need to explain why that approach wont work
			// The NPI Hijack exploit resulting in the SetRole and Shapeshift RPCs not working for other players is a huge annoyance and requires a lot of workarounds
			// I have been trying to find a way to resolve it, but I have been unable to do so
			PlayerControl hijackPlayer = Object.Instantiate<PlayerControl>(AmongUsClient.Instance.PlayerPrefab);
			hijackPlayer.PlayerId = player.PlayerId;
			hijackPlayer.DespawnOnDestroy = false;

			BatchedMessage batch = new BatchedMessage();
			batch.QueueSpawn(hijackPlayer, AmongUsClient.Instance.ClientId, SpawnFlags.None);
			batch.QueueSetLevel(hijackPlayer, level);
			batch.QueueDespawn(hijackPlayer.MyPhysics);

			batch.FinishBatch();
		}

		public static int GetVotekickCount(VoteBanSystem system, int clientId)
		{
			if(!system.Votes.TryGetValue(clientId, out Il2CppStructArray<int> votes)) return 0;

			int voteCount = 0;
			foreach(int voter in votes)
			{
				if(voter != 0) voteCount++;
			}

			return voteCount;
		}
	}
}