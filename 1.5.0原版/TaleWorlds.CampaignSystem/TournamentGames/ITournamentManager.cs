using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.TournamentGames
{
	// Token: 0x020002E4 RID: 740
	public interface ITournamentManager
	{
		// Token: 0x0600283E RID: 10302
		void AddTournament(TournamentGame game);

		// Token: 0x0600283F RID: 10303
		TournamentGame GetTournamentGame(Town town);

		// Token: 0x06002840 RID: 10304
		void OnPlayerJoinMatch(Type gameType);

		// Token: 0x06002841 RID: 10305
		void OnPlayerJoinTournament(Type gameType, Settlement settlement);

		// Token: 0x06002842 RID: 10306
		void OnPlayerWatchTournament(Type gameType, Settlement settlement);

		// Token: 0x06002843 RID: 10307
		void OnPlayerWinMatch(Type gameType);

		// Token: 0x06002844 RID: 10308
		void OnPlayerWinTournament(Type gameType);

		// Token: 0x06002845 RID: 10309
		void InitializeLeaderboardEntry(Hero hero, int initialVictories = 0);

		// Token: 0x06002846 RID: 10310
		void AddLeaderboardEntry(Hero hero);

		// Token: 0x06002847 RID: 10311
		void GivePrizeToWinner(TournamentGame tournament, Hero winner, bool isPlayerParticipated);

		// Token: 0x06002848 RID: 10312
		void DeleteLeaderboardEntry(Hero hero);

		// Token: 0x06002849 RID: 10313
		List<KeyValuePair<Hero, int>> GetLeaderboard();

		// Token: 0x0600284A RID: 10314
		int GetLeaderBoardRank(Hero hero);

		// Token: 0x0600284B RID: 10315
		Hero GetLeaderBoardLeader();

		// Token: 0x0600284C RID: 10316
		void ResolveTournament(TournamentGame tournament, Town town);
	}
}
