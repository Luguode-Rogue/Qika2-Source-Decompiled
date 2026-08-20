using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.OrderOfBattle
{
	// Token: 0x02000029 RID: 41
	public class NavalOrderOfBattleShipItemVM : ViewModel
	{
		// Token: 0x0600036B RID: 875 RVA: 0x00010D60 File Offset: 0x0000EF60
		public NavalOrderOfBattleShipItemVM(IShipOrigin shipOrigin, Action<NavalOrderOfBattleShipItemVM, bool> onSelected, Func<NavalOrderOfBattleShipItemVM, NavalOrderOfBattleFormationItemVM> findFormationOfShip)
		{
			this._onSelected = onSelected;
			this._findFormationOfShip = findFormationOfShip;
			this.ShipOrigin = shipOrigin;
			this.PrefabId = NavalUIHelper.GetPrefabIdOfShipHull(shipOrigin.Hull);
			Ship ship;
			this.IsFlagship = ((ship = (this.ShipOrigin as Ship)) != null && ship == NavalUIHelper.GetFlagship(ship.Owner));
			this.Tooltip = new BasicTooltipViewModel(() => this._cachedTooltipProperties);
			this.RefreshValues();
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00010DDC File Offset: 0x0000EFDC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ShipName = this.ShipOrigin.Name.ToString();
			if (this.MissionShip != null)
			{
				this.HealthRatio = this.MissionShip.HitPoints / this.MissionShip.MaxHealth;
				this.MainDeckCrewCount = this.MissionShip.Formation.CountOfUnits;
				this.ReserveCrewCount = Mission.Current.GetMissionBehavior<NavalAgentsLogic>().GetReservedTroopsCountOfShip(this.MissionShip);
				this.MainDeckCrewCapacity = this.MissionShip.CrewSizeOnMainDeck;
				this.MainDeckCrewRatio = (float)this.MainDeckCrewCount / (float)(this.MainDeckCrewCapacity + this.ReserveCrewCount);
				this.TotalCrewRatio = (float)(this.MainDeckCrewCount + this.ReserveCrewCount) / (float)(this.MainDeckCrewCapacity + this.ReserveCrewCount);
			}
			else
			{
				this.HealthRatio = this.ShipOrigin.HitPoints / this.ShipOrigin.MaxHitPoints;
				this.MainDeckCrewCount = 0;
				this.ReserveCrewCount = 0;
				this.MainDeckCrewCapacity = this.ShipOrigin.MainDeckCrewCapacity;
				this.MainDeckCrewRatio = 0f;
				this.TotalCrewRatio = 0f;
			}
			this.HealthPercentageAsString = new TextObject("{=gYATKZJp}{NUMBER}%", null).SetTextVariable("NUMBER", ((int)(this.HealthRatio * 100f)).ToString()).ToString();
			this.CrewCountAsString = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", this.MainDeckCrewCount).SetTextVariable("RIGHT", this.MainDeckCrewCapacity).ToString();
			if (this.ReserveCrewCount > 0)
			{
				string variable = GameTexts.FindText("str_plus_with_number", null).SetTextVariable("NUMBER", this.ReserveCrewCount).ToString();
				this.ReserveCrewCountAsString = GameTexts.FindText("str_STR_in_parentheses", null).SetTextVariable("STR", variable).ToString();
			}
			else
			{
				this.ReserveCrewCountAsString = string.Empty;
			}
			this._cachedTooltipProperties = this.GetTooltip();
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00010FD1 File Offset: 0x0000F1D1
		public void ExecuteSelect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleShipItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, true);
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00010FED File Offset: 0x0000F1ED
		public void ExecuteToggleSelect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleShipItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, !this.IsSelected);
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00011011 File Offset: 0x0000F211
		public void ExecuteDeselect()
		{
			if (!this.IsDisabled)
			{
				Action<NavalOrderOfBattleShipItemVM, bool> onSelected = this._onSelected;
				if (onSelected == null)
				{
					return;
				}
				onSelected(this, false);
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00011030 File Offset: 0x0000F230
		private List<TooltipProperty> GetTooltip()
		{
			List<TooltipProperty> list = new List<TooltipProperty>
			{
				new TooltipProperty(this.ShipName, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.Title)
			};
			if (this.IsDisabled)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=cIpPMkry}You can only change your formation's ship when you are not the general.", null).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			Ship ship;
			if ((ship = (this.ShipOrigin as Ship)) != null)
			{
				list.Add(new TooltipProperty(GameTexts.FindText("str_owner", null).ToString(), ship.Owner.Name.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(new TextObject("{=wEmx6fZi}Hull", null).ToString(), ship.ShipHull.Name.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			list.Add(new TooltipProperty(new TextObject("{=sqdzHOPe}Class", null).ToString(), GameTexts.FindText("str_ship_type", this.ShipOrigin.Hull.Type.ToString().ToLowerInvariant()).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			if (this.MissionShip == null)
			{
				string value = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)this.ShipOrigin.HitPoints).SetTextVariable("RIGHT", (int)this.ShipOrigin.MaxHitPoints).ToString();
				list.Add(new TooltipProperty(new TextObject("{=oBbiVeKE}Hit Points", null).ToString(), value, 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(new TextObject("{=TrbfOCyF}Main Deck Crew Capacity", null).ToString(), this.ShipOrigin.MainDeckCrewCapacity.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				int num = this.ShipOrigin.TotalCrewCapacity - this.ShipOrigin.MainDeckCrewCapacity;
				if (num > 0)
				{
					list.Add(new TooltipProperty(new TextObject("{=saS6Sub2}Reserve Crew Capacity", null).ToString(), num.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
			}
			else
			{
				string value2 = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)this.MissionShip.HitPoints).SetTextVariable("RIGHT", (int)this.MissionShip.MaxHealth).ToString();
				list.Add(new TooltipProperty(new TextObject("{=oBbiVeKE}Hit Points", null).ToString(), value2, 0, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(new TextObject("{=LfOIa8eh}Troops On Deck", null).ToString(), this.CrewCountAsString, 0, false, TooltipProperty.TooltipPropertyFlags.None));
				if (this.ReserveCrewCount > 0)
				{
					string value3 = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", this.ReserveCrewCount).SetTextVariable("RIGHT", this.MissionShip.CrewSizeOnLowerDeck).ToString();
					list.Add(new TooltipProperty(new TextObject("{=25fleLuY}Troops In Reserve", null).ToString(), value3, 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
			}
			List<ShipSlotAndPieceName> shipSlotAndPieceNames = this.ShipOrigin.GetShipSlotAndPieceNames();
			if (shipSlotAndPieceNames.Count > 0)
			{
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator)
				{
					OnlyShowWhenExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=zMvUzdKR}Ship Upgrades", null).ToString(), -1, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenExtended = true
				});
				foreach (ShipSlotAndPieceName shipSlotAndPieceName in shipSlotAndPieceNames)
				{
					list.Add(new TooltipProperty(shipSlotAndPieceName.SlotName, shipSlotAndPieceName.PieceName, 0, false, TooltipProperty.TooltipPropertyFlags.None)
					{
						OnlyShowWhenExtended = true
					});
				}
			}
			if (shipSlotAndPieceNames.Count > 0)
			{
				if (Input.IsGamepadActive)
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.GetHotKeyGameText("MapHotKeyCategory", "MapFollowModifier").ToString());
				}
				else
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.FindText("str_game_key_text", "anyalt").ToString());
				}
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenNotExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, GameTexts.FindText("str_map_tooltip_info", null).ToString(), -1, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenNotExtended = true
				});
			}
			return list;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0001149C File Offset: 0x0000F69C
		public bool GetCanBeUnassignedOrMoved()
		{
			if (this.IsDisabled)
			{
				return false;
			}
			Func<NavalOrderOfBattleShipItemVM, NavalOrderOfBattleFormationItemVM> findFormationOfShip = this._findFormationOfShip;
			if (findFormationOfShip == null)
			{
				return true;
			}
			NavalOrderOfBattleFormationItemVM navalOrderOfBattleFormationItemVM = findFormationOfShip(this);
			bool? flag;
			if (navalOrderOfBattleFormationItemVM == null)
			{
				flag = null;
			}
			else
			{
				NavalOrderOfBattleHeroItemVM captain = navalOrderOfBattleFormationItemVM.Captain;
				flag = ((captain != null) ? new bool?(captain.IsMainHero) : null);
			}
			bool? flag2 = flag;
			bool flag3 = true;
			return !(flag2.GetValueOrDefault() == flag3 & flag2 != null);
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0001150A File Offset: 0x0000F70A
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00011512 File Offset: 0x0000F712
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00011530 File Offset: 0x0000F730
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00011538 File Offset: 0x0000F738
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00011556 File Offset: 0x0000F756
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0001155E File Offset: 0x0000F75E
		[DataSourceProperty]
		public bool IsFlagship
		{
			get
			{
				return this._isFlagship;
			}
			set
			{
				if (value != this._isFlagship)
				{
					this._isFlagship = value;
					base.OnPropertyChangedWithValue(value, "IsFlagship");
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0001157C File Offset: 0x0000F77C
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00011584 File Offset: 0x0000F784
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

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000115A7 File Offset: 0x0000F7A7
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000115AF File Offset: 0x0000F7AF
		[DataSourceProperty]
		public string ShipName
		{
			get
			{
				return this._shipName;
			}
			set
			{
				if (value != this._shipName)
				{
					this._shipName = value;
					base.OnPropertyChangedWithValue<string>(value, "ShipName");
				}
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600037C RID: 892 RVA: 0x000115D2 File Offset: 0x0000F7D2
		// (set) Token: 0x0600037D RID: 893 RVA: 0x000115DA File Offset: 0x0000F7DA
		[DataSourceProperty]
		public float HealthRatio
		{
			get
			{
				return this._healthRatio;
			}
			set
			{
				if (value != this._healthRatio)
				{
					this._healthRatio = value;
					base.OnPropertyChangedWithValue(value, "HealthRatio");
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000115F8 File Offset: 0x0000F7F8
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00011600 File Offset: 0x0000F800
		[DataSourceProperty]
		public string HealthPercentageAsString
		{
			get
			{
				return this._healthPercentageAsString;
			}
			set
			{
				if (value != this._healthPercentageAsString)
				{
					this._healthPercentageAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "HealthPercentageAsString");
				}
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00011623 File Offset: 0x0000F823
		// (set) Token: 0x06000381 RID: 897 RVA: 0x0001162B File Offset: 0x0000F82B
		[DataSourceProperty]
		public int MainDeckCrewCount
		{
			get
			{
				return this._mainDeckCrewCount;
			}
			set
			{
				if (value != this._mainDeckCrewCount)
				{
					this._mainDeckCrewCount = value;
					base.OnPropertyChangedWithValue(value, "MainDeckCrewCount");
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00011649 File Offset: 0x0000F849
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00011651 File Offset: 0x0000F851
		[DataSourceProperty]
		public int ReserveCrewCount
		{
			get
			{
				return this._reserveCrewCount;
			}
			set
			{
				if (value != this._reserveCrewCount)
				{
					this._reserveCrewCount = value;
					base.OnPropertyChangedWithValue(value, "ReserveCrewCount");
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0001166F File Offset: 0x0000F86F
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00011677 File Offset: 0x0000F877
		[DataSourceProperty]
		public int MainDeckCrewCapacity
		{
			get
			{
				return this._mainDeckCrewCapacity;
			}
			set
			{
				if (value != this._mainDeckCrewCapacity)
				{
					this._mainDeckCrewCapacity = value;
					base.OnPropertyChangedWithValue(value, "MainDeckCrewCapacity");
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00011695 File Offset: 0x0000F895
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0001169D File Offset: 0x0000F89D
		[DataSourceProperty]
		public string CrewCountAsString
		{
			get
			{
				return this._crewCountAsString;
			}
			set
			{
				if (value != this._crewCountAsString)
				{
					this._crewCountAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "CrewCountAsString");
				}
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000388 RID: 904 RVA: 0x000116C0 File Offset: 0x0000F8C0
		// (set) Token: 0x06000389 RID: 905 RVA: 0x000116C8 File Offset: 0x0000F8C8
		[DataSourceProperty]
		public string ReserveCrewCountAsString
		{
			get
			{
				return this._reserveCrewCountAsString;
			}
			set
			{
				if (value != this._reserveCrewCountAsString)
				{
					this._reserveCrewCountAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "ReserveCrewCountAsString");
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600038A RID: 906 RVA: 0x000116EB File Offset: 0x0000F8EB
		// (set) Token: 0x0600038B RID: 907 RVA: 0x000116F3 File Offset: 0x0000F8F3
		[DataSourceProperty]
		public float MainDeckCrewRatio
		{
			get
			{
				return this._mainDeckCrewRatio;
			}
			set
			{
				if (value != this._mainDeckCrewRatio)
				{
					this._mainDeckCrewRatio = value;
					base.OnPropertyChangedWithValue(value, "MainDeckCrewRatio");
				}
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00011711 File Offset: 0x0000F911
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00011719 File Offset: 0x0000F919
		[DataSourceProperty]
		public float TotalCrewRatio
		{
			get
			{
				return this._totalCrewRatio;
			}
			set
			{
				if (value != this._totalCrewRatio)
				{
					this._totalCrewRatio = value;
					base.OnPropertyChangedWithValue(value, "TotalCrewRatio");
				}
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00011737 File Offset: 0x0000F937
		// (set) Token: 0x0600038F RID: 911 RVA: 0x0001173F File Offset: 0x0000F93F
		[DataSourceProperty]
		public BasicTooltipViewModel Tooltip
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
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Tooltip");
				}
			}
		}

		// Token: 0x04000144 RID: 324
		public readonly IShipOrigin ShipOrigin;

		// Token: 0x04000145 RID: 325
		public MissionShip MissionShip;

		// Token: 0x04000146 RID: 326
		private readonly Action<NavalOrderOfBattleShipItemVM, bool> _onSelected;

		// Token: 0x04000147 RID: 327
		private readonly Func<NavalOrderOfBattleShipItemVM, NavalOrderOfBattleFormationItemVM> _findFormationOfShip;

		// Token: 0x04000148 RID: 328
		private List<TooltipProperty> _cachedTooltipProperties;

		// Token: 0x04000149 RID: 329
		private bool _isDisabled;

		// Token: 0x0400014A RID: 330
		private bool _isSelected;

		// Token: 0x0400014B RID: 331
		private bool _isFlagship;

		// Token: 0x0400014C RID: 332
		private string _prefabId;

		// Token: 0x0400014D RID: 333
		private string _shipName;

		// Token: 0x0400014E RID: 334
		private float _healthRatio;

		// Token: 0x0400014F RID: 335
		private string _healthPercentageAsString;

		// Token: 0x04000150 RID: 336
		private int _mainDeckCrewCount;

		// Token: 0x04000151 RID: 337
		private int _reserveCrewCount;

		// Token: 0x04000152 RID: 338
		private int _mainDeckCrewCapacity;

		// Token: 0x04000153 RID: 339
		private string _crewCountAsString;

		// Token: 0x04000154 RID: 340
		private string _reserveCrewCountAsString;

		// Token: 0x04000155 RID: 341
		private float _mainDeckCrewRatio;

		// Token: 0x04000156 RID: 342
		private float _totalCrewRatio;

		// Token: 0x04000157 RID: 343
		private BasicTooltipViewModel _tooltip;
	}
}
