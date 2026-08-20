using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000BD RID: 189
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetUsableMissionObjectIsDisabledForPlayers : GameNetworkMessage
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x0000D0E9 File Offset: 0x0000B2E9
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x0000D0F1 File Offset: 0x0000B2F1
		public MissionObjectId UsableGameObjectId { get; private set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x0000D0FA File Offset: 0x0000B2FA
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x0000D102 File Offset: 0x0000B302
		public bool IsDisabledForPlayers { get; private set; }

		// Token: 0x06000799 RID: 1945 RVA: 0x0000D10B File Offset: 0x0000B30B
		public SetUsableMissionObjectIsDisabledForPlayers(MissionObjectId usableGameObjectId, bool isDisabledForPlayers)
		{
			this.UsableGameObjectId = usableGameObjectId;
			this.IsDisabledForPlayers = isDisabledForPlayers;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0000D121 File Offset: 0x0000B321
		public SetUsableMissionObjectIsDisabledForPlayers()
		{
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0000D12C File Offset: 0x0000B32C
		protected override bool OnRead()
		{
			bool result = true;
			this.UsableGameObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.IsDisabledForPlayers = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0000D156 File Offset: 0x0000B356
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.UsableGameObjectId);
			GameNetworkMessage.WriteBoolToPacket(this.IsDisabledForPlayers);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0000D16E File Offset: 0x0000B36E
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjects;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0000D178 File Offset: 0x0000B378
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set IsDisabled for player: ",
				this.IsDisabledForPlayers ? "True" : "False",
				" on UsableMissionObject with ID: ",
				this.UsableGameObjectId
			});
		}
	}
}
