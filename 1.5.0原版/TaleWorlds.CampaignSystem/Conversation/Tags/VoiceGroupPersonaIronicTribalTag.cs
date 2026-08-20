using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A2 RID: 674
	public class VoiceGroupPersonaIronicTribalTag : ConversationTag
	{
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060024AC RID: 9388 RVA: 0x0009EF92 File Offset: 0x0009D192
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaIronicTribalTag";
			}
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x0009EF99 File Offset: 0x0009D199
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaIronic && ConversationTagHelper.TribalVoiceGroup(character);
		}

		// Token: 0x04000AE7 RID: 2791
		public const string Id = "VoiceGroupPersonaIronicTribalTag";
	}
}
