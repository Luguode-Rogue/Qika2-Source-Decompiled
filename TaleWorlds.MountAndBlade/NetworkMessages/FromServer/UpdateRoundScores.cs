using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000CF RID: 207
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class UpdateRoundScores : GameNetworkMessage
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x0000E759 File Offset: 0x0000C959
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x0000E761 File Offset: 0x0000C961
		public int AttackerTeamScore { get; private set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x0000E76A File Offset: 0x0000C96A
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x0000E772 File Offset: 0x0000C972
		public int DefenderTeamScore { get; private set; }

		// Token: 0x06000885 RID: 2181 RVA: 0x0000E77B File Offset: 0x0000C97B
		public UpdateRoundScores(int attackerTeamScore, int defenderTeamScore)
		{
			this.AttackerTeamScore = attackerTeamScore;
			this.DefenderTeamScore = defenderTeamScore;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0000E791 File Offset: 0x0000C991
		public UpdateRoundScores()
		{
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0000E79C File Offset: 0x0000C99C
		protected override bool OnRead()
		{
			bool result = true;
			this.AttackerTeamScore = GameNetworkMessage.ReadIntFromPacket(CompressionMission.TeamScoreCompressionInfo, ref result);
			this.DefenderTeamScore = GameNetworkMessage.ReadIntFromPacket(CompressionMission.TeamScoreCompressionInfo, ref result);
			return result;
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0000E7D0 File Offset: 0x0000C9D0
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket(this.AttackerTeamScore, CompressionMission.TeamScoreCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.DefenderTeamScore, CompressionMission.TeamScoreCompressionInfo);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0000E7F2 File Offset: 0x0000C9F2
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Mission | MultiplayerMessageFilter.GameMode;
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0000E7FA File Offset: 0x0000C9FA
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				"Update round score. Attackers: ",
				this.AttackerTeamScore,
				", defenders: ",
				this.DefenderTeamScore
			});
		}
	}
}
