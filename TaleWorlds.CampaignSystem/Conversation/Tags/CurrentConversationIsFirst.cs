using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000270 RID: 624
	public class CurrentConversationIsFirst : ConversationTag
	{
		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002416 RID: 9238 RVA: 0x0009E5D8 File Offset: 0x0009C7D8
		public override string StringId
		{
			get
			{
				return "CurrentConversationIsFirst";
			}
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x0009E5DF File Offset: 0x0009C7DF
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Campaign.Current.ConversationManager.CurrentConversationIsFirst;
		}

		// Token: 0x04000AB4 RID: 2740
		public const string Id = "CurrentConversationIsFirst";
	}
}
