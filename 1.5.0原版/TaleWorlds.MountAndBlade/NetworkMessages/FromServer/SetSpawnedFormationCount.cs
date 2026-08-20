using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000BA RID: 186
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetSpawnedFormationCount : GameNetworkMessage
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0000CE9A File Offset: 0x0000B09A
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x0000CEA2 File Offset: 0x0000B0A2
		public int NumOfFormationsTeamOne { get; private set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0000CEAB File Offset: 0x0000B0AB
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x0000CEB3 File Offset: 0x0000B0B3
		public int NumOfFormationsTeamTwo { get; private set; }

		// Token: 0x0600077B RID: 1915 RVA: 0x0000CEBC File Offset: 0x0000B0BC
		public SetSpawnedFormationCount(int numFormationsTeamOne, int numFormationsTeamTwo)
		{
			this.NumOfFormationsTeamOne = numFormationsTeamOne;
			this.NumOfFormationsTeamTwo = numFormationsTeamTwo;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0000CED2 File Offset: 0x0000B0D2
		public SetSpawnedFormationCount()
		{
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0000CEDC File Offset: 0x0000B0DC
		protected override bool OnRead()
		{
			bool result = true;
			this.NumOfFormationsTeamOne = GameNetworkMessage.ReadIntFromPacket(CompressionMission.FormationClassCompressionInfo, ref result);
			this.NumOfFormationsTeamTwo = GameNetworkMessage.ReadIntFromPacket(CompressionMission.FormationClassCompressionInfo, ref result);
			return result;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0000CF10 File Offset: 0x0000B110
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket(this.NumOfFormationsTeamOne, CompressionMission.FormationClassCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.NumOfFormationsTeamTwo, CompressionMission.FormationClassCompressionInfo);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0000CF32 File Offset: 0x0000B132
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Peers;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0000CF36 File Offset: 0x0000B136
		protected override string OnGetLogFormat()
		{
			return "Syncing formation count";
		}
	}
}
