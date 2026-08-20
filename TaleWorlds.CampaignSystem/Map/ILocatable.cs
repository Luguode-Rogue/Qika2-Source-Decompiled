using System;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Map
{
	// Token: 0x0200022A RID: 554
	internal interface ILocatable<T>
	{
		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x0600216D RID: 8557
		// (set) Token: 0x0600216E RID: 8558
		[CachedData]
		int LocatorNodeIndex { get; set; }

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x0600216F RID: 8559
		// (set) Token: 0x06002170 RID: 8560
		[CachedData]
		T NextLocatable { get; set; }

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06002171 RID: 8561
		[CachedData]
		Vec2 GetPosition2D { get; }
	}
}
