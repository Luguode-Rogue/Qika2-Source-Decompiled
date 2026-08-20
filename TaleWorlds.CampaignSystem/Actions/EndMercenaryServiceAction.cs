using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004D7 RID: 1239
	public static class EndMercenaryServiceAction
	{
		// Token: 0x06004D80 RID: 19840 RVA: 0x001877B2 File Offset: 0x001859B2
		private static void Apply(Clan clan, EndMercenaryServiceAction.EndMercenaryServiceActionDetails details)
		{
			clan.EndMercenaryService(details == EndMercenaryServiceAction.EndMercenaryServiceActionDetails.ApplyByLeavingKingdom);
			CampaignEventDispatcher.Instance.OnMercenaryServiceEnded(clan, details);
		}

		// Token: 0x06004D81 RID: 19841 RVA: 0x001877CA File Offset: 0x001859CA
		public static void EndByDefault(Clan clan)
		{
			EndMercenaryServiceAction.Apply(clan, EndMercenaryServiceAction.EndMercenaryServiceActionDetails.ApplyByDefault);
		}

		// Token: 0x06004D82 RID: 19842 RVA: 0x001877D3 File Offset: 0x001859D3
		public static void EndByLeavingKingdom(Clan clan)
		{
			EndMercenaryServiceAction.Apply(clan, EndMercenaryServiceAction.EndMercenaryServiceActionDetails.ApplyByLeavingKingdom);
		}

		// Token: 0x06004D83 RID: 19843 RVA: 0x001877DC File Offset: 0x001859DC
		public static void EndByBecomingVassal(Clan clan)
		{
			EndMercenaryServiceAction.Apply(clan, EndMercenaryServiceAction.EndMercenaryServiceActionDetails.ApplyByBecomingVassal);
		}

		// Token: 0x020008E3 RID: 2275
		public enum EndMercenaryServiceActionDetails
		{
			// Token: 0x04002678 RID: 9848
			ApplyByDefault,
			// Token: 0x04002679 RID: 9849
			ApplyByLeavingKingdom,
			// Token: 0x0400267A RID: 9850
			ApplyByBecomingVassal
		}
	}
}
