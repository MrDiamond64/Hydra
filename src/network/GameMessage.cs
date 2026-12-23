using AmongUs.InnerNet.GameDataMessages;
using Hazel;

namespace HydraMenu.network
{
	public abstract class GameMessage
	{
		public abstract GameDataTypes GameDataType { get; }

		public abstract void Serialize(MessageWriter writer);
		public abstract void Deserialize(MessageReader reader);
		public abstract void Handle();

		// For RPCs that are sent by AmongUsClient::SendRpcImmediately are never batched
		// RPCs sent by InnerNetClient::LateBroadcastReliableMessage or InnerNetClient::LateBroadcastUnreliableMessage are batched with other RPCs
		public virtual bool SupportsBatching()
		{
			return true;
		}
	}
}