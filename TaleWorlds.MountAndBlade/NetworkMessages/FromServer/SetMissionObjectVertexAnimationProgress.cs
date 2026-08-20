using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B0 RID: 176
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectVertexAnimationProgress : GameNetworkMessage
	{
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x0000C6DF File Offset: 0x0000A8DF
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x0000C6E7 File Offset: 0x0000A8E7
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x0000C6F0 File Offset: 0x0000A8F0
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x0000C6F8 File Offset: 0x0000A8F8
		public float Progress { get; private set; }

		// Token: 0x0600071B RID: 1819 RVA: 0x0000C701 File Offset: 0x0000A901
		public SetMissionObjectVertexAnimationProgress(MissionObjectId missionObjectId, float progress)
		{
			this.MissionObjectId = missionObjectId;
			this.Progress = progress;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0000C717 File Offset: 0x0000A917
		public SetMissionObjectVertexAnimationProgress()
		{
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0000C720 File Offset: 0x0000A920
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Progress = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.AnimationProgressCompressionInfo, ref result);
			return result;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0000C74F File Offset: 0x0000A94F
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteFloatToPacket(this.Progress, CompressionBasic.AnimationProgressCompressionInfo);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0000C76C File Offset: 0x0000A96C
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0000C774 File Offset: 0x0000A974
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set progress of Vertex Animation on MissionObject with ID: ",
				this.MissionObjectId,
				" to: ",
				this.Progress
			});
		}
	}
}
