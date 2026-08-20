using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000AA RID: 170
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectFrame : GameNetworkMessage
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0000BF2E File Offset: 0x0000A12E
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x0000BF36 File Offset: 0x0000A136
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0000BF3F File Offset: 0x0000A13F
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x0000BF47 File Offset: 0x0000A147
		public MatrixFrame Frame { get; private set; }

		// Token: 0x060006D5 RID: 1749 RVA: 0x0000BF50 File Offset: 0x0000A150
		public SetMissionObjectFrame(MissionObjectId missionObjectId, ref MatrixFrame frame)
		{
			this.MissionObjectId = missionObjectId;
			this.Frame = frame;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0000BF6B File Offset: 0x0000A16B
		public SetMissionObjectFrame()
		{
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0000BF74 File Offset: 0x0000A174
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Frame = GameNetworkMessage.ReadMatrixFrameFromPacket(ref result);
			return result;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0000BF9E File Offset: 0x0000A19E
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteMatrixFrameToPacket(this.Frame);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0000BFB6 File Offset: 0x0000A1B6
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0000BFBE File Offset: 0x0000A1BE
		protected override string OnGetLogFormat()
		{
			return "Set Frame on MissionObject with ID: " + this.MissionObjectId;
		}
	}
}
