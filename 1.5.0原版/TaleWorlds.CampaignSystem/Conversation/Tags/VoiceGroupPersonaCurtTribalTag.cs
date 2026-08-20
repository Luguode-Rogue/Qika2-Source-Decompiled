using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200029F RID: 671
	public class VoiceGroupPersonaCurtTribalTag : ConversationTag
	{
		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060024A3 RID: 9379 RVA: 0x0009EF20 File Offset: 0x0009D120
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaCurtTribalTag";
			}
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x0009EF27 File Offset: 0x0009D127
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaCurt && ConversationTagHelper.TribalVoiceGroup(character);
		}

		// Token: 0x04000AE4 RID: 2788
		public const string Id = "VoiceGroupPersonaCurtTribalTag";
	}
}
