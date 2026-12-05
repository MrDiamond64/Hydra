using HydraMenu.features;
using HydraMenu.network;
using System.Collections.Generic;
using UnityEngine;

namespace HydraMenu.routines
{
	internal class ZiplineSpammer : Routine, IMultiPlayerSpecificToggle, IGlobalPlayerToggle
	{
		public ZiplineSpammer() : base("ZiplineSpammer") { }

		private readonly HashSet<int> targets = new HashSet<int>();

		private readonly System.Random rnd = new System.Random();
		private readonly float ZIPLINE_DELAY = 5.0f;
		private float timeElapsed = 0.0f;
		private FungleShipStatus shipStatus = null;

		public override void Run()
		{
			timeElapsed += Time.deltaTime;
			if(timeElapsed < ZIPLINE_DELAY) return;
			timeElapsed = 0.0f;

			if(shipStatus == null)
			{
				return;
			}

			int packingLimit = AmongUsClient.Instance.GetMaxMessagePackingLimit();
			BatchedMessage batch = new BatchedMessage();

			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				if(!IsGlobal() && !targets.Contains(player.GetHashCode())) continue;

				if(batch.msgCount >= packingLimit)
				{
					batch.FinishBatch();
					batch = new BatchedMessage();
				}

				bool fromTop = rnd.Next(0, 2) == 0;
				batch.QueueUseZipline(player, shipStatus.Zipline, fromTop);
			}

			batch.FinishBatch();
		}

		public bool IsGlobal()
		{
			return targets.Count == 1 && targets.Contains(int.MaxValue);
		}

		public bool IsTarget(PlayerControl player)
		{
			return targets.Contains(player.GetHashCode());
		}

		public void AddTarget(PlayerControl target)
		{
			targets.Add(target.GetHashCode());
			Enabled = targets.Count != 0;
		}

		public void RemoveTarget(PlayerControl target)
		{
			targets.Remove(target.GetHashCode());
			Enabled = targets.Count != 0;
		}

		public void SetGlobal(bool global)
		{
			if(global)
			{
				targets.Add(int.MaxValue);
			}
			else
			{
				targets.Remove(int.MaxValue);
			}

			Enabled = targets.Count != 0;
		}

		protected override void OnEnable()
		{
			if(PlayerControl.LocalPlayer == null || ShipStatus.Instance == null)
			{
				Hydra.notifications.Send("Zipline Spammer", "Zipline Spammer can only be used once the game has started.", 10);
				Enabled = false;
				return;
			}

			if(Utilities.GetCurrentMap() != MapNames.Fungle)
			{
				Hydra.notifications.Send("Zipline Spammer", "Zipline Spammer can only be used on The Fungle.", 10);
				Enabled = false;
				return;
			}

			shipStatus = ShipStatus.Instance.Cast<FungleShipStatus>();
		}

		protected override void OnDisable()
		{
			targets.Clear();
		}
	}
}