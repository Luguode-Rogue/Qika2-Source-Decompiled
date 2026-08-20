using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000BC RID: 188
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetUsableMissionObjectIsDeactivated : GameNetworkMessage
	{
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0000D00D File Offset: 0x0000B20D
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x0000D015 File Offset: 0x0000B215
		public MissionObjectId UsableGameObjectId { get; private set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0000D01E File Offset: 0x0000B21E
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x0000D026 File Offset: 0x0000B226
		public bool IsDeactivated { get; private set; }

		// Token: 0x0600078F RID: 1935 RVA: 0x0000D02F File Offset: 0x0000B22F
		public SetUsableMissionObjectIsDeactivated(MissionObjectId usableGameObjectId, bool isDeactivated)
		{
			this.UsableGameObjectId = usableGameObjectId;
			this.IsDeactivated = isDeactivated;
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0000D045 File Offset: 0x0000B245
		public SetUsableMissionObjectIsDeactivated()
		{
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0000D050 File Offset: 0x0000B250
		protected override bool OnRead()
		{
			bool result = true;
			this.UsableGameObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.IsDeactivated = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0000D07A File Offset: 0x0000B27A
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.UsableGameObjectId);
			GameNetworkMessage.WriteBoolToPacket(this.IsDeactivated);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0000D092 File Offset: 0x0000B292
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjects;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0000D09C File Offset: 0x0000B29C
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set IsDeactivated: ",
				this.IsDeactivated ? "True" : "False",
				" on UsableMissionObject with ID: ",
				this.UsableGameObjectId
			});
		}
	}
}
