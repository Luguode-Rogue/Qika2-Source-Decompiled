using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000254 RID: 596
	public static class MBSceneUtilities
	{
		// Token: 0x06002216 RID: 8726 RVA: 0x00077F04 File Offset: 0x00076104
		public static MBList<Path> GetAllSpawnPaths(Scene scene)
		{
			MBList<Path> mblist = new MBList<Path>();
			for (int i = 0; i < 32; i++)
			{
				string name = "spawn_path_" + i.ToString("D2");
				Path pathWithName = scene.GetPathWithName(name);
				if (pathWithName != null && pathWithName.NumberOfPoints > 1)
				{
					mblist.Add(pathWithName);
				}
			}
			return mblist;
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x00077F60 File Offset: 0x00076160
		public static MBList<Vec2> GetSoftBoundaryPoints(Scene scene)
		{
			MBList<Vec2> mblist = new MBList<Vec2>();
			int softBoundaryVertexCount = scene.GetSoftBoundaryVertexCount();
			if (softBoundaryVertexCount > 2)
			{
				for (int i = 0; i < softBoundaryVertexCount; i++)
				{
					Vec2 softBoundaryVertex = scene.GetSoftBoundaryVertex(i);
					mblist.Add(softBoundaryVertex);
				}
			}
			return mblist;
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x00077F9C File Offset: 0x0007619C
		public static MBList<Vec2> GetHardBoundaryPoints(Scene scene)
		{
			MBList<Vec2> mblist = new MBList<Vec2>();
			int hardBoundaryVertexCount = scene.GetHardBoundaryVertexCount();
			for (int i = 0; i < hardBoundaryVertexCount; i++)
			{
				Vec2 hardBoundaryVertex = scene.GetHardBoundaryVertex(i);
				mblist.Add(hardBoundaryVertex);
			}
			return mblist;
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x00077FD4 File Offset: 0x000761D4
		public static MBList<Vec2> GetSceneLimitPoints(Scene scene, out Vec2 sceneLimitMin, out Vec2 sceneLimitMax)
		{
			MBList<Vec2> mblist = new MBList<Vec2>();
			Vec3 vec;
			Vec3 vec2;
			scene.GetSceneLimits(out vec, out vec2);
			mblist.Add(new Vec2(vec.x, vec.y));
			mblist.Add(new Vec2(vec2.x, vec.y));
			mblist.Add(new Vec2(vec2.x, vec2.y));
			mblist.Add(new Vec2(vec.x, vec2.y));
			sceneLimitMin = vec.AsVec2;
			sceneLimitMax = vec2.AsVec2;
			return mblist;
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x00078068 File Offset: 0x00076268
		[return: TupleElementNames(new string[]
		{
			"tag",
			"boundaryPoints",
			"insideAllowance"
		})]
		public static MBList<ValueTuple<string, MBList<Vec2>, bool>> GetDeploymentBoundaries(BattleSideEnum battleSide)
		{
			IEnumerable<GameEntity> enumerable = Mission.Current.Scene.FindEntitiesWithTagExpression("deployment_castle_boundary(_\\d+)*");
			List<ValueTuple<string, List<GameEntity>>> list = new List<ValueTuple<string, List<GameEntity>>>();
			foreach (GameEntity gameEntity in enumerable)
			{
				if (gameEntity.HasTag(battleSide.ToString()))
				{
					string[] tags = gameEntity.Tags;
					for (int i = 0; i < tags.Length; i++)
					{
						string tag = tags[i];
						if (tag.Contains("deployment_castle_boundary"))
						{
							ValueTuple<string, List<GameEntity>> valueTuple = list.FirstOrDefault(([TupleElementNames(new string[]
							{
								"tag",
								"boundaryEntities"
							})] ValueTuple<string, List<GameEntity>> tuple) => tuple.Item1.Equals(tag));
							if (valueTuple.Item1 == null)
							{
								valueTuple = new ValueTuple<string, List<GameEntity>>(tag, new List<GameEntity>());
								list.Add(valueTuple);
							}
							valueTuple.Item2.Add(gameEntity);
							break;
						}
					}
				}
			}
			MBList<ValueTuple<string, MBList<Vec2>, bool>> mblist = new MBList<ValueTuple<string, MBList<Vec2>, bool>>();
			foreach (ValueTuple<string, List<GameEntity>> valueTuple2 in list)
			{
				string item = valueTuple2.Item1;
				bool item2 = !valueTuple2.Item2.Any((GameEntity e) => e.HasTag("out"));
				MBList<Vec2> item3 = (from bp in valueTuple2.Item2
				select bp.GlobalPosition.AsVec2).ToMBList<Vec2>();
				MBSceneUtilities.RadialSortBoundary(ref item3);
				mblist.Add(new ValueTuple<string, MBList<Vec2>, bool>(item, item3, item2));
			}
			return mblist;
		}

		// Token: 0x0600221B RID: 8731 RVA: 0x0007822C File Offset: 0x0007642C
		public static void GetAxisAlignedBoundaryRectangle(List<Vec2> boundaryPoints, out Vec2 boundsMin, out Vec2 boundsMax)
		{
			boundsMin = new Vec2(float.MaxValue, float.MaxValue);
			boundsMax = new Vec2(float.MinValue, float.MinValue);
			for (int i = 0; i < boundaryPoints.Count; i++)
			{
				Vec2 vec = boundaryPoints[i];
				if (vec.x < boundsMin.X)
				{
					boundsMin.x = vec.x;
				}
				if (vec.y < boundsMin.Y)
				{
					boundsMin.y = vec.y;
				}
				if (vec.x > boundsMax.X)
				{
					boundsMax.x = vec.x;
				}
				if (vec.y > boundsMax.Y)
				{
					boundsMax.y = vec.y;
				}
			}
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x000782E4 File Offset: 0x000764E4
		public static void FindConvexHull(ref MBList<Vec2> boundary)
		{
			Vec2[] array = boundary.ToArray();
			int num = 0;
			MBAPI.IMBMission.FindConvexHull(array, boundary.Count, ref num);
			boundary = array.ToMBList<Vec2>();
			boundary.RemoveRange(num, boundary.Count - num);
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x00078328 File Offset: 0x00076528
		public static void RadialSortBoundary(ref MBList<Vec2> boundary)
		{
			MBSceneUtilities.<>c__DisplayClass18_0 CS$<>8__locals1 = new MBSceneUtilities.<>c__DisplayClass18_0();
			if (boundary.Count == 0)
			{
				return;
			}
			CS$<>8__locals1.boundaryCenter = Vec2.Zero;
			foreach (Vec2 v in boundary)
			{
				CS$<>8__locals1.boundaryCenter += v;
			}
			MBSceneUtilities.<>c__DisplayClass18_0 CS$<>8__locals2 = CS$<>8__locals1;
			CS$<>8__locals2.boundaryCenter.x = CS$<>8__locals2.boundaryCenter.x / (float)boundary.Count;
			MBSceneUtilities.<>c__DisplayClass18_0 CS$<>8__locals3 = CS$<>8__locals1;
			CS$<>8__locals3.boundaryCenter.y = CS$<>8__locals3.boundaryCenter.y / (float)boundary.Count;
			boundary = (from b in boundary
			orderby (b - CS$<>8__locals1.boundaryCenter).RotationInRadians
			select b).ToMBList<Vec2>();
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x000783E8 File Offset: 0x000765E8
		public static void RadialSortBoundary(ref MBList<Vec3> boundary)
		{
			MBSceneUtilities.<>c__DisplayClass19_0 CS$<>8__locals1 = new MBSceneUtilities.<>c__DisplayClass19_0();
			if (boundary.Count == 0)
			{
				return;
			}
			CS$<>8__locals1.boundaryCenter = Vec2.Zero;
			foreach (Vec3 vec in boundary)
			{
				CS$<>8__locals1.boundaryCenter += vec.AsVec2;
			}
			MBSceneUtilities.<>c__DisplayClass19_0 CS$<>8__locals2 = CS$<>8__locals1;
			CS$<>8__locals2.boundaryCenter.x = CS$<>8__locals2.boundaryCenter.x / (float)boundary.Count;
			MBSceneUtilities.<>c__DisplayClass19_0 CS$<>8__locals3 = CS$<>8__locals1;
			CS$<>8__locals3.boundaryCenter.y = CS$<>8__locals3.boundaryCenter.y / (float)boundary.Count;
			boundary = (from b in boundary
			orderby (b.AsVec2 - CS$<>8__locals1.boundaryCenter).RotationInRadians
			select b).ToMBList<Vec3>();
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x000784AC File Offset: 0x000766AC
		public static bool IsConvexAndRadiallySorted(MBList<Vec2> boundary)
		{
			int count = boundary.Count;
			if (count < 3)
			{
				return false;
			}
			Vec2 vec = new Vec2(0f, 0f);
			foreach (Vec2 v in boundary)
			{
				vec += v;
			}
			vec /= (float)count;
			Vec2 vec2 = (boundary[0] - vec).Normalized();
			vec2.RotateCCW(-0.001f);
			Vec2 vec3 = vec2;
			for (int i = 0; i < count; i++)
			{
				Vec2 vec4 = boundary[i];
				vec2 = (vec4 - vec).Normalized();
				if (vec3.AngleBetween(vec2) <= 0f)
				{
					return false;
				}
				vec3 = vec2;
				Vec2 v2 = boundary[(i + 1) % count];
				Vec2 v3 = boundary[(i + 2) % count];
				Vec2 vec5 = v2 - vec4;
				Vec2 vec6 = v3 - vec4;
				if (Vec2.Determinant(vec5, vec6) < 0f)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x000785CC File Offset: 0x000767CC
		public static bool IsPointInsideBoundaries(in Vec2 point, MBList<Vec2> boundaries, float acceptanceThreshold = 0.05f)
		{
			if (boundaries.Count <= 2)
			{
				return false;
			}
			acceptanceThreshold = MathF.Max(0f, acceptanceThreshold);
			bool result = true;
			for (int i = 0; i < boundaries.Count; i++)
			{
				Vec2 v = boundaries[i];
				Vec2 vec = boundaries[(i + 1) % boundaries.Count] - v;
				Vec2 vec2 = point - v;
				if (vec.x * vec2.y - vec.y * vec2.x < 0f)
				{
					vec.Normalize();
					Vec2 v2 = vec2.DotProduct(vec) * vec;
					if ((vec2 - v2).LengthSquared > acceptanceThreshold * acceptanceThreshold)
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x00078690 File Offset: 0x00076890
		public static float FindClosestPointToBoundaries(in Vec2 position, MBList<Vec2> boundaries, out Vec2 closestPoint)
		{
			closestPoint = position;
			float num = float.MaxValue;
			for (int i = 0; i < boundaries.Count; i++)
			{
				Vec2 vec = boundaries[i];
				Vec2 vec2 = boundaries[(i + 1) % boundaries.Count];
				Vec2 closestPointOnLineSegmentToPoint = MBMath.GetClosestPointOnLineSegmentToPoint(vec, vec2, position);
				Vec2 vec3 = position;
				float num2 = vec3.DistanceSquared(closestPointOnLineSegmentToPoint);
				if (num2 <= num)
				{
					num = num2;
					closestPoint = closestPointOnLineSegmentToPoint;
				}
			}
			return MathF.Sqrt(num);
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x00078710 File Offset: 0x00076910
		public static float FindClosestPointToBoundariesReturnDistanceSquared(in Vec2 position, MBList<Vec2> boundaries, out Vec2 closestPoint, out bool isPositionInsideBoundaries)
		{
			closestPoint = position;
			float num = float.MaxValue;
			for (int i = 0; i < boundaries.Count; i++)
			{
				Vec2 vec = boundaries[i];
				Vec2 vec2 = boundaries[(i + 1) % boundaries.Count];
				Vec2 closestPointOnLineSegmentToPoint = MBMath.GetClosestPointOnLineSegmentToPoint(vec, vec2, position);
				Vec2 vec3 = position;
				float num2 = vec3.DistanceSquared(closestPointOnLineSegmentToPoint);
				if (num2 <= num)
				{
					num = num2;
					closestPoint = closestPointOnLineSegmentToPoint;
				}
			}
			isPositionInsideBoundaries = MBSceneUtilities.IsPointInsideBoundaries(position, boundaries, 0.05f);
			return MathF.Sqrt(num);
		}

		// Token: 0x04000D25 RID: 3365
		public const int MaxNumberOfSpawnPaths = 32;

		// Token: 0x04000D26 RID: 3366
		public const string SpawnPathPrefix = "spawn_path_";

		// Token: 0x04000D27 RID: 3367
		public const string SoftBorderVertexTag = "walk_area_vertex";

		// Token: 0x04000D28 RID: 3368
		public const string HardBorderVertexTag = "walk_area_vertex_hard";

		// Token: 0x04000D29 RID: 3369
		public const string SoftBoundaryName = "walk_area";

		// Token: 0x04000D2A RID: 3370
		public const string SceneBoundaryName = "scene_boundary";

		// Token: 0x04000D2B RID: 3371
		public const float SceneToHardBoundaryMargin = 100f;

		// Token: 0x04000D2C RID: 3372
		public const string DefenderDeploymentReferencePositionTag = "defender_infantry";

		// Token: 0x04000D2D RID: 3373
		public const string AttackerDeploymentReferencePositionTag = "attacker_infantry";

		// Token: 0x04000D2E RID: 3374
		private const string DeploymentBoundaryTag = "deployment_castle_boundary";

		// Token: 0x04000D2F RID: 3375
		private const string DeploymentBoundaryTagExpression = "deployment_castle_boundary(_\\d+)*";
	}
}
