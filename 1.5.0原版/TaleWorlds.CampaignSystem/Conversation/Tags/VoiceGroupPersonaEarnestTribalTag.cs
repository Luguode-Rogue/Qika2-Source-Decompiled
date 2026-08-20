using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200029C RID: 668
	public class VoiceGroupPersonaEarnestTribalTag : ConversationTag
	{
		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x0600249A RID: 9370 RVA: 0x0009EEAE File Offset: 0x0009D0AE
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaEarnestTribalTag";
			}
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x0009EEB5 File Offset: 0x0009D0B5
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaEarnest && ConversationTagHelper.TribalVoiceGroup(character);
		}

		// Token: 0x04000AE1 RID: 2785
		public const string Id = "VoiceGroupPersonaEarnestTribalTag";
	}
}
