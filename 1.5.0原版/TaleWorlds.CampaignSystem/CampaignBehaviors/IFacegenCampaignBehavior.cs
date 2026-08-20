using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200041F RID: 1055
	public interface IFacegenCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x0600433C RID: 17212
		IFaceGeneratorCustomFilter GetFaceGenFilter();
	}
}
