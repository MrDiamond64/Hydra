using HydraMenu.modules;
using UnityEngine;

namespace HydraMenu.ui.sections
{
	internal class VisualSection : Section
	{
		public VisualSection() : base("Visual") { }

		public override void Render()
		{
			Controls.FeatureToggle(ModuleManager.skipShhhAnimation, "Skip Shhh Animation");
			Controls.FeatureToggle(ModuleManager.noSeekerAnimation, "Skip Seeker Animation");
			Controls.FeatureToggle(ModuleManager.accurateDisconnectReason, "Use more accurate disconnection reasons");

			Controls.FeatureToggle(ModuleManager.fullbright, "Fullbright");
			Controls.FeatureToggle(ModuleManager.showProtections, "Show Guardian Angel Protections");

			Controls.FeatureToggle(ModuleManager.alwaysVisibleChat, "Always Visible Chat");

			Controls.FeatureToggle(ModuleManager.showGhosts, "Show Ghosts");
			Controls.FeatureToggle(ModuleManager.showGhostMessages, "Show messages by ghosts");

			Controls.FeatureToggle(ModuleManager.showAnonymousVotes, "Show Anonymous Votes");
			Controls.FeatureToggle(ModuleManager.realtimeVotes, "Show Realtime Votes");
		}
	}
}