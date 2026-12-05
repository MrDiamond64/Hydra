using Hazel;
using HydraMenu.features;
using System;

namespace HydraMenu.anticheat
{
	internal abstract class RpcCheck : IFeature
	{
		public bool Enabled { get; set; } = true;

		public virtual bool Validate(PlayerControl player, MessageReader reader)
		{
			return true;
		}

		public abstract RpcCalls GetId();

		public virtual bool IsHostOnly()
		{
			return false;
		}

		public virtual Type GetExpectedNetObject()
		{
			// There are more RPCs for the PlayerControl net object than for any other net object
			// To make it easier for us, each instance of RpcCheck will be for the PlayerControl net object unless stated otherwise
			return typeof(PlayerControl);
		}
	}
}