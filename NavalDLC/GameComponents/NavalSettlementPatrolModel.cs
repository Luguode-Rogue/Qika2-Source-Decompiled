using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000147 RID: 327
	public class NavalSettlementPatrolModel : SettlementPatrolModel
	{
		// Token: 0x060015D3 RID: 5587 RVA: 0x00099054 File Offset: 0x00097254
		public override bool CanSettlementHavePatrolParties(Settlement settlement, bool naval)
		{
			if (naval)
			{
				return settlement.OwnerClan != null && !settlement.OwnerClan.IsRebelClan && settlement.IsTown && settlement.HasPort && settlement.OwnerClan.Kingdom != null && this.HasCoastalEdict(settlement.OwnerClan.Kingdom);
			}
			return base.BaseModel.CanSettlementHavePatrolParties(settlement, naval);
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x000990B7 File Offset: 0x000972B7
		public override PartyTemplateObject GetPartyTemplateForPatrolParty(Settlement settlement, bool naval)
		{
			if (naval)
			{
				return settlement.OwnerClan.Culture.SettlementPatrolPartyTemplateNaval;
			}
			return base.BaseModel.GetPartyTemplateForPatrolParty(settlement, naval);
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x000990DC File Offset: 0x000972DC
		public override CampaignTime GetPatrolPartySpawnDuration(Settlement settlement, bool naval)
		{
			if (naval)
			{
				return CampaignTime.Days(settlement.RandomFloatWithSeed((uint)CampaignTime.Now.ElapsedMillisecondsUntilNow, 5f, 7f));
			}
			return base.BaseModel.GetPatrolPartySpawnDuration(settlement, naval);
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x0009911D File Offset: 0x0009731D
		private bool HasCoastalEdict(Kingdom kingdom)
		{
			return kingdom.HasPolicy(NavalPolicies.CoastalGuardEdict);
		}
	}
}
