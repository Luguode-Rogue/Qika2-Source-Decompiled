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
	// Token: 0x0200001F RID: 31
	public class PortScreenManageFleetModeHandler : PortScreenHandler
	{
		// Token: 0x06000278 RID: 632 RVA: 0x0000CF4D File Offset: 0x0000B14D
		public PortScreenManageFleetModeHandler(TextObject leftSideName, PartyBase rightSide, MBReadOnlyList<Ship> initialLeftShips, MBReadOnlyList<Ship> initialRightShips) : base(initialLeftShips, initialRightShips)
		{
			this._leftSideName = leftSideName;
			this._rightSide = rightSide;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000CF66 File Offset: 0x0000B166
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			disabledHint = null;
			return true;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000CF6C File Offset: 0x0000B16C
		public override PartyBase GetLeftSideOwnerParty()
		{
			return null;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000CF6F File Offset: 0x0000B16F
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightSide;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000CF77 File Offset: 0x0000B177
		public override TextObject GetLeftRosterName()
		{
			return this._leftSideName;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000CF7F File Offset: 0x0000B17F
		public override TextObject GetRightRosterName()
		{
			return this._rightSide.Name;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000CF8C File Offset: 0x0000B18C
		public override int GetTradeCostOfShip(Ship ship, bool isSelling)
		{
			return 0;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000CF8F File Offset: 0x0000B18F
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000CF92 File Offset: 0x0000B192
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000CF95 File Offset: 0x0000B195
		public override int GetTotalGoldCost()
		{
			return 0;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000CF98 File Offset: 0x0000B198
		public override void OnConfirmChanges()
		{
			for (int i = 0; i < base.ShipsToSell.Count; i++)
			{
				DestroyShipAction.ApplyByDiscard(base.ShipsToSell[i].Ship);
			}
			for (int j = 0; j < base.ShipsToBuy.Count; j++)
			{
				PortScreenHandler.ShipTradeInfo shipTradeInfo = base.ShipsToBuy[j];
				ChangeShipOwnerAction.ApplyByTransferring(this._rightSide, shipTradeInfo.Ship);
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				PortScreenHandler.ShipRenameInfo shipRenameInfo = base.ShipsToRename[k];
				shipRenameInfo.Ship.SetName(new TextObject("{=!}" + shipRenameInfo.NewName, null));
			}
			IFleetManagementCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<IFleetManagementCampaignBehavior>();
			for (int l = 0; l < base.ShipsToSend.Count; l++)
			{
				campaignBehavior.SendShipToClan(base.ShipsToSend[l], Clan.PlayerClan);
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000D0C0 File Offset: 0x0000B2C0
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			if (base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_take_ship_back", null), null);
			}
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_take", null), null);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000D11C File Offset: 0x0000B31C
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			if (MobileParty.MainParty.IsCurrentlyAtSea && base.RightShips.Count == 1)
			{
				return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_discard_ship", null), GameTexts.FindText("str_cannot_give_all_ships", null));
			}
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_discard_ship", null), null);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000D174 File Offset: 0x0000B374
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(new TextObject("{=4d7XLElL}You can't upgrade ships outside a port.", null));
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000D186 File Offset: 0x0000B386
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_rename_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000D19F File Offset: 0x0000B39F
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000D1BE File Offset: 0x0000B3BE
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			int troopsCountToSend = base.ShipsToSend.Count * Campaign.Current.Models.FleetManagementModel.MinimumTroopCountRequiredToSendShips;
			TextObject tooltip;
			return PortActionInfo.CreateValid(Campaign.Current.Models.FleetManagementModel.CanSendShipToPlayerClan(ship, base.RightShips.Count, troopsCountToSend, out tooltip), 0, GameTexts.FindText("str_port_send_ship_to_clan", null), tooltip);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000D243 File Offset: 0x0000B443
		protected override PortActionInfo CanStashShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000D24B File Offset: 0x0000B44B
		protected override PortActionInfo CanViewStash(bool isRightRoster)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000D254 File Offset: 0x0000B454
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

		// Token: 0x0600028D RID: 653 RVA: 0x0000D3DC File Offset: 0x0000B5DC
		private TextObject GetShipNameConsideringRenames(Ship ship)
		{
			TextObject result = ship.Name;
			if (base.ShipsToRename.Any((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship))
			{
				result = new TextObject("{=!}" + base.ShipsToRename.First((PortScreenHandler.ShipRenameInfo x) => x.Ship == ship).NewName, null);
			}
			return result;
		}

		// Token: 0x040000F1 RID: 241
		private readonly TextObject _leftSideName;

		// Token: 0x040000F2 RID: 242
		private readonly PartyBase _rightSide;
	}
}
