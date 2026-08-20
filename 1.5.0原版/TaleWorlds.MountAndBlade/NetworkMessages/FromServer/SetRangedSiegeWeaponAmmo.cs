using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B4 RID: 180
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetRangedSiegeWeaponAmmo : GameNetworkMessage
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0000CA41 File Offset: 0x0000AC41
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0000CA49 File Offset: 0x0000AC49
		public MissionObjectId RangedSiegeWeaponId { get; private set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0000CA52 File Offset: 0x0000AC52
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x0000CA5A File Offset: 0x0000AC5A
		public int AmmoCount { get; private set; }

		// Token: 0x06000743 RID: 1859 RVA: 0x0000CA63 File Offset: 0x0000AC63
		public SetRangedSiegeWeaponAmmo(MissionObjectId rangedSiegeWeaponId, int ammoCount)
		{
			this.RangedSiegeWeaponId = rangedSiegeWeaponId;
			this.AmmoCount = ammoCount;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0000CA79 File Offset: 0x0000AC79
		public SetRangedSiegeWeaponAmmo()
		{
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0000CA84 File Offset: 0x0000AC84
		protected override bool OnRead()
		{
			bool result = true;
			this.RangedSiegeWeaponId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.AmmoCount = GameNetworkMessage.ReadIntFromPacket(CompressionMission.RangedSiegeWeaponAmmoCompressionInfo, ref result);
			return result;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0000CAB3 File Offset: 0x0000ACB3
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.RangedSiegeWeaponId);
			GameNetworkMessage.WriteIntToPacket(this.AmmoCount, CompressionMission.RangedSiegeWeaponAmmoCompressionInfo);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.SiegeWeaponsDetailed;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set ammo left to: ",
				this.AmmoCount,
				" on RangedSiegeWeapon with ID: ",
				this.RangedSiegeWeaponId
			});
		}
	}
}
