using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B7 RID: 183
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetSiegeMachineMovementDistance : GameNetworkMessage
	{
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x0000CC81 File Offset: 0x0000AE81
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x0000CC89 File Offset: 0x0000AE89
		public MissionObjectId UsableMachineId { get; private set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0000CC92 File Offset: 0x0000AE92
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x0000CC9A File Offset: 0x0000AE9A
		public float Distance { get; private set; }

		// Token: 0x0600075F RID: 1887 RVA: 0x0000CCA3 File Offset: 0x0000AEA3
		public SetSiegeMachineMovementDistance(MissionObjectId usableMachineId, float distance)
		{
			this.UsableMachineId = usableMachineId;
			this.Distance = distance;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0000CCB9 File Offset: 0x0000AEB9
		public SetSiegeMachineMovementDistance()
		{
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0000CCC4 File Offset: 0x0000AEC4
		protected override bool OnRead()
		{
			bool result = true;
			this.UsableMachineId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Distance = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.PositionCompressionInfo, ref result);
			return result;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0000CCF3 File Offset: 0x0000AEF3
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.UsableMachineId);
			GameNetworkMessage.WriteFloatToPacket(this.Distance, CompressionBasic.PositionCompressionInfo);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0000CD10 File Offset: 0x0000AF10
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.SiegeWeaponsDetailed;
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0000CD18 File Offset: 0x0000AF18
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Movement Distance: ",
				this.Distance,
				" of SiegeMachine with ID: ",
				this.UsableMachineId
			});
		}
	}
}
