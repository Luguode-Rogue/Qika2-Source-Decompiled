using System;
using System.Collections.Generic;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace NavalDLC.ViewModelCollection.Order
{
	// Token: 0x02000025 RID: 37
	public class NavalMissionOrderVM : MissionOrderVM
	{
		// Token: 0x060002EC RID: 748 RVA: 0x0000F1CC File Offset: 0x0000D3CC
		public NavalMissionOrderVM(OrderController orderController, bool isDeployment, bool isMultiplayer) : base(orderController, isDeployment, isMultiplayer)
		{
			this.RefreshValues();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000F1DD File Offset: 0x0000D3DD
		protected override MissionOrderTroopControllerVM CreateTroopController(OrderController orderController)
		{
			return new NavalMissionOrderTroopControllerVM(this, base.IsDeployment, new Action(base.OnTransferFinished));
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000F1F7 File Offset: 0x0000D3F7
		public void OnClassesSet(List<MissionOrderVM.ClassConfiguration> classData)
		{
			this._classData = classData;
			(base.TroopController as NavalMissionOrderTroopControllerVM).OnClassesSet(this._classData);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000F216 File Offset: 0x0000D416
		public override void OnOrderLayoutTypeChanged()
		{
			base.OnOrderLayoutTypeChanged();
			(base.TroopController as NavalMissionOrderTroopControllerVM).OnClassesSet(this._classData);
		}

		// Token: 0x040000FB RID: 251
		private List<MissionOrderVM.ClassConfiguration> _classData;
	}
}
