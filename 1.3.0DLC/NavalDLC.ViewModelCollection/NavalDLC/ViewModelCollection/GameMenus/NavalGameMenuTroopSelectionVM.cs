using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.GameMenu.TroopSelection;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.GameMenus
{
	// Token: 0x0200003B RID: 59
	public class NavalGameMenuTroopSelectionVM : GameMenuTroopSelectionVM
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x000155EC File Offset: 0x000137EC
		public NavalGameMenuTroopSelectionVM(TroopRoster fullRoster, TroopRoster initialTroopSelections, List<Ship> eligibleShips, List<Ship> initialShipSelections, Func<CharacterObject, bool> canChangeChangeStatusOfTroop, Action<TroopRoster, List<Ship>> onDone, int minSelectableTroopCount, int minSelectableShipCount, int maxSelectableShipCount, bool anyOtherPartiesOnPlayerSide) : base(fullRoster, initialTroopSelections, canChangeChangeStatusOfTroop, delegate(TroopRoster _)
		{
		}, 0, minSelectableTroopCount)
		{
			this._onDone = onDone;
			this._minSelectableShipCount = minSelectableShipCount;
			this._maxSelectableShipCount = maxSelectableShipCount;
			this._anyOtherPartiesOnPlayerSide = anyOtherPartiesOnPlayerSide;
			this._initialShipSelections = initialShipSelections;
			this.Ships = new MBBindingList<NavalGameMenuShipItemVM>();
			for (int i = 0; i < eligibleShips.Count; i++)
			{
				this.Ships.Add(new NavalGameMenuShipItemVM(eligibleShips[i], new Action(this.OnSelectedShipsChanged))
				{
					IsSelected = this._initialShipSelections.Contains(eligibleShips[i])
				});
			}
			this.OnSelectedShipsChanged();
			this.RefreshValues();
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000156B0 File Offset: 0x000138B0
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CurrentSelectedShipAmountTitle = new TextObject("{=4QvmDZoR}Chosen Ships", null).ToString();
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000156D0 File Offset: 0x000138D0
		private List<Ship> GetSelectedShips()
		{
			List<Ship> list = new List<Ship>();
			for (int i = 0; i < this.Ships.Count; i++)
			{
				if (this.Ships[i].IsSelected)
				{
					list.Add(this.Ships[i].Ship);
				}
			}
			return list;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00015724 File Offset: 0x00013924
		private void OnSelectedShipsChanged()
		{
			List<Ship> selectedShips = this.GetSelectedShips();
			int num = 0;
			for (int i = 0; i < selectedShips.Count; i++)
			{
				num += selectedShips[i].ShipHull.MainDeckCrewCapacity;
			}
			base.UpdateMaxSelectableTroopCount(num);
			bool flag = selectedShips.Count >= this._maxSelectableShipCount;
			for (int j = 0; j < this.Ships.Count; j++)
			{
				this.Ships[j].IsDisabled = (flag && !this.Ships[j].IsSelected);
			}
			this.OnCurrentSelectedAmountChange();
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000157C8 File Offset: 0x000139C8
		protected override void OnCurrentSelectedAmountChange()
		{
			base.OnCurrentSelectedAmountChange();
			if (this.Ships == null)
			{
				return;
			}
			int count = this.GetSelectedShips().Count;
			if (count < this._minSelectableShipCount || count > this._maxSelectableShipCount)
			{
				base.IsDoneEnabled = false;
			}
			GameTexts.SetVariable("LEFT", count);
			GameTexts.SetVariable("RIGHT", this._maxSelectableShipCount);
			this.CurrentSelectedShipAmountText = GameTexts.FindText("str_LEFT_over_RIGHT_in_paranthesis", null).ToString();
			this.RefreshDoneHint();
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00015840 File Offset: 0x00013A40
		protected override void RefreshDoneHint()
		{
			if (this.Ships == null)
			{
				base.RefreshDoneHint();
				return;
			}
			int count = this.GetSelectedShips().Count;
			if (base.IsDoneEnabled)
			{
				base.DoneHint.HintText = TextObject.GetEmpty();
				return;
			}
			if (count < this._minSelectableShipCount)
			{
				base.DoneHint.HintText = new TextObject("{=ibM1yGMC}You must select at least {SHIP_COUNT} {?SHIP_COUNT > 1}ships{?}ship{\\?}", null).SetTextVariable("SHIP_COUNT", this._minSelectableShipCount);
				return;
			}
			if (count > this._maxSelectableShipCount)
			{
				base.DoneHint.HintText = new TextObject("{=5xfLMBOu}You cannot select more than {SHIP_COUNT} {?SHIP_COUNT > 1}ships{?}ship{\\?}", null).SetTextVariable("SHIP_COUNT", this._maxSelectableShipCount);
				return;
			}
			base.RefreshDoneHint();
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000158E8 File Offset: 0x00013AE8
		public override void ExecuteReset()
		{
			base.ExecuteReset();
			for (int i = 0; i < this.Ships.Count; i++)
			{
				this.Ships[i].IsSelected = this._initialShipSelections.Contains(this.Ships[i].Ship);
			}
			this.OnSelectedShipsChanged();
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00015944 File Offset: 0x00013B44
		public override void ExecuteClearSelection()
		{
			base.ExecuteClearSelection();
			for (int i = 0; i < this.Ships.Count; i++)
			{
				this.Ships[i].IsSelected = false;
			}
			this.OnSelectedShipsChanged();
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00015988 File Offset: 0x00013B88
		protected override void OnDone()
		{
			TroopRoster troopRoster = base.BuildSelectedTroopRoster();
			base.IsEnabled = false;
			this._onDone.DynamicInvokeWithLog(new object[]
			{
				troopRoster,
				this.GetSelectedShips()
			});
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000159C2 File Offset: 0x00013BC2
		protected override TextObject GetWarningMessageOnDone()
		{
			if (base.GetAvailableSelectableTroopCount() > 0 && this._anyOtherPartiesOnPlayerSide)
			{
				return new TextObject("{=lJRQx5lZ}The remaining room for soldiers will be filled by the other parties on your side. Do you want to proceed?", null);
			}
			return base.GetWarningMessageOnDone();
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x000159E7 File Offset: 0x00013BE7
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x000159EF File Offset: 0x00013BEF
		[DataSourceProperty]
		public string CurrentSelectedShipAmountTitle
		{
			get
			{
				return this._currentSelectedShipAmountTitle;
			}
			set
			{
				if (value != this._currentSelectedShipAmountTitle)
				{
					this._currentSelectedShipAmountTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentSelectedShipAmountTitle");
				}
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00015A12 File Offset: 0x00013C12
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x00015A1A File Offset: 0x00013C1A
		[DataSourceProperty]
		public string CurrentSelectedShipAmountText
		{
			get
			{
				return this._currentSelectedShipAmountText;
			}
			set
			{
				if (value != this._currentSelectedShipAmountText)
				{
					this._currentSelectedShipAmountText = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentSelectedShipAmountText");
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00015A3D File Offset: 0x00013C3D
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x00015A45 File Offset: 0x00013C45
		[DataSourceProperty]
		public MBBindingList<NavalGameMenuShipItemVM> Ships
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
					base.OnPropertyChangedWithValue<MBBindingList<NavalGameMenuShipItemVM>>(value, "Ships");
				}
			}
		}

		// Token: 0x040001DD RID: 477
		private readonly Action<TroopRoster, List<Ship>> _onDone;

		// Token: 0x040001DE RID: 478
		private readonly int _minSelectableShipCount;

		// Token: 0x040001DF RID: 479
		private readonly int _maxSelectableShipCount;

		// Token: 0x040001E0 RID: 480
		private readonly bool _anyOtherPartiesOnPlayerSide;

		// Token: 0x040001E1 RID: 481
		private readonly List<Ship> _initialShipSelections;

		// Token: 0x040001E2 RID: 482
		private string _currentSelectedShipAmountTitle;

		// Token: 0x040001E3 RID: 483
		private string _currentSelectedShipAmountText;

		// Token: 0x040001E4 RID: 484
		private MBBindingList<NavalGameMenuShipItemVM> _ships;
	}
}
