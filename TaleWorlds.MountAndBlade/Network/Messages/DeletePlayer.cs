using System;

namespace TaleWorlds.MountAndBlade.Network.Messages
{
	// Token: 0x020003C2 RID: 962
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class DeletePlayer : GameNetworkMessage
	{
		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06003620 RID: 13856 RVA: 0x000DFB3D File Offset: 0x000DDD3D
		// (set) Token: 0x06003621 RID: 13857 RVA: 0x000DFB45 File Offset: 0x000DDD45
		public int PlayerIndex { get; private set; }

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06003622 RID: 13858 RVA: 0x000DFB4E File Offset: 0x000DDD4E
		// (set) Token: 0x06003623 RID: 13859 RVA: 0x000DFB56 File Offset: 0x000DDD56
		public bool AddToDisconnectList { get; private set; }

		// Token: 0x06003624 RID: 13860 RVA: 0x000DFB5F File Offset: 0x000DDD5F
		public DeletePlayer(int playerIndex, bool addToDisconnectList)
		{
			this.PlayerIndex = playerIndex;
			this.AddToDisconnectList = addToDisconnectList;
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x000DFB75 File Offset: 0x000DDD75
		public DeletePlayer()
		{
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x000DFB7D File Offset: 0x000DDD7D
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket(this.PlayerIndex, CompressionBasic.PlayerCompressionInfo);
			GameNetworkMessage.WriteBoolToPacket(this.AddToDisconnectList);
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x000DFB9C File Offset: 0x000DDD9C
		protected override bool OnRead()
		{
			bool result = true;
			this.PlayerIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.PlayerCompressionInfo, ref result);
			this.AddToDisconnectList = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x000DFBCB File Offset: 0x000DDDCB
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Peers;
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x000DFBCF File Offset: 0x000DDDCF
		protected override string OnGetLogFormat()
		{
			return "Delete player with index" + this.PlayerIndex;
		}
	}
}
