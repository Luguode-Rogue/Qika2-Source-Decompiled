using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000BE RID: 190
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetWeaponAmmoData : GameNetworkMessage
	{
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x0000D1CD File Offset: 0x0000B3CD
		public int AgentIndex { get; private set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0000D1D6 File Offset: 0x0000B3D6
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x0000D1DE File Offset: 0x0000B3DE
		public EquipmentIndex WeaponEquipmentIndex { get; private set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0000D1E7 File Offset: 0x0000B3E7
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0000D1EF File Offset: 0x0000B3EF
		public EquipmentIndex AmmoEquipmentIndex { get; private set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0000D1F8 File Offset: 0x0000B3F8
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x0000D200 File Offset: 0x0000B400
		public short Ammo { get; private set; }

		// Token: 0x060007A7 RID: 1959 RVA: 0x0000D209 File Offset: 0x0000B409
		public SetWeaponAmmoData(int agentIndex, EquipmentIndex weaponEquipmentIndex, EquipmentIndex ammoEquipmentIndex, short ammo)
		{
			this.AgentIndex = agentIndex;
			this.WeaponEquipmentIndex = weaponEquipmentIndex;
			this.AmmoEquipmentIndex = ammoEquipmentIndex;
			this.Ammo = ammo;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0000D22E File Offset: 0x0000B42E
		public SetWeaponAmmoData()
		{
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0000D238 File Offset: 0x0000B438
		protected override bool OnRead()
		{
			bool result = true;
			this.AgentIndex = GameNetworkMessage.ReadAgentIndexFromPacket(ref result);
			this.WeaponEquipmentIndex = (EquipmentIndex)GameNetworkMessage.ReadIntFromPacket(CompressionMission.ItemSlotCompressionInfo, ref result);
			this.AmmoEquipmentIndex = (EquipmentIndex)GameNetworkMessage.ReadIntFromPacket(CompressionMission.WieldSlotCompressionInfo, ref result);
			this.Ammo = (short)GameNetworkMessage.ReadIntFromPacket(CompressionMission.ItemDataCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0000D28C File Offset: 0x0000B48C
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteAgentIndexToPacket(this.AgentIndex);
			GameNetworkMessage.WriteIntToPacket((int)this.WeaponEquipmentIndex, CompressionMission.ItemSlotCompressionInfo);
			GameNetworkMessage.WriteIntToPacket((int)this.AmmoEquipmentIndex, CompressionMission.WieldSlotCompressionInfo);
			GameNetworkMessage.WriteIntToPacket((int)this.Ammo, CompressionMission.ItemDataCompressionInfo);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0000D2C9 File Offset: 0x0000B4C9
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.EquipmentDetailed;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0000D2D0 File Offset: 0x0000B4D0
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set ammo: ",
				this.Ammo,
				" for weapon with EquipmentIndex: ",
				this.WeaponEquipmentIndex,
				" on Agent with agent-index: ",
				this.AgentIndex
			});
		}
	}
}
