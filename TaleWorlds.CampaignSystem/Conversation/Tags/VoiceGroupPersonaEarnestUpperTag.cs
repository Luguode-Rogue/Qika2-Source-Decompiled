using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200029D RID: 669
	public class VoiceGroupPersonaEarnestUpperTag : ConversationTag
	{
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x0600249D RID: 9373 RVA: 0x0009EED4 File Offset: 0x0009D0D4
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaEarnestUpperTag";
			}
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x0009EEDB File Offset: 0x0009D0DB
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaEarnest && ConversationTagHelper.UsesHighRegister(character);
		}

		// Token: 0x04000AE2 RID: 2786
		public const string Id = "VoiceGroupPersonaEarnestUpperTag";
	}
}
