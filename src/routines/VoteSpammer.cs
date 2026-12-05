using HydraMenu.features;
using HydraMenu.modules;
using HydraMenu.network;
using System.Collections.Generic;
using UnityEngine;

namespace HydraMenu.routines
{
	internal class VoteSpammer : Routine, IMultiPlayerSpecificToggle, IGlobalPlayerToggle
	{
		public VoteSpammer() : base("VoteSpammer") { }

		private readonly HashSet<int> targets = new HashSet<int>();

		private readonly float VOTE_DELAY = 1.0f;
		private float timeElapsed = 0.0f;

		public override void Run()
		{
			timeElapsed += Time.deltaTime;
			if(timeElapsed < VOTE_DELAY) return;
			timeElapsed = 0.0f;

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

				batch.QueueSendChatNote(PlayerControl.LocalPlayer, player.PlayerId, ChatNoteTypes.DidVote);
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

		private void OnMeetingEnd()
		{
			Hydra.notifications.Send("Vote Spammer", "Vote Spammer was disabled as the current meeting has ended.");
			Enabled = false;
		}

		protected override void OnEnable()
		{
			if(MeetingHud.Instance == null)
			{
				Hydra.notifications.Send("Vote Spammer", "There must be an active meeting for this feature to work.");
				Enabled = false;
				return;
			}

			if(Utilities.IsAnticheatPresent() && !AmongUsClient.Instance.AmHost)
			{
				Hydra.notifications.Send("Vote Spammer", "Vote Spammer can only be used if you are the host of the lobby.");
				Enabled = false;
				return;
			}

			EventCoordinator.OnMeetingEnd += OnMeetingEnd;
		}

		protected override void OnDisable()
		{
			targets.Clear();

			EventCoordinator.OnMeetingEnd -= OnMeetingEnd;
		}
	}
}