using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001CD RID: 461
	public abstract class SettlementMilitiaModel : MBGameModel<SettlementMilitiaModel>
	{
		// Token: 0x06001E94 RID: 7828
		public abstract int MilitiaToSpawnAfterSiege(Town town);

		// Token: 0x06001E95 RID: 7829
		public abstract ExplainedNumber CalculateMilitiaChange(Settlement settlement, bool includeDescriptions = false);

		// Token: 0x06001E96 RID: 7830
		public abstract ExplainedNumber CalculateVeteranMilitiaSpawnChance(Settlement settlement);

		// Token: 0x06001E97 RID: 7831
		public abstract void CalculateMilitiaSpawnRate(Settlement settlement, out float meleeTroopRate, out float rangedTroopRate);
	}
}
