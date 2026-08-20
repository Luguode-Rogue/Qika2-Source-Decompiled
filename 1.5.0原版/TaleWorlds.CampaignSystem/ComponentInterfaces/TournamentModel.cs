using System;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001ED RID: 493
	public abstract class TournamentModel : MBGameModel<TournamentModel>
	{
		// Token: 0x06001F76 RID: 8054
		public abstract float GetTournamentStartChance(Town town);

		// Token: 0x06001F77 RID: 8055
		public abstract TournamentGame CreateTournament(Town town);

		// Token: 0x06001F78 RID: 8056
		public abstract float GetTournamentEndChance(TournamentGame tournament);

		// Token: 0x06001F79 RID: 8057
		public abstract int GetNumLeaderboardVictoriesAtGameStart();

		// Token: 0x06001F7A RID: 8058
		public abstract float GetTournamentSimulationScore(CharacterObject character);

		// Token: 0x06001F7B RID: 8059
		public abstract int GetRenownReward(Hero winner, Town town);

		// Token: 0x06001F7C RID: 8060
		public abstract int GetInfluenceReward(Hero winner, Town town);

		// Token: 0x06001F7D RID: 8061
		[return: TupleElementNames(new string[]
		{
			"skill",
			"xp"
		})]
		public abstract ValueTuple<SkillObject, int> GetSkillXpGainFromTournament(Town town);

		// Token: 0x06001F7E RID: 8062
		public abstract Equipment GetParticipantArmor(CharacterObject participant);

		// Token: 0x06001F7F RID: 8063
		public abstract MBList<ItemObject> GetRegularRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue);

		// Token: 0x06001F80 RID: 8064
		public abstract MBList<ItemObject> GetEliteRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue);
	}
}
