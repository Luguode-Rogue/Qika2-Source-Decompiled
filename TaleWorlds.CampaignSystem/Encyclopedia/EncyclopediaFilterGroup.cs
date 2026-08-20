using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x0200017C RID: 380
	public class EncyclopediaFilterGroup : ViewModel
	{
		// Token: 0x06001BF1 RID: 7153 RVA: 0x0009057D File Offset: 0x0008E77D
		public EncyclopediaFilterGroup(List<EncyclopediaFilterItem> filters, TextObject name)
		{
			this.Filters = filters;
			this.Name = name;
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x00090593 File Offset: 0x0008E793
		public Predicate<object> Predicate
		{
			get
			{
				return delegate(object item)
				{
					if (!this.Filters.Any((EncyclopediaFilterItem f) => f.IsActive))
					{
						return true;
					}
					foreach (EncyclopediaFilterItem encyclopediaFilterItem in this.Filters)
					{
						if (encyclopediaFilterItem.IsActive && encyclopediaFilterItem.Predicate(item))
						{
							return true;
						}
					}
					return false;
				};
			}
		}

		// Token: 0x04000949 RID: 2377
		public readonly List<EncyclopediaFilterItem> Filters;

		// Token: 0x0400094A RID: 2378
		public readonly TextObject Name;
	}
}
