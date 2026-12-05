using HydraMenu.features;
using HydraMenu.network;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HydraMenu.routines
{
	public class DiscoHostRoutine : Routine, IMultiPlayerSpecificToggle, IGlobalPlayerToggle
	{
		public DiscoHostRoutine() : base("DiscoHost") { }

		private readonly HashSet<int> targets = new HashSet<int>();

		public float RandomizationDelay { get; set; } = 0.5f;
		private float timeElapsed = 0f;

		private readonly System.Random rnd = new System.Random();

		public override void Run()
		{
			timeElapsed += Time.deltaTime;
			if(timeElapsed < RandomizationDelay) return;
			timeElapsed = 0f;

			List<int> colors = Enumerable.Range(0, 18).ToList();

			// On +25 modded protocol lobbies, we are able to send SetColor RPCs as non-host
			// however we are still affected by message packing limits
			int packingLimit = AmongUsClient.Instance.GetMaxMessagePackingLimit();
			BatchedMessage batch = new BatchedMessage();

			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				if(!IsGlobal() && !targets.Contains(player.GetHashCode())) continue;

				// Assign each player a unique color
				int color;
				if(colors.Count != 0)
				{
					color = colors[rnd.Next(0, colors.Count)];
					colors.Remove(color);
				}
				else
				{
					// To ensure compatability for lobbies with more than 18 players
					color = rnd.Next(0, 18);
				}

				if(batch.msgCount >= packingLimit)
				{
					batch.FinishBatch();
					batch = new BatchedMessage();
				}

				batch.QueueSetColor(player, (byte)color);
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
			if(PlayerControl.LocalPlayer == null)
			{
				Hydra.notifications.Send("Disco Party", "Disco Party can only be used inside of a game.", 10);
				Enabled = false;
				return;
			}

			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				Hydra.notifications.Send("Disco Party", "Disco Party can only be used if you are the host of the lobby.", 10);
				Enabled = false;
				return;
			}
		}
	}
}