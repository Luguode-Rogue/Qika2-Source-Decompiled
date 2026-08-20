using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.ViewModelCollection.Port.PortScreenHandlers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x0200000D RID: 13
	public class PortShipStashPopupVM : ViewModel
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00005C99 File Offset: 0x00003E99
		public PortShipStashPopupVM()
		{
			this.Groups = new MBBindingList<PortShipStashSettlementGroupVM>();
			this.SelectedGroupShips = this._emptyShipsList;
			this._pendingTakes = new List<Ship>();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005CD0 File Offset: 0x00003ED0
		public override void RefreshValues()
		{
			base.RefreshValues();
			foreach (PortShipStashSettlementGroupVM portShipStashSettlementGroupVM in this.Groups)
			{
				foreach (PortShipStashItemVM portShipStashItemVM in portShipStashSettlementGroupVM.Ships)
				{
					portShipStashItemVM.RefreshValues();
				}
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005D54 File Offset: 0x00003F54
		public void Open(Settlement currentSettlement, PortScreenHandler portScreenHandler, Func<Ship, ShipItemVM> retrieveShipItemVM, Action<List<Ship>> onClosed)
		{
			this._onClosed = onClosed;
			this.Title = new TextObject("{=5NeHXwft}Moored Ships", null).ToString();
			this.TakeToPartyLbl = new TextObject("{=JJ6ssNiC}Take to Party", null).ToString();
			this.NoShipInTheSettlementStash = new TextObject("{=iMvaVrgG}No ships are moored at the current settlement", null).ToString();
			this._retrieveShipItemVM = retrieveShipItemVM;
			this.CanTakeToParty = false;
			this.SelectedGroupShips = this._emptyShipsList;
			this.HasNoShipsInSelectedGroup = true;
			this._pendingTakes.Clear();
			this.Groups.Clear();
			this.BuildGroups(currentSettlement, portScreenHandler);
			this.RefreshValues();
			this.IsOpen = true;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005DF8 File Offset: 0x00003FF8
		public void ExecuteTakeToParty()
		{
			foreach (PortShipStashSettlementGroupVM portShipStashSettlementGroupVM in this.Groups)
			{
				for (int i = portShipStashSettlementGroupVM.Ships.Count - 1; i >= 0; i--)
				{
					PortShipStashItemVM portShipStashItemVM = portShipStashSettlementGroupVM.Ships[i];
					if (portShipStashItemVM.IsSelected)
					{
						this._pendingTakes.Add(portShipStashItemVM.CurrentShip);
					}
				}
			}
			this.Close();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005E84 File Offset: 0x00004084
		public void ExecuteCancel()
		{
			this._pendingTakes.Clear();
			this.Close();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005E97 File Offset: 0x00004097
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005EA6 File Offset: 0x000040A6
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005EB5 File Offset: 0x000040B5
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.Groups.Clear();
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey == null)
			{
				return;
			}
			cancelInputKey.OnFinalize();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005EEC File Offset: 0x000040EC
		private void SelectGroup(PortShipStashSettlementGroupVM groupToSelect)
		{
			foreach (PortShipStashSettlementGroupVM portShipStashSettlementGroupVM in this.Groups)
			{
				portShipStashSettlementGroupVM.IsSelected = false;
			}
			if (groupToSelect != null)
			{
				groupToSelect.IsSelected = true;
				this.SelectedGroupShips = groupToSelect.Ships;
			}
			else
			{
				this.SelectedGroupShips = this._emptyShipsList;
			}
			this.HasNoShipsInSelectedGroup = (this.SelectedGroupShips.Count == 0);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005F70 File Offset: 0x00004170
		private void BuildGroups(Settlement currentSettlement, PortScreenHandler portScreenHandler)
		{
			PortShipStashSettlementGroupVM groupToSelect = null;
			if (currentSettlement != null)
			{
				PortShipStashSettlementGroupVM portShipStashSettlementGroupVM = new PortShipStashSettlementGroupVM(currentSettlement, new Action<PortShipStashSettlementGroupVM>(this.SelectGroup));
				foreach (Ship arg in (from x in currentSettlement.ShipStash
				where !portScreenHandler.ShipsToRetrieveFromStash.Contains(x)
				select x).ToList<Ship>())
				{
					portShipStashSettlementGroupVM.Ships.Add(new PortShipStashItemVM(this._retrieveShipItemVM(arg), true, new Action<PortShipStashItemVM>(this.OnItemToggleSelect)));
				}
				if (portScreenHandler.ShipsToStash != null && portScreenHandler.ShipsToStash.Count > 0)
				{
					foreach (Ship arg2 in portScreenHandler.ShipsToStash)
					{
						portShipStashSettlementGroupVM.Ships.Add(new PortShipStashItemVM(this._retrieveShipItemVM(arg2), true, new Action<PortShipStashItemVM>(this.OnItemToggleSelect)));
					}
				}
				this.Groups.Add(portShipStashSettlementGroupVM);
				groupToSelect = portShipStashSettlementGroupVM;
			}
			foreach (Settlement settlement in Campaign.Current.Settlements)
			{
				if (settlement != currentSettlement && settlement.ShipStash != null && settlement.ShipStash.Count != 0)
				{
					PortShipStashSettlementGroupVM portShipStashSettlementGroupVM2 = new PortShipStashSettlementGroupVM(settlement, new Action<PortShipStashSettlementGroupVM>(this.SelectGroup));
					foreach (Ship ship in settlement.ShipStash)
					{
						portShipStashSettlementGroupVM2.Ships.Add(new PortShipStashItemVM(ship, false, new Action<PortShipStashItemVM>(this.OnItemToggleSelect)));
					}
					this.Groups.Add(portShipStashSettlementGroupVM2);
				}
			}
			this.SelectGroup(groupToSelect);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000061B0 File Offset: 0x000043B0
		private void OnItemToggleSelect(PortShipStashItemVM item)
		{
			this.RefreshCanTakeToParty();
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000061B8 File Offset: 0x000043B8
		private void RefreshCanTakeToParty()
		{
			bool canTakeToParty = false;
			using (IEnumerator<PortShipStashItemVM> enumerator = this.SelectedGroupShips.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsSelected)
					{
						canTakeToParty = true;
						break;
					}
				}
			}
			this.CanTakeToParty = canTakeToParty;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00006214 File Offset: 0x00004414
		private void Close()
		{
			this.IsOpen = false;
			this.Groups.Clear();
			this.SelectedGroupShips = this._emptyShipsList;
			Action<List<Ship>> onClosed = this._onClosed;
			if (onClosed != null)
			{
				onClosed(this._pendingTakes);
			}
			this._onClosed = null;
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00006252 File Offset: 0x00004452
		// (set) Token: 0x06000069 RID: 105 RVA: 0x0000625A File Offset: 0x0000445A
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00006278 File Offset: 0x00004478
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00006280 File Offset: 0x00004480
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000062A3 File Offset: 0x000044A3
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000062AB File Offset: 0x000044AB
		[DataSourceProperty]
		public string TakeToPartyLbl
		{
			get
			{
				return this._takeToPartyLbl;
			}
			set
			{
				if (value != this._takeToPartyLbl)
				{
					this._takeToPartyLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "TakeToPartyLbl");
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000062CE File Offset: 0x000044CE
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000062D6 File Offset: 0x000044D6
		[DataSourceProperty]
		public string NoShipInTheSettlementStash
		{
			get
			{
				return this._noShipInTheSettlementStash;
			}
			set
			{
				if (value != this._noShipInTheSettlementStash)
				{
					this._noShipInTheSettlementStash = value;
					base.OnPropertyChangedWithValue<string>(value, "NoShipInTheSettlementStash");
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000062F9 File Offset: 0x000044F9
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00006301 File Offset: 0x00004501
		[DataSourceProperty]
		public MBBindingList<PortShipStashSettlementGroupVM> Groups
		{
			get
			{
				return this._groups;
			}
			set
			{
				if (value != this._groups)
				{
					this._groups = value;
					base.OnPropertyChangedWithValue<MBBindingList<PortShipStashSettlementGroupVM>>(value, "Groups");
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000631F File Offset: 0x0000451F
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00006327 File Offset: 0x00004527
		[DataSourceProperty]
		public bool CanTakeToParty
		{
			get
			{
				return this._canTakeToParty;
			}
			set
			{
				if (value != this._canTakeToParty)
				{
					this._canTakeToParty = value;
					base.OnPropertyChangedWithValue(value, "CanTakeToParty");
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00006345 File Offset: 0x00004545
		// (set) Token: 0x06000075 RID: 117 RVA: 0x0000634D File Offset: 0x0000454D
		[DataSourceProperty]
		public MBBindingList<PortShipStashItemVM> SelectedGroupShips
		{
			get
			{
				return this._selectedGroupShips;
			}
			set
			{
				if (value != this._selectedGroupShips)
				{
					this._selectedGroupShips = value;
					base.OnPropertyChangedWithValue<MBBindingList<PortShipStashItemVM>>(value, "SelectedGroupShips");
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000636B File Offset: 0x0000456B
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00006373 File Offset: 0x00004573
		[DataSourceProperty]
		public bool HasNoShipsInSelectedGroup
		{
			get
			{
				return this._hasNoShipsInSelectedGroup;
			}
			set
			{
				if (value != this._hasNoShipsInSelectedGroup)
				{
					this._hasNoShipsInSelectedGroup = value;
					base.OnPropertyChangedWithValue(value, "HasNoShipsInSelectedGroup");
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00006391 File Offset: 0x00004591
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00006399 File Offset: 0x00004599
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000063B7 File Offset: 0x000045B7
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000063BF File Offset: 0x000045BF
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

		// Token: 0x04000022 RID: 34
		private Action<List<Ship>> _onClosed;

		// Token: 0x04000023 RID: 35
		private Func<Ship, ShipItemVM> _retrieveShipItemVM;

		// Token: 0x04000024 RID: 36
		private readonly MBBindingList<PortShipStashItemVM> _emptyShipsList = new MBBindingList<PortShipStashItemVM>();

		// Token: 0x04000025 RID: 37
		private List<Ship> _pendingTakes;

		// Token: 0x04000026 RID: 38
		private bool _isOpen;

		// Token: 0x04000027 RID: 39
		private string _title;

		// Token: 0x04000028 RID: 40
		private string _takeToPartyLbl;

		// Token: 0x04000029 RID: 41
		private string _noShipInTheSettlementStash;

		// Token: 0x0400002A RID: 42
		private MBBindingList<PortShipStashSettlementGroupVM> _groups;

		// Token: 0x0400002B RID: 43
		private bool _canTakeToParty;

		// Token: 0x0400002C RID: 44
		private MBBindingList<PortShipStashItemVM> _selectedGroupShips;

		// Token: 0x0400002D RID: 45
		private bool _hasNoShipsInSelectedGroup;

		// Token: 0x0400002E RID: 46
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x0400002F RID: 47
		private InputKeyItemVM _doneInputKey;
	}
}
