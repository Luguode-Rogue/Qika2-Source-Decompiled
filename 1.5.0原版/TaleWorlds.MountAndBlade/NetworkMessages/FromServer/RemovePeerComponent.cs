using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D9 RID: 217
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class RemovePeerComponent : GameNetworkMessage
	{
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x0000EF28 File Offset: 0x0000D128
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x0000EF30 File Offset: 0x0000D130
		public NetworkCommunicator Peer { get; private set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x0000EF39 File Offset: 0x0000D139
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x0000EF41 File Offset: 0x0000D141
		public uint ComponentId { get; private set; }

		// Token: 0x060008E1 RID: 2273 RVA: 0x0000EF4A File Offset: 0x0000D14A
		public RemovePeerComponent(NetworkCommunicator peer, uint componentId)
		{
			this.Peer = peer;
			this.ComponentId = componentId;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0000EF60 File Offset: 0x0000D160
		public RemovePeerComponent()
		{
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0000EF68 File Offset: 0x0000D168
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteNetworkPeerReferenceToPacket(this.Peer);
			GameNetworkMessage.WriteUintToPacket(this.ComponentId, CompressionBasic.PeerComponentCompressionInfo);
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0000EF88 File Offset: 0x0000D188
		protected override bool OnRead()
		{
			bool result = true;
			this.Peer = GameNetworkMessage.ReadNetworkPeerReferenceFromPacket(ref result, false);
			this.ComponentId = GameNetworkMessage.ReadUintFromPacket(CompressionBasic.PeerComponentCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0000EFB8 File Offset: 0x0000D1B8
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Peers;
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0000EFBC File Offset: 0x0000D1BC
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Remove component with ID: ",
				this.ComponentId,
				" from peer: ",
				this.Peer.UserName,
				" with peer-index: ",
				this.Peer.Index
			});
		}
	}
}
