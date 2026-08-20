using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000A7 RID: 167
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectAnimationPaused : GameNetworkMessage
	{
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0000BCF2 File Offset: 0x00009EF2
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x0000BCFA File Offset: 0x00009EFA
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0000BD03 File Offset: 0x00009F03
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x0000BD0B File Offset: 0x00009F0B
		public bool IsPaused { get; private set; }

		// Token: 0x060006B7 RID: 1719 RVA: 0x0000BD14 File Offset: 0x00009F14
		public SetMissionObjectAnimationPaused(MissionObjectId missionObjectId, bool isPaused)
		{
			this.MissionObjectId = missionObjectId;
			this.IsPaused = isPaused;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0000BD2A File Offset: 0x00009F2A
		public SetMissionObjectAnimationPaused()
		{
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0000BD34 File Offset: 0x00009F34
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.IsPaused = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0000BD5E File Offset: 0x00009F5E
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteBoolToPacket(this.IsPaused);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0000BD76 File Offset: 0x00009F76
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0000BD80 File Offset: 0x00009F80
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set animation to be: ",
				this.IsPaused ? "Paused" : "Not paused",
				" on MissionObject with ID: ",
				this.MissionObjectId
			});
		}
	}
}
