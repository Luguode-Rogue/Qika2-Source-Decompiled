using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000AC RID: 172
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectGlobalFrame : GameNetworkMessage
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x0000C0EC File Offset: 0x0000A2EC
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x0000C0F4 File Offset: 0x0000A2F4
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x0000C0FD File Offset: 0x0000A2FD
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x0000C105 File Offset: 0x0000A305
		public MatrixFrame Frame { get; private set; }

		// Token: 0x060006EB RID: 1771 RVA: 0x0000C10E File Offset: 0x0000A30E
		public SetMissionObjectGlobalFrame(MissionObjectId missionObjectId, ref MatrixFrame frame)
		{
			this.MissionObjectId = missionObjectId;
			this.Frame = frame;
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0000C129 File Offset: 0x0000A329
		public SetMissionObjectGlobalFrame()
		{
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0000C134 File Offset: 0x0000A334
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
			return flag;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0000C1C4 File Offset: 0x0000A3C4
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
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0000C289 File Offset: 0x0000A489
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0000C291 File Offset: 0x0000A491
		protected override string OnGetLogFormat()
		{
			return "Set Global Frame on MissionObject with ID: " + this.MissionObjectId;
		}
	}
}
