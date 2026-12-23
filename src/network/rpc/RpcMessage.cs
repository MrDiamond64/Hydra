using AmongUs.InnerNet.GameDataMessages;
using Hazel;
using InnerNet;

namespace HydraMenu.network.rpc
{
	public abstract class RpcMessage : GameMessage
	{
		public override GameDataTypes GameDataType { get; } = GameDataTypes.RpcFlag;
		public readonly InnerNetObject netObject;
		public readonly RpcCalls rpcId;

		protected RpcMessage(InnerNetObject netObject, RpcCalls rpcId)
		{
			this.netObject = netObject;
			this.rpcId = rpcId;
		}

		public override void Serialize(MessageWriter writer)
		{
			writer.WritePacked(netObject.NetId);
			writer.Write((byte)rpcId);
		}
	}
}