using System;
using TaleWorlds.Library.EventSystem;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.Events
{
	// Token: 0x020000C7 RID: 199
	public class SettlementOverlayLeaveCharacterPermissionEvent : EventBase
	{
		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x0004E7EF File Offset: 0x0004C9EF
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x0004E7F7 File Offset: 0x0004C9F7
		public Action<bool, TextObject> IsLeaveAvailable { get; private set; }

		// Token: 0x06001355 RID: 4949 RVA: 0x0004E800 File Offset: 0x0004CA00
		public SettlementOverlayLeaveCharacterPermissionEvent(Action<bool, TextObject> isLeaveAvailable)
		{
			this.IsLeaveAvailable = isLeaveAvailable;
		}
	}
}
