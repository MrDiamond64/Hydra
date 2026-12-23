using UnityEngine;

namespace HydraMenu.modules.misc
{
	internal class UnlockFPS : Module
	{
		public UnlockFPS() : base("UnlockFPS") { }

		// https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/application/
		// Unity does not limit FPS if the target framerate is -1
		// Among Us sets the target framerate to 60 in AmongUsClient::Awake
		// I feel like having unlimited FPS is wasteful as the system spend resources on frames that will not be rendered, and the user may just want to increase the upper bound
		// so we allow the target framerate to be customized through the config
		private readonly int defaultFPS = 60;
		public int MaxFPS { get; set; } = -1;

		private bool wasVsyncEnabled = false;

		private void OnApplicationStart()
		{
			Application.targetFrameRate = MaxFPS;
		}

		protected override void OnEnable()
		{
			EventCoordinator.OnApplicationStart += OnApplicationStart;

			Application.targetFrameRate = MaxFPS;

			// https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/qualitysettings/vsynccount
			wasVsyncEnabled = QualitySettings.vSyncCount != 0;
			if(wasVsyncEnabled)
			{
				QualitySettings.vSyncCount = 0;
			}
		}

		protected override void OnDisable()
		{
			EventCoordinator.OnApplicationStart -= OnApplicationStart;

			Application.targetFrameRate = defaultFPS;

			if(wasVsyncEnabled)
			{
				QualitySettings.vSyncCount = 1;
			}
		}
	}
}