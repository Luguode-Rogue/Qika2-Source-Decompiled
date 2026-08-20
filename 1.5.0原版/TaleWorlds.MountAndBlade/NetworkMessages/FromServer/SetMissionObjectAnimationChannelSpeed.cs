using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000A6 RID: 166
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectAnimationChannelSpeed : GameNetworkMessage
	{
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0000BBC2 File Offset: 0x00009DC2
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x0000BBCA File Offset: 0x00009DCA
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0000BBD3 File Offset: 0x00009DD3
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x0000BBDB File Offset: 0x00009DDB
		public int ChannelNo { get; private set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0000BBE4 File Offset: 0x00009DE4
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x0000BBEC File Offset: 0x00009DEC
		public float Speed { get; private set; }

		// Token: 0x060006AD RID: 1709 RVA: 0x0000BBF5 File Offset: 0x00009DF5
		public SetMissionObjectAnimationChannelSpeed(MissionObjectId missionObjectId, int channelNo, float speed)
		{
			this.MissionObjectId = missionObjectId;
			this.ChannelNo = channelNo;
			this.Speed = speed;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0000BC12 File Offset: 0x00009E12
		public SetMissionObjectAnimationChannelSpeed()
		{
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0000BC1C File Offset: 0x00009E1C
		protected override bool OnRead()
		{
			bool flag = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref flag);
			bool flag2 = GameNetworkMessage.ReadBoolFromPacket(ref flag);
			if (flag)
			{
				this.ChannelNo = (flag2 ? 1 : 0);
			}
			this.Speed = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.AnimationSpeedCompressionInfo, ref flag);
			return flag;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0000BC63 File Offset: 0x00009E63
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteBoolToPacket(this.ChannelNo == 1);
			GameNetworkMessage.WriteFloatToPacket(this.Speed, CompressionBasic.AnimationSpeedCompressionInfo);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0000BC8E File Offset: 0x00009E8E
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjectsDetailed;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0000BC98 File Offset: 0x00009E98
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Set animation speed: ",
				this.Speed,
				" on channel: ",
				this.ChannelNo,
				" of MissionObject with ID: ",
				this.MissionObjectId
			});
		}
	}
}
