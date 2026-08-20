using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000AB RID: 171
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectFrameOverTime : GameNetworkMessage
	{
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x0000BFD5 File Offset: 0x0000A1D5
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x0000BFDD File Offset: 0x0000A1DD
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x0000BFE6 File Offset: 0x0000A1E6
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x0000BFEE File Offset: 0x0000A1EE
		public MatrixFrame Frame { get; private set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0000BFF7 File Offset: 0x0000A1F7
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x0000BFFF File Offset: 0x0000A1FF
		public float Duration { get; private set; }

		// Token: 0x060006E1 RID: 1761 RVA: 0x0000C008 File Offset: 0x0000A208
		public SetMissionObjectFrameOverTime(MissionObjectId missionObjectId, ref MatrixFrame frame, float duration)
		{
			this.MissionObjectId = missionObjectId;
			this.Frame = frame;
			this.Duration = duration;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0000C02A File Offset: 0x0000A22A
		public SetMissionObjectFrameOverTime()
		{
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0000C034 File Offset: 0x0000A234
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Frame = GameNetworkMessage.ReadMatrixFrameFromPacket(ref result);
			this.Duration = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.FlagCapturePointDurationCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0000C070 File Offset: 0x0000A270
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteMatrixFrameToPacket(this.Frame);
			GameNetworkMessage.WriteFloatToPacket(this.Duration, CompressionMission.FlagCapturePointDurationCompressionInfo);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0000C098 File Offset: 0x0000A298
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0000C0A0 File Offset: 0x0000A2A0
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Move-to-frame on MissionObject with ID: ",
				this.MissionObjectId,
				" over a period of ",
				this.Duration,
				" seconds."
			});
		}
	}
}
