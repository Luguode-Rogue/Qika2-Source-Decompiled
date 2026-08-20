using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000CD RID: 205
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class TeamSetIsEnemyOf : GameNetworkMessage
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0000E5DF File Offset: 0x0000C7DF
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x0000E5E7 File Offset: 0x0000C7E7
		public int Team1Index { get; private set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0000E5F0 File Offset: 0x0000C7F0
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x0000E5F8 File Offset: 0x0000C7F8
		public int Team2Index { get; private set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0000E601 File Offset: 0x0000C801
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0000E609 File Offset: 0x0000C809
		public bool IsEnemyOf { get; private set; }

		// Token: 0x06000873 RID: 2163 RVA: 0x0000E612 File Offset: 0x0000C812
		public TeamSetIsEnemyOf(int team1Index, int team2Index, bool isEnemyOf)
		{
			this.Team1Index = team1Index;
			this.Team2Index = team2Index;
			this.IsEnemyOf = isEnemyOf;
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0000E62F File Offset: 0x0000C82F
		public TeamSetIsEnemyOf()
		{
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0000E637 File Offset: 0x0000C837
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteTeamIndexToPacket(this.Team1Index);
			GameNetworkMessage.WriteTeamIndexToPacket(this.Team2Index);
			GameNetworkMessage.WriteBoolToPacket(this.IsEnemyOf);
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0000E65C File Offset: 0x0000C85C
		protected override bool OnRead()
		{
			bool result = true;
			this.Team1Index = GameNetworkMessage.ReadTeamIndexFromPacket(ref result);
			this.Team2Index = GameNetworkMessage.ReadTeamIndexFromPacket(ref result);
			this.IsEnemyOf = GameNetworkMessage.ReadBoolFromPacket(ref result);
			return result;
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0000E693 File Offset: 0x0000C893
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Mission;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0000E69C File Offset: 0x0000C89C
		protected override string OnGetLogFormat()
		{
			return string.Concat(new object[]
			{
				this.Team1Index,
				" is now ",
				this.IsEnemyOf ? "" : "not an ",
				"enemy of ",
				this.Team2Index
			});
		}
	}
}
