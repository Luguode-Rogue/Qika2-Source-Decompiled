using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000297 RID: 663
	public class RogueSkillsTag : ConversationTag
	{
		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x0600248B RID: 9355 RVA: 0x0009EDE0 File Offset: 0x0009CFE0
		public override string StringId
		{
			get
			{
				return "RogueSkillsTag";
			}
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x0009EDE7 File Offset: 0x0009CFE7
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.GetTraitLevel(DefaultTraits.RogueSkills) > 0;
		}

		// Token: 0x04000ADC RID: 2780
		public const string Id = "RogueSkillsTag";
	}
}
