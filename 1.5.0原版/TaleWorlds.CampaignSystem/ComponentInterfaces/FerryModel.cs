using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200020D RID: 525
	public abstract class FerryModel : MBGameModel<FerryModel>
	{
		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x0600205E RID: 8286
		public abstract int MaximumFerryCapacityForPassengers { get; }

		// Token: 0x0600205F RID: 8287
		public abstract ExplainedNumber GetFerryCost(Settlement departureVillage, bool includeReason = false);
	}
}
