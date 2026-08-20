using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A6 RID: 678
	public class VoiceGroupPersonaSoftspokenUpperTag : ConversationTag
	{
		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x0009F02A File Offset: 0x0009D22A
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaSoftspokenUpperTag";
			}
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x0009F031 File Offset: 0x0009D231
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaSoftspoken && ConversationTagHelper.UsesHighRegister(character);
		}

		// Token: 0x04000AEB RID: 2795
		public const string Id = "VoiceGroupPersonaSoftspokenUpperTag";
	}
}
