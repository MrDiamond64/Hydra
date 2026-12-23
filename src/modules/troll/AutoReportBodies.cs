using HydraMenu.features;

namespace HydraMenu.modules.troll
{
	internal class AutoReportBodies : Module, IPlayerSpecificToggle
	{
		public AutoReportBodies() : base("AutoReportBodies") { }

		// The player that should be framed for reporting the body
		private PlayerControl target;

		private void OnPlayerMurder(PlayerControl murderer, PlayerControl victim, MurderResultFlags flags)
		{
			if(!flags.HasFlag(MurderResultFlags.Succeeded)) return;

			if(AmongUsClient.Instance.AmHost)
			{
				Utilities.OpenMeeting(target ?? PlayerControl.LocalPlayer, victim.Data);
				return;
			}

			if(PlayerControl.LocalPlayer.Data.IsDead) return;

			Hydra.notifications.Send("Auto Report Bodies", $"{victim.Data.PlayerName} was killed by {murderer.Data.PlayerName} ({Utilities.GetPlayerColor(murderer.Data)}), their body has been automatically reported.");
			PlayerControl.LocalPlayer.CmdReportDeadBody(victim.Data);
		}

		public PlayerControl GetTarget()
		{
			return target;
		}

		public void SetTarget(PlayerControl target)
		{
			if((Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost) && target != PlayerControl.LocalPlayer && target != null)
			{
				Hydra.notifications.Send("Auto Report Bodies", "You must be the host in order to make other players automatically report bodies.");
				return;
			}

			this.target = target;
			Enabled = target != null;
		}

		protected override void OnEnable()
		{
			EventCoordinator.OnPlayerMurder += OnPlayerMurder;

			base.OnEnable();
		}

		protected override void OnDisable()
		{
			target = null;

			EventCoordinator.OnPlayerMurder -= OnPlayerMurder;

			base.OnDisable();
		}
	}
}