using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000286 RID: 646
	public class VlandianTag : ConversationTag
	{
		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06002458 RID: 9304 RVA: 0x0009EA7B File Offset: 0x0009CC7B
		public override string StringId
		{
			get
			{
				return "VlandianTag";
			}
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x0009EA82 File Offset: 0x0009CC82
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Culture.StringId == "vlandia";
		}

		// Token: 0x04000ACB RID: 2763
		public const string Id = "VlandianTag";
	}
}
