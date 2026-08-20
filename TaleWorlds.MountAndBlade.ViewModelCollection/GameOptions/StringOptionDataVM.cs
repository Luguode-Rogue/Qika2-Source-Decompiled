using System;
using System.Collections.Generic;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x02000074 RID: 116
	public class StringOptionDataVM : GenericOptionDataVM
	{
		// Token: 0x0600093C RID: 2364 RVA: 0x0001F29C File Offset: 0x0001D49C
		public StringOptionDataVM(OptionsVM optionsVM, ISelectionOptionData option, TextObject name, TextObject description) : base(optionsVM, option, name, description, OptionsVM.OptionsDataType.MultipleSelectionOption)
		{
			this.Selector = new SelectorVM<SelectorItemVM>(0, null);
			this._selectionOptionData = option;
			this.UpdateData(true);
			this._initialValue = (int)this.Option.GetValue(false);
			this.Selector.SelectedIndex = this._initialValue;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0001F2F4 File Offset: 0x0001D4F4
		public override void UpdateData(bool initialUpdate)
		{
			base.UpdateData(initialUpdate);
			IEnumerable<SelectionData> selectableOptionNames = this._selectionOptionData.GetSelectableOptionNames();
			this.Selector.SetOnChangeAction(null);
			bool flag = (int)this.Option.GetValue(true) != this.Selector.SelectedIndex;
			this.Selector.ItemList.Clear();
			foreach (SelectionData selectionData in selectableOptionNames)
			{
				if (selectionData.IsLocalizationId)
				{
					TextObject s = Module.CurrentModule.GlobalTextManager.FindText(selectionData.Data, null);
					this.Selector.AddItem(new SelectorItemVM(s));
				}
				else
				{
					this.Selector.AddItem(new SelectorItemVM(selectionData.Data));
				}
			}
			int num = (int)this.Option.GetValue(!initialUpdate);
			if (this.Selector.ItemList.Count > 0 && num == -1)
			{
				num = 0;
			}
			this.Selector.SelectedIndex = num;
			this.Selector.SetOnChangeAction(new Action<SelectorVM<SelectorItemVM>>(this.UpdateValue));
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0001F418 File Offset: 0x0001D618
		public override void RefreshValues()
		{
			base.RefreshValues();
			SelectorVM<SelectorItemVM> selector = this.Selector;
			if (selector == null)
			{
				return;
			}
			selector.RefreshValues();
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0001F430 File Offset: 0x0001D630
		public void UpdateValue(SelectorVM<SelectorItemVM> selector)
		{
			if (selector.SelectedIndex >= 0)
			{
				this.Option.SetValue((float)selector.SelectedIndex);
				this.Option.Commit();
				this._optionsVM.SetConfig(this.Option, (float)selector.SelectedIndex);
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0001F470 File Offset: 0x0001D670
		public override void UpdateValue()
		{
			if (this.Selector.SelectedIndex >= 0 && (float)this.Selector.SelectedIndex != this.Option.GetValue(false))
			{
				this.Option.Commit();
				this._optionsVM.SetConfig(this.Option, (float)this.Selector.SelectedIndex);
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0001F4CD File Offset: 0x0001D6CD
		public override void Cancel()
		{
			this.Selector.SelectedIndex = this._initialValue;
			this.UpdateValue();
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0001F4E6 File Offset: 0x0001D6E6
		public override void SetValue(float value)
		{
			this.Selector.SelectedIndex = (int)value;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0001F4F5 File Offset: 0x0001D6F5
		public override void ResetData()
		{
			this.Selector.SelectedIndex = (int)this.Option.GetDefaultValue();
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0001F50E File Offset: 0x0001D70E
		public override bool IsChanged()
		{
			return this._initialValue != this.Selector.SelectedIndex;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0001F526 File Offset: 0x0001D726
		public override void ApplyValue()
		{
			if (this._initialValue != this.Selector.SelectedIndex)
			{
				this._initialValue = this.Selector.SelectedIndex;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0001F54C File Offset: 0x0001D74C
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x0001F55B File Offset: 0x0001D75B
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> Selector
		{
			get
			{
				SelectorVM<SelectorItemVM> selector = this._selector;
				return this._selector;
			}
			set
			{
				if (value != this._selector)
				{
					this._selector = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "Selector");
				}
			}
		}

		// Token: 0x04000425 RID: 1061
		private int _initialValue;

		// Token: 0x04000426 RID: 1062
		private ISelectionOptionData _selectionOptionData;

		// Token: 0x04000427 RID: 1063
		public SelectorVM<SelectorItemVM> _selector;
	}
}
