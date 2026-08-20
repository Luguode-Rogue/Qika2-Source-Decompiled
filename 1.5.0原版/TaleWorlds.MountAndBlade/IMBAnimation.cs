using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001A9 RID: 425
	[ScriptingInterfaceBase]
	internal interface IMBAnimation
	{
		// Token: 0x060017F3 RID: 6131
		[EngineMethod("get_id_with_index", false, null, false)]
		string GetIDWithIndex(int index);

		// Token: 0x060017F4 RID: 6132
		[EngineMethod("get_index_with_id", false, null, false)]
		int GetIndexWithID(string id);

		// Token: 0x060017F5 RID: 6133
		[EngineMethod("get_displacement_vector", false, null, false)]
		Vec3 GetDisplacementVector(int actionSetNo, int actionIndex);

		// Token: 0x060017F6 RID: 6134
		[EngineMethod("check_animation_clip_exists", false, null, false)]
		bool CheckAnimationClipExists(int actionSetNo, int actionIndex);

		// Token: 0x060017F7 RID: 6135
		[EngineMethod("prefetch_animation_clip", false, null, false)]
		void PrefetchAnimationClip(int actionSetNo, int actionIndex);

		// Token: 0x060017F8 RID: 6136
		[EngineMethod("get_animation_index_of_action_code", false, null, true)]
		int AnimationIndexOfActionCode(int actionSetNo, int actionIndex);

		// Token: 0x060017F9 RID: 6137
		[EngineMethod("get_animation_flags", false, null, false)]
		AnimFlags GetAnimationFlags(int actionSetNo, int actionIndex);

		// Token: 0x060017FA RID: 6138
		[EngineMethod("get_action_type", false, null, true)]
		Agent.ActionCodeType GetActionType(int actionIndex);

		// Token: 0x060017FB RID: 6139
		[EngineMethod("get_animation_duration", false, null, false)]
		float GetAnimationDuration(int animationIndex);

		// Token: 0x060017FC RID: 6140
		[EngineMethod("get_animation_parameter1", false, null, false)]
		float GetAnimationParameter1(int animationIndex);

		// Token: 0x060017FD RID: 6141
		[EngineMethod("get_animation_parameter2", false, null, false)]
		float GetAnimationParameter2(int animationIndex);

		// Token: 0x060017FE RID: 6142
		[EngineMethod("get_animation_parameter3", false, null, false)]
		float GetAnimationParameter3(int animationIndex);

		// Token: 0x060017FF RID: 6143
		[EngineMethod("get_action_animation_duration", false, null, false)]
		float GetActionAnimationDuration(int actionSetNo, int actionIndex);

		// Token: 0x06001800 RID: 6144
		[EngineMethod("get_animation_name", false, null, false)]
		string GetAnimationName(int actionSetNo, int actionIndex);

		// Token: 0x06001801 RID: 6145
		[EngineMethod("get_animation_continue_to_action", false, null, false)]
		int GetAnimationContinueToAction(int actionSetNo, int actionIndex);

		// Token: 0x06001802 RID: 6146
		[EngineMethod("get_animation_blend_in_period", false, null, false)]
		float GetAnimationBlendInPeriod(int animationIndex);

		// Token: 0x06001803 RID: 6147
		[EngineMethod("get_action_blend_out_start_progress", false, null, false)]
		float GetActionBlendOutStartProgress(int actionSetNo, int actionIndex);

		// Token: 0x06001804 RID: 6148
		[EngineMethod("get_animation_blends_with_action_index", false, null, false)]
		int GetAnimationBlendsWithActionIndex(int animationIndex);

		// Token: 0x06001805 RID: 6149
		[EngineMethod("get_animation_displacement_at_progress", false, null, true)]
		Vec3 GetAnimationDisplacementAtProgress(int animationIndex, float progress);

		// Token: 0x06001806 RID: 6150
		[EngineMethod("get_action_code_with_name", false, null, false)]
		int GetActionCodeWithName(string name);

		// Token: 0x06001807 RID: 6151
		[EngineMethod("get_action_name_with_code", false, null, false)]
		string GetActionNameWithCode(int index);

		// Token: 0x06001808 RID: 6152
		[EngineMethod("get_num_action_codes", false, null, false)]
		int GetNumActionCodes();

		// Token: 0x06001809 RID: 6153
		[EngineMethod("get_num_animations", false, null, false)]
		int GetNumAnimations();

		// Token: 0x0600180A RID: 6154
		[EngineMethod("is_any_animation_loading_from_disk", false, null, false)]
		bool IsAnyAnimationLoadingFromDisk();
	}
}
