using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004E2 RID: 1250
	public static class LiftSiegeAction
	{
		// Token: 0x06004DB9 RID: 19897 RVA: 0x00188D77 File Offset: 0x00186F77
		private static void ApplyInternal(MobileParty side1Party, Settlement settlement)
		{
			settlement.SiegeEvent.BesiegerCamp.RemoveAllSiegeParties();
		}

		// Token: 0x06004DBA RID: 19898 RVA: 0x00188D89 File Offset: 0x00186F89
		public static void GetGameAction(MobileParty side1Party)
		{
			LiftSiegeAction.ApplyInternal(side1Party, side1Party.BesiegedSettlement);
		}
	}
}
