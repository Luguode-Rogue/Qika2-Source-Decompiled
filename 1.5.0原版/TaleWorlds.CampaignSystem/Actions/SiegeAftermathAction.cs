using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004EF RID: 1263
	public static class SiegeAftermathAction
	{
		// Token: 0x06004DE8 RID: 19944 RVA: 0x0018A224 File Offset: 0x00188424
		private static void ApplyInternal(MobileParty attackerParty, Settlement settlement, SiegeAftermathAction.SiegeAftermath aftermathType, Clan previousSettlementOwner, Dictionary<MobileParty, float> partyContributions)
		{
			CampaignEventDispatcher.Instance.OnSiegeAftermathApplied(attackerParty, settlement, aftermathType, previousSettlementOwner, partyContributions);
		}

		// Token: 0x06004DE9 RID: 19945 RVA: 0x0018A236 File Offset: 0x00188436
		public static void ApplyAftermath(MobileParty attackerParty, Settlement settlement, SiegeAftermathAction.SiegeAftermath aftermathType, Clan previousSettlementOwner, Dictionary<MobileParty, float> partyContributions)
		{
			SiegeAftermathAction.ApplyInternal(attackerParty, settlement, aftermathType, previousSettlementOwner, partyContributions);
		}

		// Token: 0x020008F0 RID: 2288
		public enum SiegeAftermath
		{
			// Token: 0x040026B8 RID: 9912
			Devastate,
			// Token: 0x040026B9 RID: 9913
			Pillage,
			// Token: 0x040026BA RID: 9914
			ShowMercy
		}
	}
}
