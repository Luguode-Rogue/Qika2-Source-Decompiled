using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D5 RID: 213
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class PingReplication : GameNetworkMessage
	{
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0000EC47 File Offset: 0x0000CE47
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x0000EC4F File Offset: 0x0000CE4F
		internal NetworkCommunicator Peer { get; private set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0000EC58 File Offset: 0x0000CE58
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0000EC60 File Offset: 0x0000CE60
		internal int PingValue { get; private set; }

		// Token: 0x060008C1 RID: 2241 RVA: 0x0000EC69 File Offset: 0x0000CE69
		public PingReplication()
		{
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0000EC71 File Offset: 0x0000CE71
		internal PingReplication(NetworkCommunicator peer, int ping)
		{
			this.Peer = peer;
			this.PingValue = ping;
			if (this.PingValue > 1023)
			{
				this.PingValue = 1023;
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0000ECA0 File Offset: 0x0000CEA0
		protected override bool OnRead()
		{
			bool result = true;
			this.Peer = GameNetworkMessage.ReadNetworkPeerReferenceFromPacket(ref result, true);
			this.PingValue = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.PingValueCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0000ECD0 File Offset: 0x0000CED0
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteNetworkPeerReferenceToPacket(this.Peer);
			GameNetworkMessage.WriteIntToPacket(this.PingValue, CompressionBasic.PingValueCompressionInfo);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0000ECED File Offset: 0x0000CEED
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionDetailed;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0000ECF5 File Offset: 0x0000CEF5
		protected override string OnGetLogFormat()
		{
			return "PingReplication";
		}

		// Token: 0x040001FE RID: 510
		public const int MaxPingToReplicate = 1023;
	}
}
