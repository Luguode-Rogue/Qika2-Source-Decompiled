using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000013 RID: 19
	public class ShipRosterVM : ViewModel
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000986E File Offset: 0x00007A6E
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00009876 File Offset: 0x00007A76
		public PartyBase Owner { get; private set; }

		// Token: 0x06000175 RID: 373 RVA: 0x0000987F File Offset: 0x00007A7F
		public ShipRosterVM(Action onSelected)
		{
			this._onSelected = onSelected;
			this.Ships = new MBBindingList<ShipItemVM>();
			this.Tooltip = new HintViewModel();
			this.RefreshValues();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000098AC File Offset: 0x00007AAC
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject rosterName = this._rosterName;
			this.Name = ((rosterName != null) ? rosterName.ToString() : null);
			this.HasNoShipsText = new TextObject("{=vfXHD89T}No ships available", null).ToString();
			this.ShipCountText = new TextObject("{=nx9Pk1ca}{AMOUNT} {?AMOUNT==1}ship{?}ships{\\?}", null).SetTextVariable("AMOUNT", this.Ships.Count).ToString();
			if (this.HasOwnerCharacter)
			{
				float num = this.Owner.IsMobile ? Campaign.Current.Models.InventoryCapacityModel.CalculateTotalWeightCarried(this.Owner.MobileParty, true, false).ResultNumber : 0f;
				float num2;
				if (!this.Owner.IsMobile || !this.HasAnyShips)
				{
					num2 = this._ships.Sum((ShipItemVM x) => x.Ship.InventoryCapacity);
				}
				else
				{
					num2 = Campaign.Current.Models.InventoryCapacityModel.CalculateInventoryCapacity(this.Owner.MobileParty, true, false, 0, 0, 0, false).ResultNumber;
				}
				float num3 = num2;
				this.WeightText = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)num).SetTextVariable("RIGHT", (int)num3).ToString();
				this.IsWeightDangerous = (num > num3);
				int numberOfAllMembers = this.Owner.NumberOfAllMembers;
				int num4 = this._ships.Sum((ShipItemVM x) => x.Ship.TotalCrewCapacity);
				this.TroopCountText = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", numberOfAllMembers).SetTextVariable("RIGHT", num4).ToString();
				this.IsTroopCountDangerous = (numberOfAllMembers > num4);
			}
			else
			{
				this.WeightText = string.Empty;
				this.TroopCountText = string.Empty;
				this.IsWeightDangerous = false;
				this.IsTroopCountDangerous = false;
			}
			if (!this.HasAnyShips)
			{
				this.Tooltip.HintText = new TextObject("{=vfXHD89T}No ships available", null);
			}
			else if (this.IsTroopCountDangerous)
			{
				this.Tooltip.HintText = new TextObject("{=LPUWr7J1}Over the troop limit, sailing speed will be negatively affected!", null);
			}
			else if (this.IsWeightDangerous)
			{
				this.Tooltip.HintText = new TextObject("{=qSRbt9qc}Over the carrying limit, sailing speed will be negatively affected!", null);
			}
			else
			{
				this.Tooltip.HintText = null;
			}
			this.Ships.ApplyActionOnAllItems(delegate(ShipItemVM s)
			{
				s.RefreshValues();
			});
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00009B33 File Offset: 0x00007D33
		public void SetRosterName(TextObject rosterName)
		{
			this._rosterName = rosterName;
			this.RefreshValues();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00009B44 File Offset: 0x00007D44
		public void SetRosterOwner(PartyBase owner)
		{
			this.Owner = owner;
			this.HasOwnerCharacter = (this.Owner != null && this.Owner.LeaderHero != null);
			PartyBase owner2 = this.Owner;
			this.IsTownShipyard = (owner2 != null && owner2.IsSettlement && this.Owner.Settlement.HasPort);
			int townShipyardLevel;
			if (!this.IsTownShipyard)
			{
				townShipyardLevel = 0;
			}
			else
			{
				Town town = this.Owner.Settlement.Town;
				int? num;
				if (town == null)
				{
					num = null;
				}
				else
				{
					Building shipyard = town.GetShipyard();
					num = ((shipyard != null) ? new int?(shipyard.CurrentLevel) : null);
				}
				townShipyardLevel = (num ?? 0);
			}
			this.TownShipyardLevel = townShipyardLevel;
			CharacterImageIdentifierVM ownerCharacterVisual = this.OwnerCharacterVisual;
			if (ownerCharacterVisual != null)
			{
				ownerCharacterVisual.OnFinalize();
			}
			if (this.HasOwnerCharacter)
			{
				this.OwnerCharacterVisual = new CharacterImageIdentifierVM(CharacterCode.CreateFrom(this.Owner.LeaderHero.CharacterObject));
			}
			else
			{
				this.OwnerCharacterVisual = null;
			}
			this.RefreshValues();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00009C50 File Offset: 0x00007E50
		public void RefreshShips(MBReadOnlyList<ShipItemVM> removedShips, MBReadOnlyList<ShipItemVM> addedShips, MBReadOnlyList<Ship> orderedShipsList)
		{
			for (int i = 0; i < removedShips.Count; i++)
			{
				this.Ships.Remove(removedShips[i]);
			}
			for (int j = 0; j < addedShips.Count; j++)
			{
				this.Ships.Add(addedShips[j]);
			}
			this.Ships.Sort(new ShipRosterVM.PortShipVMComparer(orderedShipsList));
			this.HasAnyShips = (this.Ships.Count > 0);
			this.HasMultipleShips = (this.Ships.Count > 1);
			this.RefreshValues();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00009CE3 File Offset: 0x00007EE3
		public void ExecuteSelectRoster()
		{
			Action onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00009CF8 File Offset: 0x00007EF8
		public override void OnFinalize()
		{
			base.OnFinalize();
			foreach (ShipItemVM shipItemVM in this.Ships)
			{
				shipItemVM.OnFinalize();
			}
			this.Ships.Clear();
			CharacterImageIdentifierVM ownerCharacterVisual = this.OwnerCharacterVisual;
			if (ownerCharacterVisual != null)
			{
				ownerCharacterVisual.OnFinalize();
			}
			this.OwnerCharacterVisual = null;
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00009D6C File Offset: 0x00007F6C
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00009D74 File Offset: 0x00007F74
		[DataSourceProperty]
		public bool HasAnyShips
		{
			get
			{
				return this._hasAnyShips;
			}
			set
			{
				if (value != this._hasAnyShips)
				{
					this._hasAnyShips = value;
					base.OnPropertyChangedWithValue(value, "HasAnyShips");
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00009D92 File Offset: 0x00007F92
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00009D9A File Offset: 0x00007F9A
		[DataSourceProperty]
		public bool HasMultipleShips
		{
			get
			{
				return this._hasMultipleShips;
			}
			set
			{
				if (value != this._hasMultipleShips)
				{
					this._hasMultipleShips = value;
					base.OnPropertyChangedWithValue(value, "HasMultipleShips");
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009DB8 File Offset: 0x00007FB8
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00009DC0 File Offset: 0x00007FC0
		[DataSourceProperty]
		public bool HasOwnerCharacter
		{
			get
			{
				return this._hasOwnerCharacter;
			}
			set
			{
				if (value != this._hasOwnerCharacter)
				{
					this._hasOwnerCharacter = value;
					base.OnPropertyChangedWithValue(value, "HasOwnerCharacter");
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00009DDE File Offset: 0x00007FDE
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00009DE6 File Offset: 0x00007FE6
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00009E04 File Offset: 0x00008004
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00009E0C File Offset: 0x0000800C
		[DataSourceProperty]
		public bool IsTownShipyard
		{
			get
			{
				return this._isTownShipyard;
			}
			set
			{
				if (value != this._isTownShipyard)
				{
					this._isTownShipyard = value;
					base.OnPropertyChangedWithValue(value, "IsTownShipyard");
				}
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00009E2A File Offset: 0x0000802A
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00009E32 File Offset: 0x00008032
		[DataSourceProperty]
		public int TownShipyardLevel
		{
			get
			{
				return this._townShipyardLevel;
			}
			set
			{
				if (value != this._townShipyardLevel)
				{
					this._townShipyardLevel = value;
					base.OnPropertyChangedWithValue(value, "TownShipyardLevel");
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00009E50 File Offset: 0x00008050
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00009E58 File Offset: 0x00008058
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00009E7B File Offset: 0x0000807B
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00009E83 File Offset: 0x00008083
		[DataSourceProperty]
		public string HasNoShipsText
		{
			get
			{
				return this._hasNoShipsText;
			}
			set
			{
				if (value != this._hasNoShipsText)
				{
					this._hasNoShipsText = value;
					base.OnPropertyChangedWithValue<string>(value, "HasNoShipsText");
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00009EA6 File Offset: 0x000080A6
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00009EAE File Offset: 0x000080AE
		[DataSourceProperty]
		public string ShipCountText
		{
			get
			{
				return this._shipCountText;
			}
			set
			{
				if (value != this._shipCountText)
				{
					this._shipCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "ShipCountText");
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00009ED1 File Offset: 0x000080D1
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00009ED9 File Offset: 0x000080D9
		[DataSourceProperty]
		public string WeightText
		{
			get
			{
				return this._weightText;
			}
			set
			{
				if (value != this._weightText)
				{
					this._weightText = value;
					base.OnPropertyChangedWithValue<string>(value, "WeightText");
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00009EFC File Offset: 0x000080FC
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00009F04 File Offset: 0x00008104
		[DataSourceProperty]
		public string TroopCountText
		{
			get
			{
				return this._troopCountText;
			}
			set
			{
				if (value != this._troopCountText)
				{
					this._troopCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "TroopCountText");
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00009F27 File Offset: 0x00008127
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00009F2F File Offset: 0x0000812F
		[DataSourceProperty]
		public bool IsWeightDangerous
		{
			get
			{
				return this._isWeightDangerous;
			}
			set
			{
				if (value != this._isWeightDangerous)
				{
					this._isWeightDangerous = value;
					base.OnPropertyChangedWithValue(value, "IsWeightDangerous");
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00009F4D File Offset: 0x0000814D
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00009F55 File Offset: 0x00008155
		[DataSourceProperty]
		public bool IsTroopCountDangerous
		{
			get
			{
				return this._isTroopCountDangerous;
			}
			set
			{
				if (value != this._isTroopCountDangerous)
				{
					this._isTroopCountDangerous = value;
					base.OnPropertyChangedWithValue(value, "IsTroopCountDangerous");
				}
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00009F73 File Offset: 0x00008173
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00009F7B File Offset: 0x0000817B
		[DataSourceProperty]
		public MBBindingList<ShipItemVM> Ships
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
					base.OnPropertyChangedWithValue<MBBindingList<ShipItemVM>>(value, "Ships");
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00009F99 File Offset: 0x00008199
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00009FA1 File Offset: 0x000081A1
		[DataSourceProperty]
		public CharacterImageIdentifierVM OwnerCharacterVisual
		{
			get
			{
				return this._ownerVisual;
			}
			set
			{
				if (value != this._ownerVisual)
				{
					this._ownerVisual = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "OwnerCharacterVisual");
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00009FBF File Offset: 0x000081BF
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00009FC7 File Offset: 0x000081C7
		[DataSourceProperty]
		public HintViewModel Tooltip
		{
			get
			{
				return this._tooltip;
			}
			set
			{
				if (value != this._tooltip)
				{
					this._tooltip = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "Tooltip");
				}
			}
		}

		// Token: 0x04000092 RID: 146
		private TextObject _rosterName;

		// Token: 0x04000093 RID: 147
		private readonly Action _onSelected;

		// Token: 0x04000094 RID: 148
		private bool _hasAnyShips;

		// Token: 0x04000095 RID: 149
		private bool _hasMultipleShips;

		// Token: 0x04000096 RID: 150
		private bool _hasOwnerCharacter;

		// Token: 0x04000097 RID: 151
		private bool _isSelected;

		// Token: 0x04000098 RID: 152
		private bool _isTownShipyard;

		// Token: 0x04000099 RID: 153
		private int _townShipyardLevel;

		// Token: 0x0400009A RID: 154
		private string _name;

		// Token: 0x0400009B RID: 155
		private string _hasNoShipsText;

		// Token: 0x0400009C RID: 156
		private string _shipCountText;

		// Token: 0x0400009D RID: 157
		private string _weightText;

		// Token: 0x0400009E RID: 158
		private string _troopCountText;

		// Token: 0x0400009F RID: 159
		private bool _isWeightDangerous;

		// Token: 0x040000A0 RID: 160
		private bool _isTroopCountDangerous;

		// Token: 0x040000A1 RID: 161
		private MBBindingList<ShipItemVM> _ships;

		// Token: 0x040000A2 RID: 162
		private CharacterImageIdentifierVM _ownerVisual;

		// Token: 0x040000A3 RID: 163
		private HintViewModel _tooltip;

		// Token: 0x02000051 RID: 81
		private class PortShipVMComparer : IComparer<ShipItemVM>
		{
			// Token: 0x06000514 RID: 1300 RVA: 0x00016681 File Offset: 0x00014881
			public PortShipVMComparer(MBReadOnlyList<Ship> orderedShipsList)
			{
				this._orderedShipsList = orderedShipsList;
			}

			// Token: 0x06000515 RID: 1301 RVA: 0x00016690 File Offset: 0x00014890
			public int Compare(ShipItemVM x, ShipItemVM y)
			{
				int num = this._orderedShipsList.IndexOf(x.Ship);
				int value = this._orderedShipsList.IndexOf(y.Ship);
				return num.CompareTo(value);
			}

			// Token: 0x04000202 RID: 514
			private readonly MBReadOnlyList<Ship> _orderedShipsList;
		}
	}
}
