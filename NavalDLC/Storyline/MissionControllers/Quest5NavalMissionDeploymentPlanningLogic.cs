using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Deployment;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x0200006F RID: 111
	public class Quest5NavalMissionDeploymentPlanningLogic : NavalMissionDeploymentPlanningLogic
	{
		// Token: 0x060006A4 RID: 1700 RVA: 0x0002861F File Offset: 0x0002681F
		public Quest5NavalMissionDeploymentPlanningLogic(Mission mission) : base(mission)
		{
			this._mission = mission;
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0002863C File Offset: 0x0002683C
		public override void Initialize()
		{
			this._teamDeploymentPlans.Clear();
			foreach (Team team in this._mission.Teams)
			{
				DefaultDeploymentPlan item = DefaultDeploymentPlan.CreateInitialPlan(this._mission, team);
				this._teamDeploymentPlans.Add(new ValueTuple<Team, DefaultDeploymentPlan>(team, item));
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x000286B8 File Offset: 0x000268B8
		public override void ClearDeploymentPlan(Team team)
		{
			this.GetTeamPlan(team).ClearPlan();
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x000286C6 File Offset: 0x000268C6
		public override bool SupportsReinforcements()
		{
			return false;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x000286C9 File Offset: 0x000268C9
		public override bool SupportsNavmesh(Team team)
		{
			return false;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000286CC File Offset: 0x000268CC
		public override bool HasPlayerSpawnFrame(BattleSideEnum battleSide)
		{
			return false;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x000286CF File Offset: 0x000268CF
		public override bool GetPlayerSpawnFrame(BattleSideEnum battleSide, out WorldPosition position, out Vec2 direction)
		{
			position = WorldPosition.Invalid;
			direction = Vec2.Invalid;
			return false;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x000286E8 File Offset: 0x000268E8
		public new void ClearAddedShips(Team team)
		{
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x000286EC File Offset: 0x000268EC
		public override void ClearAll()
		{
			foreach (ValueTuple<Team, DefaultDeploymentPlan> valueTuple in this._teamDeploymentPlans)
			{
				valueTuple.Item2.ClearPlan();
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00028744 File Offset: 0x00026944
		public new void AddShip(Team team, FormationClass formationIndex, IShipOrigin shipOrigin)
		{
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00028746 File Offset: 0x00026946
		public new bool RemoveShip(Team team, FormationClass formationIndex)
		{
			return true;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00028749 File Offset: 0x00026949
		public override void MakeDeploymentPlan(Team team, float spawnPathOffset = 0f, float targetOffset = 0f)
		{
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0002874B File Offset: 0x0002694B
		public override bool RemakeDeploymentPlan(Team team)
		{
			return true;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0002874E File Offset: 0x0002694E
		public override bool IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position)
		{
			return true;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00028751 File Offset: 0x00026951
		public override Vec2 GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position)
		{
			return position;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00028759 File Offset: 0x00026959
		public override void ProjectPositionToDeploymentBoundaries(Team team, ref WorldPosition position)
		{
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0002875B File Offset: 0x0002695B
		public override bool GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection)
		{
			intersection = WorldPosition.Invalid;
			return true;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0002876A File Offset: 0x0002696A
		public override float GetSpawnPathOffset(Team team)
		{
			return 1f;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00028771 File Offset: 0x00026971
		public override MatrixFrame GetZoomFocusFrame(Team team)
		{
			return MatrixFrame.Identity;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00028778 File Offset: 0x00026978
		public override float GetZoomOffset(Team team, float fovAngle)
		{
			return 1f;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0002877F File Offset: 0x0002697F
		public override IFormationDeploymentPlan GetFormationPlan(Team team, FormationClass fClass, bool isReinforcement = false)
		{
			if (!isReinforcement)
			{
				return this.GetTeamPlan(team).GetFormationPlan(fClass);
			}
			Debug.FailedAssert("Reinforcement plans are not supported by naval deployment plans", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\Quest5NavalMissionDeploymentPlanningLogic.cs", "GetFormationPlan", 149);
			return null;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x000287AC File Offset: 0x000269AC
		public override bool IsPlanMade(Team team)
		{
			return this.GetTeamPlan(team) != null;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x000287B8 File Offset: 0x000269B8
		public override bool IsPlanMade(Team team, out bool isFirstPlan)
		{
			isFirstPlan = false;
			if (this.GetTeamPlan(team) != null)
			{
				isFirstPlan = true;
				return true;
			}
			return false;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x000287CC File Offset: 0x000269CC
		public override bool HasDeploymentBoundaries(Team team)
		{
			return false;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000287CF File Offset: 0x000269CF
		public override MatrixFrame GetDeploymentZoneFrame(Team team)
		{
			return MatrixFrame.Identity;
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x000287D6 File Offset: 0x000269D6
		public new float GetTargetOffset(Team team)
		{
			return this.GetTeamPlan(team).TargetOffset;
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x000287E4 File Offset: 0x000269E4
		public override MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries(Team team)
		{
			return null;
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000287E7 File Offset: 0x000269E7
		public override bool GetMeanBoundaryPosition(Team team, out Vec2 meanPosition, int boundaryIndex = 0)
		{
			meanPosition = Vec2.Invalid;
			return true;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000287F8 File Offset: 0x000269F8
		private DefaultDeploymentPlan GetTeamPlan(Team team)
		{
			DefaultDeploymentPlan defaultDeploymentPlan = this._teamDeploymentPlans.FirstOrDefault(([TupleElementNames(new string[]
			{
				"team",
				"plan"
			})] ValueTuple<Team, DefaultDeploymentPlan> t) => t.Item1 == team).Item2;
			if (defaultDeploymentPlan == null)
			{
				defaultDeploymentPlan = DefaultDeploymentPlan.CreateInitialPlan(this._mission, team);
				this._teamDeploymentPlans.Add(new ValueTuple<Team, DefaultDeploymentPlan>(team, defaultDeploymentPlan));
			}
			return defaultDeploymentPlan;
		}

		// Token: 0x04000361 RID: 865
		private Mission _mission;

		// Token: 0x04000362 RID: 866
		[TupleElementNames(new string[]
		{
			"team",
			"plan"
		})]
		private List<ValueTuple<Team, DefaultDeploymentPlan>> _teamDeploymentPlans = new List<ValueTuple<Team, DefaultDeploymentPlan>>();
	}
}
