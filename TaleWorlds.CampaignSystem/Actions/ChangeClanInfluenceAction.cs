using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004BE RID: 1214
	public static class ChangeClanInfluenceAction
	{
		// Token: 0x06004D08 RID: 19720 RVA: 0x00185659 File Offset: 0x00183859
		private static void ApplyInternal(Clan clan, float amount)
		{
			clan.Influence += amount;
			CampaignEventDispatcher.Instance.OnClanInfluenceChanged(clan, amount);
		}

		// Token: 0x06004D09 RID: 19721 RVA: 0x00185675 File Offset: 0x00183875
		public static void Apply(Clan clan, float amount)
		{
			ChangeClanInfluenceAction.ApplyInternal(clan, amount);
		}
	}
}
