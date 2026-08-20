using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000271 RID: 625
	public class MetBeforeTag : ConversationTag
	{
		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x0009E5F8 File Offset: 0x0009C7F8
		public override string StringId
		{
			get
			{
				return "MetBeforeTag";
			}
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x0009E5FF File Offset: 0x0009C7FF
		public override bool IsApplicableTo(CharacterObject character)
		{
			return !Campaign.Current.ConversationManager.CurrentConversationIsFirst;
		}

		// Token: 0x04000AB5 RID: 2741
		public const string Id = "MetBeforeTag";
	}
}
