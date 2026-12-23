using Hazel;
using InnerNet;
using System.Collections.Generic;
using UnityEngine;

namespace HydraMenu.network
{
	internal class MessageQueue : MonoBehaviour
	{
		private readonly Queue<GameMessage> messageQueue = new Queue<GameMessage>();

		public bool UseAggressiveBatching { get; set; } = true;

		private readonly float FLUSH_BATCH_DELAY = 0.1f;
		private float timeElapsed = 0.0f;

		public void Send(GameMessage message)
		{
			if(UseAggressiveBatching || message.SupportsBatching())
			{
				SendQueued(message);
			}
			else
			{
				SendImmediate(message);
			}
		}

		public void SendImmediate(GameMessage message)
		{
			MessageWriter
				writer = MessageWriter.Get(SendOption.Reliable);
			writer.StartMessage(InnerNet.Tags.GameData);
			writer.Write(AmongUsClient.Instance.GameId);

			writer.StartMessage((byte)message.GameDataType);
			message.Serialize(writer);
			writer.EndMessage();

			writer.EndMessage();
			AmongUsClient.Instance.SendOrDisconnect(writer);
			writer.Recycle();
		}

		public void SendQueued(GameMessage message)
		{
			messageQueue.Enqueue(message);
		}

		public void Update()
		{
			if(AmongUsClient.Instance == null || AmongUsClient.Instance.GameState == InnerNetClient.GameStates.NotJoined || messageQueue.Count == 0) return;

			timeElapsed += Time.deltaTime;
			if(timeElapsed < FLUSH_BATCH_DELAY) return;
			timeElapsed = 0f;

			int packingLimit = GetPackingLimit();

			MessageWriter  writer = MessageWriter.Get(SendOption.Reliable);
			writer.StartMessage(InnerNet.Tags.GameData);
			writer.Write(AmongUsClient.Instance.GameId);

			for(int i = 0; i < packingLimit; i++)
			{
				messageQueue.TryDequeue(out GameMessage message);
				if(message == null) break;

				Hydra.Log.LogMessage($"Sending message {i}");

				message.Handle();

				writer.StartMessage((byte)message.GameDataType);
				message.Serialize(writer);
				writer.EndMessage();
			}

			writer.EndMessage();
			AmongUsClient.Instance.SendOrDisconnect(writer);
			writer.Recycle();
		}

		private int GetPackingLimit()
		{
			if(!UseAggressiveBatching)
			{
				return AmongUsClient.Instance.GetMaxMessagePackingLimit();
			}

			// For non-hosts, the max amount of game message in a message is ten
			// For hosts, it is ten plus two for each player in the lobby
			// When the backend AU servers validates if a game message exceeds the packing limit, they default to 40 for hosts, no matter how many players there are
			// to handle conditions where a host sends a message hitting the packing limit right after a player leaves
			// https://github.com/Impostor/Impostor/pull/732#discussion_r3442745953
			return AmongUsClient.Instance.AmHost ? 40 : 10;
		}
	}
}