using System;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.WeaponDesign
{
	// Token: 0x0200010C RID: 268
	public class CraftingWeaponClassSelectionOpenedEvent : EventBase
	{
		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x0005B9D0 File Offset: 0x00059BD0
		// (set) Token: 0x060017D4 RID: 6100 RVA: 0x0005B9D8 File Offset: 0x00059BD8
		public bool IsOpen { get; private set; }

		// Token: 0x060017D5 RID: 6101 RVA: 0x0005B9E1 File Offset: 0x00059BE1
		public CraftingWeaponClassSelectionOpenedEvent(bool isOpen)
		{
			this.IsOpen = isOpen;
		}
	}
}
