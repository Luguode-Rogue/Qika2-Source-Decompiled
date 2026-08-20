using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200028C RID: 652
	public class GenerosityTag : ConversationTag
	{
		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x0600246A RID: 9322 RVA: 0x0009EB6F File Offset: 0x0009CD6F
		public override string StringId
		{
			get
			{
				return "GenerosityTag";
			}
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x0009EB76 File Offset: 0x0009CD76
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Generosity) > 0;
		}

		// Token: 0x04000AD1 RID: 2769
		public const string Id = "GenerosityTag";
	}
}
