using System;

namespace TaleWorlds.CampaignSystem.Conversation
{
	// Token: 0x0200023C RID: 572
	public static class CampaignMapConversation
	{
		// Token: 0x060022E5 RID: 8933 RVA: 0x0009A6D2 File Offset: 0x000988D2
		public static void OpenConversation(ConversationCharacterData playerCharacterData, ConversationCharacterData conversationPartnerData)
		{
			Campaign.Current.ConversationManager.OpenMapConversation(playerCharacterData, conversationPartnerData);
		}
	}
}
