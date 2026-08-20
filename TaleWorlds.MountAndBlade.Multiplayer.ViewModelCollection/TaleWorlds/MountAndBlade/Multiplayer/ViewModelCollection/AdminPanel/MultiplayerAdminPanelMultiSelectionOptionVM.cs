using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Multiplayer.Admin;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.AdminPanel
{
	// Token: 0x020000AC RID: 172
	public class MultiplayerAdminPanelMultiSelectionOptionVM : MultiplayerAdminPanelOptionBaseVM
	{
		// Token: 0x0600105E RID: 4190 RVA: 0x00032FD6 File Offset: 0x000311D6
		public MultiplayerAdminPanelMultiSelectionOptionVM(IAdminPanelMultiSelectionOption option) : base(option)
		{
			this._option = option;
			this.MultiSelectionOptions = new MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorVM(-1, null);
			this.IsMultiSelectionOption = true;
			this.RefreshValues();
			this._initialValue = this.MultiSelectionOptions.SelectedItem;
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00033011 File Offset: 0x00031211
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.RefreshOptions();
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0003301F File Offset: 0x0003121F
		private void OnSelectorChange(SelectorVM<MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM> selector)
		{
			IAdminPanelOption<IAdminPanelMultiSelectionItem> option = this._option;
			MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM selectedItem = selector.SelectedItem;
			option.SetValue((selectedItem != null) ? selectedItem.SelectionItem : null);
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00033040 File Offset: 0x00031240
		public override void UpdateValues()
		{
			base.UpdateValues();
			if (!this._option.GetAvailableOptions().SequenceEqual(from i in this.MultiSelectionOptions.ItemList
			select i.SelectionItem))
			{
				this.RefreshOptions();
			}
			for (int j = 0; j < this.MultiSelectionOptions.ItemList.Count; j++)
			{
				if (this.MultiSelectionOptions.ItemList[j].SelectionItem == this._option.GetValue())
				{
					this.MultiSelectionOptions.SelectedIndex = j;
					return;
				}
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x000330E5 File Offset: 0x000312E5
		public override void ExecuteRestoreDefaults()
		{
			base.ExecuteRestoreDefaults();
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x000330ED File Offset: 0x000312ED
		public override void ExecuteRevertChanges()
		{
			base.ExecuteRevertChanges();
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x000330F8 File Offset: 0x000312F8
		private void RefreshOptions()
		{
			if (this.MultiSelectionOptions == null)
			{
				return;
			}
			List<MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM> list = new List<MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM>();
			if (this._option == null)
			{
				this.MultiSelectionOptions.Refresh(list, 0, new Action<SelectorVM<MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM>>(this.OnSelectorChange));
				return;
			}
			IAdminPanelMultiSelectionItem value = this._option.GetValue();
			MBReadOnlyList<IAdminPanelMultiSelectionItem> mbreadOnlyList = this._option.GetAvailableOptions() ?? new MBReadOnlyList<IAdminPanelMultiSelectionItem>();
			if (mbreadOnlyList != null)
			{
				for (int i = 0; i < mbreadOnlyList.Count; i++)
				{
					list.Add(new MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM(mbreadOnlyList[i]));
				}
			}
			this.MultiSelectionOptions.IsEnabled = !base.IsDisabled;
			this.MultiSelectionOptions.Refresh(list, 0, new Action<SelectorVM<MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM>>(this.OnSelectorChange));
			if (this.MultiSelectionOptions != null)
			{
				for (int j = 0; j < this.MultiSelectionOptions.ItemList.Count; j++)
				{
					if (this.MultiSelectionOptions.ItemList[j].SelectionItem == value)
					{
						this.MultiSelectionOptions.SelectedIndex = j;
						return;
					}
				}
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x000331F9 File Offset: 0x000313F9
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x00033201 File Offset: 0x00031401
		[DataSourceProperty]
		public bool IsMultiSelectionOption
		{
			get
			{
				return this._isMultiSelectionOption;
			}
			set
			{
				if (value != this._isMultiSelectionOption)
				{
					this._isMultiSelectionOption = value;
					base.OnPropertyChangedWithValue(value, "IsMultiSelectionOption");
				}
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0003321F File Offset: 0x0003141F
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x00033227 File Offset: 0x00031427
		[DataSourceProperty]
		public MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorVM MultiSelectionOptions
		{
			get
			{
				return this._multiSelectionOptions;
			}
			set
			{
				if (value != this._multiSelectionOptions)
				{
					this._multiSelectionOptions = value;
					base.OnPropertyChangedWithValue<MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorVM>(value, "MultiSelectionOptions");
				}
			}
		}

		// Token: 0x040007A0 RID: 1952
		private new readonly IAdminPanelMultiSelectionOption _option;

		// Token: 0x040007A1 RID: 1953
		private readonly SelectorItemVM _initialValue;

		// Token: 0x040007A2 RID: 1954
		private bool _isMultiSelectionOption;

		// Token: 0x040007A3 RID: 1955
		private MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorVM _multiSelectionOptions;

		// Token: 0x02000197 RID: 407
		public class AdminPanelOptionSelectorVM : SelectorVM<MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM>
		{
			// Token: 0x0600130A RID: 4874 RVA: 0x0003B975 File Offset: 0x00039B75
			public AdminPanelOptionSelectorVM(int selectedIndex, Action<SelectorVM<MultiplayerAdminPanelMultiSelectionOptionVM.AdminPanelOptionSelectorItemVM>> onChange) : base(selectedIndex, onChange)
			{
			}

			// Token: 0x170005AB RID: 1451
			// (get) Token: 0x0600130B RID: 4875 RVA: 0x0003B97F File Offset: 0x00039B7F
			// (set) Token: 0x0600130C RID: 4876 RVA: 0x0003B987 File Offset: 0x00039B87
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

			// Token: 0x04000A74 RID: 2676
			private bool _isEnabled;
		}

		// Token: 0x02000198 RID: 408
		public class AdminPanelOptionSelectorItemVM : SelectorItemVM
		{
			// Token: 0x0600130D RID: 4877 RVA: 0x0003B9A5 File Offset: 0x00039BA5
			public AdminPanelOptionSelectorItemVM(IAdminPanelMultiSelectionItem selectionItem) : base(((selectionItem != null) ? selectionItem.DisplayName : null) ?? ((selectionItem != null) ? selectionItem.Value : null))
			{
				this.SelectionItem = selectionItem;
			}

			// Token: 0x04000A75 RID: 2677
			public readonly IAdminPanelMultiSelectionItem SelectionItem;
		}
	}
}
