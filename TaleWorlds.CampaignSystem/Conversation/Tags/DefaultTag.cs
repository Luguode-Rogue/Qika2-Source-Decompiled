using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000249 RID: 585
	public class DefaultTag : ConversationTag
	{
		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x060023A1 RID: 9121 RVA: 0x0009DBD8 File Offset: 0x0009BDD8
		public override string StringId
		{
			get
			{
				return "DefaultTag";
			}
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x0009DBDF File Offset: 0x0009BDDF
		public override bool IsApplicableTo(CharacterObject character)
		{
			return true;
		}

		// Token: 0x04000A8D RID: 2701
		public const string Id = "DefaultTag";
	}
}
