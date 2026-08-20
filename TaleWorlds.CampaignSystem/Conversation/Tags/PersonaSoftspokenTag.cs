using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200029B RID: 667
	public class PersonaSoftspokenTag : ConversationTag
	{
		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x0009EE86 File Offset: 0x0009D086
		public override string StringId
		{
			get
			{
				return "PersonaSoftspokenTag";
			}
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x0009EE8D File Offset: 0x0009D08D
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.GetPersona() == DefaultTraits.PersonaSoftspoken;
		}

		// Token: 0x04000AE0 RID: 2784
		public const string Id = "PersonaSoftspokenTag";
	}
}
