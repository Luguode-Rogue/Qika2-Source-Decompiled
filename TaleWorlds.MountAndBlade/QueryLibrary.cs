using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200017C RID: 380
	public static class QueryLibrary
	{
		// Token: 0x0600142F RID: 5167 RVA: 0x0004A46B File Offset: 0x0004866B
		public static bool IsInfantry(Agent a)
		{
			return !a.HasMount && !a.IsRangedCached;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x0004A480 File Offset: 0x00048680
		public static bool IsInfantryWithoutBanner(Agent a)
		{
			return a.Banner == null && !a.HasMount && !a.IsRangedCached;
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x0004A49D File Offset: 0x0004869D
		public static bool HasShield(Agent a)
		{
			return a.HasShieldCached;
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x0004A4A5 File Offset: 0x000486A5
		public static bool IsRanged(Agent a)
		{
			return !a.HasMount && a.IsRangedCached;
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x0004A4B7 File Offset: 0x000486B7
		public static bool IsRangedWithoutBanner(Agent a)
		{
			return a.Banner == null && !a.HasMount && a.IsRangedCached;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x0004A4D1 File Offset: 0x000486D1
		public static bool IsCavalry(Agent a)
		{
			return a.HasMount && !a.IsRangedCached;
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0004A4E6 File Offset: 0x000486E6
		public static bool IsCavalryWithoutBanner(Agent a)
		{
			return a.Banner == null && a.HasMount && !a.IsRangedCached;
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0004A503 File Offset: 0x00048703
		public static bool IsRangedCavalry(Agent a)
		{
			return a.HasMount && a.IsRangedCached;
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0004A515 File Offset: 0x00048715
		public static bool IsRangedCavalryWithoutBanner(Agent a)
		{
			return a.Banner == null && a.HasMount && a.IsRangedCached;
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x0004A52F File Offset: 0x0004872F
		public static bool HasSpear(Agent a)
		{
			return a.HasSpearCached;
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x0004A537 File Offset: 0x00048737
		public static bool HasThrown(Agent a)
		{
			return a.HasThrownCached;
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x0004A53F File Offset: 0x0004873F
		public static bool IsHeavy(Agent a)
		{
			return MissionGameModels.Current.AgentStatCalculateModel.HasHeavyArmor(a);
		}
	}
}
