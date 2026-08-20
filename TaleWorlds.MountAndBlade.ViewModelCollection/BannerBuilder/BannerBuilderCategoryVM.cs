using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.BannerBuilder
{
	// Token: 0x02000084 RID: 132
	public class BannerBuilderCategoryVM : ViewModel
	{
		// Token: 0x06000AD5 RID: 2773 RVA: 0x00026BB0 File Offset: 0x00024DB0
		public BannerBuilderCategoryVM(BannerIconGroup category, Action<BannerBuilderItemVM> onItemSelection)
		{
			this.ItemsList = new MBBindingList<BannerBuilderItemVM>();
			this._category = category;
			this._onItemSelection = onItemSelection;
			this.IsPattern = this._category.IsPattern;
			this.IsEnabled = true;
			this.PopulateItems();
			this.RefreshValues();
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00026C00 File Offset: 0x00024E00
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Title = this._category.Name.ToString();
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00026C20 File Offset: 0x00024E20
		private void PopulateItems()
		{
			this.ItemsList.Clear();
			if (this.IsPattern)
			{
				for (int i = 0; i < this._category.AllBackgrounds.Count; i++)
				{
					KeyValuePair<int, string> keyValuePair = this._category.AllBackgrounds.ElementAt(i);
					this.ItemsList.Add(new BannerBuilderItemVM(keyValuePair.Key, keyValuePair.Value, this._onItemSelection));
				}
				return;
			}
			for (int j = 0; j < this._category.AllIcons.Count; j++)
			{
				KeyValuePair<int, BannerIconData> keyValuePair2 = this._category.AllIcons.ElementAt(j);
				this.ItemsList.Add(new BannerBuilderItemVM(keyValuePair2.Key, keyValuePair2.Value, this._onItemSelection));
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x00026CE3 File Offset: 0x00024EE3
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x00026CEB File Offset: 0x00024EEB
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00026D0E File Offset: 0x00024F0E
		// (set) Token: 0x06000ADB RID: 2779 RVA: 0x00026D16 File Offset: 0x00024F16
		[DataSourceProperty]
		public bool IsPattern
		{
			get
			{
				return this._isPattern;
			}
			set
			{
				if (value != this._isPattern)
				{
					this._isPattern = value;
					base.OnPropertyChangedWithValue(value, "IsPattern");
				}
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00026D34 File Offset: 0x00024F34
		// (set) Token: 0x06000ADD RID: 2781 RVA: 0x00026D3C File Offset: 0x00024F3C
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

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00026D5A File Offset: 0x00024F5A
		// (set) Token: 0x06000ADF RID: 2783 RVA: 0x00026D62 File Offset: 0x00024F62
		[DataSourceProperty]
		public MBBindingList<BannerBuilderItemVM> ItemsList
		{
			get
			{
				return this._itemsList;
			}
			set
			{
				if (value != this._itemsList)
				{
					this._itemsList = value;
					base.OnPropertyChangedWithValue<MBBindingList<BannerBuilderItemVM>>(value, "ItemsList");
				}
			}
		}

		// Token: 0x040004FD RID: 1277
		private readonly BannerIconGroup _category;

		// Token: 0x040004FE RID: 1278
		private readonly Action<BannerBuilderItemVM> _onItemSelection;

		// Token: 0x040004FF RID: 1279
		private string _title;

		// Token: 0x04000500 RID: 1280
		private bool _isPattern;

		// Token: 0x04000501 RID: 1281
		private bool _isEnabled;

		// Token: 0x04000502 RID: 1282
		private MBBindingList<BannerBuilderItemVM> _itemsList;
	}
}
