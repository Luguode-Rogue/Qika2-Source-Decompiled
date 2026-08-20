using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000019 RID: 25
	public class NavalCustomBattleTroopTypeSelectionPopUpVM : ViewModel
	{
		// Token: 0x0600015E RID: 350 RVA: 0x000077A0 File Offset: 0x000059A0
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.DoneLbl = GameTexts.FindText("str_done", null).ToString();
			this.CancelLbl = GameTexts.FindText("str_cancel", null).ToString();
			this.SelectAllLbl = GameTexts.FindText("str_custom_battle_select_all", null).ToString();
			this.BackToDefaultLbl = GameTexts.FindText("str_custom_battle_back_to_default", null).ToString();
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000780B File Offset: 0x00005A0B
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.DoneInputKey.OnFinalize();
			this.CancelInputKey.OnFinalize();
			this.ResetInputKey.OnFinalize();
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00007834 File Offset: 0x00005A34
		public void OpenPopUp(string title, MBBindingList<NavalCustomBattleTroopTypeVM> troops)
		{
			this._itemSelectionsBackUp = new List<bool>();
			foreach (NavalCustomBattleTroopTypeVM navalCustomBattleTroopTypeVM in troops)
			{
				this._itemSelectionsBackUp.Add(navalCustomBattleTroopTypeVM.IsSelected);
			}
			this._selectedItemCount = troops.Count((NavalCustomBattleTroopTypeVM x) => x.IsSelected);
			this.Title = title;
			this.Items = troops;
			this.IsOpen = true;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000078D4 File Offset: 0x00005AD4
		public void OnItemSelectionToggled(NavalCustomBattleTroopTypeVM item)
		{
			if (this._selectedItemCount > 1 || !item.IsSelected)
			{
				item.IsSelected = !item.IsSelected;
				this._selectedItemCount += (item.IsSelected ? 1 : -1);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00007920 File Offset: 0x00005B20
		public void ExecuteSelectAll()
		{
			this.Items.ApplyActionOnAllItems(delegate(NavalCustomBattleTroopTypeVM x)
			{
				x.IsSelected = true;
			});
			this._selectedItemCount = this.Items.Count;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00007960 File Offset: 0x00005B60
		public void ExecuteBackToDefault()
		{
			this.Items.ApplyActionOnAllItems(delegate(NavalCustomBattleTroopTypeVM x)
			{
				x.IsSelected = x.IsDefault;
			});
			this._selectedItemCount = this.Items.Count((NavalCustomBattleTroopTypeVM x) => x.IsSelected);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000079C7 File Offset: 0x00005BC7
		public void ExecuteCancel()
		{
			this.ExecuteReset();
			Action onPopUpClosed = this.OnPopUpClosed;
			if (onPopUpClosed != null)
			{
				onPopUpClosed();
			}
			this.IsOpen = false;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000079E7 File Offset: 0x00005BE7
		public void ExecuteDone()
		{
			this.IsOpen = false;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000079F0 File Offset: 0x00005BF0
		public void ExecuteReset()
		{
			int count = this._itemSelectionsBackUp.Count;
			if (count != this.Items.Count)
			{
				Debug.FailedAssert("Backup troop count does not match with the actual troop count.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.CustomBattle\\CustomBattle\\NavalCustomBattleTroopTypeSelectionPopUpVM.cs", "ExecuteReset", 99);
				return;
			}
			for (int i = 0; i < count; i++)
			{
				this.Items[i].IsSelected = this._itemSelectionsBackUp[i];
			}
			this._selectedItemCount = this.Items.Count((NavalCustomBattleTroopTypeVM x) => x.IsSelected);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00007A87 File Offset: 0x00005C87
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00007A96 File Offset: 0x00005C96
		public void SetDoneInputKey(HotKey hotkey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00007AA5 File Offset: 0x00005CA5
		public void SetResetInputKey(HotKey hotkey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00007AB4 File Offset: 0x00005CB4
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00007ABC File Offset: 0x00005CBC
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00007ADA File Offset: 0x00005CDA
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00007AE2 File Offset: 0x00005CE2
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00007B00 File Offset: 0x00005D00
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00007B08 File Offset: 0x00005D08
		[DataSourceProperty]
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				if (value != this._resetInputKey)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00007B26 File Offset: 0x00005D26
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00007B2E File Offset: 0x00005D2E
		[DataSourceProperty]
		public MBBindingList<NavalCustomBattleTroopTypeVM> Items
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
					base.OnPropertyChangedWithValue<MBBindingList<NavalCustomBattleTroopTypeVM>>(value, "Items");
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00007B4C File Offset: 0x00005D4C
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00007B54 File Offset: 0x00005D54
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00007B77 File Offset: 0x00005D77
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00007B7F File Offset: 0x00005D7F
		[DataSourceProperty]
		public string DoneLbl
		{
			get
			{
				return this._doneLbl;
			}
			set
			{
				if (value != this._doneLbl)
				{
					this._doneLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "DoneLbl");
				}
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00007BA2 File Offset: 0x00005DA2
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00007BAA File Offset: 0x00005DAA
		[DataSourceProperty]
		public string CancelLbl
		{
			get
			{
				return this._cancelLbl;
			}
			set
			{
				if (value != this._cancelLbl)
				{
					this._cancelLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelLbl");
				}
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00007BCD File Offset: 0x00005DCD
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00007BD5 File Offset: 0x00005DD5
		[DataSourceProperty]
		public string SelectAllLbl
		{
			get
			{
				return this._selectAllLbl;
			}
			set
			{
				if (value != this._selectAllLbl)
				{
					this._selectAllLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "SelectAllLbl");
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00007BF8 File Offset: 0x00005DF8
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00007C00 File Offset: 0x00005E00
		[DataSourceProperty]
		public string BackToDefaultLbl
		{
			get
			{
				return this._backToDefaultLbl;
			}
			set
			{
				if (value != this._backToDefaultLbl)
				{
					this._backToDefaultLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "BackToDefaultLbl");
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00007C23 File Offset: 0x00005E23
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00007C2B File Offset: 0x00005E2B
		[DataSourceProperty]
		public bool IsOpen
		{
			get
			{
				return this._isOpen;
			}
			set
			{
				if (value != this._isOpen)
				{
					this._isOpen = value;
					base.OnPropertyChangedWithValue(value, "IsOpen");
				}
			}
		}

		// Token: 0x040000B3 RID: 179
		public Action OnPopUpClosed;

		// Token: 0x040000B4 RID: 180
		private List<bool> _itemSelectionsBackUp;

		// Token: 0x040000B5 RID: 181
		private int _selectedItemCount;

		// Token: 0x040000B6 RID: 182
		private InputKeyItemVM _doneInputKey;

		// Token: 0x040000B7 RID: 183
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x040000B8 RID: 184
		private InputKeyItemVM _resetInputKey;

		// Token: 0x040000B9 RID: 185
		private MBBindingList<NavalCustomBattleTroopTypeVM> _items;

		// Token: 0x040000BA RID: 186
		private string _title;

		// Token: 0x040000BB RID: 187
		private string _doneLbl;

		// Token: 0x040000BC RID: 188
		private string _cancelLbl;

		// Token: 0x040000BD RID: 189
		private string _selectAllLbl;

		// Token: 0x040000BE RID: 190
		private string _backToDefaultLbl;

		// Token: 0x040000BF RID: 191
		private bool _isOpen;
	}
}
