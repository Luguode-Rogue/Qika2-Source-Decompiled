using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B3 RID: 179
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetRangedSiegeWeaponState : GameNetworkMessage
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0000C973 File Offset: 0x0000AB73
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x0000C97B File Offset: 0x0000AB7B
		public MissionObjectId RangedSiegeWeaponId { get; private set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0000C984 File Offset: 0x0000AB84
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x0000C98C File Offset: 0x0000AB8C
		public RangedSiegeWeapon.WeaponState State { get; private set; }

		// Token: 0x06000739 RID: 1849 RVA: 0x0000C995 File Offset: 0x0000AB95
		public SetRangedSiegeWeaponState(MissionObjectId rangedSiegeWeaponId, RangedSiegeWeapon.WeaponState state)
		{
			this.RangedSiegeWeaponId = rangedSiegeWeaponId;
			this.State = state;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0000C9AB File Offset: 0x0000ABAB
		public SetRangedSiegeWeaponState()
		{
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		protected override bool OnRead()
		{
			bool result = true;
			this.RangedSiegeWeaponId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.State = (RangedSiegeWeapon.WeaponState)GameNetworkMessage.ReadIntFromPacket(CompressionMission.RangedSiegeWeaponStateCompressionInfo, ref result);
			return result;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0000C9E3 File Offset: 0x0000ABE3
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.RangedSiegeWeaponId);
			GameNetworkMessage.WriteIntToPacket((int)this.State, CompressionMission.RangedSiegeWeaponStateCompressionInfo);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0000CA00 File Offset: 0x0000AC00
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.SiegeWeaponsDetailed;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0000CA08 File Offset: 0x0000AC08
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set RangedSiegeWeapon State to: ",
				this.State,
				" on RangedSiegeWeapon with ID: ",
				this.RangedSiegeWeaponId
			});
		}
	}
}
