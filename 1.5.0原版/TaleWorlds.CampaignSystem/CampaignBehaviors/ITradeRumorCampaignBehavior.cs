using System;
using System.Collections.Generic;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200042F RID: 1071
	public interface ITradeRumorCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x060043FD RID: 17405
		IEnumerable<TradeRumor> TradeRumors { get; }
	}
}
