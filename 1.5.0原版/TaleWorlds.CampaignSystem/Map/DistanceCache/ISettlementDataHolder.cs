using System;

namespace TaleWorlds.CampaignSystem.Map.DistanceCache
{
	// Token: 0x02000230 RID: 560
	public interface ISettlementDataHolder
	{
		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060021AE RID: 8622
		CampaignVec2 GatePosition { get; }

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060021AF RID: 8623
		CampaignVec2 PortPosition { get; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060021B0 RID: 8624
		string StringId { get; }

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060021B1 RID: 8625
		bool IsFortification { get; }

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060021B2 RID: 8626
		bool HasPort { get; }
	}
}
