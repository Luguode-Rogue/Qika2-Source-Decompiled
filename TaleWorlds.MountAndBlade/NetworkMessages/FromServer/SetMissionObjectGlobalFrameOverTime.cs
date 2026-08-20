using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000AD RID: 173
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectGlobalFrameOverTime : GameNetworkMessage
	{
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0000C2A8 File Offset: 0x0000A4A8
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0000C2B0 File Offset: 0x0000A4B0
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0000C2B9 File Offset: 0x0000A4B9
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x0000C2C1 File Offset: 0x0000A4C1
		public MatrixFrame Frame { get; private set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0000C2CA File Offset: 0x0000A4CA
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x0000C2D2 File Offset: 0x0000A4D2
		public float Duration { get; private set; }

		// Token: 0x060006F7 RID: 1783 RVA: 0x0000C2DB File Offset: 0x0000A4DB
		public SetMissionObjectGlobalFrameOverTime(MissionObjectId missionObjectId, ref MatrixFrame frame, float duration)
		{
			this.MissionObjectId = missionObjectId;
			this.Frame = frame;
			this.Duration = duration;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0000C2FD File Offset: 0x0000A4FD
		public SetMissionObjectGlobalFrameOverTime()
		{
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0000C308 File Offset: 0x0000A508
		protected override bool OnRead()
		{
			bool flag = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref flag);
			Vec3 vec = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.UnitVectorCompressionInfo, ref flag);
			Vec3 vec2 = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.UnitVectorCompressionInfo, ref flag);
			Vec3 vec3 = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.UnitVectorCompressionInfo, ref flag);
			Vec3 vec4 = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.ScaleCompressionInfo, ref flag);
			Vec3 vec5 = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.PositionCompressionInfo, ref flag);
			if (flag)
			{
				Mat3 mat = new Mat3(ref vec, ref vec2, ref vec3);
				this.Frame = new MatrixFrame(ref mat, ref vec5);
				this.Frame.Scale(vec4);
			}
			this.Duration = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.FlagCapturePointDurationCompressionInfo, ref flag);
			return flag;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0000C3AC File Offset: 0x0000A5AC
		protected override void OnWrite()
		{
			Vec3 scaleVector = this.Frame.rotation.GetScaleVector();
			MatrixFrame frame = this.Frame;
			Vec3 vec = new Vec3(1f / scaleVector.x, 1f / scaleVector.y, 1f / scaleVector.z, -1f);
			frame.Scale(vec);
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteVec3ToPacket(frame.rotation.f, CompressionBasic.UnitVectorCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(frame.rotation.s, CompressionBasic.UnitVectorCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(frame.rotation.u, CompressionBasic.UnitVectorCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(scaleVector, CompressionBasic.ScaleCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(frame.origin, CompressionBasic.PositionCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.Duration, CompressionMission.FlagCapturePointDurationCompressionInfo);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0000C481 File Offset: 0x0000A681
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0000C48C File Offset: 0x0000A68C
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Move-to-global-frame on MissionObject with ID: ",
				this.MissionObjectId,
				" over a period of ",
				this.Duration,
				" seconds."
			});
		}
	}
}
