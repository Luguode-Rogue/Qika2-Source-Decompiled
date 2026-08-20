using System;

namespace TaleWorlds.CampaignSystem.BarterSystem
{
	// Token: 0x0200049C RID: 1180
	public class PrisonerBarterGroup : BarterGroup
	{
		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06004BAE RID: 19374 RVA: 0x00180E1D File Offset: 0x0017F01D
		public override float AIDecisionWeight
		{
			get
			{
				return 0.7f;
			}
		}
	}
}
