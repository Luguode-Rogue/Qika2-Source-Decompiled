using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x02000020 RID: 32
	public class PortScreenManageOtherFleetModeHandler : PortScreenHandler
	{
		// Token: 0x0600028E RID: 654 RVA: 0x0000D449 File Offset: 0x0000B649
		public PortScreenManageOtherFleetModeHandler(PartyBase other) : base(other.Ships, MobileParty.MainParty.Ships)
		{
			this._other = other;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000D468 File Offset: 0x0000B668
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			disabledHint = null;
			return true;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000D46E File Offset: 0x0000B66E
		public override PartyBase GetLeftSideOwnerParty()
		{
			return this._other;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000D476 File Offset: 0x0000B676
		public override PartyBase GetRightSideOwnerParty()
		{
			return MobileParty.MainParty.Party;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000D482 File Offset: 0x0000B682
		public override TextObject GetLeftRosterName()
		{
			if (this._other.IsSettlement)
			{
				return new TextObject("{=UeUkbDVz}Port of {SETTLEMENT}", null).SetTextVariable("SETTLEMENT", this._other.Name);
			}
			return this._other.Name;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000D4BD File Offset: 0x0000B6BD
		public override int GetTradeCostOfShip(Ship ship, bool isRightSideSelling)
		{
			return 0;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000D4C0 File Offset: 0x0000B6C0
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000D4C3 File Offset: 0x0000B6C3
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000D4C6 File Offset: 0x0000B6C6
		public override TextObject GetRightRosterName()
		{
			return MobileParty.MainParty.Name;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000D4D2 File Offset: 0x0000B6D2
		public override int GetTotalGoldCost()
		{
			return 0;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
		public override void OnConfirmChanges()
		{
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				Ship ship = base.ShipsToBuy[i].Ship;
				ChangeShipOwnerAction.ApplyByTransferring(MobileParty.MainParty.Party, ship);
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				Ship ship2 = base.ShipsToSell[j].Ship;
				ChangeShipOwnerAction.ApplyByTransferring(this._other, ship2);
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
			}
			if (this._other.Ships.Count == 0 && this._other.IsMobile && this._other.MobileParty.Anchor.IsValid)
			{
				this._other.MobileParty.Anchor.ResetPosition();
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				PortScreenHandler.ShipRenameInfo shipRenameInfo = base.ShipsToRename[k];
				shipRenameInfo.Ship.SetName(new TextObject("{=!}" + shipRenameInfo.NewName, null));
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000D61C File Offset: 0x0000B81C
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			TextObject name = base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship) ? GameTexts.FindText("str_take_ship_back", null) : GameTexts.FindText("str_take", null);
			TextObject tooltip;
			return PortActionInfo.CreateValid(this.CanBuyShip(ship, out tooltip), 0, name, tooltip);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000D680 File Offset: 0x0000B880
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			TextObject name = base.ShipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship) ? GameTexts.FindText("str_give_ship_back", null) : GameTexts.FindText("str_give", null);
			TextObject tooltip;
			return PortActionInfo.CreateValid(this.CanSellShip(ship, out tooltip), 0, name, tooltip);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000D6E2 File Offset: 0x0000B8E2
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(new TextObject("{=4d7XLElL}You can't upgrade ships outside a port.", null));
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000D6F4 File Offset: 0x0000B8F4
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(true, 0, GameTexts.FindText("str_port_rename_ship", null), TextObject.GetEmpty());
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000D70D File Offset: 0x0000B90D
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000D72C File Offset: 0x0000B92C
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=Pm6JbaXa}You can't repair ships outside a port.", null));
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000D74B File Offset: 0x0000B94B
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000D753 File Offset: 0x0000B953
		protected override PortActionInfo CanStashShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000D75B File Offset: 0x0000B95B
		protected override PortActionInfo CanViewStash(bool isRightRoster)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000D764 File Offset: 0x0000B964
		private bool CanSellShip(Ship ship, out TextObject disabledHint)
		{
			disabledHint = TextObject.GetEmpty();
			if (base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				return false;
			}
			if (MobileParty.MainParty.IsCurrentlyAtSea && base.RightShips.Count == 1)
			{
				disabledHint = GameTexts.FindText("str_cannot_give_all_ships", null);
				return false;
			}
			return true;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000D7CC File Offset: 0x0000B9CC
		private bool CanBuyShip(Ship ship, out TextObject disabledHint)
		{
			disabledHint = TextObject.GetEmpty();
			if (base.ShipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship))
			{
				return false;
			}
			if (this._other.MobileParty.IsCurrentlyAtSea && this._other.Ships.Count + base.ShipsToSell.Count - base.ShipsToBuy.Count <= 1)
			{
				disabledHint = GameTexts.FindText("str_cannot_take_all_ships", null);
				return false;
			}
			return true;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000D858 File Offset: 0x0000BA58
		public override List<PortChangeInfo> GetChanges()
		{
			List<PortChangeInfo> list = new List<PortChangeInfo>();
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=TsQzdjvd}Take {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToBuy[i].Ship.Name).ToString()));
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=LZsY5SyD}Give {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToSell[j].Ship.Name).ToString()));
			}
			for (int k = 0; k < base.ShipsToRename.Count; k++)
			{
				list.Add(new PortChangeInfo(0f, new TextObject("{=Fidoxgd1}Rename {SHIP_NAME} to {NEW_SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToRename[k].Ship.Name).SetTextVariable("NEW_SHIP_NAME", base.ShipsToRename[k].NewName).ToString()));
			}
			return list;
		}

		// Token: 0x040000F3 RID: 243
		private readonly PartyBase _other;
	}
}
