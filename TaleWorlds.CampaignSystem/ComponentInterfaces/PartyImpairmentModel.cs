using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001B6 RID: 438
	public abstract class PartyImpairmentModel : MBGameModel<PartyImpairmentModel>
	{
		// Token: 0x06001DD2 RID: 7634
		public abstract ExplainedNumber GetDisorganizedStateDuration(MobileParty party);

		// Token: 0x06001DD3 RID: 7635
		public abstract float GetVulnerabilityStateDuration(PartyBase party);

		// Token: 0x06001DD4 RID: 7636
		public abstract float GetSiegeExpectedVulnerabilityTime();

		// Token: 0x06001DD5 RID: 7637
		public abstract bool CanGetDisorganized(PartyBase partyBase);
	}
}
