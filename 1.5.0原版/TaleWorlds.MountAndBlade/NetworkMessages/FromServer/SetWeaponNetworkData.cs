using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000BF RID: 191
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetWeaponNetworkData : GameNetworkMessage
	{
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0000D32A File Offset: 0x0000B52A
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x0000D332 File Offset: 0x0000B532
		public int AgentIndex { get; private set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x0000D33B File Offset: 0x0000B53B
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x0000D343 File Offset: 0x0000B543
		public EquipmentIndex WeaponEquipmentIndex { get; private set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x0000D34C File Offset: 0x0000B54C
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x0000D354 File Offset: 0x0000B554
		public short DataValue { get; private set; }

		// Token: 0x060007B3 RID: 1971 RVA: 0x0000D35D File Offset: 0x0000B55D
		public SetWeaponNetworkData(int agent, EquipmentIndex weaponEquipmentIndex, short dataValue)
		{
			this.AgentIndex = agent;
			this.WeaponEquipmentIndex = weaponEquipmentIndex;
			this.DataValue = dataValue;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0000D37A File Offset: 0x0000B57A
		public SetWeaponNetworkData()
		{
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0000D384 File Offset: 0x0000B584
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.WeaponEquipmentIndex = (EquipmentIndex)GameNetworkMessage.ReadIntFromPacket(CompressionMission.ItemSlotCompressionInfo, ref result);
			this.DataValue = (short)GameNetworkMessage.ReadIntFromPacket(CompressionMission.ItemDataCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0000D3C6 File Offset: 0x0000B5C6
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteIntToPacket((int)this.WeaponEquipmentIndex, CompressionMission.ItemSlotCompressionInfo);
			GameNetworkMessage.WriteIntToPacket((int)this.DataValue, CompressionMission.ItemDataCompressionInfo);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0000D3F3 File Offset: 0x0000B5F3
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.EquipmentDetailed;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0000D3F8 File Offset: 0x0000B5F8
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Network data: ",
				this.DataValue,
				" for weapon with EquipmentIndex: ",
				this.WeaponEquipmentIndex,
				" on Agent with agent-index: ",
				this.AgentIndex
			});
		}
	}
}
