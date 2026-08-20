using System;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000E1 RID: 225
	public class NavalMissionDeploymentPlanningLogic : MissionDeploymentPlanningLogic
	{
		// Token: 0x060011C4 RID: 4548 RVA: 0x00083615 File Offset: 0x00081815
		public NavalMissionDeploymentPlanningLogic(Mission mission)
		{
			this._mission = mission;
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x00083630 File Offset: 0x00081830
		public override void Initialize()
		{
			this._teamDeploymentPlans.Clear();
			foreach (Team team in this._mission.Teams)
			{
				NavalTeamDeploymentPlan item = new NavalTeamDeploymentPlan(this._mission, team);
				this._teamDeploymentPlans.Add(new ValueTuple<Team, NavalTeamDeploymentPlan>(team, item));
			}
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x000836AC File Offset: 0x000818AC
		public override void ClearDeploymentPlan(Team team)
		{
			this.GetTeamPlan(team).ClearPlan(false);
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x000836BB File Offset: 0x000818BB
		public override bool SupportsReinforcements()
		{
			return false;
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x000836BE File Offset: 0x000818BE
		public override void UpdateReinforcementPlan(Team team)
		{
			Debug.FailedAssert("Naval mission deployment planning logic does not support reinforcements plans that can be updated", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "UpdateReinforcementPlan", 43);
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x000836D6 File Offset: 0x000818D6
		public override bool SupportsNavmesh(Team team)
		{
			return false;
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x000836D9 File Offset: 0x000818D9
		public override bool HasPlayerSpawnFrame(BattleSideEnum battleSide)
		{
			return false;
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x000836DC File Offset: 0x000818DC
		public override bool GetPlayerSpawnFrame(BattleSideEnum battleSide, out WorldPosition position, out Vec2 direction)
		{
			position = WorldPosition.Invalid;
			direction = Vec2.Invalid;
			return false;
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x000836F5 File Offset: 0x000818F5
		public void ClearAddedShips(Team team)
		{
			this.GetTeamPlan(team).ClearAddedShips();
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00083704 File Offset: 0x00081904
		public override void ClearAll()
		{
			foreach (ValueTuple<Team, NavalTeamDeploymentPlan> valueTuple in this._teamDeploymentPlans)
			{
				valueTuple.Item2.ClearAddedShips();
				valueTuple.Item2.ClearPlan(false);
			}
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00083768 File Offset: 0x00081968
		public void AddShip(Team team, FormationClass formationIndex, IShipOrigin shipOrigin)
		{
			this.GetTeamPlan(team).AddShip(formationIndex, shipOrigin);
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x00083778 File Offset: 0x00081978
		public bool RemoveShip(Team team, FormationClass formationIndex)
		{
			return this.GetTeamPlan(team).RemoveShip(formationIndex);
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x00083788 File Offset: 0x00081988
		public override void MakeDeploymentPlan(Team team, float spawnPathOffset = 0f, float targetOffset = 0f)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			if (!this.IsPlanMade(team))
			{
				teamPlan.MakeDeploymentPlan(spawnPathOffset, targetOffset, null, false);
				bool isFirstPlan;
				if (this.IsPlanMade(team, out isFirstPlan))
				{
					this._mission.OnDeploymentPlanMade(team, isFirstPlan);
				}
			}
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x000837C8 File Offset: 0x000819C8
		public override bool RemakeDeploymentPlan(Team team)
		{
			this.IsPlanMade(team);
			float spawnPathOffset = this.GetSpawnPathOffset(team);
			float targetOffset = this.GetTargetOffset(team);
			this.ClearAddedShips(team);
			this.ClearDeploymentPlan(team);
			NavalShipsLogic missionBehavior = this._mission.GetMissionBehavior<NavalShipsLogic>();
			for (int i = 0; i < 11; i++)
			{
				FormationClass formationIndex = (FormationClass)i;
				ShipAssignment shipAssignment = missionBehavior.GetShipAssignment(team.TeamSide, formationIndex);
				if (shipAssignment.IsSet)
				{
					this.AddShip(team, formationIndex, shipAssignment.ShipOrigin);
				}
			}
			this.MakeDeploymentPlan(team, spawnPathOffset, targetOffset);
			return this.IsPlanMade(team);
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00083850 File Offset: 0x00081A50
		public override bool IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position)
		{
			ValueTuple<string, MBList<Vec2>> valueTuple;
			return this.GetTeamPlan(team).IsPositionInsideDeploymentBoundaries(position, out valueTuple);
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x0008386C File Offset: 0x00081A6C
		public override Vec2 GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position)
		{
			return this.GetTeamPlan(team).GetClosestDeploymentBoundaryPosition(position);
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x0008387B File Offset: 0x00081A7B
		public override void ProjectPositionToDeploymentBoundaries(Team team, ref WorldPosition position)
		{
			Debug.FailedAssert("Naval deployment plan does not support projection of position to deployment boundaries as it does not support a navmesh", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "ProjectPositionToDeploymentBoundaries", 161);
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00083896 File Offset: 0x00081A96
		public override bool GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection)
		{
			Debug.FailedAssert("Naval deployment plan does not support finding boundary intersection between positions as it does not support a navmesh", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\Deployment\\NavalMissionDeploymentPlanningLogic.cs", "GetPathDeploymentBoundaryIntersection", 167);
			intersection = WorldPosition.Invalid;
			return false;
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x000838BE File Offset: 0x00081ABE
		public override float GetSpawnPathOffset(Team team)
		{
			return this.GetTeamPlan(team).GetSpawnPathOffset(false);
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x000838D0 File Offset: 0x00081AD0
		public override MatrixFrame GetZoomFocusFrame(Team team)
		{
			Vec2 vec;
			return this.GetFormationsCenterFrameAndExtents(team, out vec, true);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x000838E8 File Offset: 0x00081AE8
		public override float GetZoomOffset(Team team, float fovAngle)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			Vec2 asVec;
			MatrixFrame formationsCenterFrameAndExtents = this.GetFormationsCenterFrameAndExtents(team, out asVec, true);
			float num = float.MinValue;
			for (int i = 0; i < 11; i++)
			{
				IFormationDeploymentPlan formationPlan = teamPlan.GetFormationPlan((FormationClass)i, false);
				if (formationPlan.HasFrame())
				{
					asVec = formationPlan.GetFrame().origin.AsVec2;
					float b = asVec.DistanceSquared(formationsCenterFrameAndExtents.origin.AsVec2);
					num = MathF.Max(num, b);
				}
			}
			return (MathF.Sqrt(num) + 20f) / MathF.Max(MathF.Tan(fovAngle / 2f), 0.01f);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x0008398A File Offset: 0x00081B8A
		public override IFormationDeploymentPlan GetFormationPlan(Team team, FormationClass fClass, bool isReinforcement = false)
		{
			return this.GetTeamPlan(team).GetFormationPlan(fClass, false);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x0008399C File Offset: 0x00081B9C
		public override bool IsPlanMade(Team team)
		{
			NavalTeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			return teamPlanAux != null && teamPlanAux.IsPlanMade(false);
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x000839C0 File Offset: 0x00081BC0
		public override bool IsPlanMade(Team team, out bool isFirstPlan)
		{
			isFirstPlan = false;
			NavalTeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			if (teamPlanAux != null && teamPlanAux.IsPlanMade(false))
			{
				isFirstPlan = teamPlanAux.IsFirstPlan(false);
				return true;
			}
			return false;
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x000839F0 File Offset: 0x00081BF0
		public override bool HasDeploymentBoundaries(Team team)
		{
			NavalTeamDeploymentPlan teamPlanAux = this.GetTeamPlanAux(team);
			return teamPlanAux != null && teamPlanAux.HasDeploymentBoundaries();
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00083A10 File Offset: 0x00081C10
		public override MatrixFrame GetDeploymentZoneFrame(Team team)
		{
			return this.GetTeamPlan(team).GetDeploymentZoneFrame();
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00083A1E File Offset: 0x00081C1E
		public override MatrixFrame GetFormationsCenterFrameAndExtents(Team team, out Vec2 halfExtents, bool ignoreDimensionlessFormations = true)
		{
			return this.GetTeamPlan(team).GetFormationsCenterFrameAndExtents(out halfExtents, ignoreDimensionlessFormations);
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00083A2E File Offset: 0x00081C2E
		public float GetTargetOffset(Team team)
		{
			return this.GetTeamPlan(team).GetTargetOffset(false);
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00083A3D File Offset: 0x00081C3D
		public override MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries(Team team)
		{
			return this.GetTeamPlan(team).GetDeploymentBoundaries();
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00083A4C File Offset: 0x00081C4C
		public virtual bool GetMeanBoundaryPosition(Team team, out Vec2 meanPosition, int boundaryIndex = 0)
		{
			NavalTeamDeploymentPlan teamPlan = this.GetTeamPlan(team);
			if (teamPlan.HasDeploymentBoundaries())
			{
				meanPosition = teamPlan.GetMeanBoundaryPosition(boundaryIndex);
				return true;
			}
			meanPosition = Vec2.Invalid;
			return false;
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00083A84 File Offset: 0x00081C84
		private NavalTeamDeploymentPlan GetTeamPlan(Team team)
		{
			return this.GetTeamPlanAux(team);
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00083A90 File Offset: 0x00081C90
		private NavalTeamDeploymentPlan GetTeamPlanAux(Team team)
		{
			return this._teamDeploymentPlans.FirstOrDefault(([TupleElementNames(new string[]
			{
				"team",
				"plan"
			})] ValueTuple<Team, NavalTeamDeploymentPlan> tdp) => tdp.Item1 == team).Item2;
		}

		// Token: 0x04000A5C RID: 2652
		private Mission _mission;

		// Token: 0x04000A5D RID: 2653
		[TupleElementNames(new string[]
		{
			"team",
			"plan"
		})]
		private MBList<ValueTuple<Team, NavalTeamDeploymentPlan>> _teamDeploymentPlans = new MBList<ValueTuple<Team, NavalTeamDeploymentPlan>>();
	}
}
