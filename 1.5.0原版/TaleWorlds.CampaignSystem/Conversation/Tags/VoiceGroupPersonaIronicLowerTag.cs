using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A4 RID: 676
	public class VoiceGroupPersonaIronicLowerTag : ConversationTag
	{
		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060024B2 RID: 9394 RVA: 0x0009EFDE File Offset: 0x0009D1DE
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaIronicLowerTag";
			}
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x0009EFE5 File Offset: 0x0009D1E5
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaIronic && ConversationTagHelper.UsesLowRegister(character);
		}

		// Token: 0x04000AE9 RID: 2793
		public const string Id = "VoiceGroupPersonaIronicLowerTag";
	}
}
