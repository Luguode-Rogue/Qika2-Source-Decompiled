using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Handlers
{
	// Token: 0x020000C8 RID: 200
	public class NavalDeploymentHandler : DeploymentHandler
	{
		// Token: 0x06000F18 RID: 3864 RVA: 0x00075858 File Offset: 0x00073A58
		public NavalDeploymentHandler(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00075861 File Offset: 0x00073A61
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			base.Mission.GetDeploymentPlan<NavalMissionDeploymentPlanningLogic>(out this._navalDeploymentPlan);
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x0007588C File Offset: 0x00073A8C
		public override void AfterStart()
		{
			base.AfterStart();
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00075894 File Offset: 0x00073A94
		public override void AutoDeployTeamUsingDeploymentPlan(Team team)
		{
			this._navalDeploymentPlan.RemakeDeploymentPlan(base.Mission.PlayerTeam);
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
					IFormationDeploymentPlan formationPlan = this._navalDeploymentPlan.GetFormationPlan(team, formationIndex, false);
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
					Debug.FailedAssert("Team order controller is not of type naval order controller", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\MissionLogics\\NavalDeploymentHandler.cs", "AutoDeployTeamUsingDeploymentPlan", 148);
				}
				this._navalShipsLogic.SetTeleportShips(isTeleportingShips);
			}
			NavalDeploymentMissionController navalDeploymentMissionController;
			if (team.IsPlayerTeam && (navalDeploymentMissionController = (this._deploymentMissionController as NavalDeploymentMissionController)) != null)
			{
				navalDeploymentMissionController.OnPlayerShipsUpdated();
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00075B88 File Offset: 0x00073D88
		public override void ForceUpdateAllUnits()
		{
		}

		// Token: 0x04000980 RID: 2432
		private NavalMissionDeploymentPlanningLogic _navalDeploymentPlan;

		// Token: 0x04000981 RID: 2433
		private NavalShipsLogic _navalShipsLogic;
	}
}
