using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000DA RID: 218
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SynchronizingDone : GameNetworkMessage
	{
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x0000F01B File Offset: 0x0000D21B
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x0000F023 File Offset: 0x0000D223
		public NetworkCommunicator Peer { get; private set; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0000F02C File Offset: 0x0000D22C
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x0000F034 File Offset: 0x0000D234
		public bool Synchronized { get; private set; }

		// Token: 0x060008EB RID: 2283 RVA: 0x0000F03D File Offset: 0x0000D23D
		public SynchronizingDone(NetworkCommunicator peer, bool synchronized)
		{
			this.Peer = peer;
			this.Synchronized = synchronized;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0000F053 File Offset: 0x0000D253
		public SynchronizingDone()
		{
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0000F05C File Offset: 0x0000D25C
		protected override bool OnRead()
		{
			bool result = true;
			this.Peer = GameNetworkMessage.ReadNetworkPeerReferenceFromPacket(ref result, false);
			this.Synchronized = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0000F087 File Offset: 0x0000D287
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteNetworkPeerReferenceToPacket(this.Peer);
			GameNetworkMessage.WriteBoolToPacket(this.Synchronized);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0000F09F File Offset: 0x0000D29F
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.General;
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0000F0A4 File Offset: 0x0000D2A4
		protected override string OnGetLogFormat()
		{
			string str = string.Concat(new object[]
			{
				"peer with name: ",
				this.Peer.UserName,
				", and index: ",
				this.Peer.Index
			});
			if (!this.Synchronized)
			{
				return "Synchronized: FALSE for " + str + " (Peer will not receive broadcasted messages)";
			}
			return "Synchronized: TRUE for " + str + " (received all initial data from the server and will now receive broadcasted messages)";
		}
	}
}
