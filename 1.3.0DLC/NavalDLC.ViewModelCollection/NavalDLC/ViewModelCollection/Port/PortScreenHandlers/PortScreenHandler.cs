using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001D RID: 29
	public abstract class PortScreenHandler
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000BED6 File Offset: 0x0000A0D6
		public MBReadOnlyList<Ship> LeftShips
		{
			get
			{
				return this._leftShips;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000BEDE File Offset: 0x0000A0DE
		public MBReadOnlyList<Ship> RightShips
		{
			get
			{
				return this._rightShips;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000BEE6 File Offset: 0x0000A0E6
		public MBReadOnlyList<PortScreenHandler.ShipTradeInfo> ShipsToBuy
		{
			get
			{
				return this._shipsToBuy;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000BEEE File Offset: 0x0000A0EE
		public MBReadOnlyList<PortScreenHandler.ShipTradeInfo> ShipsToSell
		{
			get
			{
				return this._shipsToSell;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000BEF6 File Offset: 0x0000A0F6
		public MBReadOnlyList<Ship> ShipsToRepair
		{
			get
			{
				return this._shipsToRepair;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600022F RID: 559 RVA: 0x0000BEFE File Offset: 0x0000A0FE
		public MBReadOnlyList<Ship> ShipsToSend
		{
			get
			{
				return this._shipsToSend;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000BF06 File Offset: 0x0000A106
		public MBReadOnlyList<Ship> ShipsToStash
		{
			get
			{
				return this._shipsToStash;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0000BF0E File Offset: 0x0000A10E
		public MBReadOnlyList<Ship> ShipsToRetrieveFromStash
		{
			get
			{
				return this._shipsToRetrieveFromStash;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000BF16 File Offset: 0x0000A116
		public MBReadOnlyList<PortScreenHandler.ShipRenameInfo> ShipsToRename
		{
			get
			{
				return this._shipsToRename;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000233 RID: 563 RVA: 0x0000BF1E File Offset: 0x0000A11E
		public MBReadOnlyList<PortScreenHandler.ShipUpgradePieceInfo> SelectedShipPieces
		{
			get
			{
				return this._selectedShipPieces;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000BF26 File Offset: 0x0000A126
		public MBReadOnlyList<PortScreenHandler.ShipFigureheadInfo> SelectedFigureheads
		{
			get
			{
				return this._selectedFigureheads;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000BF30 File Offset: 0x0000A130
		public PortScreenHandler(MBReadOnlyList<Ship> initialLeftShips, MBReadOnlyList<Ship> initialRightShips)
		{
			this._initialLeftShips = initialLeftShips;
			this._initialRightShips = initialRightShips;
			this._leftShips = new MBList<Ship>(this._initialLeftShips);
			this._rightShips = new MBList<Ship>(this._initialRightShips);
			this._shipsToBuy = new MBList<PortScreenHandler.ShipTradeInfo>();
			this._shipsToSell = new MBList<PortScreenHandler.ShipTradeInfo>();
			this._shipsToRepair = new MBList<Ship>();
			this._shipsToRename = new MBList<PortScreenHandler.ShipRenameInfo>();
			this._shipsToSend = new MBList<Ship>();
			this._shipsToStash = new MBList<Ship>();
			this._shipsToRetrieveFromStash = new MBList<Ship>();
			this._selectedShipPieces = new MBList<PortScreenHandler.ShipUpgradePieceInfo>();
			this._selectedFigureheads = new MBList<PortScreenHandler.ShipFigureheadInfo>();
		}

		// Token: 0x06000236 RID: 566
		public abstract TextObject GetLeftRosterName();

		// Token: 0x06000237 RID: 567
		public abstract TextObject GetRightRosterName();

		// Token: 0x06000238 RID: 568
		public abstract PartyBase GetLeftSideOwnerParty();

		// Token: 0x06000239 RID: 569
		public abstract PartyBase GetRightSideOwnerParty();

		// Token: 0x0600023A RID: 570 RVA: 0x0000BFD8 File Offset: 0x0000A1D8
		public PortActionInfo GetCanBuyShip(Ship ship)
		{
			if (!this.LeftShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(null);
			}
			PortActionInfo portActionInfo = this.CanBuyShip(ship);
			if (portActionInfo.IsRelevant && (!ship.IsTradeable || ship.IsUsedByQuest))
			{
				return PortActionInfo.CreateValid(false, 0, portActionInfo.ActionName, new TextObject("{=pWd0AQm8}You cannot buy this ship", null));
			}
			return portActionInfo;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000C034 File Offset: 0x0000A234
		public PortActionInfo GetCanSellShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(null);
			}
			PortActionInfo portActionInfo = this.CanSellShip(ship);
			if (portActionInfo.IsRelevant && (!ship.IsTradeable || ship.IsUsedByQuest))
			{
				return PortActionInfo.CreateValid(false, 0, portActionInfo.ActionName, GameTexts.FindText("str_port_cant_take_action_quest_ship", null));
			}
			return portActionInfo;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000C090 File Offset: 0x0000A290
		public PortActionInfo GetCanRepairShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship) || ship.HitPoints >= ship.MaxHitPoints)
			{
				return PortActionInfo.CreateInvalid(null);
			}
			return this.CanRepairShip(ship);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000C0BC File Offset: 0x0000A2BC
		public PortActionInfo GetCanRepairAll(Ship selectedShip)
		{
			if (this.RightShips.Contains(selectedShip))
			{
				if (!this.RightShips.TrueForAll((Ship ship) => ship.HitPoints >= ship.MaxHitPoints))
				{
					return this.CanRepairAll();
				}
			}
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000C110 File Offset: 0x0000A310
		public PortActionInfo GetCanUpgradeShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(new TextObject("{=hlBSanaL}You can't upgrade ships that don't belong to you", null));
			}
			if (ship.HitPoints < ship.MaxHitPoints && !this.ShipsToRepair.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(new TextObject("{=8KEmXkaT}You can't upgrade ships that need repairs", null));
			}
			return this.CanUpgradeShip(ship);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000C170 File Offset: 0x0000A370
		public PortActionInfo GetCanRenameShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(new TextObject("{=NmWkD50x}You can't rename ships that don't belong to you", null));
			}
			return this.CanRenameShip(ship);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000C198 File Offset: 0x0000A398
		public PortActionInfo GetCanSendToClan(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(null);
			}
			PortActionInfo portActionInfo = this.CanSendToClan(ship);
			if (portActionInfo.IsRelevant && this.RightShips.Count == 1)
			{
				return PortActionInfo.CreateValid(false, 0, portActionInfo.ActionName, new TextObject("{=DSoB9VCu}You can't send your only ship to your clan", null));
			}
			return portActionInfo;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		public PortActionInfo GetCanStashShip(Ship ship)
		{
			if (!this.RightShips.Contains(ship))
			{
				return PortActionInfo.CreateInvalid(null);
			}
			PortActionInfo portActionInfo = this.CanStashShip(ship);
			if (portActionInfo.IsRelevant && this.RightShips.Count == 1)
			{
				return PortActionInfo.CreateValid(false, 0, portActionInfo.ActionName, new TextObject("{=nW1cRMoP}You can't moor your only ship", null));
			}
			return portActionInfo;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000C24E File Offset: 0x0000A44E
		public PortActionInfo GetCanViewStash(bool isSelectedRosterRightSide)
		{
			if (!isSelectedRosterRightSide && this.RightShips.Count != 0)
			{
				return PortActionInfo.CreateInvalid(null);
			}
			return this.CanViewStash(isSelectedRosterRightSide);
		}

		// Token: 0x06000243 RID: 579
		public abstract int GetTradeCostOfShip(Ship ship, bool isRightSideSelling);

		// Token: 0x06000244 RID: 580
		public abstract int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing);

		// Token: 0x06000245 RID: 581
		public abstract int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading);

		// Token: 0x06000246 RID: 582
		public abstract int GetTotalGoldCost();

		// Token: 0x06000247 RID: 583
		public abstract bool GetCanConfirm(out TextObject disabledHint);

		// Token: 0x06000248 RID: 584
		public abstract void OnConfirmChanges();

		// Token: 0x06000249 RID: 585
		public abstract List<PortChangeInfo> GetChanges();

		// Token: 0x0600024A RID: 586
		protected abstract PortActionInfo CanBuyShip(Ship ship);

		// Token: 0x0600024B RID: 587
		protected abstract PortActionInfo CanSellShip(Ship ship);

		// Token: 0x0600024C RID: 588
		protected abstract PortActionInfo CanRepairShip(Ship ship);

		// Token: 0x0600024D RID: 589
		protected abstract PortActionInfo CanRepairAll();

		// Token: 0x0600024E RID: 590
		protected abstract PortActionInfo CanUpgradeShip(Ship ship);

		// Token: 0x0600024F RID: 591
		protected abstract PortActionInfo CanRenameShip(Ship ship);

		// Token: 0x06000250 RID: 592
		protected abstract PortActionInfo CanSendToClan(Ship ship);

		// Token: 0x06000251 RID: 593
		protected abstract PortActionInfo CanStashShip(Ship ship);

		// Token: 0x06000252 RID: 594
		protected abstract PortActionInfo CanViewStash(bool isRightRoster);

		// Token: 0x06000253 RID: 595 RVA: 0x0000C270 File Offset: 0x0000A470
		public virtual bool AreThereAnyChanges()
		{
			return this.ShipsToBuy.Count > 0 || this.ShipsToSell.Count > 0 || this.ShipsToSend.Count > 0 || this.ShipsToStash.Count > 0 || this.ShipsToRetrieveFromStash.Count > 0 || this.ShipsToRename.Count > 0 || this.ShipsToRepair.Count > 0 || this.SelectedShipPieces.Count > 0 || this.SelectedFigureheads.Count > 0;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000C300 File Offset: 0x0000A500
		public void OnBuyShip(Ship ship)
		{
			bool flag = false;
			if (this._shipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				flag = true;
				this._shipsToSell.RemoveAll((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			}
			else if (!this._shipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				this._shipsToBuy.Add(new PortScreenHandler.ShipTradeInfo(ship, this.GetTradeCostOfShip(ship, false)));
			}
			if (this._leftShips.Contains(ship))
			{
				this._leftShips.Remove(ship);
			}
			if (!this._rightShips.Contains(ship))
			{
				this._rightShips.Insert(0, ship);
			}
			this.ClearCurrentFigurehead(ship);
			if (flag)
			{
				this.ReequipPreviousFigurehead(ship);
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000C3F4 File Offset: 0x0000A5F4
		public void OnSellShip(Ship ship)
		{
			this.OnResetShipName(ship);
			this.OnResetShipUpgrade(ship);
			bool flag = false;
			if (this._shipsToRepair.Contains(ship))
			{
				this._shipsToRepair.Remove(ship);
			}
			if (this._shipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				flag = true;
				this._shipsToBuy.RemoveAll((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			}
			else if (!this._shipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				this._shipsToSell.Add(new PortScreenHandler.ShipTradeInfo(ship, this.GetTradeCostOfShip(ship, true)));
			}
			if (this._rightShips.Contains(ship))
			{
				this._rightShips.Remove(ship);
			}
			if (!this._leftShips.Contains(ship))
			{
				this._leftShips.Insert(0, ship);
			}
			if (!flag)
			{
				this.ClearCurrentFigurehead(ship);
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000C517 File Offset: 0x0000A717
		public void OnRepairShip(Ship ship)
		{
			if (!this._shipsToRepair.Contains(ship))
			{
				this._shipsToRepair.Add(ship);
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000C533 File Offset: 0x0000A733
		public void OnSendToClan(Ship ship)
		{
			if (!this._shipsToSend.Contains(ship))
			{
				this._shipsToSend.Add(ship);
				this._rightShips.Remove(ship);
			}
			this.ClearCurrentFigurehead(ship);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000C564 File Offset: 0x0000A764
		public void OnSendToStash(Ship ship)
		{
			bool flag = false;
			if (this._shipsToRetrieveFromStash.Any((Ship x) => x == ship))
			{
				flag = true;
				this._shipsToRetrieveFromStash.RemoveAll((Ship x) => x == ship);
			}
			else if (!this._shipsToStash.Any((Ship x) => x == ship))
			{
				this._shipsToStash.Add(ship);
			}
			if (this._rightShips.Contains(ship))
			{
				this._rightShips.Remove(ship);
			}
			if (!flag)
			{
				this.ClearCurrentFigurehead(ship);
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000C614 File Offset: 0x0000A814
		public void OnRetrieveFromStash(Ship ship)
		{
			bool flag = false;
			if (this._shipsToStash.Any((Ship x) => x == ship))
			{
				flag = true;
				this._shipsToStash.RemoveAll((Ship x) => x == ship);
			}
			else if (!this._shipsToRetrieveFromStash.Any((Ship x) => x == ship))
			{
				this._shipsToRetrieveFromStash.Add(ship);
			}
			if (!this._rightShips.Contains(ship))
			{
				this._rightShips.Insert(0, ship);
			}
			if (flag)
			{
				this.ReequipPreviousFigurehead(ship);
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C6C4 File Offset: 0x0000A8C4
		public void OnRenameShip(Ship ship, string newName)
		{
			bool flag = false;
			for (int i = 0; i < this._shipsToRename.Count; i++)
			{
				if (this._shipsToRename[i].Ship == ship)
				{
					flag = true;
					this._shipsToRename[i] = new PortScreenHandler.ShipRenameInfo(ship, newName);
					break;
				}
			}
			if (!flag)
			{
				this._shipsToRename.Add(new PortScreenHandler.ShipRenameInfo(ship, newName));
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000C72C File Offset: 0x0000A92C
		public void OnResetShipName(Ship ship)
		{
			for (int i = this._shipsToRename.Count - 1; i >= 0; i--)
			{
				if (this._shipsToRename[i].Ship == ship)
				{
					this._shipsToRename.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000C774 File Offset: 0x0000A974
		public void OnResetShipUpgrade(Ship ship)
		{
			for (int i = this._selectedShipPieces.Count - 1; i >= 0; i--)
			{
				if (this._selectedShipPieces[i].Ship == ship)
				{
					this._selectedShipPieces.RemoveAt(i);
				}
			}
			for (int j = this._selectedFigureheads.Count - 1; j >= 0; j--)
			{
				if (this._selectedFigureheads[j].Ship == ship)
				{
					this._selectedFigureheads.RemoveAt(j);
				}
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
		public void OnUpgradePieceSelected(Ship ship, string shipSlotTag, ShipUpgradePiece piece)
		{
			bool flag = false;
			bool flag2 = ship.GetPieceAtSlot(shipSlotTag) == piece;
			int i = 0;
			while (i < this._selectedShipPieces.Count)
			{
				PortScreenHandler.ShipUpgradePieceInfo shipUpgradePieceInfo = this._selectedShipPieces[i];
				if (shipUpgradePieceInfo.Ship == ship && shipUpgradePieceInfo.ShipSlotTag == shipSlotTag)
				{
					flag = true;
					if (flag2)
					{
						this._selectedShipPieces.RemoveAt(i);
						break;
					}
					this._selectedShipPieces[i] = new PortScreenHandler.ShipUpgradePieceInfo(ship, shipSlotTag, piece);
					break;
				}
				else
				{
					i++;
				}
			}
			if (!flag && !flag2)
			{
				this._selectedShipPieces.Add(new PortScreenHandler.ShipUpgradePieceInfo(ship, shipSlotTag, piece));
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C88C File Offset: 0x0000AA8C
		public void OnFigureheadSelected(Ship ship, Figurehead figurehead)
		{
			bool flag = false;
			bool flag2 = figurehead == ship.Figurehead;
			int i = 0;
			while (i < this._selectedFigureheads.Count)
			{
				if (this._selectedFigureheads[i].Ship == ship)
				{
					flag = true;
					if (flag2)
					{
						this._selectedFigureheads.RemoveAt(i);
						break;
					}
					this._selectedFigureheads[i] = new PortScreenHandler.ShipFigureheadInfo(ship, figurehead);
					break;
				}
				else
				{
					i++;
				}
			}
			if (!flag && !flag2)
			{
				this._selectedFigureheads.Add(new PortScreenHandler.ShipFigureheadInfo(ship, figurehead));
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C910 File Offset: 0x0000AB10
		public void ResetChanges()
		{
			this._shipsToBuy.Clear();
			this._shipsToSell.Clear();
			this._shipsToRename.Clear();
			this._shipsToRepair.Clear();
			this._selectedShipPieces.Clear();
			this._selectedFigureheads.Clear();
			this._shipsToSend.Clear();
			this._shipsToStash.Clear();
			this._shipsToRetrieveFromStash.Clear();
			this._leftShips.Clear();
			this._rightShips.Clear();
			this._leftShips.AddRange(this._initialLeftShips);
			this._rightShips.AddRange(this._initialRightShips);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000C9B8 File Offset: 0x0000ABB8
		private void ClearCurrentFigurehead(Ship ship)
		{
			Figurehead figurehead = ship.Figurehead;
			for (int i = 0; i < this._selectedFigureheads.Count; i++)
			{
				PortScreenHandler.ShipFigureheadInfo shipFigureheadInfo = this._selectedFigureheads[i];
				if (shipFigureheadInfo.Ship == ship)
				{
					figurehead = shipFigureheadInfo.Figurehead;
					break;
				}
			}
			if (figurehead != null)
			{
				this.OnFigureheadSelected(ship, null);
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000CA0C File Offset: 0x0000AC0C
		private void ReequipPreviousFigurehead(Ship ship)
		{
			Figurehead figurehead = ship.Figurehead;
			bool flag = false;
			for (int i = 0; i < this._selectedFigureheads.Count; i++)
			{
				PortScreenHandler.ShipFigureheadInfo shipFigureheadInfo = this._selectedFigureheads[i];
				if (shipFigureheadInfo.Figurehead == figurehead && shipFigureheadInfo.Ship != null)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.OnFigureheadSelected(ship, figurehead);
			}
		}

		// Token: 0x040000E2 RID: 226
		protected MBReadOnlyList<Ship> _initialLeftShips;

		// Token: 0x040000E3 RID: 227
		protected MBReadOnlyList<Ship> _initialRightShips;

		// Token: 0x040000E4 RID: 228
		private MBList<Ship> _leftShips;

		// Token: 0x040000E5 RID: 229
		private MBList<Ship> _rightShips;

		// Token: 0x040000E6 RID: 230
		private MBList<PortScreenHandler.ShipTradeInfo> _shipsToBuy;

		// Token: 0x040000E7 RID: 231
		private MBList<PortScreenHandler.ShipTradeInfo> _shipsToSell;

		// Token: 0x040000E8 RID: 232
		private MBList<Ship> _shipsToRepair;

		// Token: 0x040000E9 RID: 233
		private MBList<Ship> _shipsToSend;

		// Token: 0x040000EA RID: 234
		private MBList<Ship> _shipsToStash;

		// Token: 0x040000EB RID: 235
		private MBList<Ship> _shipsToRetrieveFromStash;

		// Token: 0x040000EC RID: 236
		private MBList<PortScreenHandler.ShipRenameInfo> _shipsToRename;

		// Token: 0x040000ED RID: 237
		private MBList<PortScreenHandler.ShipUpgradePieceInfo> _selectedShipPieces;

		// Token: 0x040000EE RID: 238
		private MBList<PortScreenHandler.ShipFigureheadInfo> _selectedFigureheads;

		// Token: 0x0200005A RID: 90
		public readonly struct ShipUpgradePieceInfo
		{
			// Token: 0x06000534 RID: 1332 RVA: 0x000167D9 File Offset: 0x000149D9
			public ShipUpgradePieceInfo(Ship ship, string shipSlotTag, ShipUpgradePiece piece)
			{
				this.Ship = ship;
				this.ShipSlotTag = shipSlotTag;
				this.Piece = piece;
			}

			// Token: 0x04000217 RID: 535
			public readonly Ship Ship;

			// Token: 0x04000218 RID: 536
			public readonly string ShipSlotTag;

			// Token: 0x04000219 RID: 537
			public readonly ShipUpgradePiece Piece;
		}

		// Token: 0x0200005B RID: 91
		public readonly struct ShipFigureheadInfo
		{
			// Token: 0x06000535 RID: 1333 RVA: 0x000167F0 File Offset: 0x000149F0
			public ShipFigureheadInfo(Ship ship, Figurehead figurehead)
			{
				this.Ship = ship;
				this.Figurehead = figurehead;
			}

			// Token: 0x0400021A RID: 538
			public readonly Ship Ship;

			// Token: 0x0400021B RID: 539
			public readonly Figurehead Figurehead;
		}

		// Token: 0x0200005C RID: 92
		public readonly struct ShipRenameInfo
		{
			// Token: 0x06000536 RID: 1334 RVA: 0x00016800 File Offset: 0x00014A00
			public ShipRenameInfo(Ship ship, string newName)
			{
				this.Ship = ship;
				this.NewName = newName;
			}

			// Token: 0x0400021C RID: 540
			public readonly Ship Ship;

			// Token: 0x0400021D RID: 541
			public readonly string NewName;
		}

		// Token: 0x0200005D RID: 93
		public readonly struct ShipTradeInfo
		{
			// Token: 0x06000537 RID: 1335 RVA: 0x00016810 File Offset: 0x00014A10
			public ShipTradeInfo(Ship ship, int price)
			{
				this.Ship = ship;
				this.Price = price;
			}

			// Token: 0x0400021E RID: 542
			public readonly Ship Ship;

			// Token: 0x0400021F RID: 543
			public readonly int Price;
		}
	}
}
