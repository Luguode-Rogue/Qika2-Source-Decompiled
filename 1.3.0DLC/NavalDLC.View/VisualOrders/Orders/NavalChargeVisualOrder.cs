using System;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual.Default.Orders.MovementOrders;

namespace NavalDLC.View.VisualOrders.Orders
{
	// Token: 0x02000011 RID: 17
	public class NavalChargeVisualOrder : ChargeVisualOrder
	{
		// Token: 0x06000072 RID: 114 RVA: 0x0000559D File Offset: 0x0000379D
		public NavalChargeVisualOrder(string iconId) : base(iconId)
		{
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000055A8 File Offset: 0x000037A8
		protected override bool? OnGetFormationHasOrder(Formation formation)
		{
			bool? flag = base.OnGetFormationHasOrder(formation);
			bool flag2 = true;
			if (flag.GetValueOrDefault() == flag2 & flag != null)
			{
				return new bool?(true);
			}
			if (OrderController.GetActiveMovementOrderOf(formation) == OrderType.Move)
			{
				Mission mission = Mission.Current;
				NavalShipsLogic navalShipsLogic = (mission != null) ? mission.GetMissionBehavior<NavalShipsLogic>() : null;
				MissionShip missionShip;
				if (navalShipsLogic != null && navalShipsLogic.GetShip(formation, out missionShip))
				{
					ShipOrder shipOrder = missionShip.ShipOrder;
					return new bool?(shipOrder != null && shipOrder.GetIsChargeOrderOverridden());
				}
			}
			return new bool?(false);
		}
	}
}
