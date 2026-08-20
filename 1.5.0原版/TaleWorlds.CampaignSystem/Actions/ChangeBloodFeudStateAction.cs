using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004BD RID: 1213
	public static class ChangeBloodFeudStateAction
	{
		// Token: 0x06004D03 RID: 19715 RVA: 0x001855FF File Offset: 0x001837FF
		private static void ApplyInternal(Clan clan, Hero executedHero, ChangeBloodFeudStateAction.ChangeBloodFeudActionDetail detail)
		{
			clan.HasBloodFeudWithPlayer = (detail == ChangeBloodFeudStateAction.ChangeBloodFeudActionDetail.StartedByPlayerExecuteAHero || detail == ChangeBloodFeudStateAction.ChangeBloodFeudActionDetail.StartedByAIExecutePlayerRelative);
			if (detail == ChangeBloodFeudStateAction.ChangeBloodFeudActionDetail.SettledByRansomPayment)
			{
				clan.BloodFeudExecutionsDoneCount = 0;
				clan.BloodFeudExecutionsReceivedCount = 0;
			}
			CampaignEventDispatcher.Instance.OnBloodFeudStateChanged(clan, executedHero, detail);
		}

		// Token: 0x06004D04 RID: 19716 RVA: 0x00185631 File Offset: 0x00183831
		public static void StartBloodFeudWithClanByPlayerExecutingAHero(Clan clan, Hero executedHero)
		{
			ChangeBloodFeudStateAction.ApplyInternal(clan, executedHero, ChangeBloodFeudStateAction.ChangeBloodFeudActionDetail.StartedByPlayerExecuteAHero);
		}

		// Token: 0x06004D05 RID: 19717 RVA: 0x0018563B File Offset: 0x0018383B
		public static void StartBloodFeudWithClanByAIExecutingPlayerRelative(Clan clan, Hero executedHero)
		{
			ChangeBloodFeudStateAction.ApplyInternal(clan, executedHero, ChangeBloodFeudStateAction.ChangeBloodFeudActionDetail.StartedByAIExecutePlayerRelative);
		}

		// Token: 0x06004D06 RID: 19718 RVA: 0x00185645 File Offset: 0x00183845
		public static void SettleBloodFeudByRelationIncrease(Clan clan)
		{
			ChangeBloodFeudStateAction.ApplyInternal(clan, null, ChangeBloodFeudStateAction.ChangeBloodFeudActionDetail.SettledByRelationIncrease);
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x0018564F File Offset: 0x0018384F
		public static void SettleBloodFeudByRansomPayment(Clan clan)
		{
			ChangeBloodFeudStateAction.ApplyInternal(clan, null, ChangeBloodFeudStateAction.ChangeBloodFeudActionDetail.SettledByRansomPayment);
		}

		// Token: 0x020008D6 RID: 2262
		public enum ChangeBloodFeudActionDetail
		{
			// Token: 0x04002638 RID: 9784
			SettledByRelationIncrease,
			// Token: 0x04002639 RID: 9785
			SettledByRansomPayment,
			// Token: 0x0400263A RID: 9786
			StartedByPlayerExecuteAHero,
			// Token: 0x0400263B RID: 9787
			StartedByAIExecutePlayerRelative
		}
	}
}
