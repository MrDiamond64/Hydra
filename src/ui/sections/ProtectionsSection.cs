using HydraMenu.modules;
using UnityEngine;

namespace HydraMenu.ui.sections
{
	internal class ProtectionsSection : Section
	{
		public ProtectionsSection() : base("Protections") { }

		public override void Render()
		{
			// Network
			Controls.FeatureToggle(ModuleManager.forceDtls, "Force enable DTLS");

			Controls.FeatureToggle(ModuleManager.bypassDisconnectPenalty, "Bypass disconnection penalties");
			Controls.FeatureToggle(ModuleManager.blockServerTeleports, "Block position updates from server");
			Controls.FeatureToggle(ModuleManager.blockUnauthorizedUpdates, "Block unauthorized system updates");
			Controls.FeatureToggle(ModuleManager.bypassShapeshiftRatelimits, "Bypass ratelimits for Shapeshift RPC");

			Controls.FeatureToggle(ModuleManager.antiCrash, "Protect against ReportDeadBody lobby crash exploit");

			// Overloads
			GUILayout.Space(5);
			GUILayout.Label("Anti Overload:");
			Controls.FeatureToggle(ModuleManager.antiOverload, "Enabled");
			ModuleManager.antiOverload.BlockLargeGameMessages = GUILayout.Toggle(ModuleManager.antiOverload.BlockLargeGameMessages, "Block large game messages");
			ModuleManager.antiOverload.BlockInvalidGameDataMessages = GUILayout.Toggle(ModuleManager.antiOverload.BlockInvalidGameDataMessages, "Block invalid game data message types");
			ModuleManager.antiOverload.HardenedPacketUIntDeserializer = GUILayout.Toggle(ModuleManager.antiOverload.HardenedPacketUIntDeserializer, "Use hardened packed int deserializer");
			ModuleManager.antiOverload.BlockVotingCompleteOverload = GUILayout.Toggle(ModuleManager.antiOverload.BlockVotingCompleteOverload, "Protect against VotingComplete overloads");

			// Kick Exploits
			GUILayout.Space(5);
			GUILayout.Label("Anti Kick:");
			Controls.FeatureToggle(ModuleManager.antiKick, "Enabled");
			ModuleManager.antiKick.BlockVotekicks = GUILayout.Toggle(ModuleManager.antiKick.BlockVotekicks, "Protect against votekicks as host");
			ModuleManager.antiKick.BlockHostOnlyRpcExploit = GUILayout.Toggle(ModuleManager.antiKick.BlockHostOnlyRpcExploit, "Protect against host-only RPC kick exploit");
		}
	}
}