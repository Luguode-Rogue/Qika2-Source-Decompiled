using System;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000427 RID: 1063
	public interface IParleyCampaignBehavior
	{
		// Token: 0x06004372 RID: 17266
		PartyBase GetParleyedParty();

		// Token: 0x06004373 RID: 17267
		void StartParley(PartyBase partyBase);
	}
}
