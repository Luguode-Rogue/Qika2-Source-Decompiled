using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200019D RID: 413
	public abstract class PartySpeedModel : MBGameModel<PartySpeedModel>
	{
		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001CF3 RID: 7411
		public abstract float BaseSpeed { get; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001CF4 RID: 7412
		public abstract float MinimumSpeed { get; }

		// Token: 0x06001CF5 RID: 7413
		public abstract ExplainedNumber CalculateBaseSpeed(MobileParty party, bool includeDescriptions = false, int additionalTroopOnFootCount = 0, int additionalTroopOnHorseCount = 0);

		// Token: 0x06001CF6 RID: 7414
		public abstract ExplainedNumber CalculateFinalSpeed(MobileParty mobileParty, ExplainedNumber finalSpeed);
	}
}
