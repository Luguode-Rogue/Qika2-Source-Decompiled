using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.ObjectSystem;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C9 RID: 201
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SynchronizeAgentSpawnEquipment : GameNetworkMessage
	{
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x0000E0D9 File Offset: 0x0000C2D9
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x0000E0E1 File Offset: 0x0000C2E1
		public int AgentIndex { get; private set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0000E0EA File Offset: 0x0000C2EA
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x0000E0F2 File Offset: 0x0000C2F2
		public Equipment SpawnEquipment { get; private set; }

		// Token: 0x0600083F RID: 2111 RVA: 0x0000E0FC File Offset: 0x0000C2FC
		public SynchronizeAgentSpawnEquipment(int agentIndex, Equipment spawnEquipment)
		{
			this.AgentIndex = agentIndex;
			this.SpawnEquipment = new Equipment();
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumEquipmentSetSlots; equipmentIndex++)
			{
				this.SpawnEquipment[equipmentIndex] = spawnEquipment.GetEquipmentFromSlot(equipmentIndex);
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0000E141 File Offset: 0x0000C341
		public SynchronizeAgentSpawnEquipment()
		{
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0000E14C File Offset: 0x0000C34C
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.SpawnEquipment = new Equipment();
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumEquipmentSetSlots; equipmentIndex++)
			{
				this.SpawnEquipment.AddEquipmentToSlotWithoutAgent(equipmentIndex, ModuleNetworkData.ReadItemReferenceFromPacket(MBObjectManager.Instance, ref result));
			}
			return result;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0000E19C File Offset: 0x0000C39C
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.NumEquipmentSetSlots; equipmentIndex++)
			{
				ModuleNetworkData.WriteItemReferenceToPacket(this.SpawnEquipment.GetEquipmentFromSlot(equipmentIndex));
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0000E1D2 File Offset: 0x0000C3D2
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Agents;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0000E1DA File Offset: 0x0000C3DA
		protected override string OnGetLogFormat()
		{
			return "Equipment synchronized for agent-index: " + this.AgentIndex;
		}
	}
}
