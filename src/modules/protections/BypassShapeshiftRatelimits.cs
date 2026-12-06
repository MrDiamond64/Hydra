using AmongUs.GameOptions;
using InnerNet;

namespace HydraMenu.modules.protections
{
	internal class BypassShapeshiftRatelimits : Module
	{
		// Shapeshifting and reverting shapeshifts have strict ratelimits for the host, which can impact the Mass Shapeshift feature in Host options
		// We can bypass these ratelimits by sending a game options update and setting the shapeshift cooldown to zero seconds
		public BypassShapeshiftRatelimits() : base("BypassShapeshiftRatelimits")
		{
			base.Enabled = true;
		}

		private void OnGameStart()
		{
			if(!AmongUsClient.Instance.AmHost || ModuleManager.tempBanAll.Enabled) return;

			SendBypassOptions();
		}

		private void SendBypassOptions()
		{
			PlayerControl player = Utilities.GetRandomPlayer();
			if(player == null) return;

			IGameOptions options = GameOptions.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
			options.SetFloat(FloatOptionNames.ShapeshifterCooldown, 0.0f);

			// Send the settings update to a random player, we don't want to mess up our saved lobby settings
			GameOptions.SendGameOptionsToClient(options, player.OwnerId);
		}

		protected override void OnEnable()
		{
			EventCoordinator.OnGameStart += OnGameStart;

			if(AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost && AmongUsClient.Instance.GameState == InnerNetClient.GameStates.Started)
			{
				SendBypassOptions();
			}
		}

		protected override void OnDisable()
		{
			EventCoordinator.OnGameStart -= OnGameStart;

			if(AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost && AmongUsClient.Instance.GameState == InnerNetClient.GameStates.Started)
			{
				// Resend our actual game options to revert the shapeshift ratelimit bypass
				GameManager.Instance.LogicOptions.SetDirty();
			}
		}
	}
}