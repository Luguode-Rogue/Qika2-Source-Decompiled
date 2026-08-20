using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200024F RID: 591
	public class OutlawSympathyTag : ConversationTag
	{
		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x0009DD7B File Offset: 0x0009BF7B
		public override string StringId
		{
			get
			{
				return "OutlawSympathyTag";
			}
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x0009DD82 File Offset: 0x0009BF82
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.IsWanderer && character.HeroObject.GetTraitLevel(DefaultTraits.RogueSkills) > 0;
		}

		// Token: 0x04000A93 RID: 2707
		public const string Id = "OutlawSympathyTag";
	}
}
