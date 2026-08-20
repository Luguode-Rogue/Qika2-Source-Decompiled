using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000127 RID: 295
	public class NavalDLCPartyImpairmentModel : PartyImpairmentModel
	{
		// Token: 0x060014E5 RID: 5349 RVA: 0x00094780 File Offset: 0x00092980
		public override ExplainedNumber GetDisorganizedStateDuration(MobileParty party)
		{
			ExplainedNumber disorganizedStateDuration = base.BaseModel.GetDisorganizedStateDuration(party);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.Windborne, party, false, ref disorganizedStateDuration);
			return disorganizedStateDuration;
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x000947AA File Offset: 0x000929AA
		public override float GetVulnerabilityStateDuration(PartyBase party)
		{
			return base.BaseModel.GetVulnerabilityStateDuration(party);
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x000947B8 File Offset: 0x000929B8
		public override float GetSiegeExpectedVulnerabilityTime()
		{
			return base.BaseModel.GetSiegeExpectedVulnerabilityTime();
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x000947C5 File Offset: 0x000929C5
		public override bool CanGetDisorganized(PartyBase partyBase)
		{
			return base.BaseModel.CanGetDisorganized(partyBase);
		}
	}
}
