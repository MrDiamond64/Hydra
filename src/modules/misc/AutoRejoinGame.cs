using HarmonyLib;

namespace HydraMenu.modules.misc
{
	internal class AutoRejoinGame : Module
	{
		public AutoRejoinGame() : base("AutoRejoinGame") { }

		private static AutoRejoinGame Instance
		{
			get { return ModuleManager.autoRejoinGame; }
		}

		[HarmonyPatch(typeof(EndGameManager), nameof(EndGameManager.Start))]
		class OnEndGameScene
		{
			static void Postfix(EndGameManager __instance)
			{
				if(!Instance.Enabled) return;

				__instance.Navigation.NextGame();
				UnityEngine.Object.Destroy(__instance.Navigation.PlayAgainButton.gameObject);
			}
		}
	}
}