using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.HotKeyCategories;
using NavalDLC.ViewModelCollection.Port.PortScreenHandlers;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x0200000F RID: 15
	public class PortVM : ViewModel
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000064F2 File Offset: 0x000046F2
		public MBReadOnlyList<ShipItemVM> AllShips
		{
			get
			{
				return this._allShips;
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000064FC File Offset: 0x000046FC
		public PortVM(PortScreenHandler portScreenHandler, PortScreenModes portScreenMode, Action<Ship> onShipSelected, Action onRostersRefreshed, Action<ShipItemVM> refreshShipVisual, Action onUpgradeSlotSelected, bool isAtPortSettlement = false, Settlement portSettlement = null)
		{
			this._portScreenHandler = portScreenHandler;
			this._portScreenMode = portScreenMode;
			this._onShipSelected = onShipSelected;
			this._onRostersRefreshed = onRostersRefreshed;
			this._refreshShipVisual = refreshShipVisual;
			this._onUpgradeSlotSelected = onUpgradeSlotSelected;
			this._isAtPortSettlement = isAtPortSettlement;
			this._portSettlement = portSettlement;
			ShipItemVM.OnSelected += this.OnShipSelected;
			ShipItemVM.OnRenamed += this.OnShipRenamed;
			ShipItemVM.OnNameReset += this.OnShipNameReset;
			ShipUpgradePieceBaseVM.OnInspected += this.OnShipPieceInspected;
			ShipUpgradeSlotBaseVM.OnShipPieceSelected += this.OnShipPieceSelected;
			ShipUpgradeContainerVM.OnSlotSelected = (ShipUpgradeContainerVM.ShipSlotSelectedDelegate)Delegate.Combine(ShipUpgradeContainerVM.OnSlotSelected, new ShipUpgradeContainerVM.ShipSlotSelectedDelegate(this.OnUpgradeSlotSelected));
			ShipFigureheadSlotVM.GetCurrentFigurehead += this.GetCurrentFigurehead;
			ShipFigureheadSlotVM.GetShipOfFigurehead += this.GetShipOfFigurehead;
			ShipFigureheadSlotVM.GetIsRightSide += this.GetIsShipRightSide;
			ShipUpgradePieceVM.GetUpgradePrice += this.GetUpgradePrice;
			this._allShips = new MBList<ShipItemVM>();
			for (int i = 0; i < this._portScreenHandler.LeftShips.Count; i++)
			{
				this._allShips.Add(new ShipItemVM(this._portScreenHandler.LeftShips[i]));
			}
			for (int j = 0; j < this._portScreenHandler.RightShips.Count; j++)
			{
				this._allShips.Add(new ShipItemVM(this._portScreenHandler.RightShips[j]));
			}
			if (this._isAtPortSettlement)
			{
				for (int k = 0; k < Settlement.CurrentSettlement.ShipStash.Count; k++)
				{
					this._allShips.Add(new ShipItemVM(Settlement.CurrentSettlement.ShipStash[k]));
				}
			}
			for (int l = 0; l < this._allShips.Count; l++)
			{
				this._allShips[l].RefreshProperties(this._portScreenHandler);
			}
			this._cachedChanges = new List<PortChangeInfo>();
			this.CanConfirmHint = new HintViewModel();
			this.GoldCostHint = new BasicTooltipViewModel(() => this.GetGoldCostTooltip());
			this.LeftRoster = new ShipRosterVM(new Action(this.OnLeftRosterSelected));
			this.RightRoster = new ShipRosterVM(new Action(this.OnRightRosterSelected));
			this.BuyAction = new PortActionVM(new Action(this.ExecuteBuy));
			this.SellAction = new PortActionVM(new Action(this.ExecuteSell));
			this.RepairAction = new PortActionVM(new Action(this.ExecuteRepair));
			this.RepairAllAction = new PortActionVM(new Action(this.ExecuteRepairAll));
			this.SendToClanAction = new PortActionVM(new Action(this.ExecuteSendToClan));
			this.ShipSelectionPopup = new PortShipStashPopupVM();
			this.StashShipAction = new PortActionVM(new Action(this.ExecuteSendToStash));
			this.ViewStashedShipsAction = new PortActionVM(new Action(this.ExecuteOpenViewStashPopup));
			this.GamepadCameraControlKeys = new MBBindingList<InputKeyItemVM>();
			this.KeyboardMoveCameraInputKeys = new MBBindingList<InputKeyItemVM>();
			this.RefreshRosters();
			this.RefreshActionAvailabilities();
			this.RefreshValues();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00006830 File Offset: 0x00004A30
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CancelText = GameTexts.FindText("str_cancel", null).ToString();
			this.ConfirmText = GameTexts.FindText("str_confirm", null).ToString();
			this.LeftRoster.RefreshValues();
			this.RightRoster.RefreshValues();
			this.KeyboardMoveCameraText = GameTexts.FindText("str_key_name", typeof(PortHotKeyCategory).Name + "_MovementAxisX").ToString();
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.RefreshValues();
			}
			InputKeyItemVM resetInputKey = this.ResetInputKey;
			if (resetInputKey != null)
			{
				resetInputKey.RefreshValues();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.RefreshValues();
			}
			foreach (InputKeyItemVM inputKeyItemVM in this.GamepadCameraControlKeys)
			{
				inputKeyItemVM.RefreshValues();
			}
			foreach (InputKeyItemVM inputKeyItemVM2 in this.KeyboardMoveCameraInputKeys)
			{
				inputKeyItemVM2.RefreshValues();
			}
			InputKeyItemVM keyboardRotateCameraInputKey = this.KeyboardRotateCameraInputKey;
			if (keyboardRotateCameraInputKey != null)
			{
				keyboardRotateCameraInputKey.RefreshValues();
			}
			this.UpdateTotalGoldCost();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00006974 File Offset: 0x00004B74
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.LeftRoster.OnFinalize();
			this.RightRoster.OnFinalize();
			ShipItemVM.OnSelected -= this.OnShipSelected;
			ShipItemVM.OnRenamed -= this.OnShipRenamed;
			ShipItemVM.OnNameReset -= this.OnShipNameReset;
			ShipUpgradePieceBaseVM.OnInspected -= this.OnShipPieceInspected;
			ShipUpgradeSlotBaseVM.OnShipPieceSelected -= this.OnShipPieceSelected;
			ShipUpgradeContainerVM.OnSlotSelected = (ShipUpgradeContainerVM.ShipSlotSelectedDelegate)Delegate.Remove(ShipUpgradeContainerVM.OnSlotSelected, new ShipUpgradeContainerVM.ShipSlotSelectedDelegate(this.OnUpgradeSlotSelected));
			ShipFigureheadSlotVM.GetCurrentFigurehead -= this.GetCurrentFigurehead;
			ShipFigureheadSlotVM.GetShipOfFigurehead -= this.GetShipOfFigurehead;
			ShipFigureheadSlotVM.GetIsRightSide -= this.GetIsShipRightSide;
			ShipUpgradePieceVM.GetUpgradePrice -= this.GetUpgradePrice;
			PortShipStashPopupVM shipSelectionPopup = this.ShipSelectionPopup;
			if (shipSelectionPopup != null)
			{
				shipSelectionPopup.OnFinalize();
			}
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.OnFinalize();
			}
			InputKeyItemVM resetInputKey = this.ResetInputKey;
			if (resetInputKey != null)
			{
				resetInputKey.OnFinalize();
			}
			foreach (InputKeyItemVM inputKeyItemVM in this.GamepadCameraControlKeys)
			{
				inputKeyItemVM.OnFinalize();
			}
			foreach (InputKeyItemVM inputKeyItemVM2 in this.KeyboardMoveCameraInputKeys)
			{
				inputKeyItemVM2.OnFinalize();
			}
			InputKeyItemVM keyboardRotateCameraInputKey = this.KeyboardRotateCameraInputKey;
			if (keyboardRotateCameraInputKey == null)
			{
				return;
			}
			keyboardRotateCameraInputKey.OnFinalize();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00006B20 File Offset: 0x00004D20
		public void OnTick(float dt)
		{
			for (int i = 0; i < this._allShips.Count; i++)
			{
				this._allShips[i].Upgrades.Update();
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00006B5C File Offset: 0x00004D5C
		public void UpdateGamepadCameraControlButtonsVisibility()
		{
			bool? forcedVisibility = null;
			bool? forcedVisibility2 = null;
			if (!this.IsControllingCamera)
			{
				forcedVisibility = new bool?(false);
			}
			if (!this.CanToggleCamera)
			{
				forcedVisibility2 = new bool?(false);
			}
			for (int i = 0; i < this.GamepadCameraControlKeys.Count; i++)
			{
				InputKeyItemVM inputKeyItemVM = this.GamepadCameraControlKeys[i];
				if (inputKeyItemVM != this.GamepadToggleCameraInputKey)
				{
					inputKeyItemVM.SetForcedVisibility(forcedVisibility);
				}
				else
				{
					inputKeyItemVM.SetForcedVisibility(forcedVisibility2);
				}
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00006BD8 File Offset: 0x00004DD8
		private void UpdateTotalGoldCost()
		{
			this.TotalGoldCost = this._portScreenHandler.GetTotalGoldCost();
			this._cachedChanges = this._portScreenHandler.GetChanges();
			if (this.TotalGoldCost > 0 || (this.TotalGoldCost == 0 && this._cachedChanges.Count > 0))
			{
				this.TotalGoldCostText = new TextObject("{=jM8XqvAD}You will pay {GOLD}{GOLD_ICON}", null).SetTextVariable("GOLD", this.TotalGoldCost).SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"6\">").ToString();
			}
			else if (this.TotalGoldCost < 0)
			{
				this.TotalGoldCostText = new TextObject("{=6ELEOERd}You will receive {GOLD}{GOLD_ICON}", null).SetTextVariable("GOLD", -this.TotalGoldCost).SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"6\">").ToString();
			}
			else
			{
				this.TotalGoldCostText = string.Empty;
			}
			this.UpdateCanConfirm();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00006CB0 File Offset: 0x00004EB0
		private void UpdateCanConfirm()
		{
			TextObject hintText;
			if (this._portScreenHandler.GetCanConfirm(out hintText))
			{
				this.IsConfirmDisabled = false;
				return;
			}
			this.IsConfirmDisabled = true;
			this.CanConfirmHint.HintText = hintText;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00006CE8 File Offset: 0x00004EE8
		private List<TooltipProperty> GetGoldCostTooltip()
		{
			List<TooltipProperty> list = new List<TooltipProperty>();
			if (this.TotalGoldCost >= 0)
			{
				using (List<PortChangeInfo>.Enumerator enumerator = this._cachedChanges.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						PortChangeInfo portChangeInfo = enumerator.Current;
						list.Add(new TooltipProperty(portChangeInfo.Description, ((int)portChangeInfo.GoldCost).ToString("+#;-#;0"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
					}
					return list;
				}
			}
			if (this.TotalGoldCost < 0)
			{
				foreach (PortChangeInfo portChangeInfo2 in this._cachedChanges)
				{
					list.Add(new TooltipProperty(portChangeInfo2.Description, (-(int)portChangeInfo2.GoldCost).ToString("+#;-#;0"), 0, false, TooltipProperty.TooltipPropertyFlags.None));
				}
			}
			return list;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00006DDC File Offset: 0x00004FDC
		public bool AreThereAnyChanges()
		{
			return this._portScreenHandler.AreThereAnyChanges();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00006DEC File Offset: 0x00004FEC
		public void SelectFirstAvailableRosterAndShip()
		{
			ShipRosterVM shipRosterVM;
			ShipRosterVM shipRosterVM2;
			if (this._portScreenMode == PortScreenModes.LootMode)
			{
				shipRosterVM = this.LeftRoster;
				shipRosterVM2 = this.RightRoster;
			}
			else
			{
				shipRosterVM = this.RightRoster;
				shipRosterVM2 = this.LeftRoster;
			}
			if (shipRosterVM.HasAnyShips)
			{
				shipRosterVM.ExecuteSelectRoster();
				shipRosterVM.Ships[0].ExecuteSelect();
				return;
			}
			if (shipRosterVM2.HasAnyShips)
			{
				shipRosterVM2.ExecuteSelectRoster();
				shipRosterVM2.Ships[0].ExecuteSelect();
				return;
			}
			Debug.FailedAssert("There are no ships on either roster!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "SelectFirstAvailableRosterAndShip", 306);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00006E7C File Offset: 0x0000507C
		private void SelectClosestShipFromActiveRoster(int previousSelectedIndex)
		{
			ShipRosterVM selectedRoster = this.GetSelectedRoster();
			if (!selectedRoster.HasAnyShips || previousSelectedIndex < 0)
			{
				this.SelectFirstAvailableRosterAndShip();
				return;
			}
			int index = MathF.Min(selectedRoster.Ships.Count - 1, previousSelectedIndex);
			selectedRoster.Ships[index].ExecuteSelect();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00006EC8 File Offset: 0x000050C8
		private ShipRosterVM GetSelectedRoster()
		{
			if (!this.LeftRoster.IsSelected)
			{
				return this.RightRoster;
			}
			return this.LeftRoster;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00006EE4 File Offset: 0x000050E4
		public void ExecuteCancelWithoutInquiry()
		{
			this.ExecuteCancel(false);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00006EF0 File Offset: 0x000050F0
		public void ExecuteCancel(bool showCancelInquiry = false)
		{
			if (this._portScreenMode == PortScreenModes.LootMode)
			{
				if (this.AreThereAnyChanges())
				{
					InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_cancelling_changes", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.ExecuteCancelInternal), null, "", 0f, null, null, null), false, false);
					return;
				}
				if (this.LeftRoster.HasAnyShips)
				{
					InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_leaving_ships_behind", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.ExecuteCancelInternal), null, "", 0f, null, null, null), false, false);
					return;
				}
				this.ExecuteCancelInternal();
				return;
			}
			else
			{
				if (showCancelInquiry && this.AreThereAnyChanges())
				{
					InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_cancelling_changes", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.ExecuteCancelInternal), null, "", 0f, null, null, null), false, false);
					return;
				}
				this.ExecuteCancelInternal();
				return;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00007050 File Offset: 0x00005250
		private void ExecuteCancelInternal()
		{
			GameStateManager.Current.PopState(0);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00007060 File Offset: 0x00005260
		public void ExecuteConfirm()
		{
			if (!this.IsConfirmDisabled)
			{
				if (this._portScreenMode == PortScreenModes.LootMode && this.LeftRoster.HasAnyShips)
				{
					InformationManager.ShowInquiry(new InquiryData("", GameTexts.FindText("str_leaving_ships_behind", null).ToString(), true, true, GameTexts.FindText("str_yes", null).ToString(), GameTexts.FindText("str_no", null).ToString(), new Action(this.ExecuteConfirmInternal), null, "", 0f, null, null, null), false, false);
					return;
				}
				this.ExecuteConfirmInternal();
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000070EF File Offset: 0x000052EF
		private void ExecuteConfirmInternal()
		{
			this._portScreenHandler.OnConfirmChanges();
			GameStateManager.Current.PopState(0);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00007108 File Offset: 0x00005308
		public void ExecuteReset()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.ResetChanges();
			for (int i = 0; i < this._allShips.Count; i++)
			{
				this._allShips[i].Upgrades.ResetUpgradePieces();
			}
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
			this.UpdateTotalGoldCost();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00007178 File Offset: 0x00005378
		public void ExecuteRepair()
		{
			this._portScreenHandler.OnRepairShip(this.SelectedShip.Ship);
			this.SelectedShip.CurrentHp = this.SelectedShip.MaxHp;
			this.SelectedShip.IsRepaired = true;
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000071CC File Offset: 0x000053CC
		public void ExecuteRepairAll()
		{
			foreach (ShipItemVM shipItemVM in this.RightRoster.Ships)
			{
				Ship ship = shipItemVM.Ship;
				PortActionInfo canRepairShip = this._portScreenHandler.GetCanRepairShip(ship);
				if (canRepairShip.IsRelevant && canRepairShip.IsEnabled)
				{
					this._portScreenHandler.OnRepairShip(ship);
					shipItemVM.CurrentHp = shipItemVM.MaxHp;
					shipItemVM.IsRepaired = true;
				}
			}
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00007268 File Offset: 0x00005468
		public void ExecuteSendToClan()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.OnSendToClan(this.SelectedShip.Ship);
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000072B8 File Offset: 0x000054B8
		public void ExecuteBuy()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.OnBuyShip(this.SelectedShip.Ship);
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00007308 File Offset: 0x00005508
		public void ExecuteSell()
		{
			bool flag = false;
			for (int i = 0; i < this._portScreenHandler.SelectedShipPieces.Count; i++)
			{
				if (this._portScreenHandler.SelectedShipPieces[i].Ship == this.SelectedShip.Ship)
				{
					flag = true;
				}
			}
			for (int j = 0; j < this._portScreenHandler.SelectedFigureheads.Count; j++)
			{
				if (this._portScreenHandler.SelectedFigureheads[j].Ship == this.SelectedShip.Ship)
				{
					flag = true;
				}
			}
			if (this.SelectedShip.IsRepaired || this.SelectedShip.IsRenamed || flag)
			{
				InformationManager.ShowInquiry(new InquiryData(new TextObject("{=2H95Y2vK}Sell Ship?", null).ToString(), new TextObject("{=baQh2cwb}Selling this ship will revert your previous changes to it. Are you sure?", null).ToString(), true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(this.ExecuteSellAux), null, "", 0f, null, null, null), false, false);
				return;
			}
			this.ExecuteSellAux();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00007428 File Offset: 0x00005628
		private void ExecuteSellAux()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.OnSellShip(this.SelectedShip.Ship);
			this.SelectedShip.Upgrades.ResetUpgradePieces();
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00007488 File Offset: 0x00005688
		public void ExecuteSendToStash()
		{
			int previousSelectedIndex = this.GetSelectedRoster().Ships.IndexOf(this.SelectedShip);
			this._portScreenHandler.OnSendToStash(this.SelectedShip.Ship);
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
			this.SelectClosestShipFromActiveRoster(previousSelectedIndex);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000074D5 File Offset: 0x000056D5
		public void ExecuteOpenViewStashPopup()
		{
			this.ShipSelectionPopup.Open(this._portSettlement, this._portScreenHandler, new Func<Ship, ShipItemVM>(this.GetShipItemVM), new Action<List<Ship>>(this.OnViewStashPopupClosed));
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00007508 File Offset: 0x00005708
		private ShipItemVM GetShipItemVM(Ship ship)
		{
			return this.AllShips.FirstOrDefault((ShipItemVM x) => x.Ship == ship);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00007540 File Offset: 0x00005740
		private void OnViewStashPopupClosed(List<Ship> takenShips)
		{
			foreach (Ship ship in takenShips)
			{
				this._portScreenHandler.OnRetrieveFromStash(ship);
			}
			this.UpdateTotalGoldCost();
			this.RefreshRosters();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000075A0 File Offset: 0x000057A0
		public void ExecuteDeselectSlot()
		{
			ShipUpgradeSlotBaseVM selectedUpgradeSlot = this.SelectedUpgradeSlot;
			if (selectedUpgradeSlot == null)
			{
				return;
			}
			selectedUpgradeSlot.ExecuteDeselect();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000075B4 File Offset: 0x000057B4
		public bool ExecuteSelectPreviousShip()
		{
			ShipRosterVM selectedRoster = this.GetSelectedRoster();
			if (!selectedRoster.HasAnyShips)
			{
				return false;
			}
			int num = selectedRoster.Ships.IndexOf(this.SelectedShip);
			if (num == -1)
			{
				Debug.FailedAssert("Selected ship not found in selected roster!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "ExecuteSelectPreviousShip", 617);
				selectedRoster.Ships[0].ExecuteSelect();
			}
			else
			{
				int num2 = num - 1;
				if (num2 < 0)
				{
					num2 = selectedRoster.Ships.Count - 1;
				}
				selectedRoster.Ships[num2].ExecuteSelect();
			}
			return true;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000763C File Offset: 0x0000583C
		public bool ExecuteSelectNextShip()
		{
			ShipRosterVM selectedRoster = this.GetSelectedRoster();
			if (!selectedRoster.HasAnyShips)
			{
				return false;
			}
			int num = selectedRoster.Ships.IndexOf(this.SelectedShip);
			if (num == -1)
			{
				Debug.FailedAssert("Selected ship not found in selected roster!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "ExecuteSelectNextShip", 646);
				selectedRoster.Ships[0].ExecuteSelect();
			}
			else
			{
				int num2 = num + 1;
				if (num2 >= selectedRoster.Ships.Count)
				{
					num2 = 0;
				}
				selectedRoster.Ships[num2].ExecuteSelect();
			}
			return true;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000076C4 File Offset: 0x000058C4
		private void OnLeftRosterSelected()
		{
			if (this.LeftRoster.IsSelected)
			{
				return;
			}
			this.LeftRoster.IsSelected = true;
			this.RightRoster.IsSelected = false;
			if (this.LeftRoster.HasAnyShips)
			{
				this.LeftRoster.Ships[0].ExecuteSelect();
			}
			this.RefreshActionAvailabilities();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00007720 File Offset: 0x00005920
		private void OnRightRosterSelected()
		{
			if (this.RightRoster.IsSelected)
			{
				return;
			}
			this.LeftRoster.IsSelected = false;
			this.RightRoster.IsSelected = true;
			if (this.RightRoster.HasAnyShips)
			{
				this.RightRoster.Ships[0].ExecuteSelect();
			}
			this.RefreshActionAvailabilities();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000777C File Offset: 0x0000597C
		private void OnShipPieceInspected(ShipUpgradePieceBaseVM piece)
		{
			if (this.InspectedUpgrade != null && this.InspectedUpgrade != piece)
			{
				this.InspectedUpgrade.IsInspected = false;
			}
			if (piece != null)
			{
				this.InspectedUpgrade = piece;
				this.InspectedUpgrade.IsInspected = true;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000077B4 File Offset: 0x000059B4
		public void OnShipPieceSelected(Ship ship, string shipSlotTag, string slotTypeId, ShipUpgradePieceBaseVM pieceVM)
		{
			if (ship == null || string.IsNullOrEmpty(shipSlotTag))
			{
				Debug.FailedAssert("Ship piece selected in an invalid state!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "OnShipPieceSelected", 716);
				return;
			}
			if (pieceVM != null && pieceVM.IsDisabled)
			{
				return;
			}
			if (string.Equals(slotTypeId, "figurehead", StringComparison.InvariantCultureIgnoreCase))
			{
				PortScreenHandler portScreenHandler = this._portScreenHandler;
				Ship ship2 = ship;
				ShipFigureheadVM shipFigureheadVM = pieceVM as ShipFigureheadVM;
				portScreenHandler.OnFigureheadSelected(ship2, (shipFigureheadVM != null) ? shipFigureheadVM.Figurehead : null);
				this.UpdateAvailableFigureheads();
			}
			else
			{
				PortScreenHandler portScreenHandler2 = this._portScreenHandler;
				Ship ship3 = ship;
				ShipUpgradePieceVM shipUpgradePieceVM = pieceVM as ShipUpgradePieceVM;
				portScreenHandler2.OnUpgradePieceSelected(ship3, shipSlotTag, (shipUpgradePieceVM != null) ? shipUpgradePieceVM.Piece : null);
			}
			this.RefreshSelectedShipProperties();
			this.UpdateTotalGoldCost();
			Action<ShipItemVM> refreshShipVisual = this._refreshShipVisual;
			if (refreshShipVisual == null)
			{
				return;
			}
			refreshShipVisual(this.AllShips.FirstOrDefault((ShipItemVM x) => x.Ship == ship));
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00007898 File Offset: 0x00005A98
		public void UpdateAvailableFigureheads()
		{
			for (int i = 0; i < this._allShips.Count; i++)
			{
				ShipFigureheadSlotVM figureheadSlot = this.GetFigureheadSlot(this._allShips[i]);
				if (figureheadSlot != null)
				{
					figureheadSlot.UpdateAvailableFigureheads();
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000078D8 File Offset: 0x00005AD8
		public Figurehead GetCurrentFigurehead(Ship ship)
		{
			foreach (PortScreenHandler.ShipFigureheadInfo shipFigureheadInfo in this._portScreenHandler.SelectedFigureheads)
			{
				if (shipFigureheadInfo.Ship == ship)
				{
					return shipFigureheadInfo.Figurehead;
				}
			}
			return ship.Figurehead;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00007944 File Offset: 0x00005B44
		public Ship GetShipOfFigurehead(Figurehead figurehead, bool isRightSide)
		{
			MBReadOnlyList<Ship> mbreadOnlyList = isRightSide ? this._portScreenHandler.RightShips : this._portScreenHandler.LeftShips;
			for (int i = 0; i < mbreadOnlyList.Count; i++)
			{
				Ship ship = mbreadOnlyList[i];
				if (this.GetCurrentFigurehead(ship) == figurehead)
				{
					return ship;
				}
			}
			return null;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00007993 File Offset: 0x00005B93
		private ShipFigureheadSlotVM GetFigureheadSlot(ShipItemVM ship)
		{
			return ship.Upgrades.UpgradeSlots.FirstOrDefault((ShipUpgradeSlotBaseVM x) => x is ShipFigureheadSlotVM) as ShipFigureheadSlotVM;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000079C9 File Offset: 0x00005BC9
		private bool GetIsShipRightSide(Ship ship)
		{
			return this._portScreenHandler.RightShips.Contains(ship);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000079DC File Offset: 0x00005BDC
		public void OnUpgradeSlotSelected(ShipUpgradeSlotBaseVM slot)
		{
			this.SelectedUpgradeSlot = slot;
			if (this.SelectedUpgradeSlot == null)
			{
				InformationManager.HideTooltip();
				ShipUpgradePieceBaseVM inspectedUpgrade = this.InspectedUpgrade;
				if (inspectedUpgrade == null || !inspectedUpgrade.IsInspectedFromSlot)
				{
					this.OnShipPieceInspected(null);
				}
			}
			Action onUpgradeSlotSelected = this._onUpgradeSlotSelected;
			if (onUpgradeSlotSelected == null)
			{
				return;
			}
			onUpgradeSlotSelected();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00007A2B File Offset: 0x00005C2B
		public int GetUpgradePrice(Ship ship, ShipUpgradePiece piece)
		{
			return this._portScreenHandler.GetUpgradeCostOfShip(ship, piece, true);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00007A3B File Offset: 0x00005C3B
		private void OnShipRenamed(ShipItemVM ship, string newName)
		{
			this._portScreenHandler.OnRenameShip(ship.Ship, newName);
			ship.RefreshProperties(this._portScreenHandler);
			this.UpdateTotalGoldCost();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00007A61 File Offset: 0x00005C61
		private void OnShipNameReset(ShipItemVM ship)
		{
			this._portScreenHandler.OnResetShipName(ship.Ship);
			ship.RefreshProperties(this._portScreenHandler);
			this.UpdateTotalGoldCost();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00007A88 File Offset: 0x00005C88
		private void OnShipSelected(ShipItemVM ship)
		{
			if (this.SelectedShip == ship)
			{
				return;
			}
			ShipItemVM selectedShip = this.SelectedShip;
			if (selectedShip != null)
			{
				ShipUpgradeContainerVM upgrades = selectedShip.Upgrades;
				if (upgrades != null)
				{
					ShipUpgradeSlotBaseVM selectedSlot = upgrades.SelectedSlot;
					if (selectedSlot != null)
					{
						selectedSlot.ExecuteDeselect();
					}
				}
			}
			InformationManager.HideTooltip();
			this.OnShipPieceInspected(null);
			this.SelectedShip = ship;
			this.RefreshSelectedShipProperties();
			Action<Ship> onShipSelected = this._onShipSelected;
			if (onShipSelected == null)
			{
				return;
			}
			ShipItemVM selectedShip2 = this.SelectedShip;
			onShipSelected((selectedShip2 != null) ? selectedShip2.Ship : null);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00007B04 File Offset: 0x00005D04
		private void RefreshSelectedShipProperties()
		{
			if (this.SelectedShip != null)
			{
				this.SelectedShip.RefreshProperties(this._portScreenHandler);
				MBList<ValueTuple<string, ShipUpgradePiece>> mblist = new MBList<ValueTuple<string, ShipUpgradePiece>>();
				for (int i = 0; i < this.SelectedShip.Upgrades.UpgradeSlots.Count; i++)
				{
					ShipUpgradeSlotBaseVM shipUpgradeSlotBaseVM = this.SelectedShip.Upgrades.UpgradeSlots[i];
					if (shipUpgradeSlotBaseVM.IsChanged && shipUpgradeSlotBaseVM is ShipUpgradeSlotVM)
					{
						List<ValueTuple<string, ShipUpgradePiece>> list = mblist;
						string shipSlotTag = shipUpgradeSlotBaseVM.ShipSlotTag;
						ShipUpgradePieceVM shipUpgradePieceVM = shipUpgradeSlotBaseVM.SelectedPiece as ShipUpgradePieceVM;
						list.Add(new ValueTuple<string, ShipUpgradePiece>(shipSlotTag, (shipUpgradePieceVM != null) ? shipUpgradePieceVM.Piece : null));
					}
				}
				this.SelectedShip.Stats.RefreshStats(this.SelectedShip.CurrentHp, mblist);
				this.RefreshActionAvailabilities();
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00007BC4 File Offset: 0x00005DC4
		private void RefreshRosters()
		{
			this.LeftRoster.SetRosterName(this._portScreenHandler.GetLeftRosterName());
			this.RightRoster.SetRosterName(this._portScreenHandler.GetRightRosterName());
			this.LeftRoster.SetRosterOwner(this._portScreenHandler.GetLeftSideOwnerParty());
			this.RightRoster.SetRosterOwner(this._portScreenHandler.GetRightSideOwnerParty());
			MBReadOnlyList<ShipItemVM> removedShips;
			MBReadOnlyList<ShipItemVM> addedShips;
			PortVM.GetRosterDifferences(this._allShips, this._portScreenHandler.LeftShips, this.LeftRoster.Ships, out removedShips, out addedShips);
			MBReadOnlyList<ShipItemVM> removedShips2;
			MBReadOnlyList<ShipItemVM> addedShips2;
			PortVM.GetRosterDifferences(this._allShips, this._portScreenHandler.RightShips, this.RightRoster.Ships, out removedShips2, out addedShips2);
			this.LeftRoster.RefreshShips(removedShips, addedShips, this._portScreenHandler.LeftShips);
			this.RightRoster.RefreshShips(removedShips2, addedShips2, this._portScreenHandler.RightShips);
			for (int i = 0; i < this._allShips.Count; i++)
			{
				this._allShips[i].RefreshProperties(this._portScreenHandler);
			}
			this.RefreshSelectedShipProperties();
			this.UpdateAvailableFigureheads();
			Action onRostersRefreshed = this._onRostersRefreshed;
			if (onRostersRefreshed == null)
			{
				return;
			}
			onRostersRefreshed();
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00007CF4 File Offset: 0x00005EF4
		private static void GetRosterDifferences(MBReadOnlyList<ShipItemVM> allShips, MBReadOnlyList<Ship> currentShips, MBBindingList<ShipItemVM> dataSourceShips, out MBReadOnlyList<ShipItemVM> removedShips, out MBReadOnlyList<ShipItemVM> addedShips)
		{
			MBList<ShipItemVM> mblist = new MBList<ShipItemVM>();
			MBList<ShipItemVM> mblist2 = new MBList<ShipItemVM>();
			for (int i = 0; i < dataSourceShips.Count; i++)
			{
				ShipItemVM shipItemVM = dataSourceShips[i];
				Ship ship = shipItemVM.Ship;
				if (!currentShips.Contains(ship))
				{
					mblist.Add(shipItemVM);
				}
			}
			for (int j = 0; j < currentShips.Count; j++)
			{
				Ship ship2 = currentShips[j];
				bool flag = false;
				for (int k = 0; k < dataSourceShips.Count; k++)
				{
					if (dataSourceShips[k].Ship == ship2)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					ShipItemVM shipItemVM2 = null;
					for (int l = 0; l < allShips.Count; l++)
					{
						if (allShips[l].Ship == ship2)
						{
							shipItemVM2 = allShips[l];
							break;
						}
					}
					if (shipItemVM2 == null)
					{
						Debug.FailedAssert(string.Format("Unable to find vm for ship: {0}", ship2), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortVM.cs", "GetRosterDifferences", 939);
					}
					else
					{
						mblist2.Add(shipItemVM2);
					}
				}
			}
			removedShips = mblist;
			addedShips = mblist2;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00007E00 File Offset: 0x00006000
		private void RefreshActionAvailabilities()
		{
			if (this.SelectedShip != null)
			{
				PortActionInfo canBuyShip = this._portScreenHandler.GetCanBuyShip(this.SelectedShip.Ship);
				this.BuyAction.RefreshWith(canBuyShip);
				this.BuyAction.AdditionalInfo = PortVM.GetGoldCostText(canBuyShip.GoldCost);
				PortActionInfo canSellShip = this._portScreenHandler.GetCanSellShip(this.SelectedShip.Ship);
				this.SellAction.RefreshWith(canSellShip);
				this.SellAction.AdditionalInfo = PortVM.GetGoldCostText(canSellShip.GoldCost);
				PortActionInfo canRepairShip = this._portScreenHandler.GetCanRepairShip(this.SelectedShip.Ship);
				this.RepairAction.RefreshWith(canRepairShip);
				this.RepairAction.AdditionalInfo = PortVM.GetGoldCostText(canRepairShip.GoldCost);
				PortActionInfo canRepairAll = this._portScreenHandler.GetCanRepairAll(this.SelectedShip.Ship);
				this.RepairAllAction.RefreshWith(canRepairAll);
				this.RepairAllAction.AdditionalInfo = PortVM.GetGoldCostText(canRepairAll.GoldCost);
				PortActionInfo canUpgradeShip = this._portScreenHandler.GetCanUpgradeShip(this.SelectedShip.Ship);
				this.SelectedShip.Upgrades.UpdateEnabledStatus(canUpgradeShip);
				TextObject actionName = canUpgradeShip.ActionName;
				this.UpgradeText = ((actionName != null) ? actionName.ToString() : null);
				PortActionInfo canRenameShip = this._portScreenHandler.GetCanRenameShip(this.SelectedShip.Ship);
				this.SelectedShip.PlayerCanChangeShipName = (canRenameShip.IsRelevant && canRenameShip.IsEnabled);
				this.SelectedShip.ChangeShipNameHint = new HintViewModel(canRenameShip.Tooltip, null);
				PortActionInfo canSendToClan = this._portScreenHandler.GetCanSendToClan(this.SelectedShip.Ship);
				this.SendToClanAction.RefreshWith(canSendToClan);
				this.SendToClanAction.AdditionalInfo = string.Empty;
				PortActionInfo canStashShip = this._portScreenHandler.GetCanStashShip(this.SelectedShip.Ship);
				this.StashShipAction.RefreshWith(canStashShip);
				this.StashShipAction.AdditionalInfo = string.Empty;
				PortActionInfo canViewStash = this._portScreenHandler.GetCanViewStash(this.RightRoster.IsSelected);
				this.ViewStashedShipsAction.RefreshWith(canViewStash);
				this.ViewStashedShipsAction.AdditionalInfo = string.Empty;
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000802C File Offset: 0x0000622C
		private static string GetGoldCostText(int cost)
		{
			if (cost == 0)
			{
				return string.Empty;
			}
			return new TextObject("{=ePmSvu1s}{AMOUNT}{GOLD_ICON}", null).SetTextVariable("AMOUNT", cost).ToString();
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00008052 File Offset: 0x00006252
		// (set) Token: 0x060000BA RID: 186 RVA: 0x0000805A File Offset: 0x0000625A
		[DataSourceProperty]
		public PortActionVM BuyAction
		{
			get
			{
				return this._buyAction;
			}
			set
			{
				if (value != this._buyAction)
				{
					this._buyAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "BuyAction");
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00008078 File Offset: 0x00006278
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00008080 File Offset: 0x00006280
		[DataSourceProperty]
		public PortActionVM SellAction
		{
			get
			{
				return this._sellAction;
			}
			set
			{
				if (value != this._sellAction)
				{
					this._sellAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "SellAction");
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000809E File Offset: 0x0000629E
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000080A6 File Offset: 0x000062A6
		[DataSourceProperty]
		public PortActionVM RepairAction
		{
			get
			{
				return this._repairAction;
			}
			set
			{
				if (value != this._repairAction)
				{
					this._repairAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "RepairAction");
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000080C4 File Offset: 0x000062C4
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000080CC File Offset: 0x000062CC
		[DataSourceProperty]
		public bool IsConfirmDisabled
		{
			get
			{
				return this._isConfirmDisabled;
			}
			set
			{
				if (value != this._isConfirmDisabled)
				{
					this._isConfirmDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsConfirmDisabled");
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000080EA File Offset: 0x000062EA
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000080F2 File Offset: 0x000062F2
		[DataSourceProperty]
		public PortActionVM SendToClanAction
		{
			get
			{
				return this._sendToClanAction;
			}
			set
			{
				if (value != this._sendToClanAction)
				{
					this._sendToClanAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "SendToClanAction");
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00008110 File Offset: 0x00006310
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00008118 File Offset: 0x00006318
		[DataSourceProperty]
		public PortActionVM RepairAllAction
		{
			get
			{
				return this._repairAllAction;
			}
			set
			{
				if (value != this._repairAllAction)
				{
					this._repairAllAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "RepairAllAction");
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00008136 File Offset: 0x00006336
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000813E File Offset: 0x0000633E
		[DataSourceProperty]
		public PortActionVM StashShipAction
		{
			get
			{
				return this._stashShipAction;
			}
			set
			{
				if (value != this._stashShipAction)
				{
					this._stashShipAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "StashShipAction");
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000815C File Offset: 0x0000635C
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00008164 File Offset: 0x00006364
		[DataSourceProperty]
		public PortActionVM ViewStashedShipsAction
		{
			get
			{
				return this._viewStashedShipsAction;
			}
			set
			{
				if (value != this._viewStashedShipsAction)
				{
					this._viewStashedShipsAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "ViewStashedShipsAction");
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00008182 File Offset: 0x00006382
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000818A File Offset: 0x0000638A
		[DataSourceProperty]
		public PortActionVM RetrieveStashedShipsAction
		{
			get
			{
				return this._retrieveStashedShipsAction;
			}
			set
			{
				if (value != this._retrieveStashedShipsAction)
				{
					this._retrieveStashedShipsAction = value;
					base.OnPropertyChangedWithValue<PortActionVM>(value, "RetrieveStashedShipsAction");
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000081A8 File Offset: 0x000063A8
		// (set) Token: 0x060000CC RID: 204 RVA: 0x000081B0 File Offset: 0x000063B0
		[DataSourceProperty]
		public PortShipStashPopupVM ShipSelectionPopup
		{
			get
			{
				return this._shipSelectionPopup;
			}
			set
			{
				if (value != this._shipSelectionPopup)
				{
					this._shipSelectionPopup = value;
					base.OnPropertyChangedWithValue<PortShipStashPopupVM>(value, "ShipSelectionPopup");
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000081CE File Offset: 0x000063CE
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000081D6 File Offset: 0x000063D6
		[DataSourceProperty]
		public bool CanUseKeyboardInputs
		{
			get
			{
				return this._canUseKeyboardInputs;
			}
			set
			{
				if (value != this._canUseKeyboardInputs)
				{
					this._canUseKeyboardInputs = value;
					base.OnPropertyChangedWithValue(value, "CanUseKeyboardInputs");
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000081F4 File Offset: 0x000063F4
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x000081FC File Offset: 0x000063FC
		[DataSourceProperty]
		public bool CanUseGamepadInputs
		{
			get
			{
				return this._canUseGamepadInputs;
			}
			set
			{
				if (value != this._canUseGamepadInputs)
				{
					this._canUseGamepadInputs = value;
					base.OnPropertyChangedWithValue(value, "CanUseGamepadInputs");
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000821A File Offset: 0x0000641A
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00008222 File Offset: 0x00006422
		[DataSourceProperty]
		public bool ShowPortScreenGamepadInputs
		{
			get
			{
				return this._showPortScreenGamepadInputs;
			}
			set
			{
				if (value != this._showPortScreenGamepadInputs)
				{
					this._showPortScreenGamepadInputs = value;
					base.OnPropertyChangedWithValue(value, "ShowPortScreenGamepadInputs");
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00008240 File Offset: 0x00006440
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00008248 File Offset: 0x00006448
		[DataSourceProperty]
		public bool IsControllingCamera
		{
			get
			{
				return this._isControllingCamera;
			}
			set
			{
				if (value != this._isControllingCamera)
				{
					this._isControllingCamera = value;
					base.OnPropertyChangedWithValue(value, "IsControllingCamera");
					this.UpdateGamepadCameraControlButtonsVisibility();
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000826C File Offset: 0x0000646C
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00008274 File Offset: 0x00006474
		[DataSourceProperty]
		public bool CanToggleCamera
		{
			get
			{
				return this._canToggleCamera;
			}
			set
			{
				if (value != this._canToggleCamera)
				{
					this._canToggleCamera = value;
					base.OnPropertyChangedWithValue(value, "CanToggleCamera");
					this.UpdateGamepadCameraControlButtonsVisibility();
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00008298 File Offset: 0x00006498
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x000082A0 File Offset: 0x000064A0
		[DataSourceProperty]
		public bool IsMapBarExtended
		{
			get
			{
				return this._isMapBarExtended;
			}
			set
			{
				if (value != this._isMapBarExtended)
				{
					this._isMapBarExtended = value;
					base.OnPropertyChangedWithValue(value, "IsMapBarExtended");
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000082BE File Offset: 0x000064BE
		// (set) Token: 0x060000DA RID: 218 RVA: 0x000082C6 File Offset: 0x000064C6
		[DataSourceProperty]
		public string KeyboardMoveCameraText
		{
			get
			{
				return this._keyboardMoveCameraText;
			}
			set
			{
				if (value != this._keyboardMoveCameraText)
				{
					this._keyboardMoveCameraText = value;
					base.OnPropertyChangedWithValue<string>(value, "KeyboardMoveCameraText");
				}
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000082E9 File Offset: 0x000064E9
		// (set) Token: 0x060000DC RID: 220 RVA: 0x000082F1 File Offset: 0x000064F1
		[DataSourceProperty]
		public string CancelText
		{
			get
			{
				return this._cancelText;
			}
			set
			{
				if (value != this._cancelText)
				{
					this._cancelText = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelText");
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00008314 File Offset: 0x00006514
		// (set) Token: 0x060000DE RID: 222 RVA: 0x0000831C File Offset: 0x0000651C
		[DataSourceProperty]
		public string ConfirmText
		{
			get
			{
				return this._confirmText;
			}
			set
			{
				if (value != this._confirmText)
				{
					this._confirmText = value;
					base.OnPropertyChangedWithValue<string>(value, "ConfirmText");
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000833F File Offset: 0x0000653F
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00008347 File Offset: 0x00006547
		[DataSourceProperty]
		public int TotalGoldCost
		{
			get
			{
				return this._totalGoldCost;
			}
			set
			{
				if (value != this._totalGoldCost)
				{
					this._totalGoldCost = value;
					base.OnPropertyChangedWithValue(value, "TotalGoldCost");
				}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00008365 File Offset: 0x00006565
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000836D File Offset: 0x0000656D
		[DataSourceProperty]
		public string TotalGoldCostText
		{
			get
			{
				return this._totalGoldCostText;
			}
			set
			{
				if (value != this._totalGoldCostText)
				{
					this._totalGoldCostText = value;
					base.OnPropertyChangedWithValue<string>(value, "TotalGoldCostText");
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00008390 File Offset: 0x00006590
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00008398 File Offset: 0x00006598
		[DataSourceProperty]
		public string RepairText
		{
			get
			{
				return this._repairText;
			}
			set
			{
				if (value != this._repairText)
				{
					this._repairText = value;
					base.OnPropertyChangedWithValue<string>(value, "RepairText");
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000083BB File Offset: 0x000065BB
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000083C3 File Offset: 0x000065C3
		[DataSourceProperty]
		public string UpgradeText
		{
			get
			{
				return this._upgradeText;
			}
			set
			{
				if (value != this._upgradeText)
				{
					this._upgradeText = value;
					base.OnPropertyChangedWithValue<string>(value, "UpgradeText");
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000083E6 File Offset: 0x000065E6
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000083EE File Offset: 0x000065EE
		[DataSourceProperty]
		public string BuyText
		{
			get
			{
				return this._buyText;
			}
			set
			{
				if (value != this._buyText)
				{
					this._buyText = value;
					base.OnPropertyChangedWithValue<string>(value, "BuyText");
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00008411 File Offset: 0x00006611
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00008419 File Offset: 0x00006619
		[DataSourceProperty]
		public string SellText
		{
			get
			{
				return this._sellText;
			}
			set
			{
				if (value != this._sellText)
				{
					this._sellText = value;
					base.OnPropertyChangedWithValue<string>(value, "SellText");
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000843C File Offset: 0x0000663C
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00008444 File Offset: 0x00006644
		[DataSourceProperty]
		public bool IsAnyUpgradeSlotSelected
		{
			get
			{
				return this._isAnyUpgradeSlotSelected;
			}
			set
			{
				if (value != this._isAnyUpgradeSlotSelected)
				{
					this._isAnyUpgradeSlotSelected = value;
					base.OnPropertyChangedWithValue(value, "IsAnyUpgradeSlotSelected");
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00008462 File Offset: 0x00006662
		// (set) Token: 0x060000EE RID: 238 RVA: 0x0000846C File Offset: 0x0000666C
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
					foreach (ShipItemVM shipItemVM in this.AllShips)
					{
						shipItemVM.IsNight = value;
					}
				}
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000084DC File Offset: 0x000066DC
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000084E4 File Offset: 0x000066E4
		[DataSourceProperty]
		public ShipRosterVM LeftRoster
		{
			get
			{
				return this._leftRoster;
			}
			set
			{
				if (value != this._leftRoster)
				{
					this._leftRoster = value;
					base.OnPropertyChangedWithValue<ShipRosterVM>(value, "LeftRoster");
				}
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00008502 File Offset: 0x00006702
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000850A File Offset: 0x0000670A
		[DataSourceProperty]
		public ShipRosterVM RightRoster
		{
			get
			{
				return this._rightRoster;
			}
			set
			{
				if (value != this._rightRoster)
				{
					this._rightRoster = value;
					base.OnPropertyChangedWithValue<ShipRosterVM>(value, "RightRoster");
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00008528 File Offset: 0x00006728
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00008530 File Offset: 0x00006730
		[DataSourceProperty]
		public ShipItemVM SelectedShip
		{
			get
			{
				return this._selectedShip;
			}
			set
			{
				if (value != this._selectedShip)
				{
					if (this._selectedShip != null)
					{
						this._selectedShip.IsSelected = false;
					}
					this._selectedShip = value;
					base.OnPropertyChangedWithValue<ShipItemVM>(value, "SelectedShip");
					if (this._selectedShip != null)
					{
						this._selectedShip.IsSelected = true;
					}
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00008581 File Offset: 0x00006781
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00008589 File Offset: 0x00006789
		[DataSourceProperty]
		public ShipUpgradeSlotBaseVM SelectedUpgradeSlot
		{
			get
			{
				return this._selectedUpgradeSlot;
			}
			set
			{
				if (value != this._selectedUpgradeSlot)
				{
					this._selectedUpgradeSlot = value;
					base.OnPropertyChangedWithValue<ShipUpgradeSlotBaseVM>(value, "SelectedUpgradeSlot");
					this.IsAnyUpgradeSlotSelected = (this._selectedUpgradeSlot != null);
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000085B6 File Offset: 0x000067B6
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000085BE File Offset: 0x000067BE
		[DataSourceProperty]
		public ShipUpgradePieceBaseVM InspectedUpgrade
		{
			get
			{
				return this._inspectedUpgrade;
			}
			set
			{
				if (value != this._inspectedUpgrade)
				{
					this._inspectedUpgrade = value;
					base.OnPropertyChangedWithValue<ShipUpgradePieceBaseVM>(value, "InspectedUpgrade");
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000085DC File Offset: 0x000067DC
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000085E4 File Offset: 0x000067E4
		[DataSourceProperty]
		public HintViewModel CanConfirmHint
		{
			get
			{
				return this._canConfirmHint;
			}
			set
			{
				if (value != this._canConfirmHint)
				{
					this._canConfirmHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CanConfirmHint");
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00008602 File Offset: 0x00006802
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0000860A File Offset: 0x0000680A
		[DataSourceProperty]
		public BasicTooltipViewModel GoldCostHint
		{
			get
			{
				return this._goldCostHint;
			}
			set
			{
				if (value != this._goldCostHint)
				{
					this._goldCostHint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "GoldCostHint");
				}
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00008628 File Offset: 0x00006828
		public void SetResetInputKey(HotKey hotKey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00008637 File Offset: 0x00006837
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.ShipSelectionPopup.SetCancelInputKey(hotKey);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00008652 File Offset: 0x00006852
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.ShipSelectionPopup.SetDoneInputKey(hotKey);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000866D File Offset: 0x0000686D
		public void SetSelectPreviousShipInputKey(HotKey hotKey)
		{
			this.SelectPreviousShipInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000867C File Offset: 0x0000687C
		public void SetSelectNextShipInputKey(HotKey hotKey)
		{
			this.SelectNextShipInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000868B File Offset: 0x0000688B
		public void SetSelectLeftRosterInputKey(HotKey hotKey)
		{
			this.SelectLeftRosterInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000869A File Offset: 0x0000689A
		public void SetSelectRightRosterInputKey(HotKey hotKey)
		{
			this.SelectRightRosterInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000086AC File Offset: 0x000068AC
		public void SetGamepadToggleCameraInputKey(HotKey hotKey)
		{
			InputKeyItemVM inputKeyItemVM = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.GamepadCameraControlKeys.Add(inputKeyItemVM);
			this.GamepadToggleCameraInputKey = inputKeyItemVM;
			this.UpdateGamepadCameraControlButtonsVisibility();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000086DC File Offset: 0x000068DC
		public void AddGamepadCameraControlInputKey(HotKey hotKey)
		{
			InputKeyItemVM item = InputKeyItemVM.CreateFromHotKey(hotKey, true);
			this.GamepadCameraControlKeys.Add(item);
			this.UpdateGamepadCameraControlButtonsVisibility();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00008704 File Offset: 0x00006904
		public void AddGamepadCameraControlInputKey(GameAxisKey gameAxisKey)
		{
			TextObject forcedName = GameTexts.FindText("str_key_name", typeof(PortHotKeyCategory).Name + "_" + gameAxisKey.Id);
			InputKeyItemVM item = InputKeyItemVM.CreateFromForcedID(gameAxisKey.AxisKey.ToString(), forcedName, true);
			this.GamepadCameraControlKeys.Add(item);
			this.UpdateGamepadCameraControlButtonsVisibility();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00008760 File Offset: 0x00006960
		public void AddKeyboardMoveCameraInputKey(GameKey gameKey)
		{
			InputKeyItemVM item = InputKeyItemVM.CreateFromGameKey(gameKey, false);
			this.KeyboardMoveCameraInputKeys.Add(item);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00008784 File Offset: 0x00006984
		public void SetKeyboardRotateCameraInputKey(HotKey hotKey)
		{
			TextObject forcedName = GameTexts.FindText("str_key_name", typeof(PortHotKeyCategory).Name + "_CameraAxisX");
			InputKeyItemVM keyboardRotateCameraInputKey = InputKeyItemVM.CreateFromForcedID(hotKey.ToString(), forcedName, false);
			this.KeyboardRotateCameraInputKey = keyboardRotateCameraInputKey;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000087CA File Offset: 0x000069CA
		// (set) Token: 0x0600010A RID: 266 RVA: 0x000087D2 File Offset: 0x000069D2
		[DataSourceProperty]
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				if (value != this._resetInputKey)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600010B RID: 267 RVA: 0x000087F0 File Offset: 0x000069F0
		// (set) Token: 0x0600010C RID: 268 RVA: 0x000087F8 File Offset: 0x000069F8
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00008816 File Offset: 0x00006A16
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000881E File Offset: 0x00006A1E
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0000883C File Offset: 0x00006A3C
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00008844 File Offset: 0x00006A44
		[DataSourceProperty]
		public InputKeyItemVM SelectPreviousShipInputKey
		{
			get
			{
				return this._selectPreviousShipInputKey;
			}
			set
			{
				if (value != this._selectPreviousShipInputKey)
				{
					this._selectPreviousShipInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SelectPreviousShipInputKey");
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00008862 File Offset: 0x00006A62
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000886A File Offset: 0x00006A6A
		[DataSourceProperty]
		public InputKeyItemVM SelectNextShipInputKey
		{
			get
			{
				return this._selectNextShipInputKey;
			}
			set
			{
				if (value != this._selectNextShipInputKey)
				{
					this._selectNextShipInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SelectNextShipInputKey");
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00008888 File Offset: 0x00006A88
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00008890 File Offset: 0x00006A90
		[DataSourceProperty]
		public InputKeyItemVM SelectLeftRosterInputKey
		{
			get
			{
				return this._selectLeftRosterInputKey;
			}
			set
			{
				if (value != this._selectLeftRosterInputKey)
				{
					this._selectLeftRosterInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SelectLeftRosterInputKey");
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000088AE File Offset: 0x00006AAE
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000088B6 File Offset: 0x00006AB6
		[DataSourceProperty]
		public InputKeyItemVM SelectRightRosterInputKey
		{
			get
			{
				return this._selectRightRosterInputKey;
			}
			set
			{
				if (value != this._selectRightRosterInputKey)
				{
					this._selectRightRosterInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "SelectRightRosterInputKey");
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000088D4 File Offset: 0x00006AD4
		// (set) Token: 0x06000118 RID: 280 RVA: 0x000088DC File Offset: 0x00006ADC
		[DataSourceProperty]
		public InputKeyItemVM GamepadToggleCameraInputKey
		{
			get
			{
				return this._gamepadToggleCameraInputKey;
			}
			set
			{
				if (value != this._gamepadToggleCameraInputKey)
				{
					this._gamepadToggleCameraInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "GamepadToggleCameraInputKey");
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000088FA File Offset: 0x00006AFA
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00008902 File Offset: 0x00006B02
		[DataSourceProperty]
		public MBBindingList<InputKeyItemVM> GamepadCameraControlKeys
		{
			get
			{
				return this._gamepadCameraControlKeys;
			}
			set
			{
				if (value != this._gamepadCameraControlKeys)
				{
					this._gamepadCameraControlKeys = value;
					base.OnPropertyChangedWithValue<MBBindingList<InputKeyItemVM>>(value, "GamepadCameraControlKeys");
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00008920 File Offset: 0x00006B20
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00008928 File Offset: 0x00006B28
		[DataSourceProperty]
		public MBBindingList<InputKeyItemVM> KeyboardMoveCameraInputKeys
		{
			get
			{
				return this._keyboardMoveCameraInputKeys;
			}
			set
			{
				if (value != this._keyboardMoveCameraInputKeys)
				{
					this._keyboardMoveCameraInputKeys = value;
					base.OnPropertyChangedWithValue<MBBindingList<InputKeyItemVM>>(value, "KeyboardMoveCameraInputKeys");
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00008946 File Offset: 0x00006B46
		// (set) Token: 0x0600011E RID: 286 RVA: 0x0000894E File Offset: 0x00006B4E
		[DataSourceProperty]
		public InputKeyItemVM KeyboardRotateCameraInputKey
		{
			get
			{
				return this._keyboardRotateCameraInputKey;
			}
			set
			{
				if (value != this._keyboardRotateCameraInputKey)
				{
					this._keyboardRotateCameraInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "KeyboardRotateCameraInputKey");
				}
			}
		}

		// Token: 0x04000035 RID: 53
		private readonly PortScreenHandler _portScreenHandler;

		// Token: 0x04000036 RID: 54
		private readonly PortScreenModes _portScreenMode;

		// Token: 0x04000037 RID: 55
		private readonly Action<Ship> _onShipSelected;

		// Token: 0x04000038 RID: 56
		private readonly Action _onRostersRefreshed;

		// Token: 0x04000039 RID: 57
		private readonly Action<ShipItemVM> _refreshShipVisual;

		// Token: 0x0400003A RID: 58
		private readonly Action _onUpgradeSlotSelected;

		// Token: 0x0400003B RID: 59
		private PortShipStashPopupVM _shipSelectionPopup;

		// Token: 0x0400003C RID: 60
		private readonly bool _isAtPortSettlement;

		// Token: 0x0400003D RID: 61
		private readonly Settlement _portSettlement;

		// Token: 0x0400003E RID: 62
		private readonly MBList<ShipItemVM> _allShips;

		// Token: 0x0400003F RID: 63
		private List<PortChangeInfo> _cachedChanges;

		// Token: 0x04000040 RID: 64
		private PortActionVM _buyAction;

		// Token: 0x04000041 RID: 65
		private PortActionVM _sellAction;

		// Token: 0x04000042 RID: 66
		private PortActionVM _repairAction;

		// Token: 0x04000043 RID: 67
		private PortActionVM _sendToClanAction;

		// Token: 0x04000044 RID: 68
		private PortActionVM _repairAllAction;

		// Token: 0x04000045 RID: 69
		private PortActionVM _stashShipAction;

		// Token: 0x04000046 RID: 70
		private PortActionVM _viewStashedShipsAction;

		// Token: 0x04000047 RID: 71
		private PortActionVM _retrieveStashedShipsAction;

		// Token: 0x04000048 RID: 72
		private bool _isConfirmDisabled;

		// Token: 0x04000049 RID: 73
		private bool _canUseKeyboardInputs;

		// Token: 0x0400004A RID: 74
		private bool _canUseGamepadInputs;

		// Token: 0x0400004B RID: 75
		private bool _isControllingCamera;

		// Token: 0x0400004C RID: 76
		private bool _showPortScreenGamepadInputs;

		// Token: 0x0400004D RID: 77
		private bool _canToggleCamera = true;

		// Token: 0x0400004E RID: 78
		private bool _isMapBarExtended;

		// Token: 0x0400004F RID: 79
		private bool _isAnyUpgradeSlotSelected;

		// Token: 0x04000050 RID: 80
		private bool _isNight;

		// Token: 0x04000051 RID: 81
		private int _totalGoldCost;

		// Token: 0x04000052 RID: 82
		private string _keyboardMoveCameraText;

		// Token: 0x04000053 RID: 83
		private string _cancelText;

		// Token: 0x04000054 RID: 84
		private string _confirmText;

		// Token: 0x04000055 RID: 85
		private string _totalGoldCostText;

		// Token: 0x04000056 RID: 86
		private string _repairText;

		// Token: 0x04000057 RID: 87
		private string _upgradeText;

		// Token: 0x04000058 RID: 88
		private string _buyText;

		// Token: 0x04000059 RID: 89
		private string _sellText;

		// Token: 0x0400005A RID: 90
		private HintViewModel _canConfirmHint;

		// Token: 0x0400005B RID: 91
		private BasicTooltipViewModel _goldCostHint;

		// Token: 0x0400005C RID: 92
		private ShipRosterVM _leftRoster;

		// Token: 0x0400005D RID: 93
		private ShipRosterVM _rightRoster;

		// Token: 0x0400005E RID: 94
		private ShipItemVM _selectedShip;

		// Token: 0x0400005F RID: 95
		private ShipUpgradePieceBaseVM _inspectedUpgrade;

		// Token: 0x04000060 RID: 96
		private ShipUpgradeSlotBaseVM _selectedUpgradeSlot;

		// Token: 0x04000061 RID: 97
		private InputKeyItemVM _resetInputKey;

		// Token: 0x04000062 RID: 98
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000063 RID: 99
		private InputKeyItemVM _doneInputKey;

		// Token: 0x04000064 RID: 100
		private InputKeyItemVM _selectPreviousShipInputKey;

		// Token: 0x04000065 RID: 101
		private InputKeyItemVM _selectNextShipInputKey;

		// Token: 0x04000066 RID: 102
		private InputKeyItemVM _selectLeftRosterInputKey;

		// Token: 0x04000067 RID: 103
		private InputKeyItemVM _selectRightRosterInputKey;

		// Token: 0x04000068 RID: 104
		private InputKeyItemVM _gamepadToggleCameraInputKey;

		// Token: 0x04000069 RID: 105
		private MBBindingList<InputKeyItemVM> _gamepadCameraControlKeys;

		// Token: 0x0400006A RID: 106
		private InputKeyItemVM _keyboardRotateCameraInputKey;

		// Token: 0x0400006B RID: 107
		private MBBindingList<InputKeyItemVM> _keyboardMoveCameraInputKeys;
	}
}
