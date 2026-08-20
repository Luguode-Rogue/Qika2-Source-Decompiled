using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000298 RID: 664
	public class PersonaEarnestTag : ConversationTag
	{
		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x0600248E RID: 9358 RVA: 0x0009EE0E File Offset: 0x0009D00E
		public override string StringId
		{
			get
			{
				return "PersonaEarnestTag";
			}
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x0009EE15 File Offset: 0x0009D015
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.GetPersona() == DefaultTraits.PersonaEarnest;
		}

		// Token: 0x04000ADD RID: 2781
		public const string Id = "PersonaEarnestTag";
	}
}
