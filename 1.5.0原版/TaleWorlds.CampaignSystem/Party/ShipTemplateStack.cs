using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Party
{
	// Token: 0x02000316 RID: 790
	public struct ShipTemplateStack
	{
		// Token: 0x06002E32 RID: 11826 RVA: 0x000C1BF9 File Offset: 0x000BFDF9
		public ShipTemplateStack(ShipHull shipHull, int minValue, int maxValue)
		{
			this.ShipHull = shipHull;
			this.MinValue = minValue;
			this.MaxValue = maxValue;
		}

		// Token: 0x04000D69 RID: 3433
		public ShipHull ShipHull;

		// Token: 0x04000D6A RID: 3434
		public int MinValue;

		// Token: 0x04000D6B RID: 3435
		public int MaxValue;
	}
}
