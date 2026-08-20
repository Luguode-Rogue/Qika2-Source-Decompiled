using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x0200000C RID: 12
	public class PortShipStashItemVM : ViewModel
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000057CF File Offset: 0x000039CF
		public Ship CurrentShip
		{
			get
			{
				if (this._shipItemVM == null)
				{
					return this._ship;
				}
				return this._shipItemVM.Ship;
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000057EB File Offset: 0x000039EB
		public PortShipStashItemVM(ShipItemVM shipItemVM, bool isEnabled, Action<PortShipStashItemVM> onToggleSelect)
		{
			this._shipItemVM = shipItemVM;
			this.CreatePortShipStashItemVM(isEnabled, onToggleSelect);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00005802 File Offset: 0x00003A02
		public PortShipStashItemVM(Ship ship, bool isEnabled, Action<PortShipStashItemVM> onToggleSelect)
		{
			this._ship = ship;
			this.CreatePortShipStashItemVM(isEnabled, onToggleSelect);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000581C File Offset: 0x00003A1C
		private void CreatePortShipStashItemVM(bool isEnabled, Action<PortShipStashItemVM> onToggleSelect)
		{
			this.Upgrades = ((this._shipItemVM != null) ? this._shipItemVM.Upgrades : new ShipUpgradeContainerVM(this._ship));
			this.PrefabId = NavalUIHelper.GetPrefabIdOfShipHull(this.CurrentShip.ShipHull);
			this._onToggleSelect = onToggleSelect;
			this.IsEnabled = isEnabled;
			this.Properties = new MBBindingList<PortShipPropertyVM>();
			this.RefreshValues();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005884 File Offset: 0x00003A84
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Properties.Clear();
			this.Upgrades.RefreshValues();
			this.HasChanges = (this._shipItemVM != null && this._shipItemVM.HasChanges);
			this.Name = ((this._shipItemVM != null) ? this._shipItemVM.Name : this.CurrentShip.Name.ToString());
			TextObject value = new TextObject("{=!}{VALUE}", null).SetTextVariable("VALUE", this.CurrentShip.ShipHull.Name.ToString());
			this.Properties.Add(new PortShipPropertyVM(new TextObject("{=wEmx6fZi}Hull", null), value));
			this.InitialHp = this.CurrentShip.HitPoints;
			this.MaxHp = this.CurrentShip.MaxHitPoints;
			this.CurrentHp = ((this._shipItemVM != null && this._shipItemVM.IsRepaired) ? this.MaxHp : this.InitialHp);
			this.IsHealthRelevant = (this.InitialHp < this.MaxHp);
			TextObject value2 = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)this.CurrentHp).SetTextVariable("RIGHT", (int)this.MaxHp);
			this.Properties.Add(new PortShipPropertyVM(new TextObject("{=oBbiVeKE}Hit Points", null), value2));
			TextObject value3 = new TextObject("{=!}{VALUE}", null).SetTextVariable("VALUE", this.CurrentShip.GetCampaignSpeed().ToString("0.##"));
			this.Properties.Add(new PortShipPropertyVM(new TextObject("{=DbERaPfF}Travel Speed", null), value3));
			TextObject value4 = new TextObject("{=!}{VALUE}", null).SetTextVariable("VALUE", this.CurrentShip.GetCombatFactor().ToString("0.##"));
			this.Properties.Add(new PortShipPropertyVM(new TextObject("{=81X52bc3}Combat Factor", null), value4));
			TextObject value5 = new TextObject("{=!}{VALUE}", null).SetTextVariable("VALUE", this.CurrentShip.SeaWorthiness.ToString());
			this.Properties.Add(new PortShipPropertyVM(new TextObject("{=yCzuXN3O}Seaworthiness", null), value5));
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005AC2 File Offset: 0x00003CC2
		public void ExecuteToggleSelect()
		{
			if (!this.IsEnabled)
			{
				return;
			}
			this.IsSelected = !this.IsSelected;
			Action<PortShipStashItemVM> onToggleSelect = this._onToggleSelect;
			if (onToggleSelect == null)
			{
				return;
			}
			onToggleSelect(this);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00005AED File Offset: 0x00003CED
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00005AF5 File Offset: 0x00003CF5
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00005B18 File Offset: 0x00003D18
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00005B20 File Offset: 0x00003D20
		[DataSourceProperty]
		public string PrefabId
		{
			get
			{
				return this._prefabId;
			}
			set
			{
				if (value != this._prefabId)
				{
					this._prefabId = value;
					base.OnPropertyChangedWithValue<string>(value, "PrefabId");
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00005B43 File Offset: 0x00003D43
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00005B4B File Offset: 0x00003D4B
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00005B69 File Offset: 0x00003D69
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00005B71 File Offset: 0x00003D71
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00005B8F File Offset: 0x00003D8F
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00005B97 File Offset: 0x00003D97
		[DataSourceProperty]
		public MBBindingList<PortShipPropertyVM> Properties
		{
			get
			{
				return this._properties;
			}
			set
			{
				if (value != this._properties)
				{
					this._properties = value;
					base.OnPropertyChangedWithValue<MBBindingList<PortShipPropertyVM>>(value, "Properties");
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00005BB5 File Offset: 0x00003DB5
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00005BBD File Offset: 0x00003DBD
		[DataSourceProperty]
		public bool IsHealthRelevant
		{
			get
			{
				return this._isHealthRelevant;
			}
			set
			{
				if (value != this._isHealthRelevant)
				{
					this._isHealthRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsHealthRelevant");
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00005BDB File Offset: 0x00003DDB
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00005BE3 File Offset: 0x00003DE3
		[DataSourceProperty]
		public bool HasChanges
		{
			get
			{
				return this._hasChanges;
			}
			set
			{
				if (value != this._hasChanges)
				{
					this._hasChanges = value;
					base.OnPropertyChangedWithValue(value, "HasChanges");
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00005C01 File Offset: 0x00003E01
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00005C09 File Offset: 0x00003E09
		[DataSourceProperty]
		public float MaxHp
		{
			get
			{
				return this._maxHp;
			}
			set
			{
				if (value != this._maxHp)
				{
					this._maxHp = value;
					base.OnPropertyChangedWithValue(value, "MaxHp");
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00005C27 File Offset: 0x00003E27
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00005C2F File Offset: 0x00003E2F
		[DataSourceProperty]
		public float InitialHp
		{
			get
			{
				return this._initialHp;
			}
			set
			{
				if (value != this._initialHp)
				{
					this._initialHp = value;
					base.OnPropertyChangedWithValue(value, "InitialHp");
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00005C4D File Offset: 0x00003E4D
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00005C55 File Offset: 0x00003E55
		[DataSourceProperty]
		public float CurrentHp
		{
			get
			{
				return this._currentHp;
			}
			set
			{
				if (value != this._currentHp)
				{
					this._currentHp = value;
					base.OnPropertyChangedWithValue(value, "CurrentHp");
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00005C73 File Offset: 0x00003E73
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00005C7B File Offset: 0x00003E7B
		[DataSourceProperty]
		public ShipUpgradeContainerVM Upgrades
		{
			get
			{
				return this._upgrades;
			}
			set
			{
				if (value != this._upgrades)
				{
					this._upgrades = value;
					base.OnPropertyChangedWithValue<ShipUpgradeContainerVM>(value, "Upgrades");
				}
			}
		}

		// Token: 0x04000014 RID: 20
		private readonly ShipItemVM _shipItemVM;

		// Token: 0x04000015 RID: 21
		private readonly Ship _ship;

		// Token: 0x04000016 RID: 22
		private Action<PortShipStashItemVM> _onToggleSelect;

		// Token: 0x04000017 RID: 23
		private string _name;

		// Token: 0x04000018 RID: 24
		private string _prefabId;

		// Token: 0x04000019 RID: 25
		private bool _isEnabled;

		// Token: 0x0400001A RID: 26
		private bool _isSelected;

		// Token: 0x0400001B RID: 27
		private bool _isHealthRelevant;

		// Token: 0x0400001C RID: 28
		private bool _hasChanges;

		// Token: 0x0400001D RID: 29
		private float _maxHp;

		// Token: 0x0400001E RID: 30
		private float _initialHp;

		// Token: 0x0400001F RID: 31
		private float _currentHp;

		// Token: 0x04000020 RID: 32
		private MBBindingList<PortShipPropertyVM> _properties;

		// Token: 0x04000021 RID: 33
		private ShipUpgradeContainerVM _upgrades;
	}
}
