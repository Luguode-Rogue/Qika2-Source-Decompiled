using System;
using TaleWorlds.Core;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.CampaignSystem.Inventory
{
	// Token: 0x020000E1 RID: 225
	public class InventoryTransferItemEvent : EventBase
	{
		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001593 RID: 5523 RVA: 0x00064335 File Offset: 0x00062535
		// (set) Token: 0x06001594 RID: 5524 RVA: 0x0006433D File Offset: 0x0006253D
		public ItemObject Item { get; private set; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001595 RID: 5525 RVA: 0x00064346 File Offset: 0x00062546
		// (set) Token: 0x06001596 RID: 5526 RVA: 0x0006434E File Offset: 0x0006254E
		public bool IsBuyForPlayer { get; private set; }

		// Token: 0x06001597 RID: 5527 RVA: 0x00064357 File Offset: 0x00062557
		public InventoryTransferItemEvent(ItemObject item, bool isBuyForPlayer)
		{
			this.Item = item;
			this.IsBuyForPlayer = isBuyForPlayer;
		}
	}
}
