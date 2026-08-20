using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200028E RID: 654
	public class HonorTag : ConversationTag
	{
		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x0009EBCB File Offset: 0x0009CDCB
		public override string StringId
		{
			get
			{
				return "HonorTag";
			}
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x0009EBD2 File Offset: 0x0009CDD2
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Honor) > 0;
		}

		// Token: 0x04000AD3 RID: 2771
		public const string Id = "HonorTag";
	}
}
