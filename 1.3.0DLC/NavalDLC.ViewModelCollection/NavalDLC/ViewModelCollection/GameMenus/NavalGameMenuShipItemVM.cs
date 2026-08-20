using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.GameMenus
{
	// Token: 0x0200003A RID: 58
	public class NavalGameMenuShipItemVM : ViewModel
	{
		// Token: 0x060004A5 RID: 1189 RVA: 0x00015357 File Offset: 0x00013557
		public NavalGameMenuShipItemVM(Ship ship, Action onToggled)
		{
			this.Ship = ship;
			this._onToggled = onToggled;
			this.RefreshValues();
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00015374 File Offset: 0x00013574
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.PrefabId = NavalUIHelper.GetPrefabIdOfShipHull(this.Ship.ShipHull);
			this.Name = this.Ship.Name.ToString();
			this.HullName = this.Ship.ShipHull.Name.ToString();
			this.HasCustomName = (this.Name != this.HullName);
			this.MaxHitPoints = this.Ship.MaxHitPoints;
			this.CurrentHitPoints = this.Ship.HitPoints;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00015407 File Offset: 0x00013607
		public void ExecuteToggleSelect()
		{
			if (this.IsDisabled)
			{
				return;
			}
			this.IsSelected = !this.IsSelected;
			Action onToggled = this._onToggled;
			if (onToggled == null)
			{
				return;
			}
			onToggled();
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00015434 File Offset: 0x00013634
		public void ExecuteLink()
		{
			Campaign.Current.EncyclopediaManager.GoToLink(Campaign.Current.EncyclopediaManager.GetIdentifier(typeof(ShipHull)) + "-" + this.Ship.ShipHull.StringId);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00015483 File Offset: 0x00013683
		public void ExecuteBeginHint()
		{
			InformationManager.ShowTooltip(typeof(Ship), new object[]
			{
				this.Ship
			});
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000154A3 File Offset: 0x000136A3
		public void ExecuteEndHint()
		{
			InformationManager.HideTooltip();
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x000154AA File Offset: 0x000136AA
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x000154B2 File Offset: 0x000136B2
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

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x000154D0 File Offset: 0x000136D0
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x000154D8 File Offset: 0x000136D8
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabled;
			}
			set
			{
				if (value != this._isDisabled)
				{
					this._isDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x000154F6 File Offset: 0x000136F6
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x000154FE File Offset: 0x000136FE
		[DataSourceProperty]
		public bool HasCustomName
		{
			get
			{
				return this._hasCustomName;
			}
			set
			{
				if (value != this._hasCustomName)
				{
					this._hasCustomName = value;
					base.OnPropertyChangedWithValue(value, "HasCustomName");
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0001551C File Offset: 0x0001371C
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00015524 File Offset: 0x00013724
		[DataSourceProperty]
		public float MaxHitPoints
		{
			get
			{
				return this._maxHitPoints;
			}
			set
			{
				if (value != this._maxHitPoints)
				{
					this._maxHitPoints = value;
					base.OnPropertyChangedWithValue(value, "MaxHitPoints");
				}
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00015542 File Offset: 0x00013742
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x0001554A File Offset: 0x0001374A
		[DataSourceProperty]
		public float CurrentHitPoints
		{
			get
			{
				return this._currentHitPoints;
			}
			set
			{
				if (value != this._currentHitPoints)
				{
					this._currentHitPoints = value;
					base.OnPropertyChangedWithValue(value, "CurrentHitPoints");
				}
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00015568 File Offset: 0x00013768
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x00015570 File Offset: 0x00013770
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00015593 File Offset: 0x00013793
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0001559B File Offset: 0x0001379B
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

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x000155BE File Offset: 0x000137BE
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x000155C6 File Offset: 0x000137C6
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

		// Token: 0x040001D3 RID: 467
		public readonly Ship Ship;

		// Token: 0x040001D4 RID: 468
		private readonly Action _onToggled;

		// Token: 0x040001D5 RID: 469
		private bool _isSelected;

		// Token: 0x040001D6 RID: 470
		private bool _isDisabled;

		// Token: 0x040001D7 RID: 471
		private bool _hasCustomName;

		// Token: 0x040001D8 RID: 472
		private float _maxHitPoints;

		// Token: 0x040001D9 RID: 473
		private float _currentHitPoints;

		// Token: 0x040001DA RID: 474
		private string _prefabId;

		// Token: 0x040001DB RID: 475
		private string _name;

		// Token: 0x040001DC RID: 476
		private string _hullName;
	}
}
