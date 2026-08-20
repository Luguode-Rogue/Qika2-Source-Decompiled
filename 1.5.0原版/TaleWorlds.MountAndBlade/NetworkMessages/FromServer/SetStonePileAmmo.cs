using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000BB RID: 187
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetStonePileAmmo : GameNetworkMessage
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0000CF3D File Offset: 0x0000B13D
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x0000CF45 File Offset: 0x0000B145
		public MissionObjectId StonePileId { get; private set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0000CF4E File Offset: 0x0000B14E
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x0000CF56 File Offset: 0x0000B156
		public int AmmoCount { get; private set; }

		// Token: 0x06000785 RID: 1925 RVA: 0x0000CF5F File Offset: 0x0000B15F
		public SetStonePileAmmo(MissionObjectId stonePileId, int ammoCount)
		{
			this.StonePileId = stonePileId;
			this.AmmoCount = ammoCount;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0000CF75 File Offset: 0x0000B175
		public SetStonePileAmmo()
		{
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0000CF80 File Offset: 0x0000B180
		protected override bool OnRead()
		{
			bool result = true;
			this.StonePileId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.AmmoCount = GameNetworkMessage.ReadIntFromPacket(CompressionMission.RangedSiegeWeaponAmmoCompressionInfo, ref result);
			return result;
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x0000CFAF File Offset: 0x0000B1AF
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.StonePileId);
			GameNetworkMessage.WriteIntToPacket(this.AmmoCount, CompressionMission.RangedSiegeWeaponAmmoCompressionInfo);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0000CFCC File Offset: 0x0000B1CC
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.SiegeWeaponsDetailed;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0000CFD4 File Offset: 0x0000B1D4
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set ammo left to: ",
				this.AmmoCount,
				" on StonePile with ID: ",
				this.StonePileId
			});
		}
	}
}
