using System;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200009C RID: 156
	public struct NavigationPermissionItem
	{
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x00057CC4 File Offset: 0x00055EC4
		// (set) Token: 0x06001335 RID: 4917 RVA: 0x00057CCC File Offset: 0x00055ECC
		public bool IsAuthorized { get; private set; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x00057CD5 File Offset: 0x00055ED5
		// (set) Token: 0x06001337 RID: 4919 RVA: 0x00057CDD File Offset: 0x00055EDD
		public TextObject ReasonString { get; private set; }

		// Token: 0x06001338 RID: 4920 RVA: 0x00057CE6 File Offset: 0x00055EE6
		public NavigationPermissionItem(bool isAuthorized, TextObject reasonString)
		{
			this.IsAuthorized = isAuthorized;
			this.ReasonString = reasonString;
		}
	}
}
