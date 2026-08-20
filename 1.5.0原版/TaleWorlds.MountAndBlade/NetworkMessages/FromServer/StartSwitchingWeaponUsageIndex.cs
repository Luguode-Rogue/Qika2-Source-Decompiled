using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C6 RID: 198
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class StartSwitchingWeaponUsageIndex : GameNetworkMessage
	{
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x0000DDA4 File Offset: 0x0000BFA4
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x0000DDAC File Offset: 0x0000BFAC
		public int AgentIndex { get; private set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x0000DDB5 File Offset: 0x0000BFB5
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x0000DDBD File Offset: 0x0000BFBD
		public EquipmentIndex EquipmentIndex { get; private set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x0000DDC6 File Offset: 0x0000BFC6
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x0000DDCE File Offset: 0x0000BFCE
		public int UsageIndex { get; private set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x0000DDD7 File Offset: 0x0000BFD7
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x0000DDDF File Offset: 0x0000BFDF
		public Agent.UsageDirection CurrentMovementFlagUsageDirection { get; private set; }

		// Token: 0x0600081F RID: 2079 RVA: 0x0000DDE8 File Offset: 0x0000BFE8
		public StartSwitchingWeaponUsageIndex(int agentIndex, EquipmentIndex equipmentIndex, int usageIndex, Agent.UsageDirection currentMovementFlagUsageDirection)
		{
			this.AgentIndex = agentIndex;
			this.EquipmentIndex = equipmentIndex;
			this.UsageIndex = usageIndex;
			this.CurrentMovementFlagUsageDirection = currentMovementFlagUsageDirection;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0000DE0D File Offset: 0x0000C00D
		public StartSwitchingWeaponUsageIndex()
		{
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0000DE18 File Offset: 0x0000C018
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.EquipmentIndex = (EquipmentIndex)GameNetworkMessage.ReadIntFromPacket(CompressionMission.ItemSlotCompressionInfo, ref result);
			this.UsageIndex = (int)((short)GameNetworkMessage.ReadIntFromPacket(CompressionMission.WeaponUsageIndexCompressionInfo, ref result));
			this.CurrentMovementFlagUsageDirection = (Agent.UsageDirection)GameNetworkMessage.ReadIntFromPacket(CompressionMission.UsageDirectionCompressionInfo, ref result);
			return result;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0000DE6C File Offset: 0x0000C06C
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteIntToPacket((int)this.EquipmentIndex, CompressionMission.ItemSlotCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.UsageIndex, CompressionMission.WeaponUsageIndexCompressionInfo);
			GameNetworkMessage.WriteIntToPacket((int)this.CurrentMovementFlagUsageDirection, CompressionMission.UsageDirectionCompressionInfo);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0000DEA9 File Offset: 0x0000C0A9
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.EquipmentDetailed;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"StartSwitchingWeaponUsageIndex: ",
				this.UsageIndex,
				" for weapon with EquipmentIndex: ",
				this.EquipmentIndex,
				" on Agent with agent-index: ",
				this.AgentIndex
			});
		}
	}
}
