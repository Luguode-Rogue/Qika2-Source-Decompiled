using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x02000176 RID: 374
	public static class ItemCategories
	{
		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x00090165 File Offset: 0x0008E365
		public static MBReadOnlyList<ItemCategory> All
		{
			get
			{
				return Campaign.Current.AllItemCategories;
			}
		}
	}
}
