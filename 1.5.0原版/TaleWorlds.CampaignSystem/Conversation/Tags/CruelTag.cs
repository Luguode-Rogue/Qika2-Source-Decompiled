using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200028B RID: 651
	public class CruelTag : ConversationTag
	{
		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x0009EB41 File Offset: 0x0009CD41
		public override string StringId
		{
			get
			{
				return "CruelTag";
			}
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x0009EB48 File Offset: 0x0009CD48
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.Mercy) < 0;
		}

		// Token: 0x04000AD0 RID: 2768
		public const string Id = "CruelTag";
	}
}
