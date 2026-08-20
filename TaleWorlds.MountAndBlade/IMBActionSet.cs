using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001A6 RID: 422
	[ScriptingInterfaceBase]
	internal interface IMBActionSet
	{
		// Token: 0x060016AD RID: 5805
		[EngineMethod("get_index_with_id", false, null, false)]
		int GetIndexWithID(string id);

		// Token: 0x060016AE RID: 5806
		[EngineMethod("get_name_with_index", false, null, false)]
		string GetNameWithIndex(int index);

		// Token: 0x060016AF RID: 5807
		[EngineMethod("get_skeleton_name", false, null, false)]
		string GetSkeletonName(int index);

		// Token: 0x060016B0 RID: 5808
		[EngineMethod("get_number_of_action_sets", false, null, false)]
		int GetNumberOfActionSets();

		// Token: 0x060016B1 RID: 5809
		[EngineMethod("get_number_of_monster_usage_sets", false, null, false)]
		int GetNumberOfMonsterUsageSets();

		// Token: 0x060016B2 RID: 5810
		[EngineMethod("get_animation_name", false, null, false)]
		string GetAnimationName(int index, int actionNo);

		// Token: 0x060016B3 RID: 5811
		[EngineMethod("are_actions_alternatives", false, null, false)]
		bool AreActionsAlternatives(int index, int actionNo1, int actionNo2);

		// Token: 0x060016B4 RID: 5812
		[EngineMethod("get_bone_index_with_id", false, null, false)]
		sbyte GetBoneIndexWithId(string actionSetId, string boneId);

		// Token: 0x060016B5 RID: 5813
		[EngineMethod("get_bone_has_parent_bone", false, null, false)]
		bool GetBoneHasParentBone(string actionSetId, sbyte boneIndex);
	}
}
