using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B5 RID: 181
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetRoundMVP : GameNetworkMessage
	{
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0000CB11 File Offset: 0x0000AD11
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x0000CB19 File Offset: 0x0000AD19
		public NetworkCommunicator MVPPeer { get; private set; }

		// Token: 0x0600074B RID: 1867 RVA: 0x0000CB22 File Offset: 0x0000AD22
		public SetRoundMVP(NetworkCommunicator mvpPeer, int mvpCount)
		{
			this.MVPPeer = mvpPeer;
			this.MVPCount = mvpCount;
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0000CB38 File Offset: 0x0000AD38
		public SetRoundMVP()
		{
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0000CB40 File Offset: 0x0000AD40
		protected override bool OnRead()
		{
			bool result = true;
			this.MVPPeer = GameNetworkMessage.ReadNetworkPeerReferenceFromPacket(ref result, false);
			this.MVPCount = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.RoundTotalCompressionInfo, ref result);
			return result;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0000CB70 File Offset: 0x0000AD70
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteNetworkPeerReferenceToPacket(this.MVPPeer);
			GameNetworkMessage.WriteIntToPacket(this.MVPCount, CompressionBasic.RoundTotalCompressionInfo);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0000CB8D File Offset: 0x0000AD8D
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Mission | MultiplayerMessageFilter.GameMode;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0000CB95 File Offset: 0x0000AD95
		protected override string OnGetLogFormat()
		{
			return "MVP selected as: " + this.MVPPeer.UserName + ".";
		}

		// Token: 0x040001A3 RID: 419
		public int MVPCount;
	}
}
