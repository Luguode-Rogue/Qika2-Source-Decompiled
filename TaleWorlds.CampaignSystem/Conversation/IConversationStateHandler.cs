using System;

namespace TaleWorlds.CampaignSystem.Conversation
{
	// Token: 0x02000244 RID: 580
	public interface IConversationStateHandler
	{
		// Token: 0x0600236D RID: 9069
		void OnConversationInstall();

		// Token: 0x0600236E RID: 9070
		void OnConversationUninstall();

		// Token: 0x0600236F RID: 9071
		void OnConversationActivate();

		// Token: 0x06002370 RID: 9072
		void OnConversationDeactivate();

		// Token: 0x06002371 RID: 9073
		void OnConversationContinue();

		// Token: 0x06002372 RID: 9074
		void ExecuteConversationContinue();
	}
}
