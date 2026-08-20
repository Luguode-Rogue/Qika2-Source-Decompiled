using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x02000173 RID: 371
	public static class Items
	{
		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x0009012B File Offset: 0x0008E32B
		public static MBReadOnlyList<ItemObject> All
		{
			get
			{
				return Campaign.Current.AllItems;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x00090137 File Offset: 0x0008E337
		public static IEnumerable<ItemObject> AllTradeGoods
		{
			get
			{
				MBReadOnlyList<ItemObject> all = Items.All;
				foreach (ItemObject itemObject in all)
				{
					if (itemObject.IsTradeGood)
					{
						yield return itemObject;
					}
				}
				List<ItemObject>.Enumerator enumerator = default(List<ItemObject>.Enumerator);
				yield break;
				yield break;
			}
		}
	}
}
