using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200028F RID: 655
	public class DeviousTag : ConversationTag
	{
		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002473 RID: 9331 RVA: 0x0009EBF9 File Offset: 0x0009CDF9
		public override string StringId
		{
			get
			{
				return "DeviousTag";
			}
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x0009EC00 File Offset: 0x0009CE00
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Honor) < 0;
		}

		// Token: 0x04000AD4 RID: 2772
		public const string Id = "DeviousTag";
	}
}
