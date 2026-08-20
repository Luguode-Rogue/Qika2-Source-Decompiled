using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x02000178 RID: 376
	public static class ItemObjectExtensions
	{
		// Token: 0x06001BD8 RID: 7128 RVA: 0x0009017D File Offset: 0x0008E37D
		public static ItemCategory GetItemCategory(this ItemObject item)
		{
			return item.ItemCategory;
		}
	}
}
