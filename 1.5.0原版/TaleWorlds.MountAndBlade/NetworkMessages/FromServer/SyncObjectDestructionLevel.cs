using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000CB RID: 203
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SyncObjectDestructionLevel : GameNetworkMessage
	{
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x0000E2DF File Offset: 0x0000C4DF
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x0000E2E7 File Offset: 0x0000C4E7
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0000E2F0 File Offset: 0x0000C4F0
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x0000E2F8 File Offset: 0x0000C4F8
		public int DestructionLevel { get; private set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x0000E301 File Offset: 0x0000C501
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x0000E309 File Offset: 0x0000C509
		public int ForcedIndex { get; private set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0000E312 File Offset: 0x0000C512
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x0000E31A File Offset: 0x0000C51A
		public float BlowMagnitude { get; private set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x0000E323 File Offset: 0x0000C523
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x0000E32B File Offset: 0x0000C52B
		public Vec3 BlowPosition { get; private set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0000E334 File Offset: 0x0000C534
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x0000E33C File Offset: 0x0000C53C
		public Vec3 BlowDirection { get; private set; }

		// Token: 0x0600085D RID: 2141 RVA: 0x0000E345 File Offset: 0x0000C545
		public SyncObjectDestructionLevel(MissionObjectId missionObjectId, int destructionLevel, int forcedIndex, float blowMagnitude, Vec3 blowPosition, Vec3 blowDirection)
		{
			this.MissionObjectId = missionObjectId;
			this.DestructionLevel = destructionLevel;
			this.ForcedIndex = forcedIndex;
			this.BlowMagnitude = blowMagnitude;
			this.BlowPosition = blowPosition;
			this.BlowDirection = blowDirection;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0000E37A File Offset: 0x0000C57A
		public SyncObjectDestructionLevel()
		{
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0000E384 File Offset: 0x0000C584
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.DestructionLevel = GameNetworkMessage.ReadIntFromPacket(CompressionMission.UsableGameObjectDestructionStateCompressionInfo, ref result);
			this.ForcedIndex = (GameNetworkMessage.ReadBoolFromPacket(ref result) ? GameNetworkMessage.ReadIntFromPacket(CompressionBasic.MissionObjectIDCompressionInfo, ref result) : -1);
			this.BlowMagnitude = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.UsableGameObjectBlowMagnitude, ref result);
			this.BlowPosition = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.PositionCompressionInfo, ref result);
			this.BlowDirection = GameNetworkMessage.ReadVec3FromPacket(CompressionMission.UsableGameObjectBlowDirection, ref result);
			return result;
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0000E408 File Offset: 0x0000C608
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteIntToPacket(this.DestructionLevel, CompressionMission.UsableGameObjectDestructionStateCompressionInfo);
			GameNetworkMessage.WriteBoolToPacket(this.ForcedIndex != -1);
			if (this.ForcedIndex != -1)
			{
				GameNetworkMessage.WriteIntToPacket(this.ForcedIndex, CompressionBasic.MissionObjectIDCompressionInfo);
			}
			GameNetworkMessage.WriteFloatToPacket(this.BlowMagnitude, CompressionMission.UsableGameObjectBlowMagnitude);
			GameNetworkMessage.WriteVec3ToPacket(this.BlowPosition, CompressionBasic.PositionCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(this.BlowDirection, CompressionMission.UsableGameObjectBlowDirection);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0000E48A File Offset: 0x0000C68A
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed | MultiplayerMessageFilter.SiegeWeaponsDetailed;
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0000E494 File Offset: 0x0000C694
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Synchronize DestructionLevel: ",
				this.DestructionLevel,
				" of MissionObject with Id: ",
				this.MissionObjectId,
				(this.ForcedIndex != -1) ? (" (New object will have ID: " + this.ForcedIndex + ")") : ""
			});
		}
	}
}
