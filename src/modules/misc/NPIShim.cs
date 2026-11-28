using HarmonyLib;

namespace HydraMenu.modules.misc
{
	internal class NPIShim : Module
	{
		// Prevent any anticheat kicks caused after using an NPI Hijack exploit
		public NPIShim() : base("NPIShim"){ }

		private static NPIShim Instance
		{
			get { return ModuleManager.npiShim; }
		}

		// After spawning in a new PlayerControl with an owner ID set to our client ID
		// we are no longer able to send Shapeshift RPCs for players other than the spawned in PlayerControl
		[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcShapeshift))]
		class CheckShapeshift
		{
			static bool Prefix(PlayerControl __instance)
			{
				if(!Instance.Enabled) return true;

				// *gulp*
				__instance.RejectShapeshift();
				return false;
			}
		}

		// We also lose the ability to send SetRole RPCs
		[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcSetRole))]
		class SetRole
		{
			static bool Prefix()
			{
				return !Instance.Enabled;
			}
		}

		// After giving a player noclip, they will see a body of themselves
		// We do not want the player reporting their own body
		[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ReportDeadBody))]
		class ReportDeadBody
		{
			static bool Prefix(PlayerControl __instance, NetworkedPlayerInfo target)
			{
				return !(Instance.Enabled && __instance.Data == target);
			}
		}

		private void OnDisconnect()
		{
			Enabled = false;
		}

		private void OnGameEnd(EndGameResult result)
		{
			Enabled = false;
		}

		protected override void OnEnable()
		{
			EventCoordinator.OnDisconnect += OnDisconnect;
			EventCoordinator.OnGameEnd += OnGameEnd;
		}

		protected override void OnDisable()
		{
			EventCoordinator.OnDisconnect -= OnDisconnect;
			EventCoordinator.OnGameEnd -= OnGameEnd;
		}
	}
}