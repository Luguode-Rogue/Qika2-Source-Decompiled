using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001EA RID: 490
	public abstract class NotablePowerModel : MBGameModel<NotablePowerModel>
	{
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001F62 RID: 8034
		public abstract int RegularNotableMaxPowerLevel { get; }

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001F63 RID: 8035
		public abstract int NotableDisappearPowerLimit { get; }

		// Token: 0x06001F64 RID: 8036
		public abstract ExplainedNumber CalculateDailyPowerChangeForHero(Hero hero, bool includeDescriptions = false);

		// Token: 0x06001F65 RID: 8037
		public abstract TextObject GetPowerRankName(Hero hero);

		// Token: 0x06001F66 RID: 8038
		public abstract float GetInfluenceBonusToClan(Hero hero);

		// Token: 0x06001F67 RID: 8039
		public abstract int GetInitialPower(Hero hero);

		// Token: 0x06001F68 RID: 8040
		public abstract int GetInitialNotableSupporterCost(Hero hero);
	}
}
