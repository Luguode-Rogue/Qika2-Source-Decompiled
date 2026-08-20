using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001A2 RID: 418
	public struct MBAnimation
	{
		// Token: 0x06001688 RID: 5768 RVA: 0x000534A9 File Offset: 0x000516A9
		public MBAnimation(MBAnimation animation)
		{
			this._index = animation._index;
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x000534B7 File Offset: 0x000516B7
		internal MBAnimation(int i)
		{
			this._index = i;
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x000534C0 File Offset: 0x000516C0
		public bool Equals(MBAnimation a)
		{
			return this._index == a._index;
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x000534D0 File Offset: 0x000516D0
		public override int GetHashCode()
		{
			return this._index;
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x000534D8 File Offset: 0x000516D8
		public static int GetAnimationIndexWithName(string animationName)
		{
			if (string.IsNullOrEmpty(animationName))
			{
				return -1;
			}
			return MBAPI.IMBAnimation.GetIndexWithID(animationName);
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x000534EF File Offset: 0x000516EF
		public static Agent.ActionCodeType GetActionType(ActionIndexCache actionIndex)
		{
			if (!(actionIndex == ActionIndexCache.act_none))
			{
				return MBAPI.IMBAnimation.GetActionType(actionIndex.Index);
			}
			return Agent.ActionCodeType.Other;
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x00053511 File Offset: 0x00051711
		public static void PrefetchAnimationClip(MBActionSet actionSet, ActionIndexCache actionIndexCache)
		{
			MBAPI.IMBAnimation.PrefetchAnimationClip(actionSet.Index, actionIndexCache.Index);
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x0005352C File Offset: 0x0005172C
		public static float GetAnimationDuration(string animationName)
		{
			int indexWithID = MBAPI.IMBAnimation.GetIndexWithID(animationName);
			return MBAPI.IMBAnimation.GetAnimationDuration(indexWithID);
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x00053550 File Offset: 0x00051750
		public static float GetAnimationDuration(int animationIndex)
		{
			return MBAPI.IMBAnimation.GetAnimationDuration(animationIndex);
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00053560 File Offset: 0x00051760
		public static float GetAnimationParameter1(string animationName)
		{
			int indexWithID = MBAPI.IMBAnimation.GetIndexWithID(animationName);
			return MBAPI.IMBAnimation.GetAnimationParameter1(indexWithID);
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00053584 File Offset: 0x00051784
		public static float GetAnimationParameter1(int animationIndex)
		{
			return MBAPI.IMBAnimation.GetAnimationParameter1(animationIndex);
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00053594 File Offset: 0x00051794
		public static float GetAnimationParameter2(string animationName)
		{
			int indexWithID = MBAPI.IMBAnimation.GetIndexWithID(animationName);
			return MBAPI.IMBAnimation.GetAnimationParameter2(indexWithID);
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x000535B8 File Offset: 0x000517B8
		public static float GetAnimationParameter2(int animationIndex)
		{
			return MBAPI.IMBAnimation.GetAnimationParameter2(animationIndex);
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x000535C8 File Offset: 0x000517C8
		public static float GetAnimationParameter3(string animationName)
		{
			int indexWithID = MBAPI.IMBAnimation.GetIndexWithID(animationName);
			return MBAPI.IMBAnimation.GetAnimationParameter3(indexWithID);
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x000535EC File Offset: 0x000517EC
		public static float GetAnimationBlendInPeriod(string animationName)
		{
			int indexWithID = MBAPI.IMBAnimation.GetIndexWithID(animationName);
			return MBAPI.IMBAnimation.GetAnimationBlendInPeriod(indexWithID);
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x00053610 File Offset: 0x00051810
		public static float GetAnimationBlendInPeriod(int animationIndex)
		{
			return MBAPI.IMBAnimation.GetAnimationBlendInPeriod(animationIndex);
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x00053620 File Offset: 0x00051820
		public static ActionIndexCache GetAnimationBlendsWithActionIndex(string animationName)
		{
			int indexWithID = MBAPI.IMBAnimation.GetIndexWithID(animationName);
			return new ActionIndexCache(MBAPI.IMBAnimation.GetAnimationBlendsWithActionIndex(indexWithID));
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00053649 File Offset: 0x00051849
		public static ActionIndexCache GetAnimationBlendsWithActionIndex(int animationIndex)
		{
			return new ActionIndexCache(MBAPI.IMBAnimation.GetAnimationBlendsWithActionIndex(animationIndex));
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x0005365C File Offset: 0x0005185C
		public static Vec3 GetAnimationDisplacementAtProgress(string animationName, float progress)
		{
			int indexWithID = MBAPI.IMBAnimation.GetIndexWithID(animationName);
			return MBAPI.IMBAnimation.GetAnimationDisplacementAtProgress(indexWithID, progress);
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x00053681 File Offset: 0x00051881
		public static Vec3 GetAnimationDisplacementAtProgress(int animationIndex, float progress)
		{
			return MBAPI.IMBAnimation.GetAnimationDisplacementAtProgress(animationIndex, progress);
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0005368F File Offset: 0x0005188F
		public static int GetActionCodeWithName(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				return MBAPI.IMBAnimation.GetActionCodeWithName(name);
			}
			return ActionIndexCache.act_none.Index;
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x000536AF File Offset: 0x000518AF
		public static int GetNumActionCodes()
		{
			return MBAPI.IMBAnimation.GetNumActionCodes();
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x000536BB File Offset: 0x000518BB
		public static int GetNumAnimations()
		{
			return MBAPI.IMBAnimation.GetNumAnimations();
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x000536C7 File Offset: 0x000518C7
		public static bool IsAnyAnimationLoadingFromDisk()
		{
			return MBAPI.IMBAnimation.IsAnyAnimationLoadingFromDisk();
		}

		// Token: 0x0400086B RID: 2155
		private readonly int _index;
	}
}
