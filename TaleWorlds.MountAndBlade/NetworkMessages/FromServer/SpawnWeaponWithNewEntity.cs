using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.ObjectSystem;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C5 RID: 197
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SpawnWeaponWithNewEntity : GameNetworkMessage
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0000DB66 File Offset: 0x0000BD66
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x0000DB6E File Offset: 0x0000BD6E
		public MissionWeapon Weapon { get; private set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0000DB77 File Offset: 0x0000BD77
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x0000DB7F File Offset: 0x0000BD7F
		public Mission.WeaponSpawnFlags WeaponSpawnFlags { get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x0000DB88 File Offset: 0x0000BD88
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x0000DB90 File Offset: 0x0000BD90
		public int ForcedIndex { get; private set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x0000DB99 File Offset: 0x0000BD99
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x0000DBA1 File Offset: 0x0000BDA1
		public MatrixFrame Frame { get; private set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0000DBAA File Offset: 0x0000BDAA
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x0000DBB2 File Offset: 0x0000BDB2
		public MissionObjectId ParentMissionObjectId { get; private set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0000DBBB File Offset: 0x0000BDBB
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x0000DBC3 File Offset: 0x0000BDC3
		public bool IsVisible { get; private set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0000DBCC File Offset: 0x0000BDCC
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x0000DBD4 File Offset: 0x0000BDD4
		public bool HasLifeTime { get; private set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0000DBDD File Offset: 0x0000BDDD
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x0000DBE5 File Offset: 0x0000BDE5
		public bool SpawnedOnACorpse { get; private set; }

		// Token: 0x06000811 RID: 2065 RVA: 0x0000DBF0 File Offset: 0x0000BDF0
		public SpawnWeaponWithNewEntity(MissionWeapon weapon, Mission.WeaponSpawnFlags weaponSpawnFlags, int forcedIndex, MatrixFrame frame, MissionObjectId parentMissionObjectId, bool isVisible, bool hasLifeTime, bool spawnedOnACorpse)
		{
			this.Weapon = weapon;
			this.WeaponSpawnFlags = weaponSpawnFlags;
			this.ForcedIndex = forcedIndex;
			this.Frame = frame;
			this.ParentMissionObjectId = parentMissionObjectId;
			this.IsVisible = isVisible;
			this.HasLifeTime = hasLifeTime;
			this.SpawnedOnACorpse = spawnedOnACorpse;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0000DC40 File Offset: 0x0000BE40
		public SpawnWeaponWithNewEntity()
		{
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0000DC48 File Offset: 0x0000BE48
		protected override bool OnRead()
		{
			bool result = true;
			this.Weapon = ModuleNetworkData.ReadWeaponReferenceFromPacket(MBObjectManager.Instance, ref result);
			this.Frame = GameNetworkMessage.ReadMatrixFrameFromPacket(ref result);
			this.WeaponSpawnFlags = (Mission.WeaponSpawnFlags)GameNetworkMessage.ReadUintFromPacket(CompressionMission.SpawnedItemWeaponSpawnFlagCompressionInfo, ref result);
			this.ForcedIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.MissionObjectIDCompressionInfo, ref result);
			this.ParentMissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.IsVisible = GameNetworkMessage.ReadBoolFromPacket(ref result);
			this.HasLifeTime = GameNetworkMessage.ReadBoolFromPacket(ref result);
			this.SpawnedOnACorpse = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0000DCD0 File Offset: 0x0000BED0
		protected override void OnWrite()
		{
			ModuleNetworkData.WriteWeaponReferenceToPacket(this.Weapon);
			GameNetworkMessage.WriteMatrixFrameToPacket(this.Frame);
			GameNetworkMessage.WriteUintToPacket((uint)this.WeaponSpawnFlags, CompressionMission.SpawnedItemWeaponSpawnFlagCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.ForcedIndex, CompressionBasic.MissionObjectIDCompressionInfo);
			GameNetworkMessage.WriteMissionObjectIdToPacket((this.ParentMissionObjectId.Id >= 0) ? this.ParentMissionObjectId : MissionObjectId.Invalid);
			GameNetworkMessage.WriteBoolToPacket(this.IsVisible);
			GameNetworkMessage.WriteBoolToPacket(this.HasLifeTime);
			GameNetworkMessage.WriteBoolToPacket(this.SpawnedOnACorpse);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0000DD54 File Offset: 0x0000BF54
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Items;
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0000DD58 File Offset: 0x0000BF58
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Spawn Weapon with name: ",
				this.Weapon.Item.Name,
				", and with ID: ",
				this.ForcedIndex
			});
		}
	}
}
