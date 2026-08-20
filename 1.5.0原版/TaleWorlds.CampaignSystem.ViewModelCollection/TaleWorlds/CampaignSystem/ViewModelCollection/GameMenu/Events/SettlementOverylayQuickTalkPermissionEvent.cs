using System;
using TaleWorlds.Library.EventSystem;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Events
{
	// Token: 0x020000C6 RID: 198
	public class SettlementOverylayQuickTalkPermissionEvent : EventBase
	{
		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x0004E7C8 File Offset: 0x0004C9C8
		// (set) Token: 0x06001351 RID: 4945 RVA: 0x0004E7D0 File Offset: 0x0004C9D0
		public Action<bool, TextObject> IsTalkAvailable { get; private set; }

		// Token: 0x06001352 RID: 4946 RVA: 0x0004E7D9 File Offset: 0x0004C9D9
		public SettlementOverylayQuickTalkPermissionEvent(Hero heroToTalkTo, Action<bool, TextObject> isTalkAvailable)
		{
			this.HeroToTalkTo = heroToTalkTo;
			this.IsTalkAvailable = isTalkAvailable;
		}

		// Token: 0x040008BE RID: 2238
		public Hero HeroToTalkTo;
	}
}
