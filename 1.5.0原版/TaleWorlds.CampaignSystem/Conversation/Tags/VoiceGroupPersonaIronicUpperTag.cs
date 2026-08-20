using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A3 RID: 675
	public class VoiceGroupPersonaIronicUpperTag : ConversationTag
	{
		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x0009EFB8 File Offset: 0x0009D1B8
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaIronicUpperTag";
			}
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x0009EFBF File Offset: 0x0009D1BF
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaIronic && ConversationTagHelper.UsesHighRegister(character);
		}

		// Token: 0x04000AE8 RID: 2792
		public const string Id = "VoiceGroupPersonaIronicUpperTag";
	}
}
