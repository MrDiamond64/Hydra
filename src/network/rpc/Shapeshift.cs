using Hazel;
using InnerNet;

namespace HydraMenu.network.rpc
{
	public class Shapeshift : RpcMessage
	{
		public PlayerControl target;
		public bool shouldAnimate;

		public Shapeshift(PlayerControl source, PlayerControl target, bool shouldAnimate) : base(source, RpcCalls.Shapeshift)
		{
			this.target = target;
			this.shouldAnimate = shouldAnimate;
		}

		public override void Serialize(MessageWriter writer)
		{
			base.Serialize(writer);

			writer.WriteNetObject(target);
			writer.Write(shouldAnimate);
		}

		public override void Deserialize(MessageReader reader)
		{
			target = reader.ReadNetObject<PlayerControl>();
			shouldAnimate = reader.ReadBoolean();
		}

		public override void Handle()
		{
			PlayerControl player = netObject.Cast<PlayerControl>();
			player.Shapeshift(target, shouldAnimate);
		}

		public override bool SupportsBatching()
		{
			return false;
		}
	}
}