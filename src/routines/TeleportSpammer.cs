using HydraMenu.features;
using System.Collections.Generic;
using UnityEngine;

namespace HydraMenu.routines
{
	public class TeleportSpammer : Routine, IMultiPlayerSpecificToggle, IGlobalPlayerToggle
	{
		public TeleportSpammer() : base("TeleportSpammer") { }

		private readonly HashSet<int> targets = new HashSet<int>();

		private readonly System.Random rnd = new System.Random();
		private readonly float TELEPORT_DELAY = 0.5f;
		private float timeElapsed = 0f;

		public override void Run()
		{
			if(ShipStatus.Instance == null) return;

			timeElapsed += Time.deltaTime;
			if(timeElapsed < TELEPORT_DELAY) return;
			timeElapsed = 0f;

			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				if(player == PlayerControl.LocalPlayer || (!IsGlobal() && !targets.Contains(player.GetHashCode()))) continue;

				int ventId = rnd.Next(0, ShipStatus.Instance.AllVents.Count);

				Teleporter.TeleportToVent(player, ventId);
			}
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
				Hydra.notifications.Send("Teleport Spammer", "Teleport Spammer can only be used once the game has started.", 10);
				Enabled = false;
				return;
			}
		}

		protected override void OnDisable()
		{
			targets.Clear();
		}
	}
}