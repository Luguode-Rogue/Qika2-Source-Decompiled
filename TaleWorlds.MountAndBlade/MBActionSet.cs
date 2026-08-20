using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200019B RID: 411
	[EngineStruct("int", false, null)]
	public struct MBActionSet
	{
		// Token: 0x0600161A RID: 5658 RVA: 0x00051DA2 File Offset: 0x0004FFA2
		internal MBActionSet(int i)
		{
			this.Index = i;
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x00051DAB File Offset: 0x0004FFAB
		public bool IsValid
		{
			get
			{
				return this.Index >= 0;
			}
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x00051DB9 File Offset: 0x0004FFB9
		public bool Equals(MBActionSet a)
		{
			return this.Index == a.Index;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00051DC9 File Offset: 0x0004FFC9
		public bool Equals(int index)
		{
			return this.Index == index;
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00051DD4 File Offset: 0x0004FFD4
		public override int GetHashCode()
		{
			return this.Index;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00051DDC File Offset: 0x0004FFDC
		public string GetName()
		{
			if (!this.IsValid)
			{
				return "Invalid";
			}
			return MBAPI.IMBActionSet.GetNameWithIndex(this.Index);
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00051DFC File Offset: 0x0004FFFC
		public string GetSkeletonName()
		{
			return MBAPI.IMBActionSet.GetSkeletonName(this.Index);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x00051E0E File Offset: 0x0005000E
		public string GetAnimationName(in ActionIndexCache actionCode)
		{
			return MBAPI.IMBActionSet.GetAnimationName(this.Index, actionCode.Index);
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x00051E26 File Offset: 0x00050026
		public bool AreActionsAlternatives(in ActionIndexCache actionCode1, in ActionIndexCache actionCode2)
		{
			return MBAPI.IMBActionSet.AreActionsAlternatives(this.Index, actionCode1.Index, actionCode2.Index);
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x00051E44 File Offset: 0x00050044
		public static int GetNumberOfActionSets()
		{
			return MBAPI.IMBActionSet.GetNumberOfActionSets();
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x00051E50 File Offset: 0x00050050
		public static int GetNumberOfMonsterUsageSets()
		{
			return MBAPI.IMBActionSet.GetNumberOfMonsterUsageSets();
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x00051E5C File Offset: 0x0005005C
		public static MBActionSet GetActionSet(string objectID)
		{
			return MBActionSet.GetActionSetWithIndex(MBAPI.IMBActionSet.GetIndexWithID(objectID));
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00051E6E File Offset: 0x0005006E
		public static MBActionSet GetActionSetWithIndex(int index)
		{
			return new MBActionSet(index);
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00051E76 File Offset: 0x00050076
		public static sbyte GetBoneIndexWithId(string actionSetId, string boneId)
		{
			return MBAPI.IMBActionSet.GetBoneIndexWithId(actionSetId, boneId);
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x00051E84 File Offset: 0x00050084
		public static bool GetBoneHasParentBone(string actionSetId, sbyte boneIndex)
		{
			return MBAPI.IMBActionSet.GetBoneHasParentBone(actionSetId, boneIndex);
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x00051E92 File Offset: 0x00050092
		public static Vec3 GetActionDisplacementVector(MBActionSet actionSet, in ActionIndexCache actionIndexCache)
		{
			return MBAPI.IMBAnimation.GetDisplacementVector(actionSet.Index, actionIndexCache.Index);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x00051EAA File Offset: 0x000500AA
		public static AnimFlags GetActionAnimationFlags(MBActionSet actionSet, in ActionIndexCache actionIndexCache)
		{
			return MBAPI.IMBAnimation.GetAnimationFlags(actionSet.Index, actionIndexCache.Index);
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x00051EC2 File Offset: 0x000500C2
		public static bool CheckActionAnimationClipExists(MBActionSet actionSet, in ActionIndexCache actionIndexCache)
		{
			return MBAPI.IMBAnimation.CheckAnimationClipExists(actionSet.Index, actionIndexCache.Index);
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x00051EDA File Offset: 0x000500DA
		public static int GetAnimationIndexOfAction(MBActionSet actionSet, in ActionIndexCache actionIndexCache)
		{
			return MBAPI.IMBAnimation.AnimationIndexOfActionCode(actionSet.Index, actionIndexCache.Index);
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x00051EF2 File Offset: 0x000500F2
		public static string GetActionAnimationName(MBActionSet actionSet, in ActionIndexCache actionIndexCache)
		{
			return MBAPI.IMBAnimation.GetAnimationName(actionSet.Index, actionIndexCache.Index);
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x00051F0A File Offset: 0x0005010A
		public static float GetActionAnimationDuration(MBActionSet actionSet, in ActionIndexCache actionIndexCache)
		{
			return MBAPI.IMBAnimation.GetActionAnimationDuration(actionSet.Index, actionIndexCache.Index);
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x00051F22 File Offset: 0x00050122
		public static ActionIndexCache GetActionAnimationContinueToAction(MBActionSet actionSet, in ActionIndexCache actionIndexCache)
		{
			return new ActionIndexCache(MBAPI.IMBAnimation.GetAnimationContinueToAction(actionSet.Index, actionIndexCache.Index));
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x00051F40 File Offset: 0x00050140
		public static float GetTotalAnimationDurationWithContinueToAction(MBActionSet actionSet, ActionIndexCache actionIndexCache)
		{
			float num = 0f;
			while (actionIndexCache != ActionIndexCache.act_none)
			{
				num += MBActionSet.GetActionAnimationDuration(actionSet, actionIndexCache);
				actionIndexCache = MBActionSet.GetActionAnimationContinueToAction(actionSet, actionIndexCache);
			}
			return num;
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x00051F78 File Offset: 0x00050178
		public static float GetActionBlendOutStartProgress(MBActionSet actionSet, in ActionIndexCache actionIndexCache)
		{
			return MBAPI.IMBAnimation.GetActionBlendOutStartProgress(actionSet.Index, actionIndexCache.Index);
		}

		// Token: 0x04000727 RID: 1831
		[CustomEngineStructMemberData("ignoredMember", true)]
		internal readonly int Index;

		// Token: 0x04000728 RID: 1832
		public static readonly MBActionSet InvalidActionSet = new MBActionSet(-1);
	}
}
