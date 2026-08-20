using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001AB RID: 427
	[ScriptingInterfaceBase]
	internal interface IMBItem
	{
		// Token: 0x0600180B RID: 6155
		[EngineMethod("get_item_usage_index", false, null, false)]
		int GetItemUsageIndex(string itemusagename);

		// Token: 0x0600180C RID: 6156
		[EngineMethod("get_item_holster_index", false, null, false)]
		int GetItemHolsterIndex(string itemholstername);

		// Token: 0x0600180D RID: 6157
		[EngineMethod("get_item_is_passive_usage", false, null, false)]
		bool GetItemIsPassiveUsage(string itemUsageName);

		// Token: 0x0600180E RID: 6158
		[EngineMethod("get_holster_frame_by_index", false, null, false)]
		void GetHolsterFrameByIndex(int index, ref MatrixFrame outFrame);

		// Token: 0x0600180F RID: 6159
		[EngineMethod("get_item_usage_set_flags", false, null, false)]
		int GetItemUsageSetFlags(string ItemUsageName);

		// Token: 0x06001810 RID: 6160
		[EngineMethod("get_item_usage_reload_action_code", false, null, false)]
		int GetItemUsageReloadActionCode(string itemUsageName, int usageDirection, bool isMounted, int leftHandUsageSetIndex, bool isLeftStance, bool isLowLookDirection);

		// Token: 0x06001811 RID: 6161
		[EngineMethod("get_item_usage_strike_type", false, null, false)]
		int GetItemUsageStrikeType(string itemUsageName, int usageDirection, bool isMounted, int leftHandUsageSetIndex, bool isLeftStance, bool isLowLookDirection);

		// Token: 0x06001812 RID: 6162
		[EngineMethod("get_missile_range", false, null, false)]
		float GetMissileRange(float shootSpeed, float zDiff);
	}
}
