using System;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011E RID: 286
	public class NavalDLCIncidentModel : IncidentModel
	{
		// Token: 0x06001483 RID: 5251 RVA: 0x00092909 File Offset: 0x00090B09
		public override float GetIncidentTriggerGlobalProbability()
		{
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				return 0f;
			}
			return base.BaseModel.GetIncidentTriggerGlobalProbability();
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00092923 File Offset: 0x00090B23
		public override float GetIncidentTriggerProbabilityDuringSiege()
		{
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				return 0f;
			}
			return base.BaseModel.GetIncidentTriggerProbabilityDuringSiege();
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0009293D File Offset: 0x00090B3D
		public override float GetIncidentTriggerProbabilityDuringWait()
		{
			if (NavalStorylineData.IsNavalStoryLineActive())
			{
				return 0f;
			}
			return base.BaseModel.GetIncidentTriggerProbabilityDuringWait();
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x00092957 File Offset: 0x00090B57
		public override CampaignTime GetMaxGlobalCooldownTime()
		{
			return base.BaseModel.GetMaxGlobalCooldownTime();
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x00092964 File Offset: 0x00090B64
		public override CampaignTime GetMinGlobalCooldownTime()
		{
			return base.BaseModel.GetMinGlobalCooldownTime();
		}
	}
}
