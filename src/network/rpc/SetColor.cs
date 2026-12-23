using Hazel;

namespace HydraMenu.network.rpc
{
	public class SetColor : RpcMessage
	{
		public uint _netId;
		public byte colorId;

		public SetColor(PlayerControl source, byte colorId) : base(source, RpcCalls.SetColor)
		{
			this._netId = source.Data.NetId;
			this.colorId = colorId;
		}

		public override void Serialize(MessageWriter writer)
		{
			base.Serialize(writer);

			writer.Write(_netId); // Random field for the NetworkedPlayerInfo net id, no idea why this exists in the protocol
			writer.Write(colorId);
		}

		public override void Deserialize(MessageReader reader)
		{
			_netId = reader.ReadUInt32();
			colorId = reader.ReadByte();
		}

		public override void Handle()
		{
			PlayerControl player = netObject.Cast<PlayerControl>();
			player.SetColor(colorId);
		}
	}
}