using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x02000022 RID: 34
	public class PortScreenStoryModeHandler : PortScreenHandler
	{
		// Token: 0x060002BA RID: 698 RVA: 0x0000DB66 File Offset: 0x0000BD66
		public PortScreenStoryModeHandler(PartyBase leftParty, PartyBase rightParty) : base(leftParty.Ships, rightParty.Ships)
		{
			this._leftParty = leftParty;
			this._rightParty = rightParty;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000DB88 File Offset: 0x0000BD88
		public override TextObject GetLeftRosterName()
		{
			if (this._leftParty.IsSettlement)
			{
				return new TextObject("{=UeUkbDVz}Port of {SETTLEMENT}", null).SetTextVariable("SETTLEMENT", this._leftParty.Name);
			}
			return this._leftParty.Name;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000DBC3 File Offset: 0x0000BDC3
		public override TextObject GetRightRosterName()
		{
			return this._rightParty.Name;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000DBD0 File Offset: 0x0000BDD0
		public override PartyBase GetLeftSideOwnerParty()
		{
			return this._leftParty;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000DBD8 File Offset: 0x0000BDD8
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightParty;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000DBE0 File Offset: 0x0000BDE0
		public override int GetTradeCostOfShip(Ship ship, bool isRightSideSelling)
		{
			PartyBase seller = isRightSideSelling ? this._rightParty : this._leftParty;
			PartyBase buyer = isRightSideSelling ? this._leftParty : this._rightParty;
			return (int)Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, seller, buyer);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000DC29 File Offset: 0x0000BE29
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000DC2C File Offset: 0x0000BE2C
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000DC30 File Offset: 0x0000BE30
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
			return num;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000DC94 File Offset: 0x0000BE94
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

		// Token: 0x060002C4 RID: 708 RVA: 0x0000DCBC File Offset: 0x0000BEBC
		public override void OnConfirmChanges()
		{
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				Ship ship = base.ShipsToBuy[i].Ship;
				ChangeShipOwnerAction.ApplyByTrade(this._rightParty, ship);
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				Ship ship2 = base.ShipsToSell[j].Ship;
				ChangeShipOwnerAction.ApplyByTrade(this._leftParty, ship2);
			}
			if (MobileParty.MainParty.Ships.Count == 0 && MobileParty.MainParty.Anchor.IsValid)
			{
				MobileParty.MainParty.Anchor.ResetPosition();
				return;
			}
			if (MobileParty.MainParty.Ships.Count > 0 && !MobileParty.MainParty.Anchor.IsValid && this._leftParty.IsSettlement)
			{
				MobileParty.MainParty.Anchor.Settlement = this._leftParty.Settlement;
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000DDB0 File Offset: 0x0000BFB0
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			bool flag = base.ShipsToSell.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			int goldCost = flag ? base.ShipsToSell.FirstOrDefault((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship).Price : this.GetTradeCostOfShip(ship, false);
			TextObject name = flag ? GameTexts.FindText("str_port_buy_ship_back", null) : GameTexts.FindText("str_port_buy_ship", null);
			return PortActionInfo.CreateValid(true, goldCost, name, TextObject.GetEmpty());
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000DE38 File Offset: 0x0000C038
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			bool flag = base.ShipsToBuy.Any((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship);
			int goldCost = flag ? base.ShipsToBuy.FirstOrDefault((PortScreenHandler.ShipTradeInfo x) => x.Ship == ship).Price : this.GetTradeCostOfShip(ship, true);
			TextObject name = flag ? GameTexts.FindText("str_port_sell_ship_back", null) : GameTexts.FindText("str_port_sell_ship", null);
			return PortActionInfo.CreateValid(true, goldCost, name, TextObject.GetEmpty());
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_rename_ship", null), new TextObject("{=i6BBEAXI}You can't rename ships at this stage", null));
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000DEDF File Offset: 0x0000C0DF
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=HqraYjwT}You can't repair ships at this stage", null));
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000DEFE File Offset: 0x0000C0FE
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=HqraYjwT}You can't repair ships at this stage", null));
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000DF1D File Offset: 0x0000C11D
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_upgrade_ship", null), new TextObject("{=b3eIbvr0}You can't upgrade ships at this stage", null));
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000DF3C File Offset: 0x0000C13C
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000DF44 File Offset: 0x0000C144
		protected override PortActionInfo CanStashShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000DF4C File Offset: 0x0000C14C
		protected override PortActionInfo CanViewStash(bool isRightRoster)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000DF54 File Offset: 0x0000C154
		public override List<PortChangeInfo> GetChanges()
		{
			List<PortChangeInfo> list = new List<PortChangeInfo>();
			for (int i = 0; i < base.ShipsToBuy.Count; i++)
			{
				list.Add(new PortChangeInfo((float)base.ShipsToBuy[i].Price, new TextObject("{=9AIOcUuH}Buy {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToBuy[i].Ship.Name).ToString()));
			}
			for (int j = 0; j < base.ShipsToSell.Count; j++)
			{
				list.Add(new PortChangeInfo((float)base.ShipsToSell[j].Price, new TextObject("{=1Yaq0qy1}Sell {SHIP_NAME}", null).SetTextVariable("SHIP_NAME", base.ShipsToSell[j].Ship.Name).ToString()));
			}
			return list;
		}

		// Token: 0x040000F6 RID: 246
		private readonly PartyBase _leftParty;

		// Token: 0x040000F7 RID: 247
		private readonly PartyBase _rightParty;
	}
}
