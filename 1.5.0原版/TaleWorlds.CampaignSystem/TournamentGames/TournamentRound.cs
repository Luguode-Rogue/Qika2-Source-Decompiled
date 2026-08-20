using System;

namespace TaleWorlds.CampaignSystem.TournamentGames
{
	// Token: 0x020002E8 RID: 744
	public class TournamentRound
	{
		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06002887 RID: 10375 RVA: 0x000A8C6B File Offset: 0x000A6E6B
		// (set) Token: 0x06002888 RID: 10376 RVA: 0x000A8C73 File Offset: 0x000A6E73
		public TournamentMatch[] Matches { get; private set; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06002889 RID: 10377 RVA: 0x000A8C7C File Offset: 0x000A6E7C
		// (set) Token: 0x0600288A RID: 10378 RVA: 0x000A8C84 File Offset: 0x000A6E84
		public int CurrentMatchIndex { get; private set; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x0600288B RID: 10379 RVA: 0x000A8C8D File Offset: 0x000A6E8D
		public TournamentMatch CurrentMatch
		{
			get
			{
				if (this.CurrentMatchIndex >= this.Matches.Length)
				{
					return null;
				}
				return this.Matches[this.CurrentMatchIndex];
			}
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x000A8CB0 File Offset: 0x000A6EB0
		public TournamentRound(int participantCount, int numberOfMatches, int numberOfTeamsPerMatch, int numberOfWinnerParticipants, TournamentGame.QualificationMode qualificationMode)
		{
			this.Matches = new TournamentMatch[numberOfMatches];
			this.CurrentMatchIndex = 0;
			int participantCount2 = participantCount / numberOfMatches;
			for (int i = 0; i < numberOfMatches; i++)
			{
				this.Matches[i] = new TournamentMatch(participantCount2, numberOfTeamsPerMatch, numberOfWinnerParticipants / numberOfMatches, qualificationMode);
			}
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x000A8CFC File Offset: 0x000A6EFC
		public void OnMatchEnded()
		{
			int currentMatchIndex = this.CurrentMatchIndex;
			this.CurrentMatchIndex = currentMatchIndex + 1;
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x000A8D1C File Offset: 0x000A6F1C
		public void EndMatch()
		{
			this.CurrentMatch.End();
			int currentMatchIndex = this.CurrentMatchIndex;
			this.CurrentMatchIndex = currentMatchIndex + 1;
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x000A8D44 File Offset: 0x000A6F44
		public void AddParticipant(TournamentParticipant participant, bool firstTime = false)
		{
			foreach (TournamentMatch tournamentMatch in this.Matches)
			{
				if (tournamentMatch.IsParticipantRequired())
				{
					tournamentMatch.AddParticipant(participant, firstTime);
					return;
				}
			}
		}
	}
}
