using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000126 RID: 294
	public class DefaultIncidentModel : IncidentModel
	{
		// Token: 0x060018CA RID: 6346 RVA: 0x0007887F File Offset: 0x00076A7F
		public override CampaignTime GetMinGlobalCooldownTime()
		{
			return CampaignTime.Days(8f);
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0007888B File Offset: 0x00076A8B
		public override CampaignTime GetMaxGlobalCooldownTime()
		{
			return CampaignTime.Days(15f);
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00078897 File Offset: 0x00076A97
		public override float GetIncidentTriggerGlobalProbability()
		{
			return 0.5f;
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x0007889E File Offset: 0x00076A9E
		public override float GetIncidentTriggerProbabilityDuringSiege()
		{
			return 0.143f;
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x000788A5 File Offset: 0x00076AA5
		public override float GetIncidentTriggerProbabilityDuringWait()
		{
			return 0.143f;
		}
	}
}
