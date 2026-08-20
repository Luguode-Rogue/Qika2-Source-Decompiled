using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200029E RID: 670
	public class VoiceGroupPersonaEarnestLowerTag : ConversationTag
	{
		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x060024A0 RID: 9376 RVA: 0x0009EEFA File Offset: 0x0009D0FA
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaEarnestLowerTag";
			}
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x0009EF01 File Offset: 0x0009D101
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaEarnest && ConversationTagHelper.UsesLowRegister(character);
		}

		// Token: 0x04000AE3 RID: 2787
		public const string Id = "VoiceGroupPersonaEarnestLowerTag";
	}
}
