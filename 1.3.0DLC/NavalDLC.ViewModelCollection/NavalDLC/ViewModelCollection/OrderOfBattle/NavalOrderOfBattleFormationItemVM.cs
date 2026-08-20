using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.OrderOfBattle;

namespace NavalDLC.ViewModelCollection.OrderOfBattle
{
	// Token: 0x02000027 RID: 39
	public class NavalOrderOfBattleFormationItemVM : ViewModel
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000F6C4 File Offset: 0x0000D8C4
		// (set) Token: 0x06000303 RID: 771 RVA: 0x0000F6CC File Offset: 0x0000D8CC
		public DeploymentFormationClass SelectedClass { get; private set; }

		// Token: 0x06000304 RID: 772 RVA: 0x0000F6D8 File Offset: 0x0000D8D8
		public NavalOrderOfBattleFormationItemVM(Formation formation, Action<NavalOrderOfBattleFormationItemVM> onSelected, Action<NavalOrderOfBattleFormationItemVM> onClassChanged, Action<NavalOrderOfBattleFormationItemVM> onFilterToggled)
		{
			this.Formation = formation;
			this._onSelected = onSelected;
			this._onClassChanged = onClassChanged;
			this._onFilterToggled = onFilterToggled;
			this.FilterItems = new MBBindingList<OrderOfBattleFormationFilterSelectorItemVM>();
			for (FormationFilterType formationFilterType = FormationFilterType.Shield; formationFilterType < FormationFilterType.NumberOfFilterTypes; formationFilterType++)
			{
				if (formationFilterType != FormationFilterType.Spear)
				{
					this.FilterItems.Add(new OrderOfBattleFormationFilterSelectorItemVM(formationFilterType, new Action<OrderOfBattleFormationFilterSelectorItemVM>(this.OnFilterToggled)));
				}
			}
			this.FilterItems.ApplyActionOnAllItems(delegate(OrderOfBattleFormationFilterSelectorItemVM x)
			{
				x.IsEnabled = this.IsSelectable;
			});
			this.Tooltip = new BasicTooltipViewModel(() => this.GetTooltip());
			this.ExecuteSelectInfantryAndRanged();
			this.RefreshValues();
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000F804 File Offset: 0x0000DA04
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.FormationName = (this.Formation.Index + 1).ToString();
			this.FormationIsEmptyText = new TextObject("{=P3IWytsr}Formation is currently empty", null).ToString();
			this.CaptainSlotHint = new HintViewModel(this._captainSlotHintText, null);
			this.ShipSlotHint = new HintViewModel(this._shipSlotHintText, null);
			this.AssignCaptainHint = new HintViewModel(this._assignCaptainHintText, null);
			this.AssignShipHint = new HintViewModel(this._assignShipHintText, null);
			this.InfantryHint = new HintViewModel(this._infantryHintText, null);
			this.RangedHint = new HintViewModel(this._rangedHintText, null);
			this.InfantryAndRangedHint = new HintViewModel(this._infantryAndRangedHintText, null);
			this.TroopCount = this.Formation.CountOfUnits;
			this.SkeletalCrewCountWarning = new TextObject("{=JEwakKND}Ship is undercrewed!", null).ToString();
			this.MinimumCrewCountWarning = new TextObject("{=DY1uYOVI}Ship cannot be operated!", null).ToString();
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000F904 File Offset: 0x0000DB04
		public override void OnFinalize()
		{
			base.OnFinalize();
			foreach (OrderOfBattleFormationFilterSelectorItemVM orderOfBattleFormationFilterSelectorItemVM in this.FilterItems)
			{
				orderOfBattleFormationFilterSelectorItemVM.OnFinalize();
			}
			this.FilterItems.Clear();
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000F960 File Offset: 0x0000DB60
		public void ExecuteSelect()
		{
			Action<NavalOrderOfBattleFormationItemVM> onSelected = this._onSelected;
			if (onSelected == null)
			{
				return;
			}
			onSelected(this);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000F973 File Offset: 0x0000DB73
		public void ExecuteAcceptShip()
		{
			if (this.GetCanAcceptShip())
			{
				Action<NavalOrderOfBattleFormationItemVM> onAcceptShip = NavalOrderOfBattleFormationItemVM.OnAcceptShip;
				if (onAcceptShip == null)
				{
					return;
				}
				onAcceptShip(this);
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000F98D File Offset: 0x0000DB8D
		public void ExecuteAcceptCaptain()
		{
			if (this.GetCanAcceptCaptain())
			{
				Action<NavalOrderOfBattleFormationItemVM> onAcceptCaptain = NavalOrderOfBattleFormationItemVM.OnAcceptCaptain;
				if (onAcceptCaptain == null)
				{
					return;
				}
				onAcceptCaptain(this);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000F9A7 File Offset: 0x0000DBA7
		private void OnFilterToggled(OrderOfBattleFormationFilterSelectorItemVM filterItem)
		{
			if (this.IsSelectable)
			{
				Action<NavalOrderOfBattleFormationItemVM> onFilterToggled = this._onFilterToggled;
				if (onFilterToggled == null)
				{
					return;
				}
				onFilterToggled(this);
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000F9C2 File Offset: 0x0000DBC2
		private bool HasAnyActiveFilter()
		{
			return this.FilterItems.Any((OrderOfBattleFormationFilterSelectorItemVM f) => f.IsActive);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
		public bool HasFilter(FormationFilterType filter)
		{
			return this.FilterItems.Any((OrderOfBattleFormationFilterSelectorItemVM f) => f.IsActive && f.FilterType == filter);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000FA21 File Offset: 0x0000DC21
		public void ExecuteSelectInfantry()
		{
			this.SelectedClass = DeploymentFormationClass.Infantry;
			this.OnClassSelectionUpdated();
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000FA30 File Offset: 0x0000DC30
		public void ExecuteSelectRanged()
		{
			this.SelectedClass = DeploymentFormationClass.Ranged;
			this.OnClassSelectionUpdated();
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000FA3F File Offset: 0x0000DC3F
		public void ExecuteSelectInfantryAndRanged()
		{
			this.SelectedClass = DeploymentFormationClass.InfantryAndRanged;
			this.OnClassSelectionUpdated();
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000FA50 File Offset: 0x0000DC50
		private void OnClassSelectionUpdated()
		{
			this.IsInfantrySelected = (this.SelectedClass == DeploymentFormationClass.Infantry);
			this.IsRangedSelected = (this.SelectedClass == DeploymentFormationClass.Ranged);
			this.IsInfantryAndRangedSelected = (this.SelectedClass == DeploymentFormationClass.InfantryAndRanged);
			this.FormationClassInt = (int)this.SelectedClass;
			if (this.IsSelectable)
			{
				Action<NavalOrderOfBattleFormationItemVM> onClassChanged = this._onClassChanged;
				if (onClassChanged == null)
				{
					return;
				}
				onClassChanged(this);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000FAAF File Offset: 0x0000DCAF
		public bool GetCanAcceptShip()
		{
			if (!this.IsEnabled)
			{
				NavalOrderOfBattleHeroItemVM captain = this.Captain;
				return captain != null && captain.IsMainHero;
			}
			return true;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000FACC File Offset: 0x0000DCCC
		public bool GetCanAcceptCaptain()
		{
			if (this.IsEnabled && this.HasShip)
			{
				NavalOrderOfBattleHeroItemVM captain = this.Captain;
				return captain == null || !captain.IsMainHero;
			}
			return false;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000FAF4 File Offset: 0x0000DCF4
		private List<TooltipProperty> GetTooltip()
		{
			List<TooltipProperty> list = new List<TooltipProperty>
			{
				new TooltipProperty(new TextObject("{=cZNA5Z6l}Formation {NUMBER}", null).SetTextVariable("NUMBER", this.FormationName).ToString(), string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.Title)
			};
			if (!this.HasShip)
			{
				return list;
			}
			List<Agent> list2 = new List<Agent>();
			int[] array = new int[4];
			using (List<IFormationUnit>.Enumerator enumerator = this.Formation.Arrangement.GetAllUnits().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Agent agent4;
					if ((agent4 = (enumerator.Current as Agent)) != null)
					{
						if (agent4.IsHero)
						{
							list2.Add(agent4);
						}
						FormationClass actualTroopType = this.GetActualTroopType(agent4);
						if (actualTroopType >= FormationClass.Infantry && actualTroopType < FormationClass.NumberOfDefaultFormations)
						{
							array[(int)actualTroopType]++;
						}
					}
				}
			}
			foreach (Agent agent2 in this.Formation.DetachedUnits)
			{
				if (agent2.IsHero)
				{
					list2.Add(agent2);
				}
				FormationClass actualTroopType2 = this.GetActualTroopType(agent2);
				if (actualTroopType2 >= FormationClass.Infantry && actualTroopType2 < FormationClass.NumberOfDefaultFormations)
				{
					array[(int)actualTroopType2]++;
				}
			}
			bool flag = false;
			for (FormationClass formationClass = FormationClass.Infantry; formationClass < FormationClass.NumberOfDefaultFormations; formationClass++)
			{
				int num = array[(int)formationClass];
				List<Agent> list3 = new List<Agent>();
				for (int i = 0; i < list2.Count; i++)
				{
					Agent agent3 = list2[i];
					if (formationClass == this.GetActualTroopType(agent3))
					{
						list3.Add(agent3);
					}
				}
				if (num > 0)
				{
					if (flag)
					{
						list.Add(new TooltipProperty(string.Empty, string.Empty, -1, false, TooltipProperty.TooltipPropertyFlags.None));
					}
					else
					{
						flag = true;
					}
					List<TooltipProperty> list4 = list;
					string id = "str_troop_group_name";
					int num2 = (int)formationClass;
					list4.Add(new TooltipProperty(GameTexts.FindText(id, num2.ToString()).ToString(), num.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					if (list3.Count > 0)
					{
						list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.RundownSeperator));
					}
					for (int j = 0; j < list3.Count; j++)
					{
						list.Add(new TooltipProperty(list3[j].Name, " ", 0, false, TooltipProperty.TooltipPropertyFlags.None));
					}
				}
			}
			if (this.HasAnyActiveFilter())
			{
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
			}
			if (this.HasFilter(FormationFilterType.Shield))
			{
				GameTexts.SetVariable("TROOP_COUNT", this.Formation.GetCountOfUnitsWithCondition((Agent agent) => agent.HasShieldCached));
				GameTexts.SetVariable("TOTAL_TROOP_COUNT", NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter(this.SelectedClass, FormationFilterType.Shield));
				list.Add(new TooltipProperty(FormationFilterType.Shield.GetFilterName().ToString(), this._filteredTroopCountInfoText.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			if (this.HasFilter(FormationFilterType.Thrown))
			{
				GameTexts.SetVariable("TROOP_COUNT", this.Formation.GetCountOfUnitsWithCondition((Agent agent) => agent.HasThrownCached));
				GameTexts.SetVariable("TOTAL_TROOP_COUNT", NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter(this.SelectedClass, FormationFilterType.Thrown));
				list.Add(new TooltipProperty(FormationFilterType.Thrown.GetFilterName().ToString(), this._filteredTroopCountInfoText.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			if (this.HasFilter(FormationFilterType.Heavy))
			{
				GameTexts.SetVariable("TROOP_COUNT", this.Formation.GetCountOfUnitsWithCondition((Agent agent) => MissionGameModels.Current.AgentStatCalculateModel.HasHeavyArmor(agent)));
				GameTexts.SetVariable("TOTAL_TROOP_COUNT", NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter(this.SelectedClass, FormationFilterType.Heavy));
				list.Add(new TooltipProperty(FormationFilterType.Heavy.GetFilterName().ToString(), this._filteredTroopCountInfoText.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			if (this.HasFilter(FormationFilterType.HighTier))
			{
				GameTexts.SetVariable("TROOP_COUNT", this.Formation.GetCountOfUnitsWithCondition((Agent agent) => agent.Character.GetBattleTier() >= 4));
				GameTexts.SetVariable("TOTAL_TROOP_COUNT", NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter(this.SelectedClass, FormationFilterType.HighTier));
				list.Add(new TooltipProperty(FormationFilterType.HighTier.GetFilterName().ToString(), this._filteredTroopCountInfoText.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			if (this.HasFilter(FormationFilterType.LowTier))
			{
				GameTexts.SetVariable("TROOP_COUNT", this.Formation.GetCountOfUnitsWithCondition((Agent agent) => agent.Character.GetBattleTier() <= 3));
				GameTexts.SetVariable("TOTAL_TROOP_COUNT", NavalOrderOfBattleFormationItemVM.GetTotalTroopCountWithFilter(this.SelectedClass, FormationFilterType.LowTier));
				list.Add(new TooltipProperty(FormationFilterType.LowTier.GetFilterName().ToString(), this._filteredTroopCountInfoText.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			NavalOrderOfBattleShipItemVM ship = this.Ship;
			if (((ship != null) ? ship.MissionShip : null) != null)
			{
				int reservedTroopsCountOfShip = Mission.Current.GetMissionBehavior<NavalAgentsLogic>().GetReservedTroopsCountOfShip(this.Ship.MissionShip);
				if (reservedTroopsCountOfShip > 0)
				{
					list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator));
					list.Add(new TooltipProperty(new TextObject("{=25fleLuY}Troops In Reserve", null).ToString(), reservedTroopsCountOfShip.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
			}
			return list;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00010064 File Offset: 0x0000E264
		private FormationClass GetActualTroopType(Agent agent)
		{
			if (QueryLibrary.IsInfantry(agent))
			{
				return FormationClass.Infantry;
			}
			if (QueryLibrary.IsRanged(agent))
			{
				return FormationClass.Ranged;
			}
			if (QueryLibrary.IsCavalry(agent))
			{
				return FormationClass.Cavalry;
			}
			if (QueryLibrary.IsRangedCavalry(agent))
			{
				return FormationClass.HorseArcher;
			}
			return FormationClass.NumberOfAllFormations;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00010090 File Offset: 0x0000E290
		private void UpdateIsWarned()
		{
			this.IsMinimumCrewCountWarningActive = (this.HasShip && this.TroopCount < 4);
			this.IsSkeletalCrewCountWarningActive = (!this.IsMinimumCrewCountWarningActive && this.HasShip && this.TroopCount < this.Ship.ShipOrigin.SkeletalCrewCapacity);
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000316 RID: 790 RVA: 0x000100E8 File Offset: 0x0000E2E8
		// (set) Token: 0x06000317 RID: 791 RVA: 0x000100F0 File Offset: 0x0000E2F0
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

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0001010E File Offset: 0x0000E30E
		// (set) Token: 0x06000319 RID: 793 RVA: 0x00010116 File Offset: 0x0000E316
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
					this.IsSelectable = (this.HasShip && this.IsEnabled);
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0001014B File Offset: 0x0000E34B
		// (set) Token: 0x0600031B RID: 795 RVA: 0x00010153 File Offset: 0x0000E353
		[DataSourceProperty]
		public bool IsSelectable
		{
			get
			{
				return this._isSelectable;
			}
			set
			{
				if (value != this._isSelectable)
				{
					this._isSelectable = value;
					base.OnPropertyChangedWithValue(value, "IsSelectable");
					this.FilterItems.ApplyActionOnAllItems(delegate(OrderOfBattleFormationFilterSelectorItemVM x)
					{
						x.IsEnabled = this.IsSelectable;
					});
				}
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00010188 File Offset: 0x0000E388
		// (set) Token: 0x0600031D RID: 797 RVA: 0x00010190 File Offset: 0x0000E390
		[DataSourceProperty]
		public bool HasCaptain
		{
			get
			{
				return this._hasCaptain;
			}
			set
			{
				if (value != this._hasCaptain)
				{
					this._hasCaptain = value;
					base.OnPropertyChangedWithValue(value, "HasCaptain");
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600031E RID: 798 RVA: 0x000101AE File Offset: 0x0000E3AE
		// (set) Token: 0x0600031F RID: 799 RVA: 0x000101B6 File Offset: 0x0000E3B6
		[DataSourceProperty]
		public bool HasShip
		{
			get
			{
				return this._hasShip;
			}
			set
			{
				if (value != this._hasShip)
				{
					this._hasShip = value;
					base.OnPropertyChangedWithValue(value, "HasShip");
					this.IsSelectable = (this.HasShip && this.IsEnabled);
					this.UpdateIsWarned();
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000320 RID: 800 RVA: 0x000101F1 File Offset: 0x0000E3F1
		// (set) Token: 0x06000321 RID: 801 RVA: 0x000101F9 File Offset: 0x0000E3F9
		[DataSourceProperty]
		public bool IsAcceptingCaptain
		{
			get
			{
				return this._isAcceptingCaptain;
			}
			set
			{
				if (value != this._isAcceptingCaptain)
				{
					this._isAcceptingCaptain = value;
					base.OnPropertyChangedWithValue(value, "IsAcceptingCaptain");
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000322 RID: 802 RVA: 0x00010217 File Offset: 0x0000E417
		// (set) Token: 0x06000323 RID: 803 RVA: 0x0001021F File Offset: 0x0000E41F
		[DataSourceProperty]
		public bool IsAcceptingShip
		{
			get
			{
				return this._isAcceptingShip;
			}
			set
			{
				if (value != this._isAcceptingShip)
				{
					this._isAcceptingShip = value;
					base.OnPropertyChangedWithValue(value, "IsAcceptingShip");
				}
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0001023D File Offset: 0x0000E43D
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00010245 File Offset: 0x0000E445
		[DataSourceProperty]
		public bool IsInfantrySelected
		{
			get
			{
				return this._isInfantrySelected;
			}
			set
			{
				if (value != this._isInfantrySelected)
				{
					this._isInfantrySelected = value;
					base.OnPropertyChangedWithValue(value, "IsInfantrySelected");
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00010263 File Offset: 0x0000E463
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0001026B File Offset: 0x0000E46B
		[DataSourceProperty]
		public bool IsRangedSelected
		{
			get
			{
				return this._isRangedSelected;
			}
			set
			{
				if (value != this._isRangedSelected)
				{
					this._isRangedSelected = value;
					base.OnPropertyChangedWithValue(value, "IsRangedSelected");
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00010289 File Offset: 0x0000E489
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00010291 File Offset: 0x0000E491
		[DataSourceProperty]
		public bool IsInfantryAndRangedSelected
		{
			get
			{
				return this._isInfantryAndRangedSelected;
			}
			set
			{
				if (value != this._isInfantryAndRangedSelected)
				{
					this._isInfantryAndRangedSelected = value;
					base.OnPropertyChangedWithValue(value, "IsInfantryAndRangedSelected");
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600032A RID: 810 RVA: 0x000102AF File Offset: 0x0000E4AF
		// (set) Token: 0x0600032B RID: 811 RVA: 0x000102B7 File Offset: 0x0000E4B7
		[DataSourceProperty]
		public string FormationName
		{
			get
			{
				return this._formationName;
			}
			set
			{
				if (value != this._formationName)
				{
					this._formationName = value;
					base.OnPropertyChangedWithValue<string>(value, "FormationName");
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600032C RID: 812 RVA: 0x000102DA File Offset: 0x0000E4DA
		// (set) Token: 0x0600032D RID: 813 RVA: 0x000102E2 File Offset: 0x0000E4E2
		[DataSourceProperty]
		public string FormationIsEmptyText
		{
			get
			{
				return this._formationIsEmptyText;
			}
			set
			{
				if (value != this._formationIsEmptyText)
				{
					this._formationIsEmptyText = value;
					base.OnPropertyChangedWithValue<string>(value, "FormationIsEmptyText");
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00010305 File Offset: 0x0000E505
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0001030D File Offset: 0x0000E50D
		[DataSourceProperty]
		public int TroopCount
		{
			get
			{
				return this._troopCount;
			}
			set
			{
				if (value != this._troopCount)
				{
					this._troopCount = value;
					base.OnPropertyChangedWithValue(value, "TroopCount");
					this.UpdateIsWarned();
				}
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00010331 File Offset: 0x0000E531
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00010339 File Offset: 0x0000E539
		[DataSourceProperty]
		public int FormationClassInt
		{
			get
			{
				return this._formationClassInt;
			}
			set
			{
				if (value != this._formationClassInt)
				{
					this._formationClassInt = value;
					base.OnPropertyChangedWithValue(value, "FormationClassInt");
				}
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00010357 File Offset: 0x0000E557
		// (set) Token: 0x06000333 RID: 819 RVA: 0x0001035F File Offset: 0x0000E55F
		[DataSourceProperty]
		public bool IsSkeletalCrewCountWarningActive
		{
			get
			{
				return this._isSkeletalCrewCountWarningActive;
			}
			set
			{
				if (value != this._isSkeletalCrewCountWarningActive)
				{
					this._isSkeletalCrewCountWarningActive = value;
					base.OnPropertyChangedWithValue(value, "IsSkeletalCrewCountWarningActive");
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0001037D File Offset: 0x0000E57D
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00010385 File Offset: 0x0000E585
		[DataSourceProperty]
		public string SkeletalCrewCountWarning
		{
			get
			{
				return this._skeletalCrewCountWarning;
			}
			set
			{
				if (value != this._skeletalCrewCountWarning)
				{
					this._skeletalCrewCountWarning = value;
					base.OnPropertyChangedWithValue<string>(value, "SkeletalCrewCountWarning");
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000336 RID: 822 RVA: 0x000103A8 File Offset: 0x0000E5A8
		// (set) Token: 0x06000337 RID: 823 RVA: 0x000103B0 File Offset: 0x0000E5B0
		[DataSourceProperty]
		public bool IsMinimumCrewCountWarningActive
		{
			get
			{
				return this._isMinimumCrewCountWarningActive;
			}
			set
			{
				if (value != this._isMinimumCrewCountWarningActive)
				{
					this._isMinimumCrewCountWarningActive = value;
					base.OnPropertyChangedWithValue(value, "IsMinimumCrewCountWarningActive");
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000338 RID: 824 RVA: 0x000103CE File Offset: 0x0000E5CE
		// (set) Token: 0x06000339 RID: 825 RVA: 0x000103D6 File Offset: 0x0000E5D6
		[DataSourceProperty]
		public string MinimumCrewCountWarning
		{
			get
			{
				return this._minimumCrewCountWarning;
			}
			set
			{
				if (value != this._minimumCrewCountWarning)
				{
					this._minimumCrewCountWarning = value;
					base.OnPropertyChangedWithValue<string>(value, "MinimumCrewCountWarning");
				}
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600033A RID: 826 RVA: 0x000103F9 File Offset: 0x0000E5F9
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00010401 File Offset: 0x0000E601
		[DataSourceProperty]
		public HintViewModel CaptainSlotHint
		{
			get
			{
				return this._captainSlotHint;
			}
			set
			{
				if (value != this._captainSlotHint)
				{
					this._captainSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CaptainSlotHint");
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0001041F File Offset: 0x0000E61F
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00010427 File Offset: 0x0000E627
		[DataSourceProperty]
		public HintViewModel ShipSlotHint
		{
			get
			{
				return this._shipSlotHint;
			}
			set
			{
				if (value != this._shipSlotHint)
				{
					this._shipSlotHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ShipSlotHint");
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00010445 File Offset: 0x0000E645
		// (set) Token: 0x0600033F RID: 831 RVA: 0x0001044D File Offset: 0x0000E64D
		[DataSourceProperty]
		public HintViewModel AssignCaptainHint
		{
			get
			{
				return this._assignCaptainHint;
			}
			set
			{
				if (value != this._assignCaptainHint)
				{
					this._assignCaptainHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "AssignCaptainHint");
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0001046B File Offset: 0x0000E66B
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00010473 File Offset: 0x0000E673
		[DataSourceProperty]
		public HintViewModel AssignShipHint
		{
			get
			{
				return this._assignShipHint;
			}
			set
			{
				if (value != this._assignShipHint)
				{
					this._assignShipHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "AssignShipHint");
				}
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00010491 File Offset: 0x0000E691
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00010499 File Offset: 0x0000E699
		[DataSourceProperty]
		public NavalOrderOfBattleHeroItemVM Captain
		{
			get
			{
				return this._captain;
			}
			set
			{
				if (value != this._captain)
				{
					this._captain = value;
					base.OnPropertyChangedWithValue<NavalOrderOfBattleHeroItemVM>(value, "Captain");
					this.HasCaptain = (this.Captain != null);
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000344 RID: 836 RVA: 0x000104C6 File Offset: 0x0000E6C6
		// (set) Token: 0x06000345 RID: 837 RVA: 0x000104D0 File Offset: 0x0000E6D0
		[DataSourceProperty]
		public NavalOrderOfBattleShipItemVM Ship
		{
			get
			{
				return this._ship;
			}
			set
			{
				if (value != this._ship)
				{
					this._ship = value;
					base.OnPropertyChangedWithValue<NavalOrderOfBattleShipItemVM>(value, "Ship");
					this.HasShip = (this.Ship != null);
					if (!this.HasShip)
					{
						foreach (OrderOfBattleFormationFilterSelectorItemVM orderOfBattleFormationFilterSelectorItemVM in this.FilterItems)
						{
							orderOfBattleFormationFilterSelectorItemVM.IsActive = false;
						}
					}
					this.UpdateIsWarned();
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00010554 File Offset: 0x0000E754
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0001055C File Offset: 0x0000E75C
		[DataSourceProperty]
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (value != this._wSign)
				{
					this._wSign = value;
					base.OnPropertyChangedWithValue(value, "WSign");
				}
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0001057A File Offset: 0x0000E77A
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00010582 File Offset: 0x0000E782
		[DataSourceProperty]
		public Vec2 ScreenPosition
		{
			get
			{
				return this._screenPosition;
			}
			set
			{
				if (value != this._screenPosition)
				{
					this._screenPosition = value;
					base.OnPropertyChangedWithValue(value, "ScreenPosition");
				}
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600034A RID: 842 RVA: 0x000105A5 File Offset: 0x0000E7A5
		// (set) Token: 0x0600034B RID: 843 RVA: 0x000105AD File Offset: 0x0000E7AD
		[DataSourceProperty]
		public MBBindingList<OrderOfBattleFormationFilterSelectorItemVM> FilterItems
		{
			get
			{
				return this._filterItems;
			}
			set
			{
				if (value != this._filterItems)
				{
					this._filterItems = value;
					base.OnPropertyChangedWithValue<MBBindingList<OrderOfBattleFormationFilterSelectorItemVM>>(value, "FilterItems");
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600034C RID: 844 RVA: 0x000105CB File Offset: 0x0000E7CB
		// (set) Token: 0x0600034D RID: 845 RVA: 0x000105D3 File Offset: 0x0000E7D3
		[DataSourceProperty]
		public HintViewModel InfantryHint
		{
			get
			{
				return this._infantryHint;
			}
			set
			{
				if (value != this._infantryHint)
				{
					this._infantryHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "InfantryHint");
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600034E RID: 846 RVA: 0x000105F1 File Offset: 0x0000E7F1
		// (set) Token: 0x0600034F RID: 847 RVA: 0x000105F9 File Offset: 0x0000E7F9
		[DataSourceProperty]
		public HintViewModel RangedHint
		{
			get
			{
				return this._rangedHint;
			}
			set
			{
				if (value != this._rangedHint)
				{
					this._rangedHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "RangedHint");
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00010617 File Offset: 0x0000E817
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0001061F File Offset: 0x0000E81F
		[DataSourceProperty]
		public HintViewModel InfantryAndRangedHint
		{
			get
			{
				return this._infantryAndRangedHint;
			}
			set
			{
				if (value != this._infantryAndRangedHint)
				{
					this._infantryAndRangedHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "InfantryAndRangedHint");
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0001063D File Offset: 0x0000E83D
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00010645 File Offset: 0x0000E845
		[DataSourceProperty]
		public HintViewModel DisabledHint
		{
			get
			{
				return this._disabledHint;
			}
			set
			{
				if (value != this._disabledHint)
				{
					this._disabledHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "DisabledHint");
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00010663 File Offset: 0x0000E863
		// (set) Token: 0x06000355 RID: 853 RVA: 0x0001066B File Offset: 0x0000E86B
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

		// Token: 0x04000106 RID: 262
		public readonly Formation Formation;

		// Token: 0x04000107 RID: 263
		private readonly Action<NavalOrderOfBattleFormationItemVM> _onSelected;

		// Token: 0x04000108 RID: 264
		private readonly Action<NavalOrderOfBattleFormationItemVM> _onClassChanged;

		// Token: 0x04000109 RID: 265
		private readonly Action<NavalOrderOfBattleFormationItemVM> _onFilterToggled;

		// Token: 0x0400010A RID: 266
		public static Action<NavalOrderOfBattleFormationItemVM> OnAcceptCaptain;

		// Token: 0x0400010B RID: 267
		public static Action<NavalOrderOfBattleFormationItemVM> OnAcceptShip;

		// Token: 0x0400010C RID: 268
		public static Func<DeploymentFormationClass, FormationFilterType, int> GetTotalTroopCountWithFilter;

		// Token: 0x0400010D RID: 269
		private readonly TextObject _captainSlotHintText = new TextObject("{=shipcaptain}Captain", null);

		// Token: 0x0400010E RID: 270
		private readonly TextObject _shipSlotHintText = new TextObject("{=1nbU1tV5}Ship", null);

		// Token: 0x0400010F RID: 271
		private readonly TextObject _assignCaptainHintText = new TextObject("{=rHEi6aVz}Assign as Captain", null);

		// Token: 0x04000110 RID: 272
		private readonly TextObject _assignShipHintText = new TextObject("{=6o2JKNbt}Assign as Ship", null);

		// Token: 0x04000111 RID: 273
		private readonly TextObject _infantryHintText = new TextObject("{=IxI1HecC}Give preference to infantry troops", null);

		// Token: 0x04000112 RID: 274
		private readonly TextObject _rangedHintText = new TextObject("{=I9X4VvhG}Give preference to ranged troops", null);

		// Token: 0x04000113 RID: 275
		private readonly TextObject _infantryAndRangedHintText = new TextObject("{=e9nO59x4}Give equal preference to infantry and ranged troops", null);

		// Token: 0x04000114 RID: 276
		private readonly TextObject _filteredTroopCountInfoText = new TextObject("{=yRIPADWl}{TROOP_COUNT}/{TOTAL_TROOP_COUNT}", null);

		// Token: 0x04000116 RID: 278
		private bool _isSelected;

		// Token: 0x04000117 RID: 279
		private bool _isEnabled;

		// Token: 0x04000118 RID: 280
		private bool _isSelectable;

		// Token: 0x04000119 RID: 281
		private bool _hasCaptain;

		// Token: 0x0400011A RID: 282
		private bool _hasShip;

		// Token: 0x0400011B RID: 283
		private bool _isAcceptingCaptain;

		// Token: 0x0400011C RID: 284
		private bool _isAcceptingShip;

		// Token: 0x0400011D RID: 285
		private bool _isInfantrySelected;

		// Token: 0x0400011E RID: 286
		private bool _isRangedSelected;

		// Token: 0x0400011F RID: 287
		private bool _isInfantryAndRangedSelected;

		// Token: 0x04000120 RID: 288
		private string _formationName;

		// Token: 0x04000121 RID: 289
		private string _formationIsEmptyText;

		// Token: 0x04000122 RID: 290
		private int _troopCount;

		// Token: 0x04000123 RID: 291
		private int _formationClassInt;

		// Token: 0x04000124 RID: 292
		private bool _isSkeletalCrewCountWarningActive;

		// Token: 0x04000125 RID: 293
		private string _skeletalCrewCountWarning;

		// Token: 0x04000126 RID: 294
		private bool _isMinimumCrewCountWarningActive;

		// Token: 0x04000127 RID: 295
		private string _minimumCrewCountWarning;

		// Token: 0x04000128 RID: 296
		private HintViewModel _captainSlotHint;

		// Token: 0x04000129 RID: 297
		private HintViewModel _shipSlotHint;

		// Token: 0x0400012A RID: 298
		private HintViewModel _assignCaptainHint;

		// Token: 0x0400012B RID: 299
		private HintViewModel _assignShipHint;

		// Token: 0x0400012C RID: 300
		private NavalOrderOfBattleHeroItemVM _captain;

		// Token: 0x0400012D RID: 301
		private NavalOrderOfBattleShipItemVM _ship;

		// Token: 0x0400012E RID: 302
		private int _wSign;

		// Token: 0x0400012F RID: 303
		private Vec2 _screenPosition;

		// Token: 0x04000130 RID: 304
		private MBBindingList<OrderOfBattleFormationFilterSelectorItemVM> _filterItems;

		// Token: 0x04000131 RID: 305
		private HintViewModel _infantryHint;

		// Token: 0x04000132 RID: 306
		private HintViewModel _rangedHint;

		// Token: 0x04000133 RID: 307
		private HintViewModel _infantryAndRangedHint;

		// Token: 0x04000134 RID: 308
		private HintViewModel _disabledHint;

		// Token: 0x04000135 RID: 309
		private BasicTooltipViewModel _tooltip;
	}
}
