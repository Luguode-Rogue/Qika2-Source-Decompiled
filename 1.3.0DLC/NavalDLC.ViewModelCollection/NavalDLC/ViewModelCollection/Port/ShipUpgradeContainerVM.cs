using System;
using System.Collections.Generic;
using NavalDLC.ViewModelCollection.Port.PortScreenHandlers;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000016 RID: 22
	public class ShipUpgradeContainerVM : ViewModel
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x0000AB44 File Offset: 0x00008D44
		public ShipUpgradeContainerVM(Ship ship)
		{
			this.UpgradeSlots = new MBBindingList<ShipUpgradeSlotBaseVM>();
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				this.UpgradeSlots.Add(new ShipUpgradeSlotVM(ship, keyValuePair.Value.GetSlotTypeName(), keyValuePair.Key, keyValuePair.Value.TypeId, new Action<ShipUpgradeSlotBaseVM>(this.OnSlotSelectedAux)));
			}
			if (ship.CanEquipFigurehead)
			{
				this.UpgradeSlots.Add(new ShipFigureheadSlotVM(ship, new TextObject("{=YLbBHN0Z}Figurehead", null), "figurehead", "figurehead", new Action<ShipUpgradeSlotBaseVM>(this.OnSlotSelectedAux)));
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000AC1C File Offset: 0x00008E1C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.UpgradeSlots.ApplyActionOnAllItems(delegate(ShipUpgradeSlotBaseVM us)
			{
				us.RefreshValues();
			});
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000AC4E File Offset: 0x00008E4E
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.UpgradeSlots.ApplyActionOnAllItems(delegate(ShipUpgradeSlotBaseVM us)
			{
				us.OnFinalize();
			});
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000AC80 File Offset: 0x00008E80
		public void ResetUpgradePieces()
		{
			this.UpgradeSlots.ApplyActionOnAllItems(delegate(ShipUpgradeSlotBaseVM s)
			{
				s.ResetPieces();
			});
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000ACAC File Offset: 0x00008EAC
		public void UpdateEnabledStatus(in PortActionInfo actionInfo)
		{
			this.CanTradeUpgrades = actionInfo.IsEnabled;
			for (int i = 0; i < this.UpgradeSlots.Count; i++)
			{
				this.UpgradeSlots[i].UpdateEnabledStatus(actionInfo);
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000ACF0 File Offset: 0x00008EF0
		private void OnSlotSelectedAux(ShipUpgradeSlotBaseVM slot)
		{
			if (this.SelectedSlot != null && this.SelectedSlot == slot)
			{
				this.SelectedSlot = null;
				ShipUpgradeContainerVM.ShipSlotSelectedDelegate onSlotSelected = ShipUpgradeContainerVM.OnSlotSelected;
				if (onSlotSelected == null)
				{
					return;
				}
				onSlotSelected(this.SelectedSlot);
				return;
			}
			else
			{
				if (slot != null && slot.AvailablePieces.Count == 0 && !slot.HasSelectedPiece)
				{
					return;
				}
				this.SelectedSlot = slot;
				ShipUpgradeContainerVM.ShipSlotSelectedDelegate onSlotSelected2 = ShipUpgradeContainerVM.OnSlotSelected;
				if (onSlotSelected2 == null)
				{
					return;
				}
				onSlotSelected2(this.SelectedSlot);
				return;
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000AD60 File Offset: 0x00008F60
		public void ExecuteClearSelection()
		{
			ShipUpgradeSlotBaseVM selectedSlot = this.SelectedSlot;
			if (selectedSlot == null)
			{
				return;
			}
			selectedSlot.ExecuteDeselect();
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000AD74 File Offset: 0x00008F74
		public void Update()
		{
			for (int i = 0; i < this.UpgradeSlots.Count; i++)
			{
				this.UpgradeSlots[i].Update();
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000ADA8 File Offset: 0x00008FA8
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x0000ADB0 File Offset: 0x00008FB0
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

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000ADCE File Offset: 0x00008FCE
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x0000ADD6 File Offset: 0x00008FD6
		[DataSourceProperty]
		public bool HasSelectedSlot
		{
			get
			{
				return this._hasSelectedSlot;
			}
			set
			{
				if (value != this._hasSelectedSlot)
				{
					this._hasSelectedSlot = value;
					base.OnPropertyChangedWithValue(value, "HasSelectedSlot");
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000ADF4 File Offset: 0x00008FF4
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000ADFC File Offset: 0x00008FFC
		[DataSourceProperty]
		public ShipUpgradeSlotBaseVM SelectedSlot
		{
			get
			{
				return this._selectedSlot;
			}
			set
			{
				if (value != this._selectedSlot)
				{
					if (this._selectedSlot != null)
					{
						this._selectedSlot.IsSelected = false;
					}
					this._selectedSlot = value;
					base.OnPropertyChangedWithValue<ShipUpgradeSlotBaseVM>(value, "SelectedSlot");
					if (this._selectedSlot != null)
					{
						this._selectedSlot.IsSelected = true;
					}
					this.HasSelectedSlot = (this._selectedSlot != null);
				}
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000AE5C File Offset: 0x0000905C
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000AE64 File Offset: 0x00009064
		[DataSourceProperty]
		public MBBindingList<ShipUpgradeSlotBaseVM> UpgradeSlots
		{
			get
			{
				return this._upgradeSlots;
			}
			set
			{
				if (value != this._upgradeSlots)
				{
					this._upgradeSlots = value;
					base.OnPropertyChangedWithValue<MBBindingList<ShipUpgradeSlotBaseVM>>(value, "UpgradeSlots");
				}
			}
		}

		// Token: 0x040000AD RID: 173
		public static ShipUpgradeContainerVM.ShipSlotSelectedDelegate OnSlotSelected;

		// Token: 0x040000AE RID: 174
		private bool _canTradeUpgrades;

		// Token: 0x040000AF RID: 175
		private bool _hasSelectedSlot;

		// Token: 0x040000B0 RID: 176
		private ShipUpgradeSlotBaseVM _selectedSlot;

		// Token: 0x040000B1 RID: 177
		private MBBindingList<ShipUpgradeSlotBaseVM> _upgradeSlots;

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000521 RID: 1313
		public delegate void ShipSlotSelectedDelegate(ShipUpgradeSlotBaseVM slot);
	}
}
