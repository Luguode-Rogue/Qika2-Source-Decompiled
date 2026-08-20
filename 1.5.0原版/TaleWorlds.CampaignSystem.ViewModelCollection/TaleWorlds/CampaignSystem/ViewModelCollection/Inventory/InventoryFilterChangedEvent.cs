using System;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Inventory
{
	// Token: 0x0200009C RID: 156
	public class InventoryFilterChangedEvent : EventBase
	{
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x0003E1CD File Offset: 0x0003C3CD
		// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x0003E1D5 File Offset: 0x0003C3D5
		public SPInventoryVM.Filters NewFilter { get; private set; }

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0003E1DE File Offset: 0x0003C3DE
		public InventoryFilterChangedEvent(SPInventoryVM.Filters newFilter)
		{
			this.NewFilter = newFilter;
		}
	}
}
