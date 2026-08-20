using System;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x0200017D RID: 381
	public class EncyclopediaFilterItem
	{
		// Token: 0x06001BF4 RID: 7156 RVA: 0x0009063C File Offset: 0x0008E83C
		public EncyclopediaFilterItem(TextObject name, Predicate<object> predicate)
		{
			this.Name = name;
			this.Predicate = predicate;
			this.IsActive = false;
		}

		// Token: 0x0400094B RID: 2379
		public readonly TextObject Name;

		// Token: 0x0400094C RID: 2380
		public readonly Predicate<object> Predicate;

		// Token: 0x0400094D RID: 2381
		public bool IsActive;
	}
}
