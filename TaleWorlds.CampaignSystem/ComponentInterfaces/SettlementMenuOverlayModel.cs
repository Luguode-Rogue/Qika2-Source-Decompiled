using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001D0 RID: 464
	public abstract class SettlementMenuOverlayModel : MBGameModel<SettlementMenuOverlayModel>
	{
		// Token: 0x06001EA6 RID: 7846
		public abstract Dictionary<Hero, bool> GetOverlayHeroes();
	}
}
