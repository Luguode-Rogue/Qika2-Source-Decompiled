using System;

namespace TaleWorlds.CampaignSystem.BarterSystem
{
	// Token: 0x0200049D RID: 1181
	public class OtherBarterGroup : BarterGroup
	{
		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06004BB0 RID: 19376 RVA: 0x00180E2C File Offset: 0x0017F02C
		public override float AIDecisionWeight
		{
			get
			{
				return 0.25f;
			}
		}
	}
}
