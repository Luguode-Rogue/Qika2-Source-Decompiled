using System;
using System.Collections.Generic;
using NavalDLC.Missions;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.View.MissionViews;
using NavalDLC.ViewModelCollection.Order;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Mission.Singleplayer;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace NavalDLC.GauntletUI.MissionViews
{
	// Token: 0x0200001A RID: 26
	[OverrideView(typeof(NavalMissionOrderUIHandler))]
	public class MissionGauntletNavalOrderUIHandler : MissionGauntletSingleplayerOrderUIHandler
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x000071E2 File Offset: 0x000053E2
		public MissionGauntletNavalOrderUIHandler()
		{
			this._radialOrderMovieName = "NavalOrderRadial";
			this._barOrderMovieName = "NavalOrderBar";
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00007200 File Offset: 0x00005400
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			this._shipTargetHandler = base.Mission.GetMissionBehavior<NavalShipTargetSelectionHandler>();
			Mission mission = base.Mission;
			OrderController orderController;
			if (mission == null)
			{
				orderController = null;
			}
			else
			{
				Team playerTeam = mission.PlayerTeam;
				orderController = ((playerTeam != null) ? playerTeam.PlayerOrderController : null);
			}
			this._orderController = orderController;
			if (this._orderController != null)
			{
				this._orderController.OnSelectedFormationsChanged += this.OnSelectedFormationsChanged;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00007267 File Offset: 0x00005467
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			if (this._orderController != null)
			{
				this._orderController.OnSelectedFormationsChanged -= this.OnSelectedFormationsChanged;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00007290 File Offset: 0x00005490
		protected override MissionOrderVM CreateDataSource(OrderController orderController)
		{
			NavalMissionOrderVM navalMissionOrderVM = new NavalMissionOrderVM(orderController, this.IsDeployment, false);
			navalMissionOrderVM.SetCallbacks(new MissionOrderCallbacks
			{
				ToggleMissionInputs = new Action<bool>(base.ToggleScreenRotation),
				GetVisualOrderExecutionParameters = new MissionOrderCallbacks.GetOrderExecutionParametersDelegate(base.GetVisualOrderExecutionParameters),
				SetSuspendTroopPlacer = new MissionOrderCallbacks.ToggleOrderPositionVisibilityDelegate(this.SetSuspendTroopPlacer),
				OnActivateToggleOrder = new MissionOrderCallbacks.OnToggleActivateOrderStateDelegate(base.OnActivateToggleOrder),
				OnDeactivateToggleOrder = new MissionOrderCallbacks.OnToggleActivateOrderStateDelegate(base.OnDeactivateToggleOrder),
				OnTransferTroopsFinished = new MissionOrderCallbacks.OnTransferTroopsFinishedDelegate(this.OnTransferFinished),
				OnBeforeOrder = new MissionOrderCallbacks.OnBeforeOrderDelegate(base.OnBeforeOrder)
			});
			return navalMissionOrderVM;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00007340 File Offset: 0x00005540
		protected override OrderItemVM GetChargeOrder()
		{
			string b = NavalDLCHelpers.IsShipOrdersAvailable() ? "order_movement_advance" : "order_movement_charge";
			for (int i = 0; i < this._dataSource.OrderSets.Count; i++)
			{
				OrderSetVM orderSetVM = this._dataSource.OrderSets[i];
				for (int j = 0; j < orderSetVM.Orders.Count; j++)
				{
					OrderItemVM orderItemVM = orderSetVM.Orders[j];
					if (orderItemVM.Order.StringId == b)
					{
						return orderItemVM;
					}
				}
			}
			return null;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000073CA File Offset: 0x000055CA
		public void OnClassesSet(List<MissionOrderVM.ClassConfiguration> classData)
		{
			(this._dataSource as NavalMissionOrderVM).OnClassesSet(classData);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000073E0 File Offset: 0x000055E0
		protected override void TickInput(float dt)
		{
			bool flag = true;
			if (Agent.Main != null)
			{
				AgentNavalComponent component = Agent.Main.GetComponent<AgentNavalComponent>();
				ShipControllerMachine shipControllerMachine;
				if (component == null)
				{
					shipControllerMachine = null;
				}
				else
				{
					MissionShip steppedShip = component.SteppedShip;
					shipControllerMachine = ((steppedShip != null) ? steppedShip.ShipControllerMachine : null);
				}
				ShipControllerMachine shipControllerMachine2 = shipControllerMachine;
				if (shipControllerMachine2 != null && shipControllerMachine2.PilotAgent == Agent.Main && shipControllerMachine2.CaptureTimer > 0f)
				{
					flag = false;
				}
			}
			if (flag)
			{
				base.TickInput(dt);
				return;
			}
			this._isReceivingInput = false;
			MissionOrderVM dataSource = this._dataSource;
			if (dataSource != null)
			{
				dataSource.UpdateCanUseShortcuts(false);
			}
			MissionOrderVM dataSource2 = this._dataSource;
			if (dataSource2 == null)
			{
				return;
			}
			dataSource2.TryCloseToggleOrder(false);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00007470 File Offset: 0x00005670
		private void OnSelectedFormationsChanged()
		{
			OrderController orderController = this._orderController;
			MBReadOnlyList<Formation> mbreadOnlyList = (orderController != null) ? orderController.SelectedFormations : null;
			if (mbreadOnlyList != null)
			{
				bool isFormationTargetingDisabled = mbreadOnlyList.Count == 1 && NavalDLCHelpers.IsPlayerCaptainOfFormationShip(mbreadOnlyList[0]);
				MissionFormationTargetSelectionHandler formationTargetHandler = this._formationTargetHandler;
				if (formationTargetHandler != null)
				{
					formationTargetHandler.SetIsFormationTargetingDisabled(isFormationTargetingDisabled);
				}
				NavalShipTargetSelectionHandler shipTargetHandler = this._shipTargetHandler;
				if (shipTargetHandler == null)
				{
					return;
				}
				shipTargetHandler.SetIsFormationTargetingDisabled(isFormationTargetingDisabled);
			}
		}

		// Token: 0x0400005B RID: 91
		protected NavalShipTargetSelectionHandler _shipTargetHandler;

		// Token: 0x0400005C RID: 92
		private OrderController _orderController;
	}
}
