using HarmonyLib;

namespace HydraMenu.modules.roles
{
	internal class InfiniteInteractionRange : Module
	{
		public InfiniteInteractionRange() : base("InfiniteInteractionRange") { }

		private static InfiniteInteractionRange Instance
		{
			get { return ModuleManager.infiniteInteractionRange; }
		}

		[HarmonyPatch(typeof(RoleBehaviour), nameof(RoleBehaviour.GetAbilityDistance))]
		class RoleAbilityDistance
		{
			static bool Prefix(ref float __result)
			{
				if(!Instance.Enabled) return true;

				__result = 999f;
				return false;
			}
		}

		[HarmonyPatch(typeof(TrackerRole), nameof(TrackerRole.GetAbilityDistance))]
		class TrackerAbilityDistance
		{
			static bool Prefix(ref float __result)
			{
				if(!Instance.Enabled) return true;

				__result = 999f;
				return false;
			}
		}

		[HarmonyPatch(typeof(DetectiveRole), nameof(DetectiveRole.GetAbilityDistance))]
		class DetectiveAbilityDistance
		{
			static bool Prefix(ref float __result)
			{
				if(!Instance.Enabled) return true;

				__result = 999f;
				return false;
			}
		}
	}
}