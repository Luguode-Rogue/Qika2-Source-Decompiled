using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D2 RID: 210
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class WeaponUsageIndexChangeMessage : GameNetworkMessage
	{
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0000EA13 File Offset: 0x0000CC13
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x0000EA1B File Offset: 0x0000CC1B
		public int AgentIndex { get; private set; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0000EA24 File Offset: 0x0000CC24
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x0000EA2C File Offset: 0x0000CC2C
		public EquipmentIndex SlotIndex { get; private set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x0000EA35 File Offset: 0x0000CC35
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x0000EA3D File Offset: 0x0000CC3D
		public int UsageIndex { get; private set; }

		// Token: 0x060008A5 RID: 2213 RVA: 0x0000EA46 File Offset: 0x0000CC46
		public WeaponUsageIndexChangeMessage()
		{
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0000EA4E File Offset: 0x0000CC4E
		public WeaponUsageIndexChangeMessage(int agentIndex, EquipmentIndex slotIndex, int usageIndex)
		{
			this.AgentIndex = agentIndex;
			this.SlotIndex = slotIndex;
			this.UsageIndex = usageIndex;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0000EA6C File Offset: 0x0000CC6C
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.SlotIndex = (EquipmentIndex)GameNetworkMessage.ReadIntFromPacket(CompressionMission.ItemSlotCompressionInfo, ref result);
			this.UsageIndex = (int)((short)GameNetworkMessage.ReadIntFromPacket(CompressionMission.WeaponUsageIndexCompressionInfo, ref result));
			return result;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0000EAAE File Offset: 0x0000CCAE
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteIntToPacket((int)this.SlotIndex, CompressionMission.ItemSlotCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.UsageIndex, CompressionMission.WeaponUsageIndexCompressionInfo);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0000EADB File Offset: 0x0000CCDB
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionDetailed;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0000EAE4 File Offset: 0x0000CCE4
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Weapon Usage Index: ",
				this.UsageIndex,
				" for weapon with EquipmentIndex: ",
				this.SlotIndex,
				" on Agent with agent-index: ",
				this.AgentIndex
			});
		}
	}
}
