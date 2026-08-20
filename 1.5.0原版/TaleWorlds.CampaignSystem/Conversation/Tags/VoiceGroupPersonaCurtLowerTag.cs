using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A1 RID: 673
	public class VoiceGroupPersonaCurtLowerTag : ConversationTag
	{
		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x060024A9 RID: 9385 RVA: 0x0009EF6C File Offset: 0x0009D16C
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaCurtLowerTag";
			}
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x0009EF73 File Offset: 0x0009D173
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaCurt && ConversationTagHelper.UsesLowRegister(character);
		}

		// Token: 0x04000AE6 RID: 2790
		public const string Id = "VoiceGroupPersonaCurtLowerTag";
	}
}
