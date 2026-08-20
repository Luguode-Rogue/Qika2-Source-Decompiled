using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200020B RID: 523
	public abstract class ClanMemberPartyRoleModel : MBGameModel<ClanMemberPartyRoleModel>
	{
		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06002052 RID: 8274
		public abstract int MaximumPartyRoleAssignmentCount { get; }

		// Token: 0x06002053 RID: 8275
		public abstract IEnumerable<PartyRole> GetAssignablePartyRoles();

		// Token: 0x06002054 RID: 8276
		public abstract SkillObject GetRelevantSkillForPartyRole(PartyRole role);

		// Token: 0x06002055 RID: 8277
		public abstract bool IsHeroAssignableForPartyRole(Hero hero, PartyRole role, MobileParty party);

		// Token: 0x06002056 RID: 8278
		public abstract bool DoesHeroHaveEnoughSkillForPartyRole(Hero hero, PartyRole role, MobileParty party);

		// Token: 0x06002057 RID: 8279
		public abstract bool IsHeroAssignableForPartyRoleInParty(PartyRole role, Hero hero, MobileParty party);
	}
}
