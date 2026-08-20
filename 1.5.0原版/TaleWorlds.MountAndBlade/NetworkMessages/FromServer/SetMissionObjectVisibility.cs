using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B1 RID: 177
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectVisibility : GameNetworkMessage
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x0000C7AD File Offset: 0x0000A9AD
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x0000C7B5 File Offset: 0x0000A9B5
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x0000C7BE File Offset: 0x0000A9BE
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x0000C7C6 File Offset: 0x0000A9C6
		public bool Visible { get; private set; }

		// Token: 0x06000725 RID: 1829 RVA: 0x0000C7CF File Offset: 0x0000A9CF
		public SetMissionObjectVisibility(MissionObjectId missionObjectId, bool visible)
		{
			this.MissionObjectId = missionObjectId;
			this.Visible = visible;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0000C7E5 File Offset: 0x0000A9E5
		public SetMissionObjectVisibility()
		{
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0000C7F0 File Offset: 0x0000A9F0
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Visible = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0000C81A File Offset: 0x0000AA1A
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteBoolToPacket(this.Visible);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0000C832 File Offset: 0x0000AA32
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjects;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0000C83C File Offset: 0x0000AA3C
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set Visibility of MissionObject with ID: ",
				this.MissionObjectId,
				" to: ",
				this.Visible ? "True" : "False"
			});
		}
	}
}
