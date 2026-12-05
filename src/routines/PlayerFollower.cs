using HydraMenu.features;
using HydraMenu.modules;
using InnerNet;
using UnityEngine;

namespace HydraMenu.routines
{
	public class PlayerFollowerRoutine : Routine, IPlayerSpecificToggle
	{
		public PlayerFollowerRoutine() : base("PlayerFollower") { }

		private PlayerControl target;

		public override void Run()
		{
			if(PlayerControl.LocalPlayer == null) return;

			/*
			float distance = Vector3.Distance(target.transform.position, PlayerControl.LocalPlayer.transform.position);
			if(distance > 2)
			{
				Hydra.Log.LogInfo($"We drifted too far away from the player we are following, teleporting back to course. Distance: {distance}");
				Teleporter.TeleportTo(target.transform.position);
			}
			*/

			// We could probably see how haunting as a ghost makes the follower walks towards a player's position so we don't have to directly teleport, but this works fine for now
			PlayerControl.LocalPlayer.transform.position = target.transform.position;
		}

		public PlayerControl GetTarget()
		{
			return target;
		}

		public void SetTarget(PlayerControl target)
		{
			this.target = target;
			Enabled = target != null;
		}

		private void OnPlayerDisconnect(ClientData client, DisconnectReasons reason)
		{
			if(client.Character != target) return;

			Hydra.notifications.Send("Follow Player", "Follow Player was disabled as the player you were following left the game.");
			Enabled = false;
		}

		protected override void OnEnable()
		{
			if(PlayerControl.LocalPlayer == null)
			{
				_enabled = false;
				return;
			}

			PlayerControl.LocalPlayer.moveable = false;
			PlayerControl.LocalPlayer.NetTransform.body.velocity = Vector2.zero;

			EventCoordinator.OnPlayerDisconnect += OnPlayerDisconnect;
		}

		protected override void OnDisable()
		{
			target = null;

			if(PlayerControl.LocalPlayer != null)
			{
				PlayerControl.LocalPlayer.moveable = true;
			}

			EventCoordinator.OnPlayerDisconnect -= OnPlayerDisconnect;
		}
	}
}