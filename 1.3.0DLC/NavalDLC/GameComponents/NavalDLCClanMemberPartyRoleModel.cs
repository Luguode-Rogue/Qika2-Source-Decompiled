using System;
using System.Collections.Generic;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000115 RID: 277
	public class NavalDLCClanMemberPartyRoleModel : ClanMemberPartyRoleModel
	{
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x00090F43 File Offset: 0x0008F143
		public override int MaximumPartyRoleAssignmentCount
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x00090F46 File Offset: 0x0008F146
		public override IEnumerable<PartyRole> GetAssignablePartyRoles()
		{
			yield return PartyRole.Quartermaster;
			yield return PartyRole.Scout;
			yield return PartyRole.Surgeon;
			yield return PartyRole.Engineer;
			yield return PartyRole.FirstMate;
			yield return PartyRole.Navigator;
			yield break;
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x00090F4F File Offset: 0x0008F14F
		public override SkillObject GetRelevantSkillForPartyRole(PartyRole role)
		{
			if (role == PartyRole.FirstMate)
			{
				return NavalSkills.Boatswain;
			}
			if (role == PartyRole.Navigator)
			{
				return NavalSkills.Shipmaster;
			}
			return base.BaseModel.GetRelevantSkillForPartyRole(role);
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x00090F73 File Offset: 0x0008F173
		public override bool IsHeroAssignableForPartyRole(Hero hero, PartyRole role, MobileParty party)
		{
			return base.BaseModel.IsHeroAssignableForPartyRole(hero, role, party);
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x00090F84 File Offset: 0x0008F184
		public override bool DoesHeroHaveEnoughSkillForPartyRole(Hero hero, PartyRole role, MobileParty party)
		{
			if (party.GetHeroPartyRoles(hero).Contains(role))
			{
				return true;
			}
			if (role == PartyRole.FirstMate || role == PartyRole.Navigator)
			{
				return Campaign.Current.Models.ClanMemberPartyRoleModel.IsHeroAssignableForPartyRoleInParty(role, hero, party);
			}
			return base.BaseModel.DoesHeroHaveEnoughSkillForPartyRole(hero, role, party);
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x00090FD2 File Offset: 0x0008F1D2
		public override bool IsHeroAssignableForPartyRoleInParty(PartyRole role, Hero hero, MobileParty party)
		{
			return base.BaseModel.IsHeroAssignableForPartyRoleInParty(role, hero, party);
		}
	}
}
