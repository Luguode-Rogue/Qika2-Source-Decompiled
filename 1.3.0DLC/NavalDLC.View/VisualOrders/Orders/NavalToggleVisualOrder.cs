using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;

namespace NavalDLC.View.VisualOrders.Orders
{
	// Token: 0x02000014 RID: 20
	public class NavalToggleVisualOrder : VisualOrder
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00005850 File Offset: 0x00003A50
		public NavalToggleVisualOrder(string stringId, OrderType positiveOrder, OrderType negativeOrder, TextObject positiveOrderName, TextObject negativeOrderName) : base(stringId)
		{
			this._positiveOrder = positiveOrder;
			this._negativeOrder = negativeOrder;
			this._positiveOrderName = positiveOrderName;
			this._negativeOrderName = negativeOrderName;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005877 File Offset: 0x00003A77
		public override void ExecuteOrder(OrderController orderController, VisualOrderExecutionParameters executionParameters)
		{
			if (base.GetActiveState(orderController) == OrderState.Active)
			{
				orderController.SetOrder(this._negativeOrder);
				return;
			}
			orderController.SetOrder(this._positiveOrder);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000589C File Offset: 0x00003A9C
		public override TextObject GetName(OrderController orderController)
		{
			OrderState activeState = base.GetActiveState(orderController);
			if (activeState == OrderState.Active || activeState == OrderState.PartiallyActive)
			{
				return this._positiveOrderName;
			}
			return this._negativeOrderName;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000058C6 File Offset: 0x00003AC6
		public override bool IsTargeted()
		{
			return false;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000058CC File Offset: 0x00003ACC
		protected override bool? OnGetFormationHasOrder(Formation formation)
		{
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (missionBehavior == null)
			{
				return new bool?(false);
			}
			MissionShip missionShip;
			missionBehavior.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
			OrderType positiveOrder = this._positiveOrder;
			int num = (int)positiveOrder;
			if (num == 14)
			{
				return new bool?(missionShip.ShipOrder.BoardAtWill);
			}
			if (num != 35)
			{
				return new bool?(VisualOrderHelper.DoesFormationHaveOrderType(formation, this._positiveOrder));
			}
			if (formation.GetReadonlyMovementOrderReference().OrderEnum != MovementOrder.MovementOrderEnum.Charge)
			{
				return new bool?(false);
			}
			return new bool?(true);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000595C File Offset: 0x00003B5C
		protected override string GetIconId()
		{
			string iconId = base.GetIconId();
			if (this._lastActiveState == OrderState.Active)
			{
				return iconId + "_active";
			}
			return iconId;
		}

		// Token: 0x04000025 RID: 37
		private OrderType _positiveOrder;

		// Token: 0x04000026 RID: 38
		private OrderType _negativeOrder;

		// Token: 0x04000027 RID: 39
		private TextObject _positiveOrderName;

		// Token: 0x04000028 RID: 40
		private TextObject _negativeOrderName;
	}
}
