using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A0 RID: 672
	public class VoiceGroupPersonaCurtUpperTag : ConversationTag
	{
		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x060024A6 RID: 9382 RVA: 0x0009EF46 File Offset: 0x0009D146
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaCurtUpperTag";
			}
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x0009EF4D File Offset: 0x0009D14D
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaCurt && ConversationTagHelper.UsesHighRegister(character);
		}

		// Token: 0x04000AE5 RID: 2789
		public const string Id = "VoiceGroupPersonaCurtUpperTag";
	}
}
