using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200024D RID: 589
	public static class ItemCollectionElementMissionExtensions
	{
		// Token: 0x060021FB RID: 8699 RVA: 0x000777DC File Offset: 0x000759DC
		public static StackArray.StackArray4Int GetItemHolsterIndices(this ItemObject item)
		{
			StackArray.StackArray4Int result = default(StackArray.StackArray4Int);
			for (int i = 0; i < item.ItemHolsters.Length; i++)
			{
				result[i] = ((item.ItemHolsters[i].Length > 0) ? MBItem.GetItemHolsterIndex(item.ItemHolsters[i]) : -1);
			}
			for (int j = item.ItemHolsters.Length; j < 4; j++)
			{
				result[j] = -1;
			}
			return result;
		}
	}
}
