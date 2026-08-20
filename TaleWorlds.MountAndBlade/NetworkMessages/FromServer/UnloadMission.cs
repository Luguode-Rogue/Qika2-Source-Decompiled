using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000CE RID: 206
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class UnloadMission : GameNetworkMessage
	{
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0000E6F7 File Offset: 0x0000C8F7
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x0000E6FF File Offset: 0x0000C8FF
		public bool UnloadingForBattleIndexMismatch { get; private set; }

		// Token: 0x0600087B RID: 2171 RVA: 0x0000E708 File Offset: 0x0000C908
		public UnloadMission()
		{
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0000E710 File Offset: 0x0000C910
		public UnloadMission(bool unloadingForBattleIndexMismatch)
		{
			this.UnloadingForBattleIndexMismatch = unloadingForBattleIndexMismatch;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0000E720 File Offset: 0x0000C920
		protected override bool OnRead()
		{
			bool result = true;
			this.UnloadingForBattleIndexMismatch = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0000E73D File Offset: 0x0000C93D
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteBoolToPacket(this.UnloadingForBattleIndexMismatch);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0000E74A File Offset: 0x0000C94A
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Mission;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0000E752 File Offset: 0x0000C952
		protected override string OnGetLogFormat()
		{
			return "Unload Mission";
		}
	}
}
