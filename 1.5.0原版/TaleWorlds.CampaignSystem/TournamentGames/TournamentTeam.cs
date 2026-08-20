using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.TournamentGames
{
	// Token: 0x020002E9 RID: 745
	public class TournamentTeam
	{
		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06002890 RID: 10384 RVA: 0x000A8D7B File Offset: 0x000A6F7B
		// (set) Token: 0x06002891 RID: 10385 RVA: 0x000A8D83 File Offset: 0x000A6F83
		public int TeamSize { get; private set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x000A8D8C File Offset: 0x000A6F8C
		// (set) Token: 0x06002893 RID: 10387 RVA: 0x000A8D94 File Offset: 0x000A6F94
		public uint TeamColor { get; private set; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06002894 RID: 10388 RVA: 0x000A8D9D File Offset: 0x000A6F9D
		// (set) Token: 0x06002895 RID: 10389 RVA: 0x000A8DA5 File Offset: 0x000A6FA5
		public Banner TeamBanner { get; private set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x000A8DAE File Offset: 0x000A6FAE
		// (set) Token: 0x06002897 RID: 10391 RVA: 0x000A8DB6 File Offset: 0x000A6FB6
		public bool IsPlayerTeam { get; private set; }

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x000A8DBF File Offset: 0x000A6FBF
		public IEnumerable<TournamentParticipant> Participants
		{
			get
			{
				return this._participants.AsEnumerable<TournamentParticipant>();
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06002899 RID: 10393 RVA: 0x000A8DCC File Offset: 0x000A6FCC
		public int Score
		{
			get
			{
				int num = 0;
				foreach (TournamentParticipant tournamentParticipant in this._participants)
				{
					num += tournamentParticipant.Score;
				}
				return num;
			}
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x000A8E24 File Offset: 0x000A7024
		public TournamentTeam(int teamSize, uint teamColor, Banner teamBanner)
		{
			this.TeamColor = teamColor;
			this.TeamBanner = teamBanner;
			this.TeamSize = teamSize;
			this._participants = new List<TournamentParticipant>();
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x000A8E4C File Offset: 0x000A704C
		public bool IsParticipantRequired()
		{
			return this._participants.Count < this.TeamSize;
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x000A8E61 File Offset: 0x000A7061
		public void AddParticipant(TournamentParticipant participant)
		{
			participant.IsAssigned = true;
			this._participants.Add(participant);
			participant.SetTeam(this);
			if (participant.IsPlayer)
			{
				this.IsPlayerTeam = true;
			}
		}

		// Token: 0x04000BC6 RID: 3014
		private List<TournamentParticipant> _participants;
	}
}
