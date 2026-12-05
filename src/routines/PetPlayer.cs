using HydraMenu.features;
using HydraMenu.modules;
using HydraMenu.network;
using InnerNet;
using UnityEngine;

namespace HydraMenu.routines
{

	public class PetPlayerRoutine : Routine, IPlayerSpecificToggle
	{
		public PetPlayerRoutine() : base("PetPlayer") { }

		// This can not be too low, otherwise the petting animation will snap and look unpleasant
		private readonly float PET_DELAY = 0.60f;

		private PlayerControl target;
		private float timeElapsed = 0.0f;

		public override void Run()
		{
			if(PlayerControl.LocalPlayer == null || target == null) return;

			timeElapsed += Time.deltaTime;
			if(timeElapsed < PET_DELAY) return;
			timeElapsed = 0.0f;

			Vector2 petPosition = target.transform.position;
			petPosition.y -= PlayerControl.LocalPlayer.cosmetics.currentPet.yOffset * 2;

			// The PlayerPhysics::CoPet function calls the PlayerPhysics::CancelPet function
			// which sets PlayerControl::moveable to true, allowing the player to move again
			// So we just reimplement the necessary parts to get our petting hand to show, and to send the Pet RPC
			PlayerControl.LocalPlayer.cosmetics.CurrentPet.SetGettingPet(true, petPosition);
			PlayerControl.LocalPlayer.cosmetics.PettingHand.StartPet(PlayerControl.LocalPlayer.cosmetics.currentPet);

			BatchedMessage batch = new BatchedMessage();
			batch.skipLocalHandling = true;

			batch.QueuePet(PlayerControl.LocalPlayer, PlayerControl.LocalPlayer.GetTruePosition(), petPosition);
			batch.FinishBatch();
		}

		public PlayerControl GetTarget()
		{
			return target;
		}

		public void SetTarget(PlayerControl target)
		{
			this.target = target;
			Enabled = target != null;
			timeElapsed = PET_DELAY;

			// If we are petting ourselves, then we do not have to worry about our player movement affecting our hand movement
			if(target == PlayerControl.LocalPlayer || target == null)
			{
				PlayerControl.LocalPlayer.moveable = true;
			}
			else
			{
				PlayerControl.LocalPlayer.moveable = false;
				PlayerControl.LocalPlayer.NetTransform.body.velocity = Vector2.zero;
			}
		}

		private void OnPlayerDisconnect(ClientData client, DisconnectReasons reason)
		{
			if(client.Character != target) return;

			Hydra.notifications.Send("Pet Player", "Pet Player was disabled as the player you were petting left the game.");
			Enabled = false;
		}

		protected override void OnEnable()
		{
			if(PlayerControl.LocalPlayer == null)
			{
				_enabled = false;
				return;
			}

			// Attempting to move will result in our petting hand following our movement
			// To avoid unexpected behavior, we prevent the player from moving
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
				PlayerControl.LocalPlayer.MyPhysics.RpcCancelPet();
			}

			EventCoordinator.OnPlayerDisconnect -= OnPlayerDisconnect;
		}
	}
}