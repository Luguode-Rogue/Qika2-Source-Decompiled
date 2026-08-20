using System;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000193 RID: 403
	public abstract class LocationModel : MBGameModel<LocationModel>
	{
		// Token: 0x06001CB8 RID: 7352
		public abstract int GetSettlementUpgradeLevel(LocationEncounter locationEncounter);

		// Token: 0x06001CB9 RID: 7353
		public abstract string GetCivilianSceneLevel(Settlement settlement);

		// Token: 0x06001CBA RID: 7354
		public abstract string GetCivilianUpgradeLevelTag(int upgradeLevel);

		// Token: 0x06001CBB RID: 7355
		public abstract string GetUpgradeLevelTag(int upgradeLevel);
	}
}
