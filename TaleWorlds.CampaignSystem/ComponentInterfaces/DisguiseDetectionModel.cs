using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001D2 RID: 466
	public abstract class DisguiseDetectionModel : MBGameModel<DisguiseDetectionModel>
	{
		// Token: 0x06001EB4 RID: 7860
		public abstract float CalculateDisguiseDetectionProbability(Settlement settlement);
	}
}
