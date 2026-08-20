using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000287 RID: 647
	public class KhuzaitTag : ConversationTag
	{
		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x0600245B RID: 9307 RVA: 0x0009EAA1 File Offset: 0x0009CCA1
		public override string StringId
		{
			get
			{
				return "KhuzaitTag";
			}
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x0009EAA8 File Offset: 0x0009CCA8
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Culture.StringId == "khuzait";
		}

		// Token: 0x04000ACC RID: 2764
		public const string Id = "KhuzaitTag";
	}
}
