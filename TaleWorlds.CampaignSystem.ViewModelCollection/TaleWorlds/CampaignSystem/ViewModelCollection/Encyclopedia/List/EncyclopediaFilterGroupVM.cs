using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.List
{
	// Token: 0x020000E1 RID: 225
	public class EncyclopediaFilterGroupVM : ViewModel
	{
		// Token: 0x06001550 RID: 5456 RVA: 0x00054C7C File Offset: 0x00052E7C
		public EncyclopediaFilterGroupVM(EncyclopediaFilterGroup filterGroup, Action<EncyclopediaListFilterVM> UpdateFilters)
		{
			this.FilterGroup = filterGroup;
			this.Filters = new MBBindingList<EncyclopediaListFilterVM>();
			foreach (EncyclopediaFilterItem filter in filterGroup.Filters)
			{
				this.Filters.Add(new EncyclopediaListFilterVM(filter, UpdateFilters));
			}
			this.RefreshValues();
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x00054CF8 File Offset: 0x00052EF8
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Filters.ApplyActionOnAllItems(delegate(EncyclopediaListFilterVM x)
			{
				x.RefreshValues();
			});
			this.FilterName = this.FilterGroup.Name.ToString();
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x00054D4C File Offset: 0x00052F4C
		public void CopyFiltersFrom(Dictionary<EncyclopediaFilterItem, bool> filters)
		{
			this.Filters.ApplyActionOnAllItems(delegate(EncyclopediaListFilterVM x)
			{
				x.CopyFilterFrom(filters);
			});
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x00054D7D File Offset: 0x00052F7D
		// (set) Token: 0x06001554 RID: 5460 RVA: 0x00054D85 File Offset: 0x00052F85
		[DataSourceProperty]
		public string FilterName
		{
			get
			{
				return this._filterName;
			}
			set
			{
				if (value != this._filterName)
				{
					this._filterName = value;
					base.OnPropertyChangedWithValue<string>(value, "FilterName");
				}
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x00054DA8 File Offset: 0x00052FA8
		// (set) Token: 0x06001556 RID: 5462 RVA: 0x00054DB0 File Offset: 0x00052FB0
		[DataSourceProperty]
		public MBBindingList<EncyclopediaListFilterVM> Filters
		{
			get
			{
				return this._filters;
			}
			set
			{
				if (value != this._filters)
				{
					this._filters = value;
					base.OnPropertyChangedWithValue<MBBindingList<EncyclopediaListFilterVM>>(value, "Filters");
				}
			}
		}

		// Token: 0x040009AB RID: 2475
		public readonly EncyclopediaFilterGroup FilterGroup;

		// Token: 0x040009AC RID: 2476
		private MBBindingList<EncyclopediaListFilterVM> _filters;

		// Token: 0x040009AD RID: 2477
		private string _filterName;
	}
}
