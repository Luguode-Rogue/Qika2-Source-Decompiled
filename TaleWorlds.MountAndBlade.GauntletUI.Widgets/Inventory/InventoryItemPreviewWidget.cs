using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x0200013F RID: 319
	public class InventoryItemPreviewWidget : Widget
	{
		// Token: 0x0600109B RID: 4251 RVA: 0x0002DC38 File Offset: 0x0002BE38
		public InventoryItemPreviewWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x0002DC41 File Offset: 0x0002BE41
		// (set) Token: 0x0600109D RID: 4253 RVA: 0x0002DC49 File Offset: 0x0002BE49
		[Editor(false)]
		public bool IsPreviewOpen
		{
			get
			{
				return this._isPreviewOpen;
			}
			set
			{
				if (this._isPreviewOpen != value)
				{
					this._isPreviewOpen = value;
					base.IsVisible = value;
					base.OnPropertyChanged(value, "IsPreviewOpen");
				}
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x0002DC6E File Offset: 0x0002BE6E
		// (set) Token: 0x0600109F RID: 4255 RVA: 0x0002DC76 File Offset: 0x0002BE76
		[Editor(false)]
		public ItemTableauWidget ItemTableau
		{
			get
			{
				return this._itemTableau;
			}
			set
			{
				if (this._itemTableau != value)
				{
					this._itemTableau = value;
					base.OnPropertyChanged<ItemTableauWidget>(value, "ItemTableau");
				}
			}
		}

		// Token: 0x0400077C RID: 1916
		private ItemTableauWidget _itemTableau;

		// Token: 0x0400077D RID: 1917
		private bool _isPreviewOpen;
	}
}
