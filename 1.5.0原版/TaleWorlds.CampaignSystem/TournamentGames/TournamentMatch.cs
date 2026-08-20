using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.TournamentGames
{
	// Token: 0x020002E6 RID: 742
	public class TournamentMatch
	{
		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06002867 RID: 10343 RVA: 0x000A8697 File Offset: 0x000A6897
		public IEnumerable<TournamentTeam> Teams
		{
			get
			{
				return this._teams.AsEnumerable<TournamentTeam>();
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06002868 RID: 10344 RVA: 0x000A86A4 File Offset: 0x000A68A4
		public IEnumerable<TournamentParticipant> Participants
		{
			get
			{
				return this._participants.AsEnumerable<TournamentParticipant>();
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06002869 RID: 10345 RVA: 0x000A86B1 File Offset: 0x000A68B1
		// (set) Token: 0x0600286A RID: 10346 RVA: 0x000A86B9 File Offset: 0x000A68B9
		public TournamentMatch.MatchState State { get; private set; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x0600286B RID: 10347 RVA: 0x000A86C2 File Offset: 0x000A68C2
		public IEnumerable<TournamentParticipant> Winners
		{
			get
			{
				return this._winners.AsEnumerable<TournamentParticipant>();
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x0600286C RID: 10348 RVA: 0x000A86CF File Offset: 0x000A68CF
		public bool IsReady
		{
			get
			{
				return this.State == TournamentMatch.MatchState.Ready;
			}
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x000A86DC File Offset: 0x000A68DC
		public TournamentMatch(int participantCount, int numberOfTeamsPerMatch, int numberOfWinnerParticipants, TournamentGame.QualificationMode qualificationMode)
		{
			this._participants = new List<TournamentParticipant>();
			this._participantCount = participantCount;
			this._teams = new TournamentTeam[numberOfTeamsPerMatch];
			this._winners = new List<TournamentParticipant>();
			this._numberOfWinnerParticipants = numberOfWinnerParticipants;
			this.QualificationMode = qualificationMode;
			this._teamSize = participantCount / numberOfTeamsPerMatch;
			int[] array = new int[]
			{
				119,
				118,
				120,
				121
			};
			int num = 0;
			for (int i = 0; i < numberOfTeamsPerMatch; i++)
			{
				this._teams[i] = new TournamentTeam(this._teamSize, BannerManager.GetColor(array[num]), Banner.CreateOneColoredEmptyBanner(array[num]));
				num++;
				num %= 4;
			}
			this.State = TournamentMatch.MatchState.Ready;
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x000A8782 File Offset: 0x000A6982
		public void End()
		{
			this.State = TournamentMatch.MatchState.Finished;
			this._winners = this.GetWinners();
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x000A8798 File Offset: 0x000A6998
		public void Start()
		{
			if (this.State != TournamentMatch.MatchState.Started)
			{
				this.State = TournamentMatch.MatchState.Started;
				foreach (TournamentParticipant tournamentParticipant in this.Participants)
				{
					tournamentParticipant.ResetScore();
				}
			}
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x000A87F4 File Offset: 0x000A69F4
		public TournamentParticipant GetParticipant(int uniqueSeed)
		{
			return this._participants.FirstOrDefault((TournamentParticipant p) => p.Descriptor.CompareTo(uniqueSeed) == 0);
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x000A8825 File Offset: 0x000A6A25
		public bool IsParticipantRequired()
		{
			return this._participants.Count < this._participantCount;
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x000A883C File Offset: 0x000A6A3C
		public void AddParticipant(TournamentParticipant participant, bool firstTime)
		{
			this._participants.Add(participant);
			foreach (TournamentTeam tournamentTeam in this.Teams)
			{
				if (tournamentTeam.IsParticipantRequired() && ((participant.Team != null && participant.Team.TeamColor == tournamentTeam.TeamColor) || firstTime))
				{
					tournamentTeam.AddParticipant(participant);
					return;
				}
			}
			foreach (TournamentTeam tournamentTeam2 in this.Teams)
			{
				if (tournamentTeam2.IsParticipantRequired())
				{
					tournamentTeam2.AddParticipant(participant);
					break;
				}
			}
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x000A8908 File Offset: 0x000A6B08
		public bool IsPlayerParticipating()
		{
			return this.Participants.Any((TournamentParticipant x) => x.Character == CharacterObject.PlayerCharacter);
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x000A8934 File Offset: 0x000A6B34
		public bool IsPlayerWinner()
		{
			if (this.IsPlayerParticipating())
			{
				return this.GetWinners().Any((TournamentParticipant x) => x.Character == CharacterObject.PlayerCharacter);
			}
			return false;
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x000A896C File Offset: 0x000A6B6C
		private List<TournamentParticipant> GetWinners()
		{
			List<TournamentParticipant> list = new List<TournamentParticipant>();
			if (this.QualificationMode == TournamentGame.QualificationMode.IndividualScore)
			{
				List<TournamentParticipant> list2 = (from x in this._participants
				orderby x.Score descending
				select x).Take(this._numberOfWinnerParticipants).ToList<TournamentParticipant>();
				using (List<TournamentParticipant>.Enumerator enumerator = this._participants.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TournamentParticipant tournamentParticipant = enumerator.Current;
						if (list2.Contains(tournamentParticipant))
						{
							tournamentParticipant.IsAssigned = false;
							list.Add(tournamentParticipant);
						}
					}
					return list;
				}
			}
			if (this.QualificationMode == TournamentGame.QualificationMode.TeamScore)
			{
				IOrderedEnumerable<TournamentTeam> orderedEnumerable = from x in this._teams
				orderby x.Score descending
				select x;
				List<TournamentTeam> list3 = orderedEnumerable.Take(this._numberOfWinnerParticipants / this._teamSize).ToList<TournamentTeam>();
				foreach (TournamentTeam tournamentTeam in this._teams)
				{
					if (list3.Contains(tournamentTeam))
					{
						foreach (TournamentParticipant tournamentParticipant2 in tournamentTeam.Participants)
						{
							tournamentParticipant2.IsAssigned = false;
							list.Add(tournamentParticipant2);
						}
					}
				}
				foreach (TournamentTeam tournamentTeam2 in orderedEnumerable)
				{
					int num = this._numberOfWinnerParticipants - list.Count;
					if (tournamentTeam2.Participants.Count<TournamentParticipant>() >= num)
					{
						IOrderedEnumerable<TournamentParticipant> source = from x in tournamentTeam2.Participants
						orderby x.Score descending
						select x;
						list.AddRange(source.Take(num));
						break;
					}
					list.AddRange(tournamentTeam2.Participants);
				}
			}
			return list;
		}

		// Token: 0x04000BB6 RID: 2998
		private readonly int _numberOfWinnerParticipants;

		// Token: 0x04000BB7 RID: 2999
		public readonly TournamentGame.QualificationMode QualificationMode;

		// Token: 0x04000BB8 RID: 3000
		private readonly TournamentTeam[] _teams;

		// Token: 0x04000BB9 RID: 3001
		private readonly List<TournamentParticipant> _participants;

		// Token: 0x04000BBB RID: 3003
		private List<TournamentParticipant> _winners;

		// Token: 0x04000BBC RID: 3004
		private readonly int _participantCount;

		// Token: 0x04000BBD RID: 3005
		private int _teamSize;

		// Token: 0x020006B1 RID: 1713
		public enum MatchState
		{
			// Token: 0x04001B83 RID: 7043
			Ready,
			// Token: 0x04001B84 RID: 7044
			Started,
			// Token: 0x04001B85 RID: 7045
			Finished
		}
	}
}
