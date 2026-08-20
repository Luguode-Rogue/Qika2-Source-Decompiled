using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000C7 RID: 199
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class StopPhysicsAndSetFrameOfMissionObject : GameNetworkMessage
	{
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x0000DF0A File Offset: 0x0000C10A
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x0000DF12 File Offset: 0x0000C112
		public MissionObjectId ObjectId { get; private set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x0000DF1B File Offset: 0x0000C11B
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x0000DF23 File Offset: 0x0000C123
		public MissionObjectId ParentId { get; private set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x0000DF2C File Offset: 0x0000C12C
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x0000DF34 File Offset: 0x0000C134
		public MatrixFrame Frame { get; private set; }

		// Token: 0x0600082B RID: 2091 RVA: 0x0000DF3D File Offset: 0x0000C13D
		public StopPhysicsAndSetFrameOfMissionObject(MissionObjectId objectId, MissionObjectId parentId, MatrixFrame frame)
		{
			this.ObjectId = objectId;
			this.ParentId = parentId;
			this.Frame = frame;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0000DF5A File Offset: 0x0000C15A
		public StopPhysicsAndSetFrameOfMissionObject()
		{
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0000DF64 File Offset: 0x0000C164
		protected override bool OnRead()
		{
			bool result = true;
			this.ObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.ParentId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Frame = GameNetworkMessage.ReadNonUniformTransformFromPacket(CompressionBasic.PositionCompressionInfo, CompressionBasic.LowResQuaternionCompressionInfo, ref result);
			return result;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0000DFA8 File Offset: 0x0000C1A8
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.ObjectId);
			GameNetworkMessage.WriteMissionObjectIdToPacket((this.ParentId.Id >= 0) ? this.ParentId : MissionObjectId.Invalid);
			GameNetworkMessage.WriteNonUniformTransformToPacket(this.Frame, CompressionBasic.PositionCompressionInfo, CompressionBasic.LowResQuaternionCompressionInfo);
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0000DFF5 File Offset: 0x0000C1F5
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjects;
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0000DFFD File Offset: 0x0000C1FD
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Stop physics and set frame of MissionObject with ID: ",
				this.ObjectId,
				" Parent Index: ",
				this.ParentId
			});
		}
	}
}
