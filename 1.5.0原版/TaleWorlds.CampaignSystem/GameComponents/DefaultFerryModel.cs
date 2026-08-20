using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200011D RID: 285
	public class DefaultFerryModel : FerryModel
	{
		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x00076B44 File Offset: 0x00074D44
		public override int MaximumFerryCapacityForPassengers
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x00076B47 File Offset: 0x00074D47
		public override ExplainedNumber GetFerryCost(Settlement departureVillage, bool includeReason = false)
		{
			return new ExplainedNumber(0f, includeReason, null);
		}
	}
}
