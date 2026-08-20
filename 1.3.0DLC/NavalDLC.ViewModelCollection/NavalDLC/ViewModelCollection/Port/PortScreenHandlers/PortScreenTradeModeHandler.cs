using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x02000023 RID: 35
	public class PortScreenTradeModeHandler : PortScreenHandler
	{
		// Token: 0x060002CF RID: 719 RVA: 0x0000E02E File Offset: 0x0000C22E
		public PortScreenTradeModeHandler(PartyBase leftOwner, PartyBase rightOwner) : base(leftOwner.Ships, rightOwner.Ships)
		{
			this._leftOwner = leftOwner;
			this._rightOwner = rightOwner;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000E050 File Offset: 0x0000C250
		public override TextObject GetLeftRosterName()
		{
			if (this._leftOwner.IsSettlement)
			{
				return new TextObject("{=UeUkbDVz}Port of {SETTLEMENT}", null).SetTextVariable("SETTLEMENT", this._leftOwner.Name);
			}
			return this._leftOwner.Name;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000E08B File Offset: 0x0000C28B
		public override TextObject GetRightRosterName()
		{
			return this._rightOwner.Name;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000E098 File Offset: 0x0000C298
		public override PartyBase GetLeftSideOwnerParty()
		{
			return this._leftOwner;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightOwner;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000E0A8 File Offset: 0x0000C2A8
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			bool flag = base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			int goldCost = flag ? base.ShipsToSell.FirstOrDefault((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship).Price : this.GetTradeCostOfShip(ship, false);
			TextObject name = flag ? GameTexts.FindText("str_port_buy_ship_back", null) : GameTexts.FindText("str_port_buy_ship", null);
			return PortActionInfo.CreateValid(true, goldCost, name, TextObject.GetEmpty());
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000E130 File Offset: 0x0000C330
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			bool flag = base.ShipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			int goldCost = flag ? base.ShipsToBuy.FirstOrDefault((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship).Price : this.GetTradeCostOfShip(ship, true);
			TextObject name = flag ? GameTexts.FindText("str_port_sell_ship_back", null) : GameTexts.FindText("str_port_sell_ship", null);
			if (MobileParty.MainParty.IsCurrentlyAtSea && base.RightShips.Count == 1)
			{
				Debug.FailedAssert("Trade mode should not be accessible from the sea!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\Port\\PortScreenHandlers\\PortScreenTradeModeHandler.cs", "CanSellShip", 67);
				PortActionInfo.CreateValid(false, goldCost, name, GameTexts.FindText("str_cannot_give_all_ships", null));
			}
			return PortActionInfo.CreateValid(true, goldCost, name, TextObject.GetEmpty());
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000E1FC File Offset: 0x0000C3FC
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			if (base.ShipsToRepair.Contains(ship))
			{
				return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=Ma26nyeo}Already repaired", null));
			}
			return PortActionInfo.CreateValid(true, this.GetRepairCostOfShip(ship, true), GameTexts.FindText("str_port_repair_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000E254 File Offset: 0x0000C454
		protected override PortActionInfo CanRepairAll()
		{
			MBList<Ship> mblist = new MBList<Ship>();
			int num = 0;
			foreach (Ship ship in base.RightShips)
			{
				if (!base.ShipsToRepair.Contains(ship) && ship.HitPoints < ship.MaxHitPoints)
				{
					mblist.Add(ship);
					num += this.GetRepairCostOfShip(ship, true);
				}
			}
			if (mblist.Count == 0)
			{
				return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=Ma26nyeo}Already repaired", null));
			}
			return PortActionInfo.CreateValid(true, num, GameTexts.FindText("str_port_repair_all_ships", null), TextObject.GetEmpty());
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000E314 File Offset: 0x0000C514
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_upgrade_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000E32D File Offset: 0x0000C52D
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_rename_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000E348 File Offset: 0x0000C548
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			int troopsCountToSend = base.ShipsToSend.Count * Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips;
			TextObject tooltip;
			return PortActionInfo.CreateValid(Campaign.Current.Models.FleetManagementModel.CanSendShipToPlayerClan(ship, base.RightShips.Count, troopsCountToSend, out tooltip), 0, GameTexts.FindText("str_port_send_ship_to_clan", null), tooltip);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000E3AB File Offset: 0x0000C5AB
		protected override PortActionInfo CanStashShip(Ship ship)
		{
			if (Settlement.CurrentSettlement == null)
			{
				PortActionInfo.CreateInvalid(null);
			}
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_stash_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000E3D4 File Offset: 0x0000C5D4
		protected override PortActionInfo CanViewStash(bool isRightRoster)
		{
			if (Settlement.CurrentSettlement == null)
			{
				PortActionInfo.CreateInvalid(null);
			}
			bool flag;
			if (base.ShipsToStash.Count <= 0)
			{
				flag = (Settlement.All.Sum((Settlement x) => x.ShipStash.Count) > base.ShipsToRetrieveFromStash.Count);
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				TextObject name = GameTexts.FindText("str_port_view_stash", null);
				return PortActionInfo.CreateValid(true, 0, name, TextObject.GetEmpty());
			}
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000E458 File Offset: 0x0000C658
		public override int GetTradeCostOfShip(Ship ship, bool isRightSideSelling)
		{
			PartyBase seller = isRightSideSelling ? this._rightOwner : this._leftOwner;
			PartyBase buyer = isRightSideSelling ? this._leftOwner : this._rightOwner;
			return (int)Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, seller, buyer);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000E4A4 File Offset: 0x0000C6A4
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			PartyBase owner = isRightSideRepairing ? this._rightOwner : this._leftOwner;
			return (int)Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, owner);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000E4DC File Offset: 0x0000C6DC
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			PartyBase owner = isRightSideUpgrading ? this._rightOwner : this._leftOwner;
			return Campaign.Current.Models.ShipCostModel.GetShipUpgradePieceCost(ship, piece, owner);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000E514 File Offset: 0x0000C714
		public override int GetTotalGoldCost()
		{
			int num = 0;
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				num += base.ShipsToBuy[i].Price;
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				num -= base.ShipsToSell[j].Price;
			}
			for (int k = 0; k < base.ShipsToRepair.Count; k++)
			{
				Ship ship = base.ShipsToRepair[k];
				num += this.GetRepairCostOfShip(ship, true);
			}
			for (int l = 0; l < base.SelectedShipPieces.Count; l++)
			{
				Ship ship2 = base.SelectedShipPieces[l].Ship;
				ShipUpgradePiece piece = base.SelectedShipPieces[l].Piece;
				if (piece != null)
				{
					num += this.GetUpgradeCostOfShip(ship2, piece, true);
				}
			}
			return num;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000E5FC File Offset: 0x0000C7FC
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			if (this.GetTotalGoldCost() > Hero.MainHero.Gold)
			{
				disabledHint = new TextObject("{=RYJdU43V}Not Enough Gold", null);
				return false;
			}
			disabledHint = null;
			return true;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000E624 File Offset: 0x0000C824
		public override void OnConfirmChanges()
		{
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				Ship ship = base.ShipsToBuy[i].Ship;
				ChangeShipOwnerAction.ApplyByTrade(this._rightOwner, ship);
			}
			for (int j = 0; j < base.ShipsToRetrieveFromStash.Count; j++)
			{
				ChangeShipOwnerAction.ApplyByUnstashingShipFromSettlement(MobileParty.MainParty.Party, this._leftOwner.Settlement, base.ShipsToRetrieveFromStash[j]);
			}
			for (int k = 0; k < base.ShipsToSell.Count; k++)
			{
				Ship ship2 = base.ShipsToSell[k].Ship;
				ChangeShipOwnerAction.ApplyByTrade(this._leftOwner, ship2);
			}
			for (int l = 0; l < base.ShipsToRepair.Count; l++)
			{
				RepairShipAction.Apply(base.ShipsToRepair[l], Settlement.CurrentSettlement);
			}
			for (int m = 0; m < base.ShipsToRename.Count; m++)
			{
				PortScreenHandler.ShipRenameInfo shipRenameInfo = base.ShipsToRename[m];
				shipRenameInfo.Ship.SetName(new TextObject("{=!}" + shipRenameInfo.NewName, null));
			}
			for (int n = 0; n < base.SelectedShipPieces.Count; n++)
			{
				Ship ship3 = base.SelectedShipPieces[n].Ship;
				string shipSlotTag = base.SelectedShipPieces[n].ShipSlotTag;
				ShipUpgradePiece piece = base.SelectedShipPieces[n].Piece;
				int num = 0;
				if (piece != null)
				{
					num += this.GetUpgradeCostOfShip(ship3, piece, true);
				}
				ship3.EquipUpgradePiece(shipSlotTag, piece);
				if (num > 0)
				{
					GiveGoldAction.ApplyForCharacterToSettlement(Hero.MainHero, this._leftOwner.Settlement, num, false);
				}
				else
				{
					GiveGoldAction.ApplyForSettlementToCharacter(this._leftOwner.Settlement, Hero.MainHero, -num, false);
				}
			}
			for (int num2 = 0; num2 < base.SelectedFigureheads.Count; num2++)
			{
				Ship ship4 = base.SelectedFigureheads[num2].Ship;
				Figurehead figurehead = base.SelectedFigureheads[num2].Figurehead;
				ship4.ChangeFigurehead(figurehead);
			}
			IFleetManagementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<IFleetManagementCampaignBehavior>();
			for (int num3 = 0; num3 < base.ShipsToSend.Count; num3++)
			{
				campaignBehavior.SendShipToClan(base.ShipsToSend[num3], Clan.PlayerClan);
			}
			for (int num4 = 0; num4 < base.ShipsToStash.Count; num4++)
			{
				ChangeShipOwnerAction.ApplyByStashingShipIntoSettlement(this._leftOwner.Settlement, base.ShipsToStash[num4]);
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
				return;
			}
			if (MobileParty.MainParty.Ships.Count > 0 && !MobileParty.MainParty.Anchor.IsValid && this._leftOwner.IsSettlement)
			{
				MobileParty.MainParty.Anchor.Settlement = this._leftOwner.Settlement;
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000E948 File Offset: 0x0000CB48
		public override List<PortChangeInfo> GetChanges()
		{
			List<PortChangeInfo> list = new List<PortChangeInfo>();
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				list.Add(new PortChangeInfo((float)base.ShipsToBuy[i].Price, new TextObject("{=9AIOcUuH}Buy {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToBuy[i].Ship.Name).ToString()));
			}
			for (int j = 0; j < base.ShipsToRetrieveFromStash.Count; j++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=OWbPPwRR}Retrieve {SHIP_NAME} from stash", null).SetTextVariable("SHIP_NAME", base.ShipsToRetrieveFromStash[j].Name).ToString()));
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=Fidoxgd1}Rename {SHIP_NAME} to {NEW_SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToRename[k].Ship.Name).SetTextVariable("NEW_SHIP_NAME", base.ShipsToRename[k].NewName).ToString()));
			}
			for (int l = 0; l < base.ShipsToRepair.Count; l++)
			{
				list.Add(new PortChangeInfo((float)this.GetRepairCostOfShip(base.ShipsToRepair[l], true), new TextObject("{=HQK9kUD9}Repair {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.ShipsToRepair[l])).ToString()));
			}
			for (int m = 0; m < base.SelectedShipPieces.Count; m++)
			{
				ShipUpgradePiece piece = base.SelectedShipPieces[m].Piece;
				ShipUpgradePiece pieceAtSlot = base.SelectedShipPieces[m].Ship.GetPieceAtSlot(base.SelectedShipPieces[m].ShipSlotTag);
				if (pieceAtSlot != null)
				{
					list.Add(new PortChangeInfo(0f, new TextObject("{=PniFsE6M}Remove {PIECE_NAME} from {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.SelectedShipPieces[m].Ship)).SetTextVariable("PIECE_NAME", pieceAtSlot.GetName()).ToString()));
				}
				if (piece != null)
				{
					list.Add(new PortChangeInfo((float)this.GetUpgradeCostOfShip(base.SelectedShipPieces[m].Ship, piece, true), new TextObject("{=jwgUwyKO}Add {PIECE_NAME} to {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.SelectedShipPieces[m].Ship)).SetTextVariable("PIECE_NAME", piece.GetName()).ToString()));
				}
			}
			for (int n = 0; n < base.SelectedFigureheads.Count; n++)
			{
				Figurehead figurehead = base.SelectedFigureheads[n].Figurehead;
				Figurehead figurehead2 = base.SelectedFigureheads[n].Ship.Figurehead;
				if (figurehead2 != null)
				{
					list.Add(new PortChangeInfo(0f, new TextObject("{=PniFsE6M}Remove {PIECE_NAME} from {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.SelectedFigureheads[n].Ship)).SetTextVariable("PIECE_NAME", figurehead2.GetName()).ToString()));
				}
				if (figurehead != null)
				{
					list.Add(new PortChangeInfo(0f, new TextObject("{=jwgUwyKO}Add {PIECE_NAME} to {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.SelectedFigureheads[n].Ship)).SetTextVariable("PIECE_NAME", figurehead.GetName()).ToString()));
				}
			}
			for (int num = 0; num < base.ShipsToSend.Count; num++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=L1x30kUJ}Send {SHIP_NAME} to clan", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.ShipsToSend[num])).ToString()));
			}
			for (int num2 = 0; num2 < base.ShipsToStash.Count; num2++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=b8gqqEHE}Stash {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.ShipsToStash[num2])).ToString()));
			}
			for (int num3 = 0; num3 < base.ShipsToSell.Count; num3++)
			{
				list.Add(new PortChangeInfo((float)(-(float)base.ShipsToSell[num3].Price), new TextObject("{=1Yaq0qy1}Sell {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToSell[num3].Ship.Name).ToString()));
			}
			return list;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000EE20 File Offset: 0x0000D020
		private TextObject GetShipNameConsideringRenames(Ship ship)
		{
			TextObject result = ship.Name;
			if (base.ShipsToRename.Any((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship))
			{
				result = new TextObject("{=!}" + base.ShipsToRename.First((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship).NewName, null);
			}
			return result;
		}

		// Token: 0x040000F8 RID: 248
		private readonly PartyBase _leftOwner;

		// Token: 0x040000F9 RID: 249
		private readonly PartyBase _rightOwner;
	}
}
