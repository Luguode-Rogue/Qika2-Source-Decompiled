using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CB RID: 203
	public class DefaultNavalMissionLogic : MissionLogic, IAgentStateDecider, IMissionBehavior
	{
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x00076BDC File Offset: 0x00074DDC
		public MBReadOnlyList<IShipOrigin> PlayerShips
		{
			get
			{
				return this._playerTeamShips;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000F48 RID: 3912 RVA: 0x00076BE4 File Offset: 0x00074DE4
		public MBReadOnlyList<IShipOrigin> PlayerAllyShips
		{
			get
			{
				return this._playerAllyTeamShips;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00076BEC File Offset: 0x00074DEC
		public MBReadOnlyList<IShipOrigin> PlayerEnemyShips
		{
			get
			{
				return this._enemyTeamShips;
			}
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00076BF4 File Offset: 0x00074DF4
		public override void OnMissionStateFinalized()
		{
			SailWindProfile.FinalizeProfile();
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00076BFC File Offset: 0x00074DFC
		public override void OnDeploymentFinished()
		{
			foreach (MissionShip missionShip in this._shipsLogic.AllShips)
			{
				missionShip.SetAnchor(false, false, 1f);
				if (!missionShip.IsPlayerShip)
				{
					missionShip.SetController(ShipControllerType.AI, true);
				}
			}
			this._shipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00076C78 File Offset: 0x00074E78
		internal void DeployBattleSide(BattleSideEnum battleSide)
		{
			this.MakeDeploymentPlansForSide(battleSide);
			foreach (Team team in Mission.GetTeamsOfSide(battleSide))
			{
				foreach (Formation formation in team.FormationsIncludingEmpty)
				{
					FormationClass formationIndex = formation.FormationIndex;
					IFormationDeploymentPlan formationPlan = this._deploymentPlan.GetFormationPlan(team, formationIndex, false);
					if (formationPlan.HasFrame())
					{
						MatrixFrame frame = formationPlan.GetFrame();
						this._shipsLogic.SpawnShip(formation, frame, true, false).SetController(ShipControllerType.None, true);
					}
				}
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00076D44 File Offset: 0x00074F44
		public DefaultNavalMissionLogic(MBList<IShipOrigin> playerShips, MBList<IShipOrigin> playerAllyShips, MBList<IShipOrigin> enemyShips, NavalShipDeploymentLimit playerTeamShipDeploymentLimit, NavalShipDeploymentLimit playerAllyTeamShipDeploymentLimit, NavalShipDeploymentLimit enemyTeamShipDeploymentLimit)
		{
			this._playerTeamShips = playerShips;
			this._playerAllyTeamShips = playerAllyShips;
			this._enemyTeamShips = enemyShips;
			this._playerTeamShipDeploymentLimit = playerTeamShipDeploymentLimit;
			this._playerAllyTeamShipDeploymentLimit = playerAllyTeamShipDeploymentLimit;
			this._enemyTeamShipDeploymentLimit = enemyTeamShipDeploymentLimit;
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00076D79 File Offset: 0x00074F79
		public override void AfterStart()
		{
			base.AfterStart();
			this._deploymentPlan = base.Mission.GetMissionBehavior<NavalMissionDeploymentPlanningLogic>();
			DefaultNavalMissionLogic.UpdateSceneWindDirection();
			if (base.Mission.TerrainType != TerrainType.River)
			{
				DefaultNavalMissionLogic.UpdateSceneWaterStrength();
			}
			this.InitializeShipAssignments();
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00076DB4 File Offset: 0x00074FB4
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
			this._shipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._shipsLogic.SetDeploymentMode(true);
			this._shipsLogic.SetTeamShipDeploymentLimit(TeamSideEnum.PlayerTeam, this._playerTeamShipDeploymentLimit);
			this._shipsLogic.SetTeamShipDeploymentLimit(TeamSideEnum.PlayerAllyTeam, this._playerAllyTeamShipDeploymentLimit);
			this._shipsLogic.SetTeamShipDeploymentLimit(TeamSideEnum.EnemyTeam, this._enemyTeamShipDeploymentLimit);
			MissionGameModels.Current.BattleInitializationModel.InitializeModel();
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00076E2F File Offset: 0x0007502F
		public AgentState GetAgentState(Agent affectedAgent, float deathProbability, out bool usedSurgery)
		{
			return DefaultNavalMissionLogic.GetNavalAgentState(affectedAgent, deathProbability, out usedSurgery);
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00076E3C File Offset: 0x0007503C
		private void InitializeShipAssignments()
		{
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._shipsLogic.ClearShipAssignments();
			if (this._playerTeamShips.Count > 0)
			{
				int num = MathF.Min(this._playerTeamShipDeploymentLimit.NetDeploymentLimit, this._playerTeamShips.Count);
				num = MathF.Min(missionBehavior.GetTeamTroopOrigins(TeamSideEnum.PlayerTeam).Count<IAgentOriginBase>(), num);
				foreach (ValueTuple<FormationClass, IShipOrigin> valueTuple in this.AssignShipsToFormations(this._playerTeamShips, num))
				{
					this._shipsLogic.SetShipAssignment(TeamSideEnum.PlayerTeam, valueTuple.Item1, valueTuple.Item2);
				}
			}
			if (this._playerAllyTeamShips != null && this._playerAllyTeamShips.Count > 0)
			{
				int num2 = MathF.Min(this._playerAllyTeamShipDeploymentLimit.NetDeploymentLimit, this._playerAllyTeamShips.Count);
				num2 = MathF.Min(missionBehavior.GetTeamTroopOrigins(TeamSideEnum.PlayerAllyTeam).Count<IAgentOriginBase>(), num2);
				foreach (ValueTuple<FormationClass, IShipOrigin> valueTuple2 in this.AssignShipsToFormations(this._playerAllyTeamShips, num2))
				{
					this._shipsLogic.SetShipAssignment(TeamSideEnum.PlayerAllyTeam, valueTuple2.Item1, valueTuple2.Item2);
				}
			}
			if (this._enemyTeamShips.Count > 0)
			{
				int num3 = MathF.Min(this._enemyTeamShipDeploymentLimit.NetDeploymentLimit, this._enemyTeamShips.Count);
				num3 = MathF.Min(missionBehavior.GetTeamTroopOrigins(TeamSideEnum.EnemyTeam).Count<IAgentOriginBase>(), num3);
				foreach (ValueTuple<FormationClass, IShipOrigin> valueTuple3 in this.AssignShipsToFormations(this._enemyTeamShips, num3))
				{
					this._shipsLogic.SetShipAssignment(TeamSideEnum.EnemyTeam, valueTuple3.Item1, valueTuple3.Item2);
				}
			}
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0007705C File Offset: 0x0007525C
		private float GetTeamSpawnPathOffsetRange(Path initialSpawnPath, Team team)
		{
			float num = 0f;
			TeamSideEnum teamSide = team.TeamSide;
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipsLogic.GetShipAssignment(team.TeamSide, (FormationClass)i);
				if (shipAssignment.IsSet)
				{
					num = Math.Max(shipAssignment.MissionShipObject.DeploymentArea.y, num);
				}
			}
			return 1.1f * num;
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000770BC File Offset: 0x000752BC
		[return: TupleElementNames(new string[]
		{
			"formationIndex",
			"ship"
		})]
		private List<ValueTuple<FormationClass, IShipOrigin>> AssignShipsToFormations(MBReadOnlyList<IShipOrigin> ships, int shipCount)
		{
			List<ValueTuple<FormationClass, IShipOrigin>> list = new List<ValueTuple<FormationClass, IShipOrigin>>();
			int num = 8;
			int num2 = 0;
			foreach (IShipOrigin item in ships)
			{
				if (num2 >= num || num2 >= shipCount)
				{
					break;
				}
				list.Add(new ValueTuple<FormationClass, IShipOrigin>((FormationClass)num2, item));
				num2++;
			}
			return list;
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0007712C File Offset: 0x0007532C
		private void MakeDeploymentPlansForSide(BattleSideEnum battleSide)
		{
			MBReadOnlyList<ValueTuple<Team, int>> mbreadOnlyList = this.CollectSortedBattleSideTeamsData(battleSide);
			SpawnPathData initialSpawnPathData = Mission.Current.GetInitialSpawnPathData(battleSide);
			Path path = initialSpawnPathData.Path;
			float[] array = new float[mbreadOnlyList.Count];
			for (int i = 0; i < mbreadOnlyList.Count; i++)
			{
				Team item = mbreadOnlyList[i].Item1;
				this.AddTeamShipsToDeploymentPlan(item);
				array[i] = this.GetTeamSpawnPathOffsetRange(path, item);
			}
			float baseDeploymentOffset = this._shipsLogic.ComputeSpawnPathDeploymentOffset(path);
			float deploymentBaseOffset;
			float targetPathOffset;
			DefaultBattleMissionAgentSpawnLogic.ComputeDeploymentBaseOffsets(initialSpawnPathData, baseDeploymentOffset, out deploymentBaseOffset, out targetPathOffset);
			float[] array2;
			DefaultBattleMissionAgentSpawnLogic.ComputeTeamDeploymentOffsets(initialSpawnPathData, deploymentBaseOffset, 32f, array, out array2);
			for (int j = 0; j < mbreadOnlyList.Count; j++)
			{
				this._deploymentPlan.MakeDeploymentPlan(mbreadOnlyList[j].Item1, array2[j], targetPathOffset);
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000771F8 File Offset: 0x000753F8
		private void AddTeamShipsToDeploymentPlan(Team team)
		{
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipsLogic.GetShipAssignment(team.TeamSide, (FormationClass)i);
				if (shipAssignment.IsSet)
				{
					this._deploymentPlan.AddShip(team, shipAssignment.FormationIndex, shipAssignment.ShipOrigin);
				}
			}
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00077245 File Offset: 0x00075445
		internal static AgentState GetNavalAgentState(Agent affectedAgent, float deathProbability, out bool usedSurgery)
		{
			if (!affectedAgent.IsInWater())
			{
				usedSurgery = false;
				return AgentState.None;
			}
			usedSurgery = true;
			if (affectedAgent.Character != null && affectedAgent.Character.IsHero)
			{
				return AgentState.Unconscious;
			}
			return AgentState.Killed;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00077270 File Offset: 0x00075470
		internal static void UpdateSceneWindDirection()
		{
			Vec2 globalWindVelocity = Mission.Current.Scene.GetGlobalWindVelocity();
			if (globalWindVelocity.IsNonZero())
			{
				float northRotation = Mission.Current.Scene.GetNorthRotation();
				globalWindVelocity.RotateCCW(northRotation);
				Mission.Current.Scene.SetGlobalWindVelocity(globalWindVelocity);
			}
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000772C0 File Offset: 0x000754C0
		internal static void UpdateSceneWaterStrength()
		{
			float length = Mission.Current.Scene.GetGlobalWindVelocity().Length;
			float num = 30f;
			float num2 = 10f;
			Mission.Current.Scene.SetWaterStrength(length * num2 / num);
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00077308 File Offset: 0x00075508
		[return: TupleElementNames(new string[]
		{
			"team",
			"shipCount"
		})]
		private MBReadOnlyList<ValueTuple<Team, int>> CollectSortedBattleSideTeamsData(BattleSideEnum battleSide)
		{
			MBList<ValueTuple<Team, int>> mblist = new MBList<ValueTuple<Team, int>>();
			foreach (Team team in base.Mission.Teams)
			{
				if (team.Side == battleSide)
				{
					int countOfSetShipAssignments = this._shipsLogic.GetCountOfSetShipAssignments(team.TeamSide);
					if (countOfSetShipAssignments > 0)
					{
						mblist.Add(new ValueTuple<Team, int>(team, countOfSetShipAssignments));
					}
				}
			}
			mblist.Sort(delegate([TupleElementNames(new string[]
			{
				"team",
				"shipCount"
			})] ValueTuple<Team, int> t1, [TupleElementNames(new string[]
			{
				"team",
				"shipCount"
			})] ValueTuple<Team, int> t2)
			{
				bool flag = t1.Item1 == base.Mission.PlayerTeam || t1.Item1 == base.Mission.PlayerEnemyTeam;
				bool flag2 = t2.Item1 == base.Mission.PlayerTeam || t2.Item1 == base.Mission.PlayerEnemyTeam;
				if (!flag && !flag2)
				{
					if (t1.Item2 > t2.Item2)
					{
						return -1;
					}
					if (t1.Item2 < t2.Item2)
					{
						return 1;
					}
					return 0;
				}
				else
				{
					if (flag)
					{
						return 1;
					}
					return -1;
				}
			});
			return mblist;
		}

		// Token: 0x0400098F RID: 2447
		private const float InterTeamDeploymentGap = 32f;

		// Token: 0x04000990 RID: 2448
		private NavalShipsLogic _shipsLogic;

		// Token: 0x04000991 RID: 2449
		private NavalMissionDeploymentPlanningLogic _deploymentPlan;

		// Token: 0x04000992 RID: 2450
		private readonly MBList<IShipOrigin> _playerTeamShips;

		// Token: 0x04000993 RID: 2451
		private readonly MBList<IShipOrigin> _playerAllyTeamShips;

		// Token: 0x04000994 RID: 2452
		private readonly MBList<IShipOrigin> _enemyTeamShips;

		// Token: 0x04000995 RID: 2453
		private readonly NavalShipDeploymentLimit _playerTeamShipDeploymentLimit;

		// Token: 0x04000996 RID: 2454
		private readonly NavalShipDeploymentLimit _playerAllyTeamShipDeploymentLimit;

		// Token: 0x04000997 RID: 2455
		private readonly NavalShipDeploymentLimit _enemyTeamShipDeploymentLimit;
	}
}
