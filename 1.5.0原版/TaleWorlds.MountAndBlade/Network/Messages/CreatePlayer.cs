using System;

namespace TaleWorlds.MountAndBlade.Network.Messages
{
	// Token: 0x020003C1 RID: 961
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class CreatePlayer : GameNetworkMessage
	{
		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06003610 RID: 13840 RVA: 0x000DF985 File Offset: 0x000DDB85
		// (set) Token: 0x06003611 RID: 13841 RVA: 0x000DF98D File Offset: 0x000DDB8D
		public int PlayerIndex { get; private set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x000DF996 File Offset: 0x000DDB96
		// (set) Token: 0x06003613 RID: 13843 RVA: 0x000DF99E File Offset: 0x000DDB9E
		public string PlayerName { get; private set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06003614 RID: 13844 RVA: 0x000DF9A7 File Offset: 0x000DDBA7
		// (set) Token: 0x06003615 RID: 13845 RVA: 0x000DF9AF File Offset: 0x000DDBAF
		public int DisconnectedPeerIndex { get; private set; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06003616 RID: 13846 RVA: 0x000DF9B8 File Offset: 0x000DDBB8
		// (set) Token: 0x06003617 RID: 13847 RVA: 0x000DF9C0 File Offset: 0x000DDBC0
		public bool IsNonExistingDisconnectedPeer { get; private set; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06003618 RID: 13848 RVA: 0x000DF9C9 File Offset: 0x000DDBC9
		// (set) Token: 0x06003619 RID: 13849 RVA: 0x000DF9D1 File Offset: 0x000DDBD1
		public bool IsReceiverPeer { get; private set; }

		// Token: 0x0600361A RID: 13850 RVA: 0x000DF9DA File Offset: 0x000DDBDA
		public CreatePlayer(int playerIndex, string playerName, int disconnectedPeerIndex, bool isNonExistingDisconnectedPeer = false, bool isReceiverPeer = false)
		{
			this.PlayerIndex = playerIndex;
			this.PlayerName = playerName;
			this.DisconnectedPeerIndex = disconnectedPeerIndex;
			this.IsNonExistingDisconnectedPeer = isNonExistingDisconnectedPeer;
			this.IsReceiverPeer = isReceiverPeer;
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x000DFA07 File Offset: 0x000DDC07
		public CreatePlayer()
		{
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x000DFA10 File Offset: 0x000DDC10
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket(this.PlayerIndex, CompressionBasic.PlayerCompressionInfo);
			GameNetworkMessage.WriteStringToPacket(this.PlayerName);
			GameNetworkMessage.WriteIntToPacket(this.DisconnectedPeerIndex, CompressionBasic.PlayerCompressionInfo);
			GameNetworkMessage.WriteBoolToPacket(this.IsNonExistingDisconnectedPeer);
			GameNetworkMessage.WriteBoolToPacket(this.IsReceiverPeer);
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x000DFA60 File Offset: 0x000DDC60
		protected override bool OnRead()
		{
			bool result = true;
			this.PlayerIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.PlayerCompressionInfo, ref result);
			this.PlayerName = GameNetworkMessage.ReadStringFromPacket(ref result);
			this.DisconnectedPeerIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.PlayerCompressionInfo, ref result);
			this.IsNonExistingDisconnectedPeer = GameNetworkMessage.ReadBoolFromPacket(ref result);
			this.IsReceiverPeer = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x000DFABB File Offset: 0x000DDCBB
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Peers;
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x000DFAC0 File Offset: 0x000DDCC0
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Create a new player with name: ",
				this.PlayerName,
				" and index: ",
				this.PlayerIndex,
				" and dcedIndex: ",
				this.DisconnectedPeerIndex,
				" which is ",
				(!this.IsNonExistingDisconnectedPeer) ? "not" : "",
				" a NonExistingDisconnectedPeer"
			});
		}
	}
}
