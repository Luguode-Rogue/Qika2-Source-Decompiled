using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.DWA;
using NavalDLC.Missions.Objects;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000DA RID: 218
	public class NavalTrajectoryPlanningLogic : MissionLogic
	{
		// Token: 0x0600115A RID: 4442 RVA: 0x00081090 File Offset: 0x0007F290
		public override void OnBehaviorInitialize()
		{
			this._simulator = new DWASimulator();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
			this._navalShipsLogic.ShipRemovedEvent += this.OnShipRemoved;
			this._simulatorParameters = DWASimulatorParameters.Create();
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x000810F2 File Offset: 0x0007F2F2
		public override void OnDeploymentFinished()
		{
			this.Initialize();
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x000810FC File Offset: 0x0007F2FC
		public override void OnMissionStateFinalized()
		{
			this._navalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
			this._navalShipsLogic.ShipRemovedEvent -= this.OnShipRemoved;
			if (this._simulator.IsInitialized)
			{
				this._simulator.Clear();
			}
			this._simulator = null;
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x00081156 File Offset: 0x0007F356
		public override void OnMissionTick(float dt)
		{
			if (base.Mission.IsDeploymentFinished)
			{
				this._simulator.Tick(dt);
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00081171 File Offset: 0x0007F371
		public void ForceReinitialize()
		{
			this.Initialize();
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x00081179 File Offset: 0x0007F379
		public void OnShipSpawned(MissionShip ship)
		{
			if (base.Mission.IsDeploymentFinished)
			{
				this.AddShipAux(ship);
			}
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x0008118F File Offset: 0x0007F38F
		public void OnShipRemoved(MissionShip ship)
		{
			if (base.Mission.IsDeploymentFinished)
			{
				this.RemoveShipAux(ship);
			}
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x000811A8 File Offset: 0x0007F3A8
		private void Initialize()
		{
			this._simulator.SetParameters(this._simulatorParameters);
			if (this._simulator.IsInitialized)
			{
				this._simulator.Clear();
			}
			foreach (MissionShip ship in this._navalShipsLogic.AllShips)
			{
				this.AddShipAux(ship);
			}
			List<GameEntity> staticObstacles = base.Mission.Scene.FindEntitiesWithTag("naval_static_obstacle").ToList<GameEntity>();
			this.AddStaticObstacles(staticObstacles);
			this._simulator.Initialize();
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00081258 File Offset: 0x0007F458
		private void AddStaticObstacles(IReadOnlyList<GameEntity> staticObstacles)
		{
			if (staticObstacles.Count == 0)
			{
				return;
			}
			MBList<Vec3> mblist = new MBList<Vec3>
			{
				Vec3.Zero,
				Vec3.Zero,
				Vec3.Zero,
				Vec3.Zero
			};
			MatrixFrame[] array = null;
			foreach (GameEntity gameEntity in staticObstacles)
			{
				Path pathWithName = Mission.Current.Scene.GetPathWithName(gameEntity.Name);
				if (pathWithName != null)
				{
					int numberOfPoints = pathWithName.NumberOfPoints;
					if (array == null || array.Length < numberOfPoints)
					{
						array = new MatrixFrame[numberOfPoints];
					}
					pathWithName.GetPoints(array);
					Vec2 vec = (array[1].origin - array[0].origin).AsVec2;
					if (vec.Normalize() < 1E-05f)
					{
						vec = Vec2.Zero;
					}
					Vec2 vec2 = NavalTrajectoryPlanningLogic.<AddStaticObstacles>g__ComputeOffset|12_0(Vec2.Zero, false, vec, true, 1);
					Vec2 vec3 = NavalTrajectoryPlanningLogic.<AddStaticObstacles>g__ComputeOffset|12_0(Vec2.Zero, false, vec, true, -1);
					for (int i = 0; i < numberOfPoints - 1; i++)
					{
						Vec3 origin = array[i].origin;
						Vec3 origin2 = array[i + 1].origin;
						Vec2 vec4 = Vec2.Zero;
						if (i + 2 < numberOfPoints)
						{
							vec4 = (array[i + 2].origin - array[i + 1].origin).AsVec2;
							if (vec4.Normalize() < 1E-05f)
							{
								vec4 = Vec2.Zero;
							}
						}
						bool hasPrev = vec.LengthSquared > 1E-05f;
						bool hasNext = vec4.LengthSquared > 1E-05f;
						Vec2 vec5 = NavalTrajectoryPlanningLogic.<AddStaticObstacles>g__ComputeOffset|12_0(vec, hasPrev, vec4, hasNext, 1);
						Vec2 vec6 = NavalTrajectoryPlanningLogic.<AddStaticObstacles>g__ComputeOffset|12_0(vec, hasPrev, vec4, hasNext, -1);
						Vec3 value = origin + vec2.ToVec3(0f);
						Vec3 value2 = origin + vec3.ToVec3(0f);
						Vec3 value3 = origin2 + vec5.ToVec3(0f);
						Vec3 value4 = origin2 + vec6.ToVec3(0f);
						mblist[0] = value2;
						mblist[1] = value;
						mblist[2] = value3;
						mblist[3] = value4;
						this._simulator.AddObstacle(mblist);
						vec2 = vec5;
						vec3 = vec6;
						vec = vec4;
					}
				}
				else
				{
					IEnumerable<GameEntity> enumerable = from entity in gameEntity.GetChildren()
					orderby entity.Name
					select entity;
					MBList<Vec3> mblist2 = new MBList<Vec3>();
					foreach (GameEntity gameEntity2 in enumerable)
					{
						Vec3 origin3 = gameEntity2.GetGlobalFrame().origin;
						mblist2.Add(origin3);
					}
					MBSceneUtilities.RadialSortBoundary(ref mblist2);
					this._simulator.AddObstacle(mblist2);
				}
			}
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x00081584 File Offset: 0x0007F784
		private void AddShipAux(MissionShip ship)
		{
			IDWAAgentDelegate agentDelegate = ship.CreateDWAAgent(this._simulator.Parameters);
			this._simulator.AddAgent(agentDelegate);
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x000815B0 File Offset: 0x0007F7B0
		private void RemoveShipAux(MissionShip ship)
		{
			this._simulator.RemoveAgent(ship.DWAAgentId);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x000815CC File Offset: 0x0007F7CC
		[CompilerGenerated]
		internal static Vec2 <AddStaticObstacles>g__ComputeOffset|12_0(in Vec2 prevDir, bool hasPrev, in Vec2 nextDir, bool hasNext, int sideSign)
		{
			if (!hasPrev && !hasNext)
			{
				return Vec2.Zero;
			}
			Vec2 vec;
			if (hasPrev && !hasNext)
			{
				vec = prevDir;
				Vec2 v = vec.RightVec() * (float)sideSign;
				if (v.LengthSquared > 1E-05f)
				{
					v = v.Normalized();
				}
				return v * 8f;
			}
			if (!hasPrev && hasNext)
			{
				vec = nextDir;
				Vec2 v2 = vec.RightVec() * (float)sideSign;
				if (v2.LengthSquared > 1E-05f)
				{
					v2 = v2.Normalized();
				}
				return v2 * 8f;
			}
			vec = prevDir;
			Vec2 vec2 = vec.RightVec() * (float)sideSign;
			vec = nextDir;
			Vec2 vec3 = vec.RightVec() * (float)sideSign;
			bool flag = vec2.LengthSquared > 1E-05f;
			bool flag2 = vec3.LengthSquared > 1E-05f;
			if (!flag && !flag2)
			{
				return Vec2.Zero;
			}
			if (!flag)
			{
				vec3 = vec3.Normalized();
				return vec3 * 8f;
			}
			if (!flag2)
			{
				vec2 = vec2.Normalized();
				return vec2 * 8f;
			}
			Vec2 vec4 = vec2 + vec3;
			float lengthSquared = vec4.LengthSquared;
			if (lengthSquared <= 1E-05f)
			{
				return vec3.Normalized() * 8f;
			}
			vec4 /= MathF.Sqrt(lengthSquared);
			Vec2 vec5 = vec3.Normalized();
			float num = MathF.Abs(Vec2.DotProduct(vec4, vec5));
			if (num <= 1E-05f)
			{
				return vec5 * 8f;
			}
			float num2 = 8f / num;
			float num3 = 32f;
			if (num2 > num3)
			{
				num2 = num3;
			}
			else if (num2 < -num3)
			{
				num2 = -num3;
			}
			return vec4 * num2;
		}

		// Token: 0x04000A32 RID: 2610
		public const string StaticObstacleTag = "naval_static_obstacle";

		// Token: 0x04000A33 RID: 2611
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000A34 RID: 2612
		private DWASimulator _simulator;

		// Token: 0x04000A35 RID: 2613
		private DWASimulatorParameters _simulatorParameters;
	}
}
