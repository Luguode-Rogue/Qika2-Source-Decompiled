using System;
using System.Linq;
using NavalDLC.ViewModelCollection.Port.PortScreenHandlers;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000012 RID: 18
	public class ShipItemVM : ViewModel
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600012F RID: 303 RVA: 0x00008F4C File Offset: 0x0000714C
		// (remove) Token: 0x06000130 RID: 304 RVA: 0x00008F80 File Offset: 0x00007180
		public static event Action<ShipItemVM> OnSelected;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000131 RID: 305 RVA: 0x00008FB4 File Offset: 0x000071B4
		// (remove) Token: 0x06000132 RID: 306 RVA: 0x00008FE8 File Offset: 0x000071E8
		public static event Action<ShipItemVM, string> OnRenamed;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000133 RID: 307 RVA: 0x0000901C File Offset: 0x0000721C
		// (remove) Token: 0x06000134 RID: 308 RVA: 0x00009050 File Offset: 0x00007250
		public static event Action<ShipItemVM> OnNameReset;

		// Token: 0x06000135 RID: 309 RVA: 0x00009084 File Offset: 0x00007284
		public ShipItemVM(Ship ship)
		{
			this.Ship = ship;
			this.PrefabId = NavalUIHelper.GetPrefabIdOfShipHull(this.Ship.ShipHull);
			this.Stats = new ShipStatsVM(this.Ship);
			this.Upgrades = new ShipUpgradeContainerVM(this.Ship);
			this.RefreshValues();
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000090DC File Offset: 0x000072DC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = (this.IsRenamed ? this._changedName : this.Ship.Name.ToString());
			this.HullName = this.Ship.ShipHull.Name.ToString();
			this.Upgrades.RefreshValues();
			this.Stats.RefreshValues();
			this.RefreshHpStrings();
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000914C File Offset: 0x0000734C
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.Upgrades.OnFinalize();
			this.Stats.OnFinalize();
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000916C File Offset: 0x0000736C
		public void RefreshProperties(PortScreenHandler handler)
		{
			this.IsBought = handler.ShipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == this.Ship);
			this.IsSold = handler.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == this.Ship);
			this.IsRepaired = handler.ShipsToRepair.Contains(this.Ship);
			this.IsRenamed = handler.ShipsToRename.Any((PortScreenHandler.ShipRenameInfo s) => s.Ship == this.Ship);
			this.IsStashed = handler.ShipsToStash.Any((Ship s) => s == this.Ship);
			this.IsRetrievedFromStash = handler.ShipsToRetrieveFromStash.Any((Ship s) => s == this.Ship);
			this.InitialHp = this.Ship.HitPoints;
			this.MaxHp = this.Ship.MaxHitPoints;
			this.CurrentHp = (this.IsRepaired ? this.Ship.MaxHitPoints : this.Ship.HitPoints);
			this.IsHealthRelevant = (this.InitialHp < this.MaxHp);
			bool hasChanges;
			if (!this.IsBought && !this.IsSold && !this.IsRepaired && !this.IsRenamed && !this.IsRetrievedFromStash && !this.IsStashed)
			{
				hasChanges = this.Upgrades.UpgradeSlots.Any((ShipUpgradeSlotBaseVM s) => s.IsChanged);
			}
			else
			{
				hasChanges = true;
			}
			this.HasChanges = hasChanges;
			if (handler.LeftShips.Contains(this.Ship))
			{
				PortActionInfo canBuyShip = handler.GetCanBuyShip(this.Ship);
				this.Price = ((canBuyShip.IsRelevant && canBuyShip.IsEnabled) ? canBuyShip.GoldCost : 0);
			}
			else
			{
				PortActionInfo canSellShip = handler.GetCanSellShip(this.Ship);
				this.Price = ((canSellShip.IsRelevant && canSellShip.IsEnabled) ? canSellShip.GoldCost : 0);
			}
			this.RefreshValues();
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00009358 File Offset: 0x00007558
		public void ExecuteChangeShipName()
		{
			InformationManager.ShowTextInquiry(new TextInquiryData(new TextObject("{=rO84r0W1}Change Ship Name", null).ToString(), string.Empty, true, true, GameTexts.FindText("str_done", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action<string>(this.OnChangeShipNameDone), null, false, new Func<string, Tuple<bool, string>>(NavalUIHelper.IsStringApplicableForShipName), "", ""), false, false);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000093CC File Offset: 0x000075CC
		public void ExecuteSelect()
		{
			Action<ShipItemVM> onSelected = ShipItemVM.OnSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000093DE File Offset: 0x000075DE
		public void ExecuteResetShipName()
		{
			if (this.IsRenamed)
			{
				this._changedName = string.Empty;
				Action<ShipItemVM> onNameReset = ShipItemVM.OnNameReset;
				if (onNameReset == null)
				{
					return;
				}
				onNameReset(this);
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00009403 File Offset: 0x00007603
		private void OnChangeShipNameDone(string newName)
		{
			if (newName != this.Name)
			{
				this._changedName = newName;
				Action<ShipItemVM, string> onRenamed = ShipItemVM.OnRenamed;
				if (onRenamed == null)
				{
					return;
				}
				onRenamed(this, newName);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000942C File Offset: 0x0000762C
		private void RefreshHpStrings()
		{
			this.CurrentHpText = ((int)this.CurrentHp).ToString();
			this.MaxHpText = ((int)this.MaxHp).ToString();
			this.SeparatorText = " / ";
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000946E File Offset: 0x0000766E
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00009476 File Offset: 0x00007676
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00009494 File Offset: 0x00007694
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0000949C File Offset: 0x0000769C
		[DataSourceProperty]
		public bool IsRepaired
		{
			get
			{
				return this._isRepaired;
			}
			set
			{
				if (value != this._isRepaired)
				{
					this._isRepaired = value;
					base.OnPropertyChangedWithValue(value, "IsRepaired");
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000142 RID: 322 RVA: 0x000094BA File Offset: 0x000076BA
		// (set) Token: 0x06000143 RID: 323 RVA: 0x000094C2 File Offset: 0x000076C2
		[DataSourceProperty]
		public bool IsRenamed
		{
			get
			{
				return this._isRenamed;
			}
			set
			{
				if (value != this._isRenamed)
				{
					this._isRenamed = value;
					base.OnPropertyChangedWithValue(value, "IsRenamed");
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000094E0 File Offset: 0x000076E0
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000094E8 File Offset: 0x000076E8
		[DataSourceProperty]
		public bool IsStashed
		{
			get
			{
				return this._isStashed;
			}
			set
			{
				if (value != this._isStashed)
				{
					this._isStashed = value;
					base.OnPropertyChangedWithValue(value, "IsStashed");
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00009506 File Offset: 0x00007706
		// (set) Token: 0x06000147 RID: 327 RVA: 0x0000950E File Offset: 0x0000770E
		[DataSourceProperty]
		public bool IsRetrievedFromStash
		{
			get
			{
				return this._isRetrievedFromStash;
			}
			set
			{
				if (value != this._isRetrievedFromStash)
				{
					this._isRetrievedFromStash = value;
					base.OnPropertyChangedWithValue(value, "IsRetrievedFromStash");
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000952C File Offset: 0x0000772C
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00009534 File Offset: 0x00007734
		[DataSourceProperty]
		public bool PlayerCanChangeShipName
		{
			get
			{
				return this._playerCanChangeShipName;
			}
			set
			{
				if (value != this._playerCanChangeShipName)
				{
					this._playerCanChangeShipName = value;
					base.OnPropertyChangedWithValue(value, "PlayerCanChangeShipName");
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00009552 File Offset: 0x00007752
		// (set) Token: 0x0600014B RID: 331 RVA: 0x0000955A File Offset: 0x0000775A
		[DataSourceProperty]
		public bool IsSold
		{
			get
			{
				return this._isSold;
			}
			set
			{
				if (value != this._isSold)
				{
					this._isSold = value;
					base.OnPropertyChangedWithValue(value, "IsSold");
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00009578 File Offset: 0x00007778
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00009580 File Offset: 0x00007780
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000959E File Offset: 0x0000779E
		// (set) Token: 0x0600014F RID: 335 RVA: 0x000095A6 File Offset: 0x000077A6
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000095C4 File Offset: 0x000077C4
		// (set) Token: 0x06000151 RID: 337 RVA: 0x000095CC File Offset: 0x000077CC
		[DataSourceProperty]
		public bool IsBought
		{
			get
			{
				return this._isBought;
			}
			set
			{
				if (value != this._isBought)
				{
					this._isBought = value;
					base.OnPropertyChangedWithValue(value, "IsBought");
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000152 RID: 338 RVA: 0x000095EA File Offset: 0x000077EA
		// (set) Token: 0x06000153 RID: 339 RVA: 0x000095F2 File Offset: 0x000077F2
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
					this.RefreshHpStrings();
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00009616 File Offset: 0x00007816
		// (set) Token: 0x06000155 RID: 341 RVA: 0x0000961E File Offset: 0x0000781E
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
					this.RefreshHpStrings();
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00009642 File Offset: 0x00007842
		// (set) Token: 0x06000157 RID: 343 RVA: 0x0000964A File Offset: 0x0000784A
		[DataSourceProperty]
		public string CurrentHpText
		{
			get
			{
				return this._currentHpText;
			}
			set
			{
				if (value != this._currentHpText)
				{
					this._currentHpText = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentHpText");
				}
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000966D File Offset: 0x0000786D
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00009675 File Offset: 0x00007875
		[DataSourceProperty]
		public string MaxHpText
		{
			get
			{
				return this._maxHpText;
			}
			set
			{
				if (value != this._maxHpText)
				{
					this._maxHpText = value;
					base.OnPropertyChangedWithValue<string>(value, "MaxHpText");
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00009698 File Offset: 0x00007898
		// (set) Token: 0x0600015B RID: 347 RVA: 0x000096A0 File Offset: 0x000078A0
		[DataSourceProperty]
		public string SeparatorText
		{
			get
			{
				return this._separatorText;
			}
			set
			{
				if (value != this._separatorText)
				{
					this._separatorText = value;
					base.OnPropertyChangedWithValue<string>(value, "SeparatorText");
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600015C RID: 348 RVA: 0x000096C3 File Offset: 0x000078C3
		// (set) Token: 0x0600015D RID: 349 RVA: 0x000096CB File Offset: 0x000078CB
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

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600015E RID: 350 RVA: 0x000096EE File Offset: 0x000078EE
		// (set) Token: 0x0600015F RID: 351 RVA: 0x000096F6 File Offset: 0x000078F6
		[DataSourceProperty]
		public string HullName
		{
			get
			{
				return this._hullName;
			}
			set
			{
				if (value != this._hullName)
				{
					this._hullName = value;
					base.OnPropertyChangedWithValue<string>(value, "HullName");
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00009719 File Offset: 0x00007919
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00009721 File Offset: 0x00007921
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00009744 File Offset: 0x00007944
		// (set) Token: 0x06000163 RID: 355 RVA: 0x0000974C File Offset: 0x0000794C
		[DataSourceProperty]
		public bool IsNight
		{
			get
			{
				return this._isNight;
			}
			set
			{
				if (value != this._isNight)
				{
					this._isNight = value;
					base.OnPropertyChangedWithValue(value, "IsNight");
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000976A File Offset: 0x0000796A
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00009772 File Offset: 0x00007972
		[DataSourceProperty]
		public int Price
		{
			get
			{
				return this._price;
			}
			set
			{
				if (value != this._price)
				{
					this._price = value;
					base.OnPropertyChangedWithValue(value, "Price");
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00009790 File Offset: 0x00007990
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00009798 File Offset: 0x00007998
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000168 RID: 360 RVA: 0x000097B6 File Offset: 0x000079B6
		// (set) Token: 0x06000169 RID: 361 RVA: 0x000097BE File Offset: 0x000079BE
		[DataSourceProperty]
		public HintViewModel ChangeShipNameHint
		{
			get
			{
				return this._changeShipNameHint;
			}
			set
			{
				if (value != this._changeShipNameHint)
				{
					this._changeShipNameHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ChangeShipNameHint");
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000097DC File Offset: 0x000079DC
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000097E4 File Offset: 0x000079E4
		[DataSourceProperty]
		public ShipStatsVM Stats
		{
			get
			{
				return this._stats;
			}
			set
			{
				if (value != this._stats)
				{
					this._stats = value;
					base.OnPropertyChangedWithValue<ShipStatsVM>(value, "Stats");
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00009802 File Offset: 0x00007A02
		// (set) Token: 0x0600016D RID: 365 RVA: 0x0000980A File Offset: 0x00007A0A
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

		// Token: 0x04000074 RID: 116
		public readonly Ship Ship;

		// Token: 0x04000078 RID: 120
		private string _changedName;

		// Token: 0x04000079 RID: 121
		private bool _isSelected;

		// Token: 0x0400007A RID: 122
		private bool _playerCanChangeShipName;

		// Token: 0x0400007B RID: 123
		private bool _isRepaired;

		// Token: 0x0400007C RID: 124
		private float _initialHp;

		// Token: 0x0400007D RID: 125
		private float _currentHp;

		// Token: 0x0400007E RID: 126
		private bool _hasChanges;

		// Token: 0x0400007F RID: 127
		private bool _isRenamed;

		// Token: 0x04000080 RID: 128
		private bool _isStashed;

		// Token: 0x04000081 RID: 129
		private bool _isRetrievedFromStash;

		// Token: 0x04000082 RID: 130
		private float _maxHp;

		// Token: 0x04000083 RID: 131
		private bool _isSold;

		// Token: 0x04000084 RID: 132
		private string _currentHpText;

		// Token: 0x04000085 RID: 133
		private bool _isBought;

		// Token: 0x04000086 RID: 134
		private string _maxHpText;

		// Token: 0x04000087 RID: 135
		private string _separatorText;

		// Token: 0x04000088 RID: 136
		private string _name;

		// Token: 0x04000089 RID: 137
		private string _hullName;

		// Token: 0x0400008A RID: 138
		private string _prefabId;

		// Token: 0x0400008B RID: 139
		private bool _isNight;

		// Token: 0x0400008C RID: 140
		private int _price;

		// Token: 0x0400008D RID: 141
		public bool _isHealthRelevant;

		// Token: 0x0400008E RID: 142
		private HintViewModel _changeShipNameHint;

		// Token: 0x0400008F RID: 143
		private ShipStatsVM _stats;

		// Token: 0x04000090 RID: 144
		private ShipUpgradeContainerVM _upgrades;
	}
}
