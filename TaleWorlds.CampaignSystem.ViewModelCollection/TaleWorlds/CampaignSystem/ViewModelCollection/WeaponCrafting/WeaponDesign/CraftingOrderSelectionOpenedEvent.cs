using System;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.WeaponDesign
{
	// Token: 0x0200010E RID: 270
	public class CraftingOrderSelectionOpenedEvent : EventBase
	{
		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x0005BA10 File Offset: 0x00059C10
		// (set) Token: 0x060017DA RID: 6106 RVA: 0x0005BA18 File Offset: 0x00059C18
		public bool IsOpen { get; private set; }

		// Token: 0x060017DB RID: 6107 RVA: 0x0005BA21 File Offset: 0x00059C21
		public CraftingOrderSelectionOpenedEvent(bool isOpen)
		{
			this.IsOpen = isOpen;
		}
	}
}
