using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C0 RID: 192
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetWeaponReloadPhase : GameNetworkMessage
	{
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0000D452 File Offset: 0x0000B652
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x0000D45A File Offset: 0x0000B65A
		public int AgentIndex { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0000D463 File Offset: 0x0000B663
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x0000D46B File Offset: 0x0000B66B
		public EquipmentIndex EquipmentIndex { get; private set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0000D474 File Offset: 0x0000B674
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x0000D47C File Offset: 0x0000B67C
		public short ReloadPhase { get; private set; }

		// Token: 0x060007BF RID: 1983 RVA: 0x0000D485 File Offset: 0x0000B685
		public SetWeaponReloadPhase(int agentIndex, EquipmentIndex equipmentIndex, short reloadPhase)
		{
			this.AgentIndex = agentIndex;
			this.EquipmentIndex = equipmentIndex;
			this.ReloadPhase = reloadPhase;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0000D4A2 File Offset: 0x0000B6A2
		public SetWeaponReloadPhase()
		{
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0000D4AC File Offset: 0x0000B6AC
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.EquipmentIndex = (EquipmentIndex)GameNetworkMessage.ReadIntFromPacket(CompressionMission.ItemSlotCompressionInfo, ref result);
			this.ReloadPhase = (short)GameNetworkMessage.ReadIntFromPacket(CompressionMission.WeaponReloadPhaseCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0000D4EE File Offset: 0x0000B6EE
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteIntToPacket((int)this.EquipmentIndex, CompressionMission.ItemSlotCompressionInfo);
			GameNetworkMessage.WriteIntToPacket((int)this.ReloadPhase, CompressionMission.WeaponReloadPhaseCompressionInfo);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0000D51B File Offset: 0x0000B71B
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.EquipmentDetailed;
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0000D520 File Offset: 0x0000B720
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Reload Phase: ",
				this.ReloadPhase,
				" for weapon with EquipmentIndex: ",
				this.EquipmentIndex,
				" on Agent with agent-index: ",
				this.AgentIndex
			});
		}
	}
}
