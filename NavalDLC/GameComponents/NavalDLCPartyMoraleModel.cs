using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000128 RID: 296
	public class NavalDLCPartyMoraleModel : PartyMoraleModel
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x000947DB File Offset: 0x000929DB
		public override float HighMoraleValue
		{
			get
			{
				return base.BaseModel.HighMoraleValue;
			}
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x000947E8 File Offset: 0x000929E8
		public override int GetDailyStarvationMoralePenalty(PartyBase party)
		{
			return base.BaseModel.GetDailyStarvationMoralePenalty(party);
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x000947F6 File Offset: 0x000929F6
		public override int GetDailyNoWageMoralePenalty(MobileParty party)
		{
			return base.BaseModel.GetDailyNoWageMoralePenalty(party);
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x00094804 File Offset: 0x00092A04
		public override float GetStandardBaseMorale(PartyBase party)
		{
			return base.BaseModel.GetStandardBaseMorale(party);
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x00094812 File Offset: 0x00092A12
		public override float GetVictoryMoraleChange(PartyBase party)
		{
			return base.BaseModel.GetVictoryMoraleChange(party);
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x00094820 File Offset: 0x00092A20
		public override float GetDefeatMoraleChange(PartyBase party)
		{
			return base.BaseModel.GetDefeatMoraleChange(party);
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x00094830 File Offset: 0x00092A30
		public override ExplainedNumber GetEffectivePartyMorale(MobileParty party, bool includeDescription = false)
		{
			ExplainedNumber effectivePartyMorale = base.BaseModel.GetEffectivePartyMorale(party, includeDescription);
			if (party.Anchor != null && party.CurrentSettlement != null && party.CurrentSettlement.HasPort && party.Anchor.IsAtSettlement(party.CurrentSettlement))
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.EfficientCaptain, party, false, ref effectivePartyMorale);
			}
			return effectivePartyMorale;
		}
	}
}
