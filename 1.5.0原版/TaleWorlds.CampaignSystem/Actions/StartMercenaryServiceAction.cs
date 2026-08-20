using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004F1 RID: 1265
	public static class StartMercenaryServiceAction
	{
		// Token: 0x06004DF0 RID: 19952 RVA: 0x0018A658 File Offset: 0x00188858
		private static void ApplyStart(Clan clan, Kingdom kingdom, int awardMultiplier, StartMercenaryServiceAction.StartMercenaryServiceActionDetails details)
		{
			if (clan.IsUnderMercenaryService)
			{
				EndMercenaryServiceAction.EndByLeavingKingdom(clan);
			}
			clan.MercenaryAwardMultiplier = awardMultiplier;
			clan.Kingdom = kingdom;
			clan.StartMercenaryService();
			if (clan == Clan.PlayerClan)
			{
				Campaign.Current.KingdomManager.PlayerMercenaryServiceNextRenewalDay = Campaign.CurrentTime + 30f * (float)CampaignTime.HoursInDay;
			}
			CampaignEventDispatcher.Instance.OnMercenaryServiceStarted(clan, details);
		}

		// Token: 0x06004DF1 RID: 19953 RVA: 0x0018A6BC File Offset: 0x001888BC
		public static void ApplyByDefault(Clan clan, Kingdom kingdom, int awardMultiplier)
		{
			StartMercenaryServiceAction.ApplyStart(clan, kingdom, awardMultiplier, StartMercenaryServiceAction.StartMercenaryServiceActionDetails.ApplyByDefault);
		}

		// Token: 0x020008F2 RID: 2290
		public enum StartMercenaryServiceActionDetails
		{
			// Token: 0x040026BE RID: 9918
			ApplyByDefault
		}
	}
}
