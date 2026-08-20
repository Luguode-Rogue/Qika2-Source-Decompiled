using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port.PortScreenHandlers
{
	// Token: 0x02000021 RID: 33
	public class PortScreenRestrictedModeHandler : PortScreenHandler
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x0000D989 File Offset: 0x0000BB89
		public PortScreenRestrictedModeHandler(PartyBase leftOwner, PartyBase rightOwner) : base(leftOwner.Ships, new MBReadOnlyList<Ship>())
		{
			this._leftOwner = leftOwner;
			this._rightOwner = rightOwner;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000D9AA File Offset: 0x0000BBAA
		protected override PortActionInfo CanBuyShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, this.GetTradeCostOfShip(ship, false), GameTexts.FindText("str_port_buy_ship", null), new TextObject("{=a2oyqIOU}You cannot buy ships when your fleet is away", null));
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		protected override PortActionInfo CanSellShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, this.GetTradeCostOfShip(ship, true), GameTexts.FindText("str_port_sell_ship", null), new TextObject("{=YCwajsdL}You cannot sell ships when your fleet is away", null));
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000D9F6 File Offset: 0x0000BBF6
		protected override PortActionInfo CanRenameShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_rename_ship", null), new TextObject("{=xmmYDcyd}You cannot rename ships when your fleet is away", null));
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000DA15 File Offset: 0x0000BC15
		protected override PortActionInfo CanRepairShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_ship", null), new TextObject("{=7ccDIA8H}You cannot repair ships when your fleet is away", null));
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000DA34 File Offset: 0x0000BC34
		protected override PortActionInfo CanRepairAll()
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_repair_all_ships", null), new TextObject("{=7ccDIA8H}You cannot repair ships when your fleet is away", null));
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000DA53 File Offset: 0x0000BC53
		protected override PortActionInfo CanUpgradeShip(Ship ship)
		{
			return PortActionInfo.CreateValid(false, 0, GameTexts.FindText("str_port_upgrade_ship", null), new TextObject("{=5CXQsbqV}You cannot upgrade ships when your fleet is away", null));
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000DA72 File Offset: 0x0000BC72
		protected override PortActionInfo CanSendToClan(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000DA7A File Offset: 0x0000BC7A
		protected override PortActionInfo CanStashShip(Ship ship)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000DA82 File Offset: 0x0000BC82
		protected override PortActionInfo CanViewStash(bool isRightRoster)
		{
			return PortActionInfo.CreateInvalid(null);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000DA8A File Offset: 0x0000BC8A
		public override bool GetCanConfirm(out TextObject disabledHint)
		{
			disabledHint = TextObject.GetEmpty();
			return true;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000DA94 File Offset: 0x0000BC94
		public override TextObject GetLeftRosterName()
		{
			PartyBase leftOwner = this._leftOwner;
			if (leftOwner != null && leftOwner.IsSettlement)
			{
				return new TextObject("{=UeUkbDVz}Port of {SETTLEMENT}", null).SetTextVariable("SETTLEMENT", this._leftOwner.Name);
			}
			PartyBase leftOwner2 = this._leftOwner;
			if (leftOwner2 == null)
			{
				return null;
			}
			return leftOwner2.Name;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000DAE8 File Offset: 0x0000BCE8
		public override int GetTradeCostOfShip(Ship ship, bool isRightSideSelling)
		{
			PartyBase seller = isRightSideSelling ? this._rightOwner : this._leftOwner;
			PartyBase buyer = isRightSideSelling ? this._leftOwner : this._rightOwner;
			return (int)Campaign.Current.Models.ShipCostModel.GetShipTradeValue(ship, seller, buyer);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000DB31 File Offset: 0x0000BD31
		public override int GetRepairCostOfShip(Ship ship, bool isRightSideRepairing)
		{
			return 0;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000DB34 File Offset: 0x0000BD34
		public override int GetUpgradeCostOfShip(Ship ship, ShipUpgradePiece piece, bool isRightSideUpgrading)
		{
			return 0;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000DB37 File Offset: 0x0000BD37
		public override TextObject GetRightRosterName()
		{
			PartyBase rightOwner = this._rightOwner;
			if (rightOwner == null)
			{
				return null;
			}
			return rightOwner.Name;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000DB4A File Offset: 0x0000BD4A
		public override PartyBase GetLeftSideOwnerParty()
		{
			return this._leftOwner;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000DB52 File Offset: 0x0000BD52
		public override PartyBase GetRightSideOwnerParty()
		{
			return this._rightOwner;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000DB5A File Offset: 0x0000BD5A
		public override int GetTotalGoldCost()
		{
			return 0;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000DB5D File Offset: 0x0000BD5D
		public override void OnConfirmChanges()
		{
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000DB5F File Offset: 0x0000BD5F
		public override List<PortChangeInfo> GetChanges()
		{
			return new List<PortChangeInfo>();
		}

		// Token: 0x040000F4 RID: 244
		private readonly PartyBase _leftOwner;

		// Token: 0x040000F5 RID: 245
		private readonly PartyBase _rightOwner;
	}
}
