using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000AE RID: 174
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectImpulse : GameNetworkMessage
	{
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x0000C4D8 File Offset: 0x0000A6D8
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x0000C4E9 File Offset: 0x0000A6E9
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x0000C4F1 File Offset: 0x0000A6F1
		public Vec3 Position { get; private set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x0000C4FA File Offset: 0x0000A6FA
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x0000C502 File Offset: 0x0000A702
		public Vec3 Impulse { get; private set; }

		// Token: 0x06000703 RID: 1795 RVA: 0x0000C50B File Offset: 0x0000A70B
		public SetMissionObjectImpulse(MissionObjectId missionObjectId, Vec3 position, Vec3 impulse)
		{
			this.MissionObjectId = missionObjectId;
			this.Position = position;
			this.Impulse = impulse;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0000C528 File Offset: 0x0000A728
		public SetMissionObjectImpulse()
		{
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0000C530 File Offset: 0x0000A730
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Position = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.LocalPositionCompressionInfo, ref result);
			this.Impulse = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.ImpulseCompressionInfo, ref result);
			return result;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0000C571 File Offset: 0x0000A771
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteVec3ToPacket(this.Position, CompressionBasic.LocalPositionCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(this.Impulse, CompressionBasic.ImpulseCompressionInfo);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0000C59E File Offset: 0x0000A79E
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjects;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0000C5A6 File Offset: 0x0000A7A6
		protected override string OnGetLogFormat()
		{
			return "Set impulse on MissionObject with ID: " + this.MissionObjectId;
		}
	}
}
