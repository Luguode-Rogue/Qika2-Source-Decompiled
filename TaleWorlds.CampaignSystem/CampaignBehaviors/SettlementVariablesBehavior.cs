using System;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000462 RID: 1122
	public class SettlementVariablesBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004892 RID: 18578 RVA: 0x001696B0 File Offset: 0x001678B0
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.HourlyTickSettlement));
		}

		// Token: 0x06004893 RID: 18579 RVA: 0x001696C9 File Offset: 0x001678C9
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004894 RID: 18580 RVA: 0x001696CC File Offset: 0x001678CC
		private void HourlyTickSettlement(Settlement settlement)
		{
			if (settlement.LastAttackerParty != null && settlement.Party.MapEvent == null && settlement.Party.SiegeEvent == null && settlement.LastThreatTime.ElapsedDaysUntilNow > this._resetLastAttackerPartyAsDays)
			{
				settlement.LastAttackerParty = null;
			}
		}

		// Token: 0x04001479 RID: 5241
		private float _resetLastAttackerPartyAsDays = 1f;
	}
}
