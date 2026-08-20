using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200029A RID: 666
	public class PersonaIronicTag : ConversationTag
	{
		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002494 RID: 9364 RVA: 0x0009EE5E File Offset: 0x0009D05E
		public override string StringId
		{
			get
			{
				return "PersonaIronicTag";
			}
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x0009EE65 File Offset: 0x0009D065
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.GetPersona() == DefaultTraits.PersonaIronic;
		}

		// Token: 0x04000ADF RID: 2783
		public const string Id = "PersonaIronicTag";
	}
}
