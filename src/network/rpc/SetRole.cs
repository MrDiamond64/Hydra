using AmongUs.GameOptions;
using Hazel;

namespace HydraMenu.network.rpc
{
	public class SetRole : RpcMessage
	{
		public RoleTypes role;
		public bool canOverride;

		public SetRole(PlayerControl source, RoleTypes role, bool canOverride) : base(source, RpcCalls.SetRole)
		{
			this.role = role;
			this.canOverride = canOverride;
		}

		public override void Serialize(MessageWriter writer)
		{
			base.Serialize(writer);

			writer.Write((ushort)role);
			writer.Write(canOverride);
		}

		public override void Deserialize(MessageReader reader)
		{
			role = (RoleTypes)reader.ReadUInt16();
			canOverride = reader.ReadBoolean();
		}

		public override void Handle()
		{
			PlayerControl player = netObject.Cast<PlayerControl>();
			player.StartCoroutine(player.CoSetRole(role, canOverride));
		}
	}
}