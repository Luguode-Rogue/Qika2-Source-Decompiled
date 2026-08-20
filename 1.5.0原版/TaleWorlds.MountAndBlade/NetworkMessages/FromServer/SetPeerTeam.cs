using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B2 RID: 178
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetPeerTeam : GameNetworkMessage
	{
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0000C889 File Offset: 0x0000AA89
		// (set) Token: 0x0600072C RID: 1836 RVA: 0x0000C891 File Offset: 0x0000AA91
		public NetworkCommunicator Peer { get; private set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0000C89A File Offset: 0x0000AA9A
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x0000C8A2 File Offset: 0x0000AAA2
		public int TeamIndex { get; private set; }

		// Token: 0x0600072F RID: 1839 RVA: 0x0000C8AB File Offset: 0x0000AAAB
		public SetPeerTeam(NetworkCommunicator peer, int teamIndex)
		{
			this.Peer = peer;
			this.TeamIndex = teamIndex;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0000C8C1 File Offset: 0x0000AAC1
		public SetPeerTeam()
		{
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0000C8CC File Offset: 0x0000AACC
		protected override bool OnRead()
		{
			bool result = true;
			this.Peer = GameNetworkMessage.ReadNetworkPeerReferenceFromPacket(ref result, false);
			this.TeamIndex = GameNetworkMessage.ReadTeamIndexFromPacket(ref result);
			return result;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0000C8F7 File Offset: 0x0000AAF7
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteNetworkPeerReferenceToPacket(this.Peer);
			GameNetworkMessage.WriteTeamIndexToPacket(this.TeamIndex);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0000C90F File Offset: 0x0000AB0F
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Peers;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0000C914 File Offset: 0x0000AB14
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Team: ",
				this.TeamIndex,
				" of NetworkPeer with name: ",
				this.Peer.UserName,
				" and peer-index",
				this.Peer.Index
			});
		}
	}
}
