using System;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Inventory
{
	// Token: 0x0200009D RID: 157
	public class InventoryItemInspectedEvent : EventBase
	{
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0003E1ED File Offset: 0x0003C3ED
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x0003E1F5 File Offset: 0x0003C3F5
		public ItemRosterElement Item { get; private set; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0003E1FE File Offset: 0x0003C3FE
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x0003E206 File Offset: 0x0003C406
		public InventoryLogic.InventorySide ItemSide { get; private set; }

		// Token: 0x06000ECE RID: 3790 RVA: 0x0003E20F File Offset: 0x0003C40F
		public InventoryItemInspectedEvent(ItemRosterElement item, InventoryLogic.InventorySide itemSide)
		{
			this.ItemSide = itemSide;
			this.Item = item;
		}
	}
}
