using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C3 RID: 195
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SpawnAttachedWeaponOnSpawnedWeapon : GameNetworkMessage
	{
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0000D823 File Offset: 0x0000BA23
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x0000D82B File Offset: 0x0000BA2B
		public MissionObjectId SpawnedWeaponId { get; private set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0000D834 File Offset: 0x0000BA34
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x0000D83C File Offset: 0x0000BA3C
		public int AttachmentIndex { get; private set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x0000D845 File Offset: 0x0000BA45
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x0000D84D File Offset: 0x0000BA4D
		public int ForcedIndex { get; private set; }

		// Token: 0x060007E9 RID: 2025 RVA: 0x0000D856 File Offset: 0x0000BA56
		public SpawnAttachedWeaponOnSpawnedWeapon(MissionObjectId spawnedWeaponId, int attachmentIndex, int forcedIndex)
		{
			this.SpawnedWeaponId = spawnedWeaponId;
			this.AttachmentIndex = attachmentIndex;
			this.ForcedIndex = forcedIndex;
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0000D873 File Offset: 0x0000BA73
		public SpawnAttachedWeaponOnSpawnedWeapon()
		{
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0000D87C File Offset: 0x0000BA7C
		protected override bool OnRead()
		{
			bool result = true;
			this.SpawnedWeaponId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.AttachmentIndex = GameNetworkMessage.ReadIntFromPacket(CompressionMission.WeaponAttachmentIndexCompressionInfo, ref result);
			this.ForcedIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.MissionObjectIDCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0000D8BD File Offset: 0x0000BABD
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.SpawnedWeaponId);
			GameNetworkMessage.WriteIntToPacket(this.AttachmentIndex, CompressionMission.WeaponAttachmentIndexCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.ForcedIndex, CompressionBasic.MissionObjectIDCompressionInfo);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0000D8EA File Offset: 0x0000BAEA
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Items;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0000D8F0 File Offset: 0x0000BAF0
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"SpawnAttachedWeaponOnSpawnedWeapon with Spawned Weapon ID: ",
				this.SpawnedWeaponId,
				" AttachmentIndex: ",
				this.AttachmentIndex,
				" Attached Weapon ID: ",
				this.ForcedIndex
			});
		}
	}
}
