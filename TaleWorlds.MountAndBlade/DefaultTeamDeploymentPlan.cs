using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000214 RID: 532
	public class DefaultTeamDeploymentPlan : ITeamDeploymentPlan
	{
		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001F29 RID: 7977 RVA: 0x0006C42D File Offset: 0x0006A62D
		// (set) Token: 0x06001F2A RID: 7978 RVA: 0x0006C435 File Offset: 0x0006A635
		public Team Team { get; private set; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001F2B RID: 7979 RVA: 0x0006C43E File Offset: 0x0006A63E
		// (set) Token: 0x06001F2C RID: 7980 RVA: 0x0006C446 File Offset: 0x0006A646
		public bool SpawnWithHorses { get; private set; }

		// Token: 0x06001F2D RID: 7981 RVA: 0x0006C450 File Offset: 0x0006A650
		public DefaultTeamDeploymentPlan(Mission mission, Team team)
		{
			this._mission = mission;
			this.Team = team;
			this._deploymentZoneFrame = MatrixFrame.Identity;
			this._deploymentBoundaries = new MBList<ValueTuple<string, MBList<Vec2>>>();
			this.SpawnWithHorses = false;
			this._initialPlan = DefaultDeploymentPlan.CreateInitialPlan(this._mission, this.Team);
			this._reinforcementPlans = new List<DefaultDeploymentPlan>();
			this._currentReinforcementPlan = this._initialPlan;
			if (this._mission.HasSpawnPath)
			{
				foreach (ValueTuple<SpawnPathData, float> valueTuple in this._mission.GetReinforcementPathsDataOfSide(this.Team.Side))
				{
					DefaultDeploymentPlan item = DefaultDeploymentPlan.CreateReinforcementPlanWithSpawnPath(this._mission, this.Team, valueTuple.Item1, valueTuple.Item2);
					this._reinforcementPlans.Add(item);
				}
				this._currentReinforcementPlan = this._reinforcementPlans[0];
				return;
			}
			DefaultDeploymentPlan defaultDeploymentPlan = DefaultDeploymentPlan.CreateReinforcementPlan(this._mission, this.Team);
			this._reinforcementPlans.Add(defaultDeploymentPlan);
			this._currentReinforcementPlan = defaultDeploymentPlan;
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x0006C57C File Offset: 0x0006A77C
		public void SetSpawnWithHorses(bool value)
		{
			this.SpawnWithHorses = value;
			this._initialPlan.SetSpawnWithHorses(value);
			foreach (DefaultDeploymentPlan defaultDeploymentPlan in this._reinforcementPlans)
			{
				defaultDeploymentPlan.SetSpawnWithHorses(value);
			}
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0006C5E0 File Offset: 0x0006A7E0
		public void MakeDeploymentPlan(float spawnPathOffset = 0f, float targetOffset = 0f, FormationSceneSpawnEntry[,] formationSceneSpawnEntries = null, bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				using (List<DefaultDeploymentPlan>.Enumerator enumerator = this._reinforcementPlans.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DefaultDeploymentPlan defaultDeploymentPlan = enumerator.Current;
						defaultDeploymentPlan.MakeDeploymentPlan(formationSceneSpawnEntries);
					}
					return;
				}
			}
			this._initialPlan.SetSpawnPathOffset(spawnPathOffset, targetOffset);
			this._initialPlan.MakeDeploymentPlan(formationSceneSpawnEntries);
			this.PlanDeploymentZone();
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x0006C654 File Offset: 0x0006A854
		public void UpdateReinforcementPlans()
		{
			if (this._reinforcementPlans.Count <= 1)
			{
				return;
			}
			foreach (DefaultDeploymentPlan defaultDeploymentPlan in this._reinforcementPlans)
			{
				defaultDeploymentPlan.UpdateSafetyScore();
			}
			if (!this._currentReinforcementPlan.IsSafeToDeploy)
			{
				this._currentReinforcementPlan = this._reinforcementPlans.MaxBy((DefaultDeploymentPlan plan) => plan.SafetyScore);
			}
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x0006C6F0 File Offset: 0x0006A8F0
		public void ClearPlan(bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				using (List<DefaultDeploymentPlan>.Enumerator enumerator = this._reinforcementPlans.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DefaultDeploymentPlan defaultDeploymentPlan = enumerator.Current;
						defaultDeploymentPlan.ClearPlan();
					}
					return;
				}
			}
			this._initialPlan.ClearPlan();
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x0006C750 File Offset: 0x0006A950
		public void ClearAddedTroops(bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				using (List<DefaultDeploymentPlan>.Enumerator enumerator = this._reinforcementPlans.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DefaultDeploymentPlan defaultDeploymentPlan = enumerator.Current;
						defaultDeploymentPlan.ClearAddedTroops();
					}
					return;
				}
			}
			this._initialPlan.ClearAddedTroops();
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x0006C7B0 File Offset: 0x0006A9B0
		public void AddTroops(FormationClass formationClass, int footTroopCount, int mountedTroopCount, bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				using (List<DefaultDeploymentPlan>.Enumerator enumerator = this._reinforcementPlans.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DefaultDeploymentPlan defaultDeploymentPlan = enumerator.Current;
						defaultDeploymentPlan.AddTroops(formationClass, footTroopCount, mountedTroopCount);
					}
					return;
				}
			}
			this._initialPlan.AddTroops(formationClass, footTroopCount, mountedTroopCount);
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x0006C818 File Offset: 0x0006AA18
		public int GetTroopCount(bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				return this._currentReinforcementPlan.TroopCount;
			}
			return this._initialPlan.TroopCount;
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x0006C834 File Offset: 0x0006AA34
		public bool IsFirstPlan(bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				return this._currentReinforcementPlan.PlanCount == 1;
			}
			return this._initialPlan.PlanCount == 1;
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x0006C856 File Offset: 0x0006AA56
		public bool IsPlanMade(bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				return this._currentReinforcementPlan.IsPlanMade;
			}
			return this._initialPlan.IsPlanMade;
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x0006C872 File Offset: 0x0006AA72
		[return: TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		public MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries()
		{
			return this._deploymentBoundaries;
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x0006C87A File Offset: 0x0006AA7A
		public float GetSpawnPathOffset(bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				return this._currentReinforcementPlan.SpawnPathReinforcementOffset;
			}
			return this._initialPlan.SpawnPathOffset;
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x0006C896 File Offset: 0x0006AA96
		public float GetTargetOffset(bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				return this._currentReinforcementPlan.TargetOffset;
			}
			return this._initialPlan.TargetOffset;
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x0006C8B2 File Offset: 0x0006AAB2
		public MatrixFrame GetDeploymentZoneFrame()
		{
			return this._deploymentZoneFrame;
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x0006C8BA File Offset: 0x0006AABA
		public MatrixFrame GetFormationsCenterFrameAndExtents(out Vec2 halfExtents, bool ignoreDimensionlessFormations = true)
		{
			return this._initialPlan.ComputeFormationsCenterFrameAndExtents(ignoreDimensionlessFormations, out halfExtents);
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x0006C8C9 File Offset: 0x0006AAC9
		public bool HasDeploymentBoundaries()
		{
			return !this._deploymentBoundaries.IsEmpty<ValueTuple<string, MBList<Vec2>>>();
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x0006C8D9 File Offset: 0x0006AAD9
		public IFormationDeploymentPlan GetFormationPlan(FormationClass fClass, bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				return this._currentReinforcementPlan.GetFormationPlan(fClass);
			}
			return this._initialPlan.GetFormationPlan(fClass);
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x0006C8F7 File Offset: 0x0006AAF7
		public Vec3 GetMeanPosition(bool isReinforcement = false)
		{
			if (isReinforcement)
			{
				return this._currentReinforcementPlan.MeanPosition;
			}
			return this._initialPlan.MeanPosition;
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x0006C913 File Offset: 0x0006AB13
		public bool IsInitialPlanSuitableForFormations(ValueTuple<int, int>[] troopDataPerFormationClass)
		{
			return this._initialPlan.IsPlanSuitableForFormations(troopDataPerFormationClass);
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x0006C924 File Offset: 0x0006AB24
		public bool IsPositionInsideDeploymentBoundaries(in Vec2 position, [TupleElementNames(new string[]
		{
			"id",
			"points"
		})] out ValueTuple<string, MBList<Vec2>> containingBoundaryTuple)
		{
			bool result = false;
			containingBoundaryTuple = new ValueTuple<string, MBList<Vec2>>("", null);
			foreach (ValueTuple<string, MBList<Vec2>> valueTuple in this._deploymentBoundaries)
			{
				MBList<Vec2> item = valueTuple.Item2;
				if (MBSceneUtilities.IsPointInsideBoundaries(position, item, 0.05f))
				{
					containingBoundaryTuple = valueTuple;
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x0006C9A4 File Offset: 0x0006ABA4
		public Vec2 GetClosestDeploymentBoundaryPosition(in Vec2 position)
		{
			Vec2 result = position;
			float num = float.MaxValue;
			foreach (ValueTuple<string, MBList<Vec2>> valueTuple in this._deploymentBoundaries)
			{
				MBList<Vec2> item = valueTuple.Item2;
				if (item.Count > 2)
				{
					Vec2 vec;
					float num2 = MBSceneUtilities.FindClosestPointToBoundaries(position, item, out vec);
					if (num2 < num)
					{
						num = num2;
						result = vec;
					}
				}
			}
			return result;
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x0006CA24 File Offset: 0x0006AC24
		public bool GetPathDeploymentBoundaryIntersection(in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection)
		{
			WorldPosition worldPosition = startPosition;
			Vec2 vec = worldPosition.AsVec2;
			ValueTuple<string, MBList<Vec2>> valueTuple;
			this.IsPositionInsideDeploymentBoundaries(vec, out valueTuple);
			intersection = WorldPosition.Invalid;
			NavigationPath value = DefaultTeamDeploymentPlan._navigationPath.Value;
			Scene scene = Mission.Current.Scene;
			worldPosition = startPosition;
			UIntPtr nearestNavMesh = worldPosition.GetNearestNavMesh();
			worldPosition = endPosition;
			UIntPtr nearestNavMesh2 = worldPosition.GetNearestNavMesh();
			worldPosition = startPosition;
			Vec2 asVec = worldPosition.AsVec2;
			worldPosition = endPosition;
			if (scene.GetPathBetweenAIFaces(nearestNavMesh, nearestNavMesh2, asVec, worldPosition.AsVec2, 0f, value, null) && value.Size > 0)
			{
				worldPosition = startPosition;
				Vec2 vec2 = worldPosition.AsVec2;
				ValueTuple<string, MBList<Vec2>> valueTuple2 = valueTuple;
				Vec2 v = Vec2.Invalid;
				for (int i = 0; i < value.Size; i++)
				{
					Vec2 vec3 = value[i];
					ValueTuple<string, MBList<Vec2>> valueTuple3;
					if (!this.IsPositionInsideDeploymentBoundaries(vec3, out valueTuple3))
					{
						v = vec3;
						break;
					}
					vec2 = vec3;
					valueTuple2 = valueTuple3;
				}
				if (v.IsValid)
				{
					intersection = startPosition;
					intersection.SetVec2(vec2);
					vec = v - vec2;
					Vec2 rayDir = vec.Normalized();
					Vec2 destination;
					MBMath.IntersectRayWithPolygon(vec2, rayDir, valueTuple2.Item2, out destination);
					intersection.SetVec2(Mission.Current.Scene.GetLastPointOnNavigationMeshFromWorldPositionToDestination(ref intersection, destination).AsVec2);
				}
				else
				{
					intersection = endPosition;
				}
			}
			else
			{
				intersection = startPosition;
			}
			DefaultTeamDeploymentPlan._navigationPath.Value.Size = 0;
			return intersection.IsValid;
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x0006CBAC File Offset: 0x0006ADAC
		public static MBList<Vec2> ComputeDeploymentBoundariesFromMissionBoundaries(ICollection<Vec2> missionBoundaries, in MatrixFrame deploymentFrame, float desiredWidth, float desiredDepth)
		{
			MBList<Vec2> mblist = new MBList<Vec2>();
			if (missionBoundaries.Count > 2)
			{
				Vec3 vec = deploymentFrame.origin;
				Vec2 asVec = vec.AsVec2;
				vec = deploymentFrame.rotation.s;
				Vec2 asVec2 = vec.AsVec2;
				Vec2 vec2 = asVec2.Normalized();
				vec = deploymentFrame.rotation.f;
				asVec2 = vec.AsVec2;
				Vec2 v = asVec2.Normalized();
				MBList<Vec2> boundaries = missionBoundaries.ToMBList<Vec2>();
				float maxLength = desiredWidth / 2f;
				List<ValueTuple<Vec2, Vec2>> list = new List<ValueTuple<Vec2, Vec2>>();
				Vec2 vec3;
				DefaultTeamDeploymentPlan.ClampRayToMissionBoundaries(boundaries, asVec, vec2, maxLength, out vec3);
				DefaultTeamDeploymentPlan.AddDeploymentBoundaryPoint(mblist, vec3);
				Vec2 vec4;
				DefaultTeamDeploymentPlan.ClampRayToMissionBoundaries(boundaries, asVec, -vec2, maxLength, out vec4);
				DefaultTeamDeploymentPlan.AddDeploymentBoundaryPoint(mblist, vec4);
				Vec2 vec5;
				bool flag = DefaultTeamDeploymentPlan.ClampRayToMissionBoundaries(boundaries, vec3, -v, desiredDepth, out vec5);
				float num = 0f;
				if (flag)
				{
					DefaultTeamDeploymentPlan.AddDeploymentBoundaryPoint(mblist, vec5);
					num = vec3.Distance(vec5);
				}
				Vec2 vec6;
				bool flag2 = DefaultTeamDeploymentPlan.ClampRayToMissionBoundaries(boundaries, vec4, -v, desiredDepth, out vec6);
				float num2 = 0f;
				if (flag2)
				{
					DefaultTeamDeploymentPlan.AddDeploymentBoundaryPoint(mblist, vec6);
					num2 = vec4.Distance(vec6);
				}
				Vec2 point;
				if (flag2 && num < desiredDepth && DefaultTeamDeploymentPlan.ClampRayToMissionBoundaries(boundaries, vec6, vec2, desiredWidth, out point) && point.DistanceToLineSegment(vec4, vec3, out asVec2) > num)
				{
					DefaultTeamDeploymentPlan.AddDeploymentBoundaryPoint(mblist, point);
				}
				Vec2 point2;
				if (flag && num2 < desiredDepth && DefaultTeamDeploymentPlan.ClampRayToMissionBoundaries(boundaries, vec5, -vec2, desiredWidth, out point2) && point2.DistanceToLineSegment(vec4, vec3, out asVec2) > num2)
				{
					DefaultTeamDeploymentPlan.AddDeploymentBoundaryPoint(mblist, point2);
				}
				if (desiredDepth < 3.4028235E+38f)
				{
					Vec2 vec7 = vec3 - v * desiredDepth;
					Vec2 vec8 = vec4 - v * desiredDepth;
					list.Add(new ValueTuple<Vec2, Vec2>(vec7, vec3));
					list.Add(new ValueTuple<Vec2, Vec2>(vec3, vec4));
					list.Add(new ValueTuple<Vec2, Vec2>(vec4, vec8));
					list.Add(new ValueTuple<Vec2, Vec2>(vec8, vec7));
				}
				else
				{
					if (flag)
					{
						list.Add(new ValueTuple<Vec2, Vec2>(vec5, vec3));
					}
					list.Add(new ValueTuple<Vec2, Vec2>(vec3, vec4));
					if (flag2)
					{
						list.Add(new ValueTuple<Vec2, Vec2>(vec4, vec6));
					}
				}
				foreach (Vec2 vec9 in missionBoundaries)
				{
					bool flag3 = true;
					foreach (ValueTuple<Vec2, Vec2> valueTuple in list)
					{
						Vec2 vec10 = vec9 - valueTuple.Item1;
						Vec2 vec11 = valueTuple.Item2 - valueTuple.Item1;
						if (vec11.x * vec10.y - vec11.y * vec10.x <= 1E-06f)
						{
							flag3 = false;
							break;
						}
					}
					if (flag3)
					{
						DefaultTeamDeploymentPlan.AddDeploymentBoundaryPoint(mblist, vec9);
					}
				}
				MBSceneUtilities.RadialSortBoundary(ref mblist);
				MBSceneUtilities.FindConvexHull(ref mblist);
			}
			return mblist;
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x0006CEB4 File Offset: 0x0006B0B4
		private void PlanDeploymentZone()
		{
			if (this._mission.HasSpawnPath || this._mission.IsFieldBattle || this._mission.IsNavalRaidBattle)
			{
				if (this._mission.HasSpawnPath || this.Team.Side == BattleSideEnum.Attacker)
				{
					this.ComputeDeploymentZoneFromFormations(true, true, 0f);
					return;
				}
				this.ComputeDeploymentZoneFromFormations(false, false, 50f);
				return;
			}
			else
			{
				if (this._mission.IsSiegeBattle)
				{
					this.ComputeDeploymentZoneFromSceneDeploymentBoundaries();
					return;
				}
				this._deploymentZoneFrame = MatrixFrame.Identity;
				this._deploymentBoundaries.Clear();
				return;
			}
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x0006CF4C File Offset: 0x0006B14C
		private void ComputeDeploymentZoneFromFormations(bool addExtraWidthFromTroopCount, bool useMaxDepth, float sideMargin = 0f)
		{
			this._initialPlan.GetFirstValidFormationFrame(out this._deploymentZoneFrame, false);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			for (int i = 0; i < 10; i++)
			{
				FormationClass fClass = (FormationClass)i;
				DefaultFormationDeploymentPlan formationPlan = this._initialPlan.GetFormationPlan(fClass);
				if (formationPlan.HasFrame() && formationPlan.PlannedTroopCount > 0)
				{
					MatrixFrame frame = formationPlan.GetFrame();
					MatrixFrame matrixFrame = this._deploymentZoneFrame.TransformToLocal(frame);
					float num5 = formationPlan.PlannedDepth * 0.5f;
					float num6 = formationPlan.PlannedWidth * 0.5f;
					Vec3 s = matrixFrame.rotation.s;
					Vec3 f = matrixFrame.rotation.f;
					float num7 = MathF.Abs(s.x) * num6 + MathF.Abs(f.x) * num5;
					float num8 = MathF.Abs(s.y) * num6 + MathF.Abs(f.y) * num5;
					num = Math.Max(matrixFrame.origin.y + num8, num);
					num2 = Math.Min(matrixFrame.origin.y - num8, num2);
					num3 = Math.Max(matrixFrame.origin.x + num7, num3);
					num4 = Math.Min(matrixFrame.origin.x - num7, num4);
				}
			}
			num += 10f;
			num2 = MathF.Abs(num2) + 20f;
			this._deploymentZoneFrame.Advance(num);
			float a = (num3 + num4) / 2f;
			this._deploymentZoneFrame.Strafe(a);
			float num9 = num3 + MathF.Abs(num4);
			this._deploymentBoundaries.Clear();
			float num10 = num9 + sideMargin;
			if (addExtraWidthFromTroopCount)
			{
				float num11 = 4f * MathF.Sqrt((float)this._initialPlan.TroopCount);
				num10 += num11;
			}
			num10 = Math.Max(num10, 50f);
			num10 = Math.Min(num10, 300f);
			float num12 = num + num2;
			float desiredDepth = useMaxDepth ? float.MaxValue : num12;
			foreach (KeyValuePair<string, ICollection<Vec2>> keyValuePair in this._mission.Boundaries)
			{
				string key = keyValuePair.Key;
				MBList<Vec2> item = DefaultTeamDeploymentPlan.ComputeDeploymentBoundariesFromMissionBoundaries(keyValuePair.Value, this._deploymentZoneFrame, num10, desiredDepth);
				this._deploymentBoundaries.Add(new ValueTuple<string, MBList<Vec2>>(key, item));
			}
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x0006D1C8 File Offset: 0x0006B3C8
		private void ComputeDeploymentZoneFromSceneDeploymentBoundaries()
		{
			this._deploymentBoundaries.Clear();
			foreach (ValueTuple<string, MBList<Vec2>, bool> valueTuple in MBSceneUtilities.GetDeploymentBoundaries(this.Team.Side))
			{
				MBList<Vec2> item = new MBList<Vec2>(valueTuple.Item2);
				MBSceneUtilities.RadialSortBoundary(ref item);
				MBSceneUtilities.FindConvexHull(ref item);
				this._deploymentBoundaries.Add(new ValueTuple<string, MBList<Vec2>>(valueTuple.Item1, item));
			}
			this._deploymentZoneFrame = this._mission.Scene.FindWeakEntityWithTag((this.Team.Side == BattleSideEnum.Attacker) ? "attacker_infantry" : "defender_infantry").GetGlobalFrame();
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x0006D294 File Offset: 0x0006B494
		private static void AddDeploymentBoundaryPoint(MBList<Vec2> deploymentBoundaries, Vec2 point)
		{
			if (!deploymentBoundaries.Exists((Vec2 boundaryPoint) => boundaryPoint.Distance(point) <= 0.1f))
			{
				deploymentBoundaries.Add(point);
			}
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x0006D2D0 File Offset: 0x0006B4D0
		private static bool ClampRayToMissionBoundaries(MBList<Vec2> boundaries, Vec2 origin, Vec2 direction, float maxLength, out Vec2 clampedIntersection)
		{
			if (Mission.Current.IsPositionInsideBoundaries(origin) && maxLength < 3.4028235E+38f)
			{
				Vec2 vec = origin + direction * maxLength;
				if (Mission.Current.IsPositionInsideBoundaries(vec))
				{
					clampedIntersection = vec;
					return true;
				}
			}
			return MBMath.IntersectRayWithPolygon(origin, direction, boundaries, out clampedIntersection);
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x0006D342 File Offset: 0x0006B542
		bool ITeamDeploymentPlan.IsPositionInsideDeploymentBoundaries(in Vec2 position, [TupleElementNames(new string[]
		{
			"id",
			"points"
		})] out ValueTuple<string, MBList<Vec2>> containingBoundaryTuple)
		{
			return this.IsPositionInsideDeploymentBoundaries(position, out containingBoundaryTuple);
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x0006D34C File Offset: 0x0006B54C
		Vec2 ITeamDeploymentPlan.GetClosestDeploymentBoundaryPosition(in Vec2 position)
		{
			return this.GetClosestDeploymentBoundaryPosition(position);
		}

		// Token: 0x04000AA7 RID: 2727
		public const float DeployZoneMinimumWidth = 50f;

		// Token: 0x04000AA8 RID: 2728
		public const float DeployZoneMaximumWidth = 300f;

		// Token: 0x04000AA9 RID: 2729
		public const float DeployZoneForwardMargin = 10f;

		// Token: 0x04000AAA RID: 2730
		public const float DeployZoneBackwardsMargin = 20f;

		// Token: 0x04000AAB RID: 2731
		public const float DeployZoneExtraWidthPerSqrtTroopCount = 4f;

		// Token: 0x04000AAC RID: 2732
		public const string DefenderDeploymentFrameEntityTag = "defender_infantry";

		// Token: 0x04000AAD RID: 2733
		public const string AttackerDeploymentFrameEntityTag = "attacker_infantry";

		// Token: 0x04000AB0 RID: 2736
		private Mission _mission;

		// Token: 0x04000AB1 RID: 2737
		private readonly DefaultDeploymentPlan _initialPlan;

		// Token: 0x04000AB2 RID: 2738
		private readonly List<DefaultDeploymentPlan> _reinforcementPlans;

		// Token: 0x04000AB3 RID: 2739
		private DefaultDeploymentPlan _currentReinforcementPlan;

		// Token: 0x04000AB4 RID: 2740
		private MatrixFrame _deploymentZoneFrame;

		// Token: 0x04000AB5 RID: 2741
		[TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		private readonly MBList<ValueTuple<string, MBList<Vec2>>> _deploymentBoundaries;

		// Token: 0x04000AB6 RID: 2742
		private static ThreadLocal<NavigationPath> _navigationPath = new ThreadLocal<NavigationPath>(() => new NavigationPath());
	}
}
