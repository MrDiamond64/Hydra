using Hazel;
using InnerNet;

namespace HydraMenu.network.rpc
{
	public class MurderPlayer : RpcMessage
	{
		public PlayerControl target;
		public MurderResultFlags result;

		public MurderPlayer(PlayerControl source, PlayerControl target, MurderResultFlags result) : base(source, RpcCalls.MurderPlayer)
		{
			this.target = target;
			this.result = result;
		}

		public override void Serialize(MessageWriter writer)
		{
			base.Serialize(writer);

			writer.WriteNetObject(target);
			writer.Write((int)result);
		}

		public override void Deserialize(MessageReader reader)
		{
			target = reader.ReadNetObject<PlayerControl>();
			result = (MurderResultFlags)reader.ReadInt32();
		}

		public override void Handle()
		{
			PlayerControl player = netObject.Cast<PlayerControl>();
			player.MurderPlayer(target, result);
		}

		public override bool SupportsBatching()
		{
			return false;
		}
	}
}