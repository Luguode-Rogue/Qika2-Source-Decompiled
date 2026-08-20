using System;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000429 RID: 1065
	public interface IRetrainOutlawPartyMembersCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x06004375 RID: 17269
		int GetRetrainedNumber(CharacterObject character);

		// Token: 0x06004376 RID: 17270
		void SetRetrainedNumber(CharacterObject character, int number);
	}
}
