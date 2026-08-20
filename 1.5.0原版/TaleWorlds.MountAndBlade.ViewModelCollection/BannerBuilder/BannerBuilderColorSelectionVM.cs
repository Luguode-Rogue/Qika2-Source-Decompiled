using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.BannerBuilder
{
	// Token: 0x02000086 RID: 134
	public class BannerBuilderColorSelectionVM : ViewModel
	{
		// Token: 0x06000AEA RID: 2794 RVA: 0x00026E50 File Offset: 0x00025050
		public BannerBuilderColorSelectionVM()
		{
			this.Items = new MBBindingList<BannerBuilderColorItemVM>();
			this.PopulateItems();
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00026E6C File Offset: 0x0002506C
		public void EnableWith(int selectedColorID, Action<BannerBuilderColorItemVM> onSelection)
		{
			this._onSelection = onSelection;
			this.Items.ApplyActionOnAllItems(delegate(BannerBuilderColorItemVM i)
			{
				i.IsSelected = (i.ColorID == selectedColorID);
			});
			this.IsEnabled = true;
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00026EAB File Offset: 0x000250AB
		private void OnItemSelection(BannerBuilderColorItemVM item)
		{
			Action<BannerBuilderColorItemVM> onSelection = this._onSelection;
			if (onSelection != null)
			{
				onSelection(item);
			}
			this._onSelection = null;
			this.IsEnabled = false;
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00026ED0 File Offset: 0x000250D0
		private void PopulateItems()
		{
			this.Items.Clear();
			MBReadOnlyDictionary<int, BannerColor> readOnlyColorPalette = BannerManager.Instance.ReadOnlyColorPalette;
			for (int i = 0; i < readOnlyColorPalette.Count; i++)
			{
				KeyValuePair<int, BannerColor> keyValuePair = readOnlyColorPalette.ElementAt(i);
				this.Items.Add(new BannerBuilderColorItemVM(new Action<BannerBuilderColorItemVM>(this.OnItemSelection), keyValuePair.Key, keyValuePair.Value));
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00026F36 File Offset: 0x00025136
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00026F3E File Offset: 0x0002513E
		[DataSourceProperty]
		public MBBindingList<BannerBuilderColorItemVM> Items
		{
			get
			{
				return this._items;
			}
			set
			{
				if (value != this._items)
				{
					this._items = value;
					base.OnPropertyChangedWithValue<MBBindingList<BannerBuilderColorItemVM>>(value, "Items");
				}
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00026F5C File Offset: 0x0002515C
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00026F64 File Offset: 0x00025164
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x04000508 RID: 1288
		private Action<BannerBuilderColorItemVM> _onSelection;

		// Token: 0x04000509 RID: 1289
		private MBBindingList<BannerBuilderColorItemVM> _items;

		// Token: 0x0400050A RID: 1290
		private bool _isEnabled;
	}
}
