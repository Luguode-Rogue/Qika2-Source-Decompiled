using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000AF RID: 175
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectVertexAnimation : GameNetworkMessage
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x0000C5BD File Offset: 0x0000A7BD
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x0000C5C5 File Offset: 0x0000A7C5
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x0000C5CE File Offset: 0x0000A7CE
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x0000C5D6 File Offset: 0x0000A7D6
		public int BeginKey { get; private set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0000C5DF File Offset: 0x0000A7DF
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x0000C5E7 File Offset: 0x0000A7E7
		public int EndKey { get; private set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x0000C5F8 File Offset: 0x0000A7F8
		public float Speed { get; private set; }

		// Token: 0x06000711 RID: 1809 RVA: 0x0000C601 File Offset: 0x0000A801
		public SetMissionObjectVertexAnimation(MissionObjectId missionObjectId, int beginKey, int endKey, float speed)
		{
			this.MissionObjectId = missionObjectId;
			this.BeginKey = beginKey;
			this.EndKey = endKey;
			this.Speed = speed;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0000C626 File Offset: 0x0000A826
		public SetMissionObjectVertexAnimation()
		{
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0000C630 File Offset: 0x0000A830
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.BeginKey = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.AnimationKeyCompressionInfo, ref result);
			this.EndKey = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.AnimationKeyCompressionInfo, ref result);
			this.Speed = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.VertexAnimationSpeedCompressionInfo, ref result);
			return result;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0000C683 File Offset: 0x0000A883
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteIntToPacket(this.BeginKey, CompressionBasic.AnimationKeyCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.EndKey, CompressionBasic.AnimationKeyCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.Speed, CompressionBasic.VertexAnimationSpeedCompressionInfo);
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0000C6C0 File Offset: 0x0000A8C0
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0000C6C8 File Offset: 0x0000A8C8
		protected override string OnGetLogFormat()
		{
			return "Set Vertex Animation on MissionObject with ID: " + this.MissionObjectId;
		}
	}
}
