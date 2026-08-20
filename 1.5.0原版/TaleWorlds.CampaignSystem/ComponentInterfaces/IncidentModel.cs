using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000209 RID: 521
	public abstract class IncidentModel : MBGameModel<IncidentModel>
	{
		// Token: 0x0600203B RID: 8251
		public abstract CampaignTime GetMinGlobalCooldownTime();

		// Token: 0x0600203C RID: 8252
		public abstract CampaignTime GetMaxGlobalCooldownTime();

		// Token: 0x0600203D RID: 8253
		public abstract float GetIncidentTriggerGlobalProbability();

		// Token: 0x0600203E RID: 8254
		public abstract float GetIncidentTriggerProbabilityDuringSiege();

		// Token: 0x0600203F RID: 8255
		public abstract float GetIncidentTriggerProbabilityDuringWait();
	}
}
