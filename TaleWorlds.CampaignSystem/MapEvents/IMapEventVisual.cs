using System;

namespace TaleWorlds.CampaignSystem.MapEvents
{
	// Token: 0x02000330 RID: 816
	public interface IMapEventVisual
	{
		// Token: 0x0600316E RID: 12654
		void Initialize(CampaignVec2 position, bool isVisible);

		// Token: 0x0600316F RID: 12655
		void OnMapEventEnd();

		// Token: 0x06003170 RID: 12656
		void SetVisibility(bool isVisible);
	}
}
