using System;
using System.Collections.Generic;
using System.Linq;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000305 RID: 773
	public static class IntermissionVoteItemListExtensions
	{
		// Token: 0x06002C37 RID: 11319 RVA: 0x000AA6EC File Offset: 0x000A88EC
		public static bool ContainsItem(this List<IntermissionVoteItem> intermissionVoteItems, string id)
		{
			return intermissionVoteItems != null && intermissionVoteItems.FirstOrDefault((IntermissionVoteItem item) => item.Id == id) != null;
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x000AA720 File Offset: 0x000A8920
		public static IntermissionVoteItem Add(this List<IntermissionVoteItem> intermissionVoteItems, string id)
		{
			IntermissionVoteItem result = null;
			if (intermissionVoteItems != null)
			{
				int count = intermissionVoteItems.Count;
				IntermissionVoteItem intermissionVoteItem = new IntermissionVoteItem(id, count);
				intermissionVoteItems.Add(intermissionVoteItem);
				result = intermissionVoteItem;
			}
			return result;
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x000AA74C File Offset: 0x000A894C
		public static IntermissionVoteItem GetItem(this List<IntermissionVoteItem> intermissionVoteItems, string id)
		{
			IntermissionVoteItem result = null;
			if (intermissionVoteItems != null)
			{
				result = intermissionVoteItems.FirstOrDefault((IntermissionVoteItem item) => item.Id == id);
			}
			return result;
		}
	}
}
