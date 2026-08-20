using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C4 RID: 196
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SpawnWeaponAsDropFromAgent : GameNetworkMessage
	{
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x0000D94A File Offset: 0x0000BB4A
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x0000D952 File Offset: 0x0000BB52
		public int AgentIndex { get; private set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0000D95B File Offset: 0x0000BB5B
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0000D963 File Offset: 0x0000BB63
		public EquipmentIndex EquipmentIndex { get; private set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0000D96C File Offset: 0x0000BB6C
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x0000D974 File Offset: 0x0000BB74
		public Vec3 Velocity { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0000D97D File Offset: 0x0000BB7D
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x0000D985 File Offset: 0x0000BB85
		public Vec3 AngularVelocity { get; private set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0000D98E File Offset: 0x0000BB8E
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x0000D996 File Offset: 0x0000BB96
		public Mission.WeaponSpawnFlags WeaponSpawnFlags { get; private set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0000D99F File Offset: 0x0000BB9F
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x0000D9A7 File Offset: 0x0000BBA7
		public int ForcedIndex { get; private set; }

		// Token: 0x060007FB RID: 2043 RVA: 0x0000D9B0 File Offset: 0x0000BBB0
		public SpawnWeaponAsDropFromAgent(int agentIndex, EquipmentIndex equipmentIndex, Vec3 velocity, Vec3 angularVelocity, Mission.WeaponSpawnFlags weaponSpawnFlags, int forcedIndex)
		{
			this.AgentIndex = agentIndex;
			this.EquipmentIndex = equipmentIndex;
			this.Velocity = velocity;
			this.AngularVelocity = angularVelocity;
			this.WeaponSpawnFlags = weaponSpawnFlags;
			this.ForcedIndex = forcedIndex;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0000D9E5 File Offset: 0x0000BBE5
		public SpawnWeaponAsDropFromAgent()
		{
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0000D9F0 File Offset: 0x0000BBF0
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.EquipmentIndex = (EquipmentIndex)GameNetworkMessage.ReadIntFromPacket(CompressionMission.ItemSlotCompressionInfo, ref result);
			this.WeaponSpawnFlags = (Mission.WeaponSpawnFlags)GameNetworkMessage.ReadUintFromPacket(CompressionMission.SpawnedItemWeaponSpawnFlagCompressionInfo, ref result);
			if (this.WeaponSpawnFlags.HasAnyFlag(Mission.WeaponSpawnFlags.WithPhysics))
			{
				this.Velocity = GameNetworkMessage.ReadVec3FromPacket(CompressionMission.SpawnedItemVelocityCompressionInfo, ref result);
				this.AngularVelocity = GameNetworkMessage.ReadVec3FromPacket(CompressionMission.SpawnedItemAngularVelocityCompressionInfo, ref result);
			}
			else
			{
				this.Velocity = Vec3.Zero;
				this.AngularVelocity = Vec3.Zero;
			}
			this.ForcedIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.MissionObjectIDCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0000DA90 File Offset: 0x0000BC90
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteIntToPacket((int)this.EquipmentIndex, CompressionMission.ItemSlotCompressionInfo);
			GameNetworkMessage.WriteUintToPacket((uint)this.WeaponSpawnFlags, CompressionMission.SpawnedItemWeaponSpawnFlagCompressionInfo);
			if (this.WeaponSpawnFlags.HasAnyFlag(Mission.WeaponSpawnFlags.WithPhysics))
			{
				GameNetworkMessage.WriteVec3ToPacket(this.Velocity, CompressionMission.SpawnedItemVelocityCompressionInfo);
				GameNetworkMessage.WriteVec3ToPacket(this.AngularVelocity, CompressionMission.SpawnedItemAngularVelocityCompressionInfo);
			}
			GameNetworkMessage.WriteIntToPacket(this.ForcedIndex, CompressionBasic.MissionObjectIDCompressionInfo);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0000DB06 File Offset: 0x0000BD06
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Items;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0000DB0C File Offset: 0x0000BD0C
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Spawn Weapon from agent with agent-index: ",
				this.AgentIndex,
				" from equipment index: ",
				this.EquipmentIndex,
				", and with ID: ",
				this.ForcedIndex
			});
		}
	}
}
