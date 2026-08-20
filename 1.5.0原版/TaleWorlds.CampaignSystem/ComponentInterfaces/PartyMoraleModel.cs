using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001AD RID: 429
	public abstract class PartyMoraleModel : MBGameModel<PartyMoraleModel>
	{
		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001D5B RID: 7515
		public abstract float HighMoraleValue { get; }

		// Token: 0x06001D5C RID: 7516
		public abstract int GetDailyStarvationMoralePenalty(PartyBase party);

		// Token: 0x06001D5D RID: 7517
		public abstract int GetDailyNoWageMoralePenalty(MobileParty party);

		// Token: 0x06001D5E RID: 7518
		public abstract float GetStandardBaseMorale(PartyBase party);

		// Token: 0x06001D5F RID: 7519
		public abstract float GetVictoryMoraleChange(PartyBase party);

		// Token: 0x06001D60 RID: 7520
		public abstract float GetDefeatMoraleChange(PartyBase party);

		// Token: 0x06001D61 RID: 7521
		public abstract ExplainedNumber GetEffectivePartyMorale(MobileParty party, bool includeDescription = false);
	}
}
