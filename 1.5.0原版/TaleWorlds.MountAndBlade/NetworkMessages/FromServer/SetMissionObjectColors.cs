using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000A8 RID: 168
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetMissionObjectColors : GameNetworkMessage
	{
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0000BDCD File Offset: 0x00009FCD
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x0000BDD5 File Offset: 0x00009FD5
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0000BDDE File Offset: 0x00009FDE
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x0000BDE6 File Offset: 0x00009FE6
		public uint Color { get; private set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0000BDEF File Offset: 0x00009FEF
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x0000BDF7 File Offset: 0x00009FF7
		public uint Color2 { get; private set; }

		// Token: 0x060006C3 RID: 1731 RVA: 0x0000BE00 File Offset: 0x0000A000
		public SetMissionObjectColors(MissionObjectId missionObjectId, uint color, uint color2)
		{
			this.MissionObjectId = missionObjectId;
			this.Color = color;
			this.Color2 = color2;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0000BE1D File Offset: 0x0000A01D
		public SetMissionObjectColors()
		{
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0000BE28 File Offset: 0x0000A028
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.Color = GameNetworkMessage.ReadUintFromPacket(CompressionBasic.ColorCompressionInfo, ref result);
			this.Color2 = GameNetworkMessage.ReadUintFromPacket(CompressionBasic.ColorCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0000BE69 File Offset: 0x0000A069
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteUintToPacket(this.Color, CompressionBasic.ColorCompressionInfo);
			GameNetworkMessage.WriteUintToPacket(this.Color2, CompressionBasic.ColorCompressionInfo);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0000BE96 File Offset: 0x0000A096
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionObjects;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0000BE9E File Offset: 0x0000A09E
		protected override string OnGetLogFormat()
		{
			return "Set Colors of MissionObject with ID: " + this.MissionObjectId;
		}
	}
}
