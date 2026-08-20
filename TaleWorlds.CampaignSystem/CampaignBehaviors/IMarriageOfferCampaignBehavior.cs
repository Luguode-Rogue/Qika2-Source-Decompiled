using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000422 RID: 1058
	public interface IMarriageOfferCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x06004341 RID: 17217
		void OnMarriageOfferedToPlayer(Hero suitor, Hero maiden);

		// Token: 0x06004342 RID: 17218
		void OnMarriageOfferCanceled(Hero suitor, Hero maiden);

		// Token: 0x06004343 RID: 17219
		MBBindingList<TextObject> GetMarriageAcceptedConsequences();

		// Token: 0x06004344 RID: 17220
		void OnMarriageOfferAcceptedOnPopUp();

		// Token: 0x06004345 RID: 17221
		void OnMarriageOfferDeclinedOnPopUp();

		// Token: 0x06004346 RID: 17222
		bool IsHeroEngaged(Hero hero);
	}
}
