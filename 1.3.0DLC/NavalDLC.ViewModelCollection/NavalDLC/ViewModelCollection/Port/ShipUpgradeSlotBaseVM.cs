using System;
using System.Collections.Generic;
using NavalDLC.ViewModelCollection.Port.PortScreenHandlers;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000019 RID: 25
	public class ShipUpgradeSlotBaseVM : ViewModel
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060001F6 RID: 502 RVA: 0x0000B500 File Offset: 0x00009700
		// (remove) Token: 0x060001F7 RID: 503 RVA: 0x0000B534 File Offset: 0x00009734
		public static event ShipUpgradeSlotBaseVM.ShipPieceSelectedDelegate OnShipPieceSelected;

		// Token: 0x060001F8 RID: 504 RVA: 0x0000B568 File Offset: 0x00009768
		public ShipUpgradeSlotBaseVM(Ship ship, TextObject slotName, string shipSlotTag, string slotTypeId, Action<ShipUpgradeSlotBaseVM> onSelected)
		{
			this._onSelected = onSelected;
			this.Ship = ship;
			this.ShipSlotTag = shipSlotTag;
			this.SlotTypeId = slotTypeId;
			this._nameText = slotName;
			this.AvailablePieces = new MBBindingList<ShipUpgradePieceBaseVM>();
			this.SlotHint = new HintViewModel();
			this.ClearSlotHint = new HintViewModel(new TextObject("{=pJgyBSz7}Clear Slot", null), null);
			this.IsChanged = false;
			this.RefreshValues();
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000B5E4 File Offset: 0x000097E4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.AvailablePieces.ApplyActionOnAllItems(delegate(ShipUpgradePieceBaseVM p)
			{
				p.RefreshValues();
			});
			this.SlotName = this._nameText.ToString();
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000B634 File Offset: 0x00009834
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.AvailablePieces.ApplyActionOnAllItems(delegate(ShipUpgradePieceBaseVM p)
			{
				p.OnFinalize();
			});
			if (this.SelectedPiece != null && !this.AvailablePieces.Contains(this.SelectedPiece))
			{
				this.SelectedPiece.OnFinalize();
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000B698 File Offset: 0x00009898
		public void Update()
		{
			bool isUnexamined = false;
			for (int i = 0; i < this.AvailablePieces.Count; i++)
			{
				this.AvailablePieces[i].Update();
				if (this.AvailablePieces[i].IsUnexamined)
				{
					isUnexamined = true;
				}
			}
			ShipUpgradePieceBaseVM selectedPiece = this.SelectedPiece;
			if (selectedPiece != null)
			{
				selectedPiece.Update();
			}
			ShipUpgradePieceBaseVM selectedPiece2 = this.SelectedPiece;
			if (selectedPiece2 != null && selectedPiece2.IsUnexamined)
			{
				isUnexamined = true;
			}
			this.IsUnexamined = isUnexamined;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000B711 File Offset: 0x00009911
		public virtual void ResetPieces()
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000B714 File Offset: 0x00009914
		public void UpdateEnabledStatus(in PortActionInfo actionInfo)
		{
			this.CanTradeUpgrades = actionInfo.IsEnabled;
			this._actionInfoTooltip = actionInfo.Tooltip;
			this.SlotHint.HintText = ((this.SelectedPiece == null) ? this._actionInfoTooltip : null);
			if (this.CanTradeUpgrades && this.AvailablePieces.Count == 0 && this.SelectedPiece == null)
			{
				this.CanTradeUpgrades = false;
				this.SlotHint.HintText = new TextObject("{=s96ObCLT}There are no available upgrades for this slot", null);
			}
			if (!this.CanTradeUpgrades && this.IsSelected)
			{
				this.ExecuteDeselect();
			}
			if (TextObject.IsNullOrEmpty(this.SlotHint.HintText) && this.SelectedPiece == null)
			{
				this.SlotHint.HintText = new TextObject("{=!}" + this.SlotName, null);
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000B7E0 File Offset: 0x000099E0
		protected virtual void OnPieceSelected(ShipUpgradePieceBaseVM piece)
		{
			this.SelectedPiece = piece;
			ShipUpgradeSlotBaseVM.ShipPieceSelectedDelegate onShipPieceSelected = ShipUpgradeSlotBaseVM.OnShipPieceSelected;
			if (onShipPieceSelected == null)
			{
				return;
			}
			onShipPieceSelected(this.Ship, this.ShipSlotTag, this.SlotTypeId, this.SelectedPiece);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000B810 File Offset: 0x00009A10
		protected virtual bool GetIsChanged()
		{
			return false;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000B813 File Offset: 0x00009A13
		public void ExecuteClearSlot()
		{
			this.ExecuteInspectEnd();
			this.OnPieceSelected(null);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000B822 File Offset: 0x00009A22
		public void ExecuteSelect()
		{
			Action<ShipUpgradeSlotBaseVM> onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000B835 File Offset: 0x00009A35
		public void ExecuteDeselect()
		{
			Action<ShipUpgradeSlotBaseVM> onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(null);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000B848 File Offset: 0x00009A48
		public void ExecuteInspectBegin()
		{
			ShipUpgradePieceBaseVM selectedPiece = this.SelectedPiece;
			if (selectedPiece == null)
			{
				return;
			}
			selectedPiece.InspectPiece(true, this._actionInfoTooltip);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000B861 File Offset: 0x00009A61
		public void ExecuteInspectEnd()
		{
			ShipUpgradePieceBaseVM selectedPiece = this.SelectedPiece;
			if (selectedPiece == null)
			{
				return;
			}
			selectedPiece.ExecuteInspectEnd();
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000B874 File Offset: 0x00009A74
		protected void UpdateAnyBetterPiecesAvailable()
		{
			int num = (int)((this.SelectedPiece != null) ? this.SelectedPiece.UpgradePieceTier : ((ShipUpgradePieceBaseVM.ShipUpgradePieceTier)(-1)));
			int num2 = -1;
			for (int i = 0; i < this.AvailablePieces.Count; i++)
			{
				ShipUpgradePieceBaseVM shipUpgradePieceBaseVM = this.AvailablePieces[i];
				if (!shipUpgradePieceBaseVM.IsDisabled)
				{
					num2 = MathF.Max((int)shipUpgradePieceBaseVM.UpgradePieceTier, num2);
				}
			}
			this.AnyBetterPiecesAvailable = (num2 > num);
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000B8DC File Offset: 0x00009ADC
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000B8E4 File Offset: 0x00009AE4
		[DataSourceProperty]
		public bool CanTradeUpgrades
		{
			get
			{
				return this._canTradeUpgrades;
			}
			set
			{
				if (value != this._canTradeUpgrades)
				{
					this._canTradeUpgrades = value;
					base.OnPropertyChangedWithValue(value, "CanTradeUpgrades");
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000B902 File Offset: 0x00009B02
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000B90A File Offset: 0x00009B0A
		[DataSourceProperty]
		public bool IsChanged
		{
			get
			{
				return this._isChanged;
			}
			set
			{
				if (value != this._isChanged)
				{
					this._isChanged = value;
					base.OnPropertyChangedWithValue(value, "IsChanged");
				}
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000B928 File Offset: 0x00009B28
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000B930 File Offset: 0x00009B30
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000B94E File Offset: 0x00009B4E
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0000B956 File Offset: 0x00009B56
		[DataSourceProperty]
		public bool HasSelectedPiece
		{
			get
			{
				return this._hasSelectedPiece;
			}
			set
			{
				if (value != this._hasSelectedPiece)
				{
					this._hasSelectedPiece = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedPiece");
					this.IsEmpty = !this._hasSelectedPiece;
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000B983 File Offset: 0x00009B83
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0000B98B File Offset: 0x00009B8B
		[DataSourceProperty]
		public bool IsEmpty
		{
			get
			{
				return this._isEmpty;
			}
			set
			{
				if (value != this._isEmpty)
				{
					this._isEmpty = value;
					base.OnPropertyChangedWithValue(value, "IsEmpty");
					this.HasSelectedPiece = !this._isEmpty;
				}
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000B9B8 File Offset: 0x00009BB8
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		[DataSourceProperty]
		public bool IsUnexamined
		{
			get
			{
				return this._isUnexamined;
			}
			set
			{
				if (value != this._isUnexamined)
				{
					this._isUnexamined = value;
					base.OnPropertyChangedWithValue(value, "IsUnexamined");
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000B9DE File Offset: 0x00009BDE
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000B9E6 File Offset: 0x00009BE6
		[DataSourceProperty]
		public string SlotName
		{
			get
			{
				return this._slotName;
			}
			set
			{
				if (value != this._slotName)
				{
					this._slotName = value;
					base.OnPropertyChangedWithValue<string>(value, "SlotName");
				}
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000BA09 File Offset: 0x00009C09
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000BA11 File Offset: 0x00009C11
		[DataSourceProperty]
		public string SlotTypeId
		{
			get
			{
				return this._slotTypeId;
			}
			set
			{
				if (value != this._slotTypeId)
				{
					this._slotTypeId = value;
					base.OnPropertyChangedWithValue<string>(value, "SlotTypeId");
				}
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000BA34 File Offset: 0x00009C34
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000BA3C File Offset: 0x00009C3C
		[DataSourceProperty]
		public HintViewModel ClearSlotHint
		{
			get
			{
				return this._clearSlotHint;
			}
			set
			{
				if (value != this._clearSlotHint)
				{
					this._clearSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ClearSlotHint");
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000BA5A File Offset: 0x00009C5A
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000BA62 File Offset: 0x00009C62
		[DataSourceProperty]
		public HintViewModel SlotHint
		{
			get
			{
				return this._slotHint;
			}
			set
			{
				if (value != this._slotHint)
				{
					this._slotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "SlotHint");
				}
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000BA80 File Offset: 0x00009C80
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000BA88 File Offset: 0x00009C88
		[DataSourceProperty]
		public ShipUpgradePieceBaseVM SelectedPiece
		{
			get
			{
				return this._selectedPiece;
			}
			set
			{
				if (value != this._selectedPiece)
				{
					if (this._selectedPiece != null)
					{
						this._selectedPiece.IsSelected = false;
					}
					this._selectedPiece = value;
					base.OnPropertyChangedWithValue<ShipUpgradePieceBaseVM>(value, "SelectedPiece");
					if (this._selectedPiece != null)
					{
						this._selectedPiece.IsSelected = true;
					}
					this.HasSelectedPiece = (this._selectedPiece != null);
					this.IsChanged = this.GetIsChanged();
					this.UpdateAnyBetterPiecesAvailable();
				}
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000BAFA File Offset: 0x00009CFA
		// (set) Token: 0x0600021D RID: 541 RVA: 0x0000BB02 File Offset: 0x00009D02
		[DataSourceProperty]
		public MBBindingList<ShipUpgradePieceBaseVM> AvailablePieces
		{
			get
			{
				return this._availablePieces;
			}
			set
			{
				if (value != this._availablePieces)
				{
					this._availablePieces = value;
					base.OnPropertyChangedWithValue<MBBindingList<ShipUpgradePieceBaseVM>>(value, "AvailablePieces");
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000BB20 File Offset: 0x00009D20
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0000BB28 File Offset: 0x00009D28
		[DataSourceProperty]
		public bool AnyBetterPiecesAvailable
		{
			get
			{
				return this._anyBetterPiecesAvailable;
			}
			set
			{
				if (value != this._anyBetterPiecesAvailable)
				{
					this._anyBetterPiecesAvailable = value;
					base.OnPropertyChangedWithValue(value, "AnyBetterPiecesAvailable");
				}
			}
		}

		// Token: 0x040000C8 RID: 200
		public readonly Ship Ship;

		// Token: 0x040000C9 RID: 201
		public readonly string ShipSlotTag;

		// Token: 0x040000CA RID: 202
		private readonly TextObject _nameText;

		// Token: 0x040000CB RID: 203
		private TextObject _actionInfoTooltip;

		// Token: 0x040000CC RID: 204
		private readonly Action<ShipUpgradeSlotBaseVM> _onSelected;

		// Token: 0x040000CD RID: 205
		private bool _canTradeUpgrades;

		// Token: 0x040000CE RID: 206
		private bool _isChanged;

		// Token: 0x040000CF RID: 207
		private bool _isSelected;

		// Token: 0x040000D0 RID: 208
		private bool _hasSelectedPiece;

		// Token: 0x040000D1 RID: 209
		private bool _isEmpty = true;

		// Token: 0x040000D2 RID: 210
		private bool _isUnexamined;

		// Token: 0x040000D3 RID: 211
		private HintViewModel _clearSlotHint;

		// Token: 0x040000D4 RID: 212
		private string _slotName;

		// Token: 0x040000D5 RID: 213
		private string _slotTypeId;

		// Token: 0x040000D6 RID: 214
		private HintViewModel _slotHint;

		// Token: 0x040000D7 RID: 215
		private ShipUpgradePieceBaseVM _selectedPiece;

		// Token: 0x040000D8 RID: 216
		private MBBindingList<ShipUpgradePieceBaseVM> _availablePieces;

		// Token: 0x040000D9 RID: 217
		private bool _anyBetterPiecesAvailable;

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x0600052A RID: 1322
		public delegate void ShipPieceSelectedDelegate(Ship ship, string shipSlotTag, string slotTypeId, ShipUpgradePieceBaseVM pieceVM);

		// Token: 0x02000058 RID: 88
		protected class UpgradePieceComparer : IComparer<ShipUpgradePieceBaseVM>
		{
			// Token: 0x0600052D RID: 1325 RVA: 0x00016760 File Offset: 0x00014960
			public int Compare(ShipUpgradePieceBaseVM x, ShipUpgradePieceBaseVM y)
			{
				int num = x.UpgradePieceTier.CompareTo(y.UpgradePieceTier);
				if (num != 0)
				{
					return num;
				}
				return this.ResolveEquality(x, y);
			}

			// Token: 0x0600052E RID: 1326 RVA: 0x0001679A File Offset: 0x0001499A
			private int ResolveEquality(ShipUpgradePieceBaseVM x, ShipUpgradePieceBaseVM y)
			{
				return x.Name.CompareTo(y.Name);
			}
		}
	}
}
