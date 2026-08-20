using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001E4 RID: 484
	public abstract class DailyTroopXpBonusModel : MBGameModel<DailyTroopXpBonusModel>
	{
		// Token: 0x06001F3A RID: 7994
		public abstract int CalculateDailyTroopXpBonus(Town town);

		// Token: 0x06001F3B RID: 7995
		public abstract float CalculateGarrisonXpBonusMultiplier(Town town);
	}
}
