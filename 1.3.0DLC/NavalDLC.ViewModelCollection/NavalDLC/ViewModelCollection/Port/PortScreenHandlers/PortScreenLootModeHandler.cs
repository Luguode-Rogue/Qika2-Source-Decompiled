using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x0200001E RID: 30
	public class PortScreenLootModeHandler : PortScreenHandler
	{
		// Token: 0x06000262 RID: 610 RVA: 0x0000CA65 File Offset: 0x0000AC65
		public PortScreenLootModeHandler(TextObject leftSideName, PartyBase rightSide, MBReadOnlyList<Ship> initialLeftShips, MBReadOnlyList<Ship> initialRightShips) : base(initialLeftShips, initialRightShips)
		{
			this._leftSideName = leftSideName;
			this._rightSide = rightSide;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000CA7E File Offset: 0x0000AC7E
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_take", null), null);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000CA94 File Offset: 0x0000AC94
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			if (MobileParty.MainParty.IsCurrentlyAtSea && base.RightShips.Count == 1)
			{
				return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_discard_ship", null), GameTexts.FindText("str_cannot_give_all_ships", null));
			}
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_discard_ship", null), null);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_rename_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000CB05 File Offset: 0x0000AD05
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000CB24 File Offset: 0x0000AD24
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CB43 File Offset: 0x0000AD43
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(new TextObject("{=4d7XLElL}You can't upgrade ships outside a port.", null));
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CB58 File Offset: 0x0000AD58
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			int troopsCountToSend = base.ShipsToSend.Count * Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips;
			TextObject tooltip;
			return PortActionInfo.CreateValid(Campaign.Current.Models.FleetManagementModel.CanSendShipToPlayerClan(ship, base.RightShips.Count, troopsCountToSend, out tooltip), 0, GameTexts.FindText("str_port_send_ship_to_clan", null), tooltip);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000CBBB File Offset: 0x0000ADBB
		protected override PortActionInfo CanStashShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000CBC3 File Offset: 0x0000ADC3
		protected override PortActionInfo CanViewStash(bool isRightRoster)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000CBCB File Offset: 0x0000ADCB
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			disabledHint = null;
			return true;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000CBD1 File Offset: 0x0000ADD1
		public override TextObject GetLeftRosterName()
		{
			return this._leftSideName;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000CBD9 File Offset: 0x0000ADD9
		public override PartyBase GetLeftSideOwnerParty()
		{
			return null;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000CBDC File Offset: 0x0000ADDC
		public override TextObject GetRightRosterName()
		{
			return this._rightSide.Name;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000CBE9 File Offset: 0x0000ADE9
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightSide;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000CBF1 File Offset: 0x0000ADF1
		public override int GetTradeCostOfShip(Ship ship, bool isSelling)
		{
			return 0;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000CBF7 File Offset: 0x0000ADF7
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000CBFA File Offset: 0x0000ADFA
		public override int GetTotalGoldCost()
		{
			return 0;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000CC00 File Offset: 0x0000AE00
		public override void OnConfirmChanges()
		{
			foreach (PortScreenHandler.ShipTradeInfo shipTradeInfo in base.ShipsToBuy)
			{
				ChangeShipOwnerAction.ApplyByLooting(PartyBase.MainParty, shipTradeInfo.Ship);
			}
			foreach (PortScreenHandler.ShipTradeInfo shipTradeInfo2 in base.ShipsToSell)
			{
				DestroyShipAction.ApplyByDiscard(shipTradeInfo2.Ship);
			}
			IFleetManagementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<IFleetManagementCampaignBehavior>();
			for (int i = 0; i < base.ShipsToSend.Count; i++)
			{
				campaignBehavior.SendShipToClan(base.ShipsToSend[i], Clan.PlayerClan);
			}
			for (int j = 0; j < base.ShipsToRename.Count; j++)
			{
				PortScreenHandler.ShipRenameInfo shipRenameInfo = base.ShipsToRename[j];
				shipRenameInfo.Ship.SetName(new TextObject("{=!}" + shipRenameInfo.NewName, null));
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000CD58 File Offset: 0x0000AF58
		public override List<PortChangeInfo> GetChanges()
		{
			List<PortChangeInfo> list = new List<PortChangeInfo>();
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=TsQzdjvd}Take {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToBuy[i].Ship.Name).ToString()));
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=cItrQpwh}Discard {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToSell[j].Ship.Name).ToString()));
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=Fidoxgd1}Rename {SHIP_NAME} to {NEW_SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToRename[k].Ship.Name).SetTextVariable("NEW_SHIP_NAME", base.ShipsToRename[k].NewName).ToString()));
			}
			for (int l = 0; l < base.ShipsToSend.Count; l++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=L1x30kUJ}Send {SHIP_NAME} to clan", null).SetTextVariable("SHIP_NAME", this.GetShipNameConsideringRenames(base.ShipsToSend[l])).ToString()));
			}
			return list;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000CEE0 File Offset: 0x0000B0E0
		private TextObject GetShipNameConsideringRenames(Ship ship)
		{
			TextObject result = ship.Name;
			if (base.ShipsToRename.Any((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship))
			{
				result = new TextObject("{=!}" + base.ShipsToRename.First((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship).NewName, null);
			}
			return result;
		}

		// Token: 0x040000EF RID: 239
		private readonly TextObject _leftSideName;

		// Token: 0x040000F0 RID: 240
		private readonly PartyBase _rightSide;
	}
}
