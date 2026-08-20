using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Handlers
{
	// Token: 0x020000C9 RID: 201
	public class NavalRaidDeploymentHandler : DeploymentHandler
	{
		// Token: 0x06000F1D RID: 3869 RVA: 0x00075B8A File Offset: 0x00073D8A
		public NavalRaidDeploymentHandler(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00075B93 File Offset: 0x00073D93
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			base.Mission.GetDeploymentPlan<NavalRaidMissionDeploymentPlanningLogic>(out this._navalRaidDeploymentPlan);
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x00075BBE File Offset: 0x00073DBE
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			if (base.PlayerTeam != null)
			{
				base.PlayerTeam.OnOrderIssued -= this.OrderController_OnOrderIssued;
			}
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00075BE5 File Offset: 0x00073DE5
		public override void AfterStart()
		{
			base.AfterStart();
			base.PlayerTeam.OnOrderIssued += this.OrderController_OnOrderIssued;
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x00075C04 File Offset: 0x00073E04
		public override void AutoDeployTeamUsingDeploymentPlan(Team team)
		{
			if (team.Side == BattleSideEnum.Attacker)
			{
				this.AutoDeployAttackerTeam(team);
				return;
			}
			this.AutoDeployDefenderTeam(team);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00075C20 File Offset: 0x00073E20
		private void AutoDeployAttackerTeam(Team team)
		{
			this._navalRaidDeploymentPlan.RemakeDeploymentPlan(base.Mission.PlayerTeam);
			List<Formation> list = team.FormationsIncludingEmpty.ToList<Formation>();
			if (list.Count > 0)
			{
				bool isTeleportingShips = this._navalShipsLogic.IsTeleportingShips;
				this._navalShipsLogic.SetTeleportShips(true);
				MBQueue<ValueTuple<MissionShip, Oriented2DArea>> mbqueue = new MBQueue<ValueTuple<MissionShip, Oriented2DArea>>();
				foreach (Formation formation in list)
				{
					FormationClass formationIndex = formation.FormationIndex;
					ShipAssignment shipAssignment = this._navalShipsLogic.GetShipAssignment(team.TeamSide, formationIndex);
					IFormationDeploymentPlan formationPlan = this._navalRaidDeploymentPlan.GetFormationPlan(team, formationIndex, false);
					MissionShip missionShip = shipAssignment.MissionShip;
					if (missionShip != null && formationPlan != null && formationPlan.HasFrame())
					{
						MatrixFrame frame = formationPlan.GetFrame();
						Vec2 asVec = frame.origin.AsVec2;
						Vec2 vec = frame.rotation.f.AsVec2;
						Vec2 vec2 = vec.Normalized();
						vec = missionShip.MissionShipObject.DeploymentArea;
						Oriented2DArea item = new Oriented2DArea(ref asVec, ref vec2, ref vec);
						mbqueue.Enqueue(new ValueTuple<MissionShip, Oriented2DArea>(missionShip, item));
					}
				}
				int num = 0;
				int num2 = mbqueue.Count * 5;
				while (!mbqueue.IsEmpty<ValueTuple<MissionShip, Oriented2DArea>>())
				{
					if (num >= num2)
					{
						break;
					}
					ValueTuple<MissionShip, Oriented2DArea> valueTuple = mbqueue.Dequeue();
					MissionShip item2 = valueTuple.Item1;
					Oriented2DArea item3 = valueTuple.Item2;
					if (this._navalShipsLogic.IsAreaFreeOfShipCollision(item3, 1f, item2.Index))
					{
						ShipOrder shipOrder = item2.ShipOrder;
						Vec2 globalCenter = item3.GlobalCenter;
						Vec2 vec = item3.GlobalForward;
						shipOrder.SetShipMovementOrder(globalCenter, vec);
					}
					else
					{
						mbqueue.Enqueue(new ValueTuple<MissionShip, Oriented2DArea>(item2, item3));
					}
					num++;
				}
				while (!mbqueue.IsEmpty<ValueTuple<MissionShip, Oriented2DArea>>())
				{
					ValueTuple<MissionShip, Oriented2DArea> valueTuple2 = mbqueue.Dequeue();
					MissionShip item4 = valueTuple2.Item1;
					Oriented2DArea item5 = valueTuple2.Item2;
					ShipOrder shipOrder2 = item4.ShipOrder;
					Vec2 globalCenter2 = item5.GlobalCenter;
					Vec2 vec = item5.GlobalForward;
					shipOrder2.SetShipMovementOrder(globalCenter2, vec);
				}
				NavalOrderController navalOrderController;
				if ((navalOrderController = ((team.IsPlayerTeam ? team.PlayerOrderController : team.MasterOrderController) as NavalOrderController)) != null)
				{
					navalOrderController.SelectAllFormations(false);
					navalOrderController.SetOrder(OrderType.AIControlOff);
					navalOrderController.SetFormationUpdateEnabledAfterSetOrder(false);
					navalOrderController.SetOrder(OrderType.Mount);
					navalOrderController.SetOrder(OrderType.FireAtWill);
					navalOrderController.SetOrder(OrderType.StandYourGround);
					navalOrderController.SetFormationUpdateEnabledAfterSetOrder(true);
					navalOrderController.ClearSelectedFormations();
					Formation formation2 = team.FormationsIncludingEmpty.FirstOrDefault((Formation x) => NavalDLCHelpers.IsPlayerCaptainOfFormationShip(x));
					if (formation2 != null)
					{
						navalOrderController.SelectFormation(formation2);
						navalOrderController.SetOrder(OrderType.Mount);
						navalOrderController.SetFormationUpdateEnabledAfterSetOrder(true);
						navalOrderController.ClearSelectedFormations();
					}
				}
				else
				{
					Debug.FailedAssert("Team order controller is not of type naval order controller", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\MissionLogics\\NavalRaidDeploymentHandler.cs", "AutoDeployAttackerTeam", 168);
				}
				this._navalShipsLogic.SetTeleportShips(isTeleportingShips);
			}
			NavalDeploymentMissionController navalDeploymentMissionController;
			if (team.IsPlayerTeam && (navalDeploymentMissionController = (this._deploymentMissionController as NavalDeploymentMissionController)) != null)
			{
				navalDeploymentMissionController.OnPlayerShipsUpdated();
			}
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00075F14 File Offset: 0x00074114
		private void AutoDeployDefenderTeam(Team team)
		{
			List<Formation> list = team.FormationsIncludingEmpty.ToList<Formation>();
			if (list.Count > 0)
			{
				bool isTeleportingAgents = base.Mission.IsTeleportingAgents;
				base.Mission.IsTeleportingAgents = true;
				OrderController orderController = team.IsPlayerTeam ? team.PlayerOrderController : team.MasterOrderController;
				orderController.SelectAllFormations(false);
				this.SetDefaultFormationOrders(orderController);
				orderController.ClearSelectedFormations();
				IMissionDeploymentPlan deploymentPlan = base.Mission.DeploymentPlan;
				if (deploymentPlan.IsPlanMade(team))
				{
					using (List<Formation>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Formation formation = enumerator.Current;
							IFormationDeploymentPlan formationPlan = deploymentPlan.GetFormationPlan(team, formation.FormationIndex, false);
							WorldPosition worldPosition;
							Vec2 vec;
							base.Mission.GetFormationSpawnFrame(formation.Team, formation.FormationIndex, false, out worldPosition, out vec, true);
							if (formationPlan.HasDimensions)
							{
								formation.SetFormOrder(FormOrder.FormOrderCustom(formationPlan.PlannedWidth), true);
							}
							formation.SetMovementOrder(MovementOrder.MovementOrderMove(worldPosition));
							formation.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection(vec));
							formation.SetPositioning(new WorldPosition?(worldPosition), new Vec2?(vec), new int?(formation.ArrangementOrder.GetUnitSpacing()));
							formation.ApplyActionOnEachUnit(delegate(Agent agent)
							{
								agent.ForceUpdateCachedAndFormationValues(true, false);
							}, null);
							formation.SetHasPendingUnitPositions(false);
							formation.SetMovementOrder(MovementOrder.MovementOrderStop);
						}
						goto IL_18C;
					}
				}
				Debug.FailedAssert("Failed to deploy team. Initial deployment plan is not made yet.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\MissionLogics\\NavalRaidDeploymentHandler.cs", "AutoDeployDefenderTeam", 228);
				IL_18C:
				foreach (Formation formation2 in list)
				{
					formation2.ApplyActionOnEachUnit(delegate(Agent agent)
					{
						agent.ForceUpdateCachedAndFormationValues(true, false);
					}, null);
					formation2.SetHasPendingUnitPositions(false);
				}
				base.Mission.IsTeleportingAgents = isTeleportingAgents;
			}
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0007612C File Offset: 0x0007432C
		private void SetDefaultFormationOrders(OrderController orderController)
		{
			orderController.SetOrder(OrderType.AIControlOff);
			orderController.SetFormationUpdateEnabledAfterSetOrder(false);
			orderController.SetOrder(OrderType.Mount);
			orderController.SetOrder(OrderType.FireAtWill);
			orderController.SetOrder(OrderType.ArrangementLine);
			orderController.SetOrder(OrderType.StandYourGround);
			orderController.SetOrder((base.Mission.IsSiegeBattle || base.Mission.IsSallyOutBattle) ? OrderType.AIControlOn : OrderType.AIControlOff);
			orderController.SetFormationUpdateEnabledAfterSetOrder(true);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00076194 File Offset: 0x00074394
		public override void ForceUpdateAllUnits()
		{
			if (base.PlayerTeam.Side == BattleSideEnum.Defender)
			{
				DeploymentHandler.OrderController_OnOrderIssued_Aux(OrderType.Move, base.PlayerTeam.FormationsIncludingSpecialAndEmpty, null, Array.Empty<object>());
			}
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x000761BA File Offset: 0x000743BA
		private void OrderController_OnOrderIssued(OrderType orderType, MBReadOnlyList<Formation> appliedFormations, OrderController orderController, params object[] delegateParams)
		{
			DeploymentHandler.OrderController_OnOrderIssued_Aux(orderType, appliedFormations, orderController, delegateParams);
		}

		// Token: 0x04000982 RID: 2434
		private NavalRaidMissionDeploymentPlanningLogic _navalRaidDeploymentPlan;

		// Token: 0x04000983 RID: 2435
		private NavalShipsLogic _navalShipsLogic;
	}
}
