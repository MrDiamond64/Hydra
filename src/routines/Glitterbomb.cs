using AmongUs.GameOptions;
using HydraMenu.modules;
using HydraMenu.network;
using UnityEngine;

namespace HydraMenu.routines
{
	public class GlitterBomb : Routine
	{
		public GlitterBomb() : base("Glitterbomb") { }

		private readonly float PHANTOM_DELAY = 0.05f;
		private float timeElapsed = 0.0f;

		private bool _revertRole = false;
		private RoleTypes _oldRole = RoleTypes.Crewmate;

		public override void Run()
		{
			timeElapsed += Time.deltaTime;
			if(timeElapsed < PHANTOM_DELAY) return;
			timeElapsed = 0.0f;

			PlayerControl.LocalPlayer.CmdCheckColor((byte)Utilities.GetRandomUnusedColor());

			BatchedMessage batch = new BatchedMessage();
			batch.QueueAppear(PlayerControl.LocalPlayer);
			batch.QueueVanish(PlayerControl.LocalPlayer);
			batch.FinishBatch();
		}

		private void OnPlayerMurder(PlayerControl murder, PlayerControl target, MurderResultFlags result)
		{
			if(target != PlayerControl.LocalPlayer) return;

			Hydra.notifications.Send("Glitter Bomb", "Glitter Bomb was disabled as you have been killed.", 10);
			Enabled = false;
		}

		protected override void OnEnable()
		{
			EventCoordinator.OnPlayerMurder += OnPlayerMurder;

			if(PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null)
			{
				Hydra.notifications.Send("Glitter Bomb", "You must be inside of a game in order for this feature to work.", 10);
				Enabled = false;
				return;
			}

			// The Phantom animations can only play if our current role is Phantom
			// Try to set our role to Phantom if possible in order to get the animation to show
			bool amPhantom = PlayerControl.LocalPlayer.Data.RoleType == RoleTypes.Phantom;
			bool canChangeRole = (!Utilities.IsAnticheatPresent() || AmongUsClient.Instance.AmHost) && (!PlayerControl.LocalPlayer.roleAssigned || TutorialManager.InstanceExists);
			_revertRole = !amPhantom && canChangeRole;

			if(!amPhantom && !canChangeRole)
			{
				Hydra.notifications.Send("Glitter Bomb", "You must be Phantom in order for this feature to work.", 10);
				Enabled = false;
				return;
			}

			if(!amPhantom)
			{
				_revertRole = true;
				_oldRole = PlayerControl.LocalPlayer.Data.RoleType;

				BatchedMessage batch = new BatchedMessage();
				batch.QueueSetRole(PlayerControl.LocalPlayer, RoleTypes.Phantom, true);
				batch.FinishBatch();
			}
		}

		protected override void OnDisable()
		{
			EventCoordinator.OnPlayerMurder -= OnPlayerMurder;

			if(_revertRole && PlayerControl.LocalPlayer != null && PlayerControl.LocalPlayer.Data != null)
			{
				BatchedMessage batch = new BatchedMessage();
				batch.QueueSetRole(PlayerControl.LocalPlayer, _oldRole, true);
				batch.FinishBatch();
			}
		}
	}
}