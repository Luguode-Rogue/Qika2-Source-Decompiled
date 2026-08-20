using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x020002A5 RID: 677
	public class VoiceGroupPersonaSoftspokenTribalTag : ConversationTag
	{
		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060024B5 RID: 9397 RVA: 0x0009F004 File Offset: 0x0009D204
		public override string StringId
		{
			get
			{
				return "VoiceGroupPersonaSoftspokenTribalTag";
			}
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x0009F00B File Offset: 0x0009D20B
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.GetPersona() == DefaultTraits.PersonaSoftspoken && ConversationTagHelper.TribalVoiceGroup(character);
		}

		// Token: 0x04000AEA RID: 2794
		public const string Id = "VoiceGroupPersonaSoftspokenTribalTag";
	}
}
