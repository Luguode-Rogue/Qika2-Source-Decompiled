using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A7 RID: 679
	public class VoiceGroupPersonaSoftspokenLowerTag : ConversationTag
	{
		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x0009F050 File Offset: 0x0009D250
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaSoftspokenLowerTag";
			}
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x0009F057 File Offset: 0x0009D257
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaSoftspoken && ConversationTagHelper.UsesLowRegister(character);
		}

		// Token: 0x04000AEC RID: 2796
		public const string Id = "VoiceGroupPersonaSoftspokenLowerTag";
	}
}
