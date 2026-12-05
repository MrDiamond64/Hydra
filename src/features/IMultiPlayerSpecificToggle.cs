namespace HydraMenu.features
{
	internal interface IMultiPlayerSpecificToggle
	{
		public bool IsTarget(PlayerControl target);
		public void AddTarget(PlayerControl player);
		public void RemoveTarget(PlayerControl player);
	}
}