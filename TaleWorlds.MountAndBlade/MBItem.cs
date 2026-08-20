using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001CE RID: 462
	public static class MBItem
	{
		// Token: 0x06001BE2 RID: 7138 RVA: 0x00060F3A File Offset: 0x0005F13A
		public static int GetItemUsageIndex(string itemUsageName)
		{
			return MBAPI.IMBItem.GetItemUsageIndex(itemUsageName);
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x00060F47 File Offset: 0x0005F147
		public static int GetItemHolsterIndex(string itemHolsterName)
		{
			return MBAPI.IMBItem.GetItemHolsterIndex(itemHolsterName);
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x00060F54 File Offset: 0x0005F154
		public static bool GetItemIsPassiveUsage(string itemUsageName)
		{
			return MBAPI.IMBItem.GetItemIsPassiveUsage(itemUsageName);
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x00060F64 File Offset: 0x0005F164
		public static MatrixFrame GetHolsterFrameByIndex(int index)
		{
			MatrixFrame result = default(MatrixFrame);
			MBAPI.IMBItem.GetHolsterFrameByIndex(index, ref result);
			return result;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x00060F87 File Offset: 0x0005F187
		public static ItemObject.ItemUsageSetFlags GetItemUsageSetFlags(string ItemUsageName)
		{
			return (ItemObject.ItemUsageSetFlags)MBAPI.IMBItem.GetItemUsageSetFlags(ItemUsageName);
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x00060F94 File Offset: 0x0005F194
		public static ActionIndexCache GetItemUsageReloadActionCode(string itemUsageName, int usageDirection, bool isMounted, int leftHandUsageSetIndex, bool isLeftStance, bool isLowLookDirection)
		{
			return new ActionIndexCache(MBAPI.IMBItem.GetItemUsageReloadActionCode(itemUsageName, usageDirection, isMounted, leftHandUsageSetIndex, isLeftStance, isLowLookDirection));
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x00060FAD File Offset: 0x0005F1AD
		public static int GetItemUsageStrikeType(string itemUsageName, int usageDirection, bool isMounted, int leftHandUsageSetIndex, bool isLeftStance, bool isLowLookDirection)
		{
			return MBAPI.IMBItem.GetItemUsageStrikeType(itemUsageName, usageDirection, isMounted, leftHandUsageSetIndex, isLeftStance, isLowLookDirection);
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x00060FC1 File Offset: 0x0005F1C1
		public static float GetMissileRange(float shotSpeed, float zDiff)
		{
			return MBAPI.IMBItem.GetMissileRange(shotSpeed, zDiff);
		}
	}
}
