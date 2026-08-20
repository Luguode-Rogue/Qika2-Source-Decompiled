using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order.Visual;

namespace NavalDLC.View.VisualOrders.Orders.TroopOrders
{
	// Token: 0x02000015 RID: 21
	public class NavalTroopDefendShipOrder : VisualOrder
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00005986 File Offset: 0x00003B86
		public NavalTroopDefendShipOrder(string iconId) : base(iconId)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000598F File Offset: 0x00003B8F
		public override void ExecuteOrder(OrderController orderController, VisualOrderExecutionParameters executionParameters)
		{
			orderController.SetOrder(OrderType.Mount);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00005999 File Offset: 0x00003B99
		public override TextObject GetName(OrderController orderController)
		{
			return new TextObject("{=FUeeV5aO}Defend Ship", null);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000059A6 File Offset: 0x00003BA6
		public override bool IsTargeted()
		{
			return false;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000059A9 File Offset: 0x00003BA9
		protected override bool? OnGetFormationHasOrder(Formation formation)
		{
			return new bool?(VisualOrderHelper.DoesFormationHaveOrderType(formation, OrderType.Mount));
		}
	}
}
