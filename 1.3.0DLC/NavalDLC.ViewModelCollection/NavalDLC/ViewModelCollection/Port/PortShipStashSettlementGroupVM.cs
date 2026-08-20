using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x0200000E RID: 14
	public class PortShipStashSettlementGroupVM : ViewModel
	{
		// Token: 0x0600007C RID: 124 RVA: 0x000063E0 File Offset: 0x000045E0
		public PortShipStashSettlementGroupVM(Settlement settlement, Action<PortShipStashSettlementGroupVM> onSelect)
		{
			this._onSelect = onSelect;
			this.SettlementName = settlement.Name.ToString();
			SettlementComponent settlementComponent = settlement.SettlementComponent;
			this.SettlementIconName = ((settlementComponent == null) ? "placeholder" : (settlementComponent.BackgroundMeshName + "_t"));
			this.Ships = new MBBindingList<PortShipStashItemVM>();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000643D File Offset: 0x0000463D
		public void ExecuteSelect()
		{
			Action<PortShipStashSettlementGroupVM> onSelect = this._onSelect;
			if (onSelect == null)
			{
				return;
			}
			onSelect(this);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00006450 File Offset: 0x00004650
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00006458 File Offset: 0x00004658
		[DataSourceProperty]
		public string SettlementIconName
		{
			get
			{
				return this._settlementIconName;
			}
			set
			{
				if (value != this._settlementIconName)
				{
					this._settlementIconName = value;
					base.OnPropertyChangedWithValue<string>(value, "SettlementIconName");
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000647B File Offset: 0x0000467B
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00006483 File Offset: 0x00004683
		[DataSourceProperty]
		public string SettlementName
		{
			get
			{
				return this._settlementName;
			}
			set
			{
				if (value != this._settlementName)
				{
					this._settlementName = value;
					base.OnPropertyChangedWithValue<string>(value, "SettlementName");
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000064A6 File Offset: 0x000046A6
		// (set) Token: 0x06000083 RID: 131 RVA: 0x000064AE File Offset: 0x000046AE
		[DataSourceProperty]
		public MBBindingList<PortShipStashItemVM> Ships
		{
			get
			{
				return this._ships;
			}
			set
			{
				if (value != this._ships)
				{
					this._ships = value;
					base.OnPropertyChangedWithValue<MBBindingList<PortShipStashItemVM>>(value, "Ships");
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000064CC File Offset: 0x000046CC
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000064D4 File Offset: 0x000046D4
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

		// Token: 0x04000030 RID: 48
		private readonly Action<PortShipStashSettlementGroupVM> _onSelect;

		// Token: 0x04000031 RID: 49
		private string _settlementIconName;

		// Token: 0x04000032 RID: 50
		private string _settlementName;

		// Token: 0x04000033 RID: 51
		private MBBindingList<PortShipStashItemVM> _ships;

		// Token: 0x04000034 RID: 52
		private bool _isSelected;
	}
}
