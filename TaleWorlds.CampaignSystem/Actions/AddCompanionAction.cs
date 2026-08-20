using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004B6 RID: 1206
	public static class AddCompanionAction
	{
		// Token: 0x06004CEE RID: 19694 RVA: 0x00184939 File Offset: 0x00182B39
		private static void ApplyInternal(Clan clan, Hero companion)
		{
			if (companion.CompanionOf != null)
			{
				RemoveCompanionAction.ApplyByFire(companion.CompanionOf, companion);
			}
			companion.CompanionOf = clan;
			CampaignEventDispatcher.Instance.OnNewCompanionAdded(companion);
		}

		// Token: 0x06004CEF RID: 19695 RVA: 0x00184961 File Offset: 0x00182B61
		public static void Apply(Clan clan, Hero companion)
		{
			AddCompanionAction.ApplyInternal(clan, companion);
		}
	}
}
