using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200027A RID: 634
	public class FirstMeetingTag : ConversationTag
	{
		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x0009E866 File Offset: 0x0009CA66
		public override string StringId
		{
			get
			{
				return "FirstMeetingTag";
			}
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x0009E86D File Offset: 0x0009CA6D
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Campaign.Current.ConversationManager.CurrentConversationIsFirst;
		}

		// Token: 0x04000ABF RID: 2751
		public const string Id = "FirstMeetingTag";
	}
}
