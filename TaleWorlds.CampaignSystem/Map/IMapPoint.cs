using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Map
{
	// Token: 0x02000227 RID: 551
	public interface IMapPoint
	{
		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x0600213B RID: 8507
		TextObject Name { get; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600213C RID: 8508
		CampaignVec2 Position { get; }

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x0600213D RID: 8509
		PathFaceRecord CurrentNavigationFace { get; }

		// Token: 0x0600213E RID: 8510
		Vec3 GetPositionAsVec3();

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x0600213F RID: 8511
		IFaction MapFaction { get; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06002140 RID: 8512
		bool IsInspected { get; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06002141 RID: 8513
		bool IsVisible { get; }

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06002142 RID: 8514
		// (set) Token: 0x06002143 RID: 8515
		bool IsActive { get; set; }
	}
}
