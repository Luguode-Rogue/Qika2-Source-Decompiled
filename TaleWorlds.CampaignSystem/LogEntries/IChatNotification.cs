using System;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.LogEntries
{
	// Token: 0x02000367 RID: 871
	public interface IChatNotification
	{
		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x060033F7 RID: 13303
		bool IsVisibleNotification { get; }

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x060033F8 RID: 13304
		ChatNotificationType NotificationType { get; }

		// Token: 0x060033F9 RID: 13305
		TextObject GetNotificationText();
	}
}
