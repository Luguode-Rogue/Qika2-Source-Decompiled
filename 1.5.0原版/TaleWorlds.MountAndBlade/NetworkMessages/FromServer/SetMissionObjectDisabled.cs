using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000A9 RID: 169
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectDisabled : GameNetworkMessage
	{
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0000BEB5 File Offset: 0x0000A0B5
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0000BEBD File Offset: 0x0000A0BD
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x060006CB RID: 1739 RVA: 0x0000BEC6 File Offset: 0x0000A0C6
		public SetMissionObjectDisabled(MissionObjectId missionObjectId)
		{
			this.MissionObjectId = missionObjectId;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0000BED5 File Offset: 0x0000A0D5
		public SetMissionObjectDisabled()
		{
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0000BEE0 File Offset: 0x0000A0E0
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			return result;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0000BEFD File Offset: 0x0000A0FD
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0000BF0A File Offset: 0x0000A10A
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjects;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0000BF12 File Offset: 0x0000A112
		protected override string OnGetLogFormat()
		{
			return "Mission Object with ID: " + this.MissionObjectId + " has been disabled.";
		}
	}
}
