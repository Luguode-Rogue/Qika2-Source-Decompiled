using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001E1 RID: 481
	public abstract class BuildingConstructionModel : MBGameModel<BuildingConstructionModel>
	{
		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001F2D RID: 7981
		public abstract int TownBoostCost { get; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001F2E RID: 7982
		public abstract int TownBoostBonus { get; }

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001F2F RID: 7983
		public abstract int CastleBoostCost { get; }

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001F30 RID: 7984
		public abstract int CastleBoostBonus { get; }

		// Token: 0x06001F31 RID: 7985
		public abstract ExplainedNumber CalculateDailyConstructionPower(Town town, bool includeDescriptions = false);

		// Token: 0x06001F32 RID: 7986
		public abstract int CalculateDailyConstructionPowerWithoutBoost(Town town);

		// Token: 0x06001F33 RID: 7987
		public abstract int GetBoostCost(Town town);

		// Token: 0x06001F34 RID: 7988
		public abstract int GetBoostAmount(Town town);
	}
}
