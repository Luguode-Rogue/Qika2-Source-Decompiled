using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200028A RID: 650
	public class MercyTag : ConversationTag
	{
		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x0009EB13 File Offset: 0x0009CD13
		public override string StringId
		{
			get
			{
				return "MercyTag";
			}
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x0009EB1A File Offset: 0x0009CD1A
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Mercy) > 0;
		}

		// Token: 0x04000ACF RID: 2767
		public const string Id = "MercyTag";
	}
}
