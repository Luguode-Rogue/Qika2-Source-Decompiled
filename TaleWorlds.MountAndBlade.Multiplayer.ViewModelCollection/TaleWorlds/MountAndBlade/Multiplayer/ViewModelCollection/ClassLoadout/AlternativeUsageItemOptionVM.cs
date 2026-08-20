using System;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.ClassLoadout
{
	// Token: 0x020000A1 RID: 161
	public class AlternativeUsageItemOptionVM : SelectorItemVM
	{
		// Token: 0x06000F73 RID: 3955 RVA: 0x0002FA52 File Offset: 0x0002DC52
		public AlternativeUsageItemOptionVM(string usageType, TextObject s, TextObject hint, SelectorVM<AlternativeUsageItemOptionVM> parentSelector, int index) : base(s, hint)
		{
			this.UsageType = usageType;
			this._index = index;
			this._parentSelector = parentSelector;
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x0002FA73 File Offset: 0x0002DC73
		private void ExecuteSelection()
		{
			this._parentSelector.SelectedIndex = this._index;
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x0002FA86 File Offset: 0x0002DC86
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x0002FA8E File Offset: 0x0002DC8E
		[DataSourceProperty]
		public string UsageType
		{
			get
			{
				return this._usageType;
			}
			set
			{
				if (value != this._usageType)
				{
					this._usageType = value;
					base.OnPropertyChangedWithValue<string>(value, "UsageType");
				}
			}
		}

		// Token: 0x0400072A RID: 1834
		private int _index;

		// Token: 0x0400072B RID: 1835
		private SelectorVM<AlternativeUsageItemOptionVM> _parentSelector;

		// Token: 0x0400072C RID: 1836
		private string _usageType;
	}
}
