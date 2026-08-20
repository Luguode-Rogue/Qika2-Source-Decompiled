using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B8 RID: 184
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetSiegeTowerGateState : GameNetworkMessage
	{
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x0000CD51 File Offset: 0x0000AF51
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x0000CD59 File Offset: 0x0000AF59
		public MissionObjectId SiegeTowerId { get; private set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0000CD62 File Offset: 0x0000AF62
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x0000CD6A File Offset: 0x0000AF6A
		public SiegeTower.GateState State { get; private set; }

		// Token: 0x06000769 RID: 1897 RVA: 0x0000CD73 File Offset: 0x0000AF73
		public SetSiegeTowerGateState(MissionObjectId siegeTowerId, SiegeTower.GateState state)
		{
			this.SiegeTowerId = siegeTowerId;
			this.State = state;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0000CD89 File Offset: 0x0000AF89
		public SetSiegeTowerGateState()
		{
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0000CD94 File Offset: 0x0000AF94
		protected override bool OnRead()
		{
			bool result = true;
			this.SiegeTowerId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.State = (SiegeTower.GateState)GameNetworkMessage.ReadIntFromPacket(CompressionMission.SiegeTowerGateStateCompressionInfo, ref result);
			return result;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0000CDC3 File Offset: 0x0000AFC3
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.SiegeTowerId);
			GameNetworkMessage.WriteIntToPacket((int)this.State, CompressionMission.SiegeTowerGateStateCompressionInfo);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.SiegeWeaponsDetailed;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set SiegeTower State to: ",
				this.State,
				" on SiegeTower with ID: ",
				this.SiegeTowerId
			});
		}
	}
}
