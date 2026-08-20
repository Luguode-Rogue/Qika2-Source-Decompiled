using System;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia
{
	// Token: 0x020000CA RID: 202
	public class EncyclopediaPageChangedEvent : EventBase
	{
		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0004E817 File Offset: 0x0004CA17
		// (set) Token: 0x06001358 RID: 4952 RVA: 0x0004E81F File Offset: 0x0004CA1F
		public EncyclopediaPages NewPage { get; private set; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x0004E828 File Offset: 0x0004CA28
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x0004E830 File Offset: 0x0004CA30
		public bool NewPageHasHiddenInformation { get; private set; }

		// Token: 0x0600135B RID: 4955 RVA: 0x0004E839 File Offset: 0x0004CA39
		public EncyclopediaPageChangedEvent(EncyclopediaPages newPage, bool hasHiddenInformation = false)
		{
			this.NewPage = newPage;
			this.NewPageHasHiddenInformation = hasHiddenInformation;
		}
	}
}
