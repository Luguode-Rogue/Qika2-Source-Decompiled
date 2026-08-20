using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x02000142 RID: 322
	public class InventoryListPanel : NavigatableListPanel
	{
		// Token: 0x060010E1 RID: 4321 RVA: 0x0002E6CC File Offset: 0x0002C8CC
		public InventoryListPanel(UIContext context) : base(context)
		{
			this._sortByTypeClickHandler = new Action<Widget>(this.OnSortByType);
			this._sortByNameClickHandler = new Action<Widget>(this.OnSortByName);
			this._sortByQuantityClickHandler = new Action<Widget>(this.OnSortByQuantity);
			this._sortByCostClickHandler = new Action<Widget>(this.OnSortByCost);
			base.ClearSelectedOnRemoval = true;
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0002E72F File Offset: 0x0002C92F
		private void OnSortByType(Widget widget)
		{
			base.RefreshChildNavigationIndices();
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0002E737 File Offset: 0x0002C937
		private void OnSortByName(Widget widget)
		{
			base.RefreshChildNavigationIndices();
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0002E73F File Offset: 0x0002C93F
		private void OnSortByQuantity(Widget widget)
		{
			base.RefreshChildNavigationIndices();
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0002E747 File Offset: 0x0002C947
		private void OnSortByCost(Widget widget)
		{
			base.RefreshChildNavigationIndices();
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x0002E74F File Offset: 0x0002C94F
		// (set) Token: 0x060010E7 RID: 4327 RVA: 0x0002E758 File Offset: 0x0002C958
		[Editor(false)]
		public ButtonWidget SortByTypeBtn
		{
			get
			{
				return this._sortByTypeBtn;
			}
			set
			{
				if (this._sortByTypeBtn != value)
				{
					if (this._sortByTypeBtn != null)
					{
						this._sortByTypeBtn.ClickEventHandlers.Remove(this._sortByTypeClickHandler);
					}
					this._sortByTypeBtn = value;
					if (this._sortByTypeBtn != null)
					{
						this._sortByTypeBtn.ClickEventHandlers.Add(this._sortByTypeClickHandler);
					}
					base.OnPropertyChanged<ButtonWidget>(value, "SortByTypeBtn");
				}
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0002E7BE File Offset: 0x0002C9BE
		// (set) Token: 0x060010E9 RID: 4329 RVA: 0x0002E7C8 File Offset: 0x0002C9C8
		[Editor(false)]
		public ButtonWidget SortByNameBtn
		{
			get
			{
				return this._sortByNameBtn;
			}
			set
			{
				if (this._sortByNameBtn != value)
				{
					if (this._sortByNameBtn != null)
					{
						this._sortByNameBtn.ClickEventHandlers.Remove(this._sortByNameClickHandler);
					}
					this._sortByNameBtn = value;
					if (this._sortByNameBtn != null)
					{
						this._sortByNameBtn.ClickEventHandlers.Add(this._sortByNameClickHandler);
					}
					base.OnPropertyChanged<ButtonWidget>(value, "SortByNameBtn");
				}
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0002E82E File Offset: 0x0002CA2E
		// (set) Token: 0x060010EB RID: 4331 RVA: 0x0002E838 File Offset: 0x0002CA38
		[Editor(false)]
		public ButtonWidget SortByQuantityBtn
		{
			get
			{
				return this._sortByQuantityBtn;
			}
			set
			{
				if (this._sortByQuantityBtn != value)
				{
					if (this._sortByQuantityBtn != null)
					{
						this._sortByQuantityBtn.ClickEventHandlers.Remove(this._sortByQuantityClickHandler);
					}
					this._sortByQuantityBtn = value;
					if (this._sortByQuantityBtn != null)
					{
						this._sortByQuantityBtn.ClickEventHandlers.Add(this._sortByQuantityClickHandler);
					}
					base.OnPropertyChanged<ButtonWidget>(value, "SortByQuantityBtn");
				}
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0002E89E File Offset: 0x0002CA9E
		// (set) Token: 0x060010ED RID: 4333 RVA: 0x0002E8A8 File Offset: 0x0002CAA8
		[Editor(false)]
		public ButtonWidget SortByCostBtn
		{
			get
			{
				return this._sortByCostBtn;
			}
			set
			{
				if (this._sortByCostBtn != value)
				{
					if (this._sortByCostBtn != null)
					{
						this._sortByCostBtn.ClickEventHandlers.Remove(this._sortByCostClickHandler);
					}
					this._sortByCostBtn = value;
					if (this._sortByCostBtn != null)
					{
						this._sortByCostBtn.ClickEventHandlers.Remove(this._sortByCostClickHandler);
					}
					base.OnPropertyChanged<ButtonWidget>(value, "SortByCostBtn");
				}
			}
		}

		// Token: 0x0400079B RID: 1947
		private Action<Widget> _sortByTypeClickHandler;

		// Token: 0x0400079C RID: 1948
		private Action<Widget> _sortByNameClickHandler;

		// Token: 0x0400079D RID: 1949
		private Action<Widget> _sortByQuantityClickHandler;

		// Token: 0x0400079E RID: 1950
		private Action<Widget> _sortByCostClickHandler;

		// Token: 0x0400079F RID: 1951
		private ButtonWidget _sortByTypeBtn;

		// Token: 0x040007A0 RID: 1952
		private ButtonWidget _sortByNameBtn;

		// Token: 0x040007A1 RID: 1953
		private ButtonWidget _sortByQuantityBtn;

		// Token: 0x040007A2 RID: 1954
		private ButtonWidget _sortByCostBtn;
	}
}
