using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000116 RID: 278
	public class NavalDLCClanPoliticsModel : ClanPoliticsModel
	{
		// Token: 0x0600141F RID: 5151 RVA: 0x00090FEC File Offset: 0x0008F1EC
		public override ExplainedNumber CalculateInfluenceChange(Clan clan, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateInfluenceChange(clan, includeDescriptions);
			if (clan.Kingdom != null && !clan.IsUnderMercenaryService && clan.Kingdom.HasPolicy(NavalPolicies.NavalConjoiningStatute))
			{
				List<Ship> source = (from x in clan.AliveLords
				where x.PartyBelongedTo != null
				select x).SelectMany((Hero x) => x.PartyBelongedTo.Ships).ToList<Ship>();
				if (source.Any((Ship x) => x.ShipHull.Type == ShipHull.ShipType.Heavy))
				{
					result.Add(1f, NavalPolicies.NavalConjoiningStatute.Name, null);
				}
				else if (source.All((Ship x) => x.ShipHull.Type == ShipHull.ShipType.Light))
				{
					result.Add(-1f, NavalPolicies.NavalConjoiningStatute.Name, null);
				}
			}
			return result;
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x00091105 File Offset: 0x0008F305
		public override float CalculateSupportForPolicyInClan(Clan clan, PolicyObject policy)
		{
			return base.BaseModel.CalculateSupportForPolicyInClan(clan, policy);
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00091114 File Offset: 0x0008F314
		public override float CalculateRelationshipChangeWithSponsor(Clan clan, Clan sponsorClan)
		{
			return base.BaseModel.CalculateRelationshipChangeWithSponsor(clan, sponsorClan);
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00091123 File Offset: 0x0008F323
		public override int GetInfluenceRequiredToOverrideKingdomDecision(DecisionOutcome popularOption, DecisionOutcome overridingOption, KingdomDecision decision)
		{
			return base.BaseModel.GetInfluenceRequiredToOverrideKingdomDecision(popularOption, overridingOption, decision);
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x00091133 File Offset: 0x0008F333
		public override bool CanHeroBeGovernor(Hero hero)
		{
			return base.BaseModel.CanHeroBeGovernor(hero);
		}
	}
}
