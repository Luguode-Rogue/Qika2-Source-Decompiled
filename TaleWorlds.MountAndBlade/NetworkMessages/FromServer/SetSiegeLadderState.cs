using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B6 RID: 182
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetSiegeLadderState : GameNetworkMessage
	{
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x0000CBB1 File Offset: 0x0000ADB1
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x0000CBB9 File Offset: 0x0000ADB9
		public MissionObjectId SiegeLadderId { get; private set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x0000CBC2 File Offset: 0x0000ADC2
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x0000CBCA File Offset: 0x0000ADCA
		public SiegeLadder.LadderState State { get; private set; }

		// Token: 0x06000755 RID: 1877 RVA: 0x0000CBD3 File Offset: 0x0000ADD3
		public SetSiegeLadderState(MissionObjectId siegeLadderId, SiegeLadder.LadderState state)
		{
			this.SiegeLadderId = siegeLadderId;
			this.State = state;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0000CBE9 File Offset: 0x0000ADE9
		public SetSiegeLadderState()
		{
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
		protected override bool OnRead()
		{
			bool result = true;
			this.SiegeLadderId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.State = (SiegeLadder.LadderState)GameNetworkMessage.ReadIntFromPacket(CompressionMission.SiegeLadderStateCompressionInfo, ref result);
			return result;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0000CC23 File Offset: 0x0000AE23
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.SiegeLadderId);
			GameNetworkMessage.WriteIntToPacket((int)this.State, CompressionMission.SiegeLadderStateCompressionInfo);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0000CC40 File Offset: 0x0000AE40
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.SiegeWeaponsDetailed;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0000CC48 File Offset: 0x0000AE48
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set SiegeLadder State to: ",
				this.State,
				" on SiegeLadderState with ID: ",
				this.SiegeLadderId
			});
		}
	}
}
