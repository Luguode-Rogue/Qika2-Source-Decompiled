using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000CC RID: 204
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SyncObjectHitpoints : GameNetworkMessage
	{
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0000E505 File Offset: 0x0000C705
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x0000E50D File Offset: 0x0000C70D
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0000E516 File Offset: 0x0000C716
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x0000E51E File Offset: 0x0000C71E
		public float Hitpoints { get; private set; }

		// Token: 0x06000867 RID: 2151 RVA: 0x0000E527 File Offset: 0x0000C727
		public SyncObjectHitpoints(MissionObjectId missionObjectId, float hitpoints)
		{
			this.MissionObjectId = missionObjectId;
			this.Hitpoints = hitpoints;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0000E53D File Offset: 0x0000C73D
		public SyncObjectHitpoints()
		{
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0000E548 File Offset: 0x0000C748
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Hitpoints = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.UsableGameObjectHealthCompressionInfo, ref result);
			return result;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0000E577 File Offset: 0x0000C777
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteFloatToPacket(MathF.Max(this.Hitpoints, 0f), CompressionMission.UsableGameObjectHealthCompressionInfo);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0000E59E File Offset: 0x0000C79E
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed | MultiplayerMessageFilter.SiegeWeaponsDetailed;
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0000E5A6 File Offset: 0x0000C7A6
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Synchronize HitPoints: ",
				this.Hitpoints,
				" of MissionObject with Id: ",
				this.MissionObjectId
			});
		}
	}
}
