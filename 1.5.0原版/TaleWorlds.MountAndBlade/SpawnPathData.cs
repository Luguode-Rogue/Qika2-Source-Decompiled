using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200021B RID: 539
	public class SpawnPathData
	{
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001F88 RID: 8072 RVA: 0x0006D439 File Offset: 0x0006B639
		public bool IsValid
		{
			get
			{
				return this.Scene != null && this.Path != null && this.Path.NumberOfPoints > 1;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x0006D467 File Offset: 0x0006B667
		public int FreeSegmentCount
		{
			get
			{
				return this._freeSegments.Count;
			}
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x0006D474 File Offset: 0x0006B674
		public SpawnPathData Invert()
		{
			float a = this.PathLength - this.PivotOffset;
			return new SpawnPathData(this.Scene, this.Path, MathF.Max(a, 0f), !this.IsInverted, this.SnapType);
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x0006D4BC File Offset: 0x0006B6BC
		public void ClampPathOffset(ref float relativePathOffset)
		{
			float num = MathF.Clamp(this.PivotOffset + relativePathOffset, 0f, this.PathLength) - this.PivotOffset;
			relativePathOffset = num;
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0006D4F0 File Offset: 0x0006B6F0
		public float ConvertPointToRelativePathOffset(int pointIndex)
		{
			float num = 0f;
			for (int i = 0; i < pointIndex; i++)
			{
				num += this.Path.GetArcLength(i);
			}
			num = MathF.Clamp(num, 0f, this.PathLength);
			num = (this.IsInverted ? (this.PathLength - num) : num);
			return num - this.PivotOffset;
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0006D54C File Offset: 0x0006B74C
		public float ConvertRelativePathOffsetToPathDistance(float relativePathOffset)
		{
			float num = MathF.Clamp(this.PivotOffset + relativePathOffset, 0f, this.PathLength);
			return this.IsInverted ? (this.PathLength - num) : num;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0006D588 File Offset: 0x0006B788
		public int GetNodeIndexAtPathDistance(float pathDistance)
		{
			int result = this.Path.NumberOfPoints - 2;
			float num = 0f;
			for (int i = 0; i < this.Path.NumberOfPoints - 1; i++)
			{
				float arcLength = this.Path.GetArcLength(i);
				if (pathDistance >= num && pathDistance < num + arcLength)
				{
					result = i;
					break;
				}
				num += arcLength;
			}
			return result;
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x0006D5E1 File Offset: 0x0006B7E1
		public float GetBaseOffset()
		{
			if (this.IsInverted)
			{
				return this.PivotOffset - this.PathLength + 1f;
			}
			return -this.PivotOffset + 1f;
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0006D60C File Offset: 0x0006B80C
		public bool IsPathOffsetValid(float relativePathOffset)
		{
			float pathDistance = this.ConvertRelativePathOffsetToPathDistance(relativePathOffset);
			int nodeIndexAtPathDistance = this.GetNodeIndexAtPathDistance(pathDistance);
			int nodeIndex = nodeIndexAtPathDistance + 1;
			return this.Path.HasValidAlphaAtPathPoint(nodeIndexAtPathDistance, 0.5f) || this.Path.HasValidAlphaAtPathPoint(nodeIndex, 0.5f);
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x0006D654 File Offset: 0x0006B854
		public float GetOffsetOverflow(float relativePathOffset)
		{
			float num = this.PivotOffset + relativePathOffset;
			if (num < 0f)
			{
				return num;
			}
			if (num > this.PathLength)
			{
				return num - this.PathLength;
			}
			return 0f;
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x0006D68C File Offset: 0x0006B88C
		public MatrixFrame GetSpawnFrame(float relativePathOffset, bool searchNearestValidFrame = false, SpawnPathData.SearchDirection searchDirection = SpawnPathData.SearchDirection.Backward)
		{
			MatrixFrame matrixFrame = MatrixFrame.Identity;
			float distance = this.ConvertRelativePathOffsetToPathDistance(relativePathOffset);
			if (searchNearestValidFrame)
			{
				bool flag = searchDirection == SpawnPathData.SearchDirection.Forward;
				flag = (this.IsInverted ? (!flag) : flag);
				matrixFrame = this.Path.GetNearestFrameWithValidAlphaForDistance(distance, flag, 0.5f);
			}
			else
			{
				matrixFrame = this.Path.GetFrameForDistance(distance);
			}
			matrixFrame.rotation.f = (this.IsInverted ? (-matrixFrame.rotation.f) : matrixFrame.rotation.f);
			matrixFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			if (this.SnapType != SpawnPathData.SnapMethod.DontSnap)
			{
				if (this.SnapType == SpawnPathData.SnapMethod.SnapToTerrain)
				{
					matrixFrame.origin.z = this.Scene.GetTerrainHeight(matrixFrame.origin.AsVec2, true);
				}
				else if (this.SnapType == SpawnPathData.SnapMethod.SnapToWaterLevel)
				{
					matrixFrame.origin.z = this.Scene.GetWaterLevel();
				}
			}
			return matrixFrame;
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x0006D77C File Offset: 0x0006B97C
		public MatrixFrame GetCenterFrame()
		{
			float distance = this.PathLength * 0.5f;
			return this.Path.GetFrameForDistance(distance);
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x0006D7A4 File Offset: 0x0006B9A4
		public void GetSpawnPathFrameFacingTarget(float basePathOffset, float targetPathOffset, bool useTangentDirection, out Vec2 spawnPathPosition, out Vec2 spawnPathDirection, bool decideDirectionDynamically = false, float dynamicDistancePercentage = 0.2f)
		{
			this.ClampPathOffset(ref basePathOffset);
			this.ClampPathOffset(ref targetPathOffset);
			MatrixFrame spawnFrame = this.GetSpawnFrame(basePathOffset, false, SpawnPathData.SearchDirection.Backward);
			float epsilon = 0.01f;
			spawnPathPosition = spawnFrame.origin.AsVec2;
			if (MBMath.ApproximatelyEquals(basePathOffset, targetPathOffset, epsilon))
			{
				if (MBMath.ApproximatelyEquals(basePathOffset, 0f, epsilon))
				{
					spawnPathDirection = this.GetSpawnFrame(0f, false, SpawnPathData.SearchDirection.Backward).rotation.f.AsVec2.Normalized();
					return;
				}
				if (useTangentDirection)
				{
					spawnPathDirection = this.GetSpawnPathTangentDirection(basePathOffset, spawnFrame, 0f);
					return;
				}
				spawnPathDirection = (this.GetSpawnFrame(0f, false, SpawnPathData.SearchDirection.Backward).origin.AsVec2 - spawnPathPosition).Normalized();
				return;
			}
			else
			{
				MatrixFrame spawnFrame2 = this.GetSpawnFrame(targetPathOffset, false, SpawnPathData.SearchDirection.Backward);
				if (decideDirectionDynamically)
				{
					WorldPosition worldPosition = new WorldPosition(this.Scene, spawnFrame.origin);
					WorldPosition worldPosition2 = new WorldPosition(this.Scene, spawnFrame2.origin);
					float num;
					if (this.Scene.GetPathDistanceBetweenPositions(ref worldPosition, ref worldPosition2, 0.1f, out num))
					{
						float length = (spawnFrame2.origin - spawnFrame.origin).Length;
						useTangentDirection = (num >= length * (1f + dynamicDistancePercentage));
					}
				}
				if (useTangentDirection)
				{
					spawnPathDirection = this.GetSpawnPathTangentDirection(basePathOffset, spawnFrame, targetPathOffset);
					return;
				}
				spawnPathDirection = (spawnFrame2.origin.AsVec2 - spawnPathPosition).Normalized();
				return;
			}
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x0006D93C File Offset: 0x0006BB3C
		private Vec2 GetSpawnPathTangentDirection(float onPathOffset, in MatrixFrame onPathFrame, float referenceOffset)
		{
			Vec3 vec = onPathFrame.origin;
			Vec2 asVec = vec.AsVec2;
			if (MBMath.ApproximatelyEquals(onPathOffset, referenceOffset, 1E-05f))
			{
				vec = onPathFrame.rotation.f;
				return vec.AsVec2.Normalized();
			}
			int num = (onPathOffset > referenceOffset) ? -1 : 1;
			float relativePathOffset = onPathOffset + (float)num * 1f;
			this.ClampPathOffset(ref relativePathOffset);
			Vec2 vec2 = this.GetSpawnFrame(relativePathOffset, false, SpawnPathData.SearchDirection.Backward).origin.AsVec2 - asVec;
			Vec2 result;
			if (vec2.LengthSquared < 1E-06f)
			{
				float f = (float)num;
				vec = onPathFrame.rotation.f;
				result = f * vec.AsVec2.Normalized();
			}
			else
			{
				result = vec2.Normalized();
			}
			return result;
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x0006DA00 File Offset: 0x0006BC00
		private SpawnPathData(Scene scene, Path path, float pivotOffset, bool isInverted = false, SpawnPathData.SnapMethod snapType = SpawnPathData.SnapMethod.DontSnap)
		{
			this.Scene = scene;
			this.Path = path;
			this.PathLength = this.Path.GetTotalLength();
			this.PivotOffset = MathF.Clamp(pivotOffset, 1f, this.PathLength - 1f);
			this.IsInverted = isInverted;
			this.SnapType = snapType;
			this.BuildFreeSegments();
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x0006DA70 File Offset: 0x0006BC70
		private void BuildFreeSegments()
		{
			if (this.IsValid)
			{
				int numberOfPoints = this.Path.NumberOfPoints;
				float[] array = new float[numberOfPoints];
				for (int i = 0; i < numberOfPoints; i++)
				{
					array[i] = this.ConvertPointToRelativePathOffset(i);
				}
				bool flag = false;
				float num = 0f;
				float num2 = 0f;
				int num3 = 0;
				int num4 = numberOfPoints - 1;
				int num5 = 1;
				if (this.IsInverted)
				{
					num3 = numberOfPoints - 1;
					num4 = 0;
					num5 = -1;
				}
				for (int num6 = num3; num6 != num4; num6 += num5)
				{
					int num7 = num6 + num5;
					bool flag2 = this.Path.HasValidAlphaAtPathPoint(num6, 0.5f) || this.Path.HasValidAlphaAtPathPoint(num7, 0.5f);
					float num8 = array[num6];
					float num9 = array[num7];
					if (!flag2)
					{
						if (flag)
						{
							float num10 = num + 0.001f;
							float num11 = num2 - 0.001f;
							if (num11 > num10)
							{
								this.ClampPathOffset(ref num10);
								this.ClampPathOffset(ref num11);
								this._freeSegments.Add(new ValueTuple<float, float>(num10, num11));
							}
							flag = false;
						}
					}
					else if (!flag)
					{
						num = num8;
						num2 = num9;
						flag = true;
					}
					else
					{
						num2 = num9;
					}
				}
				if (flag)
				{
					float num12 = num + 0.001f;
					float num13 = num2 - 0.001f;
					if (num13 > num12)
					{
						this.ClampPathOffset(ref num12);
						this.ClampPathOffset(ref num13);
						if (num13 > num12)
						{
							this._freeSegments.Add(new ValueTuple<float, float>(num12, num13));
						}
					}
				}
			}
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x0006DBD7 File Offset: 0x0006BDD7
		public static SpawnPathData Create(Scene scene, Path path, float pivotOffset, bool isInverted = false, SpawnPathData.SnapMethod snapType = SpawnPathData.SnapMethod.DontSnap)
		{
			return new SpawnPathData(scene, path, pivotOffset, isInverted, snapType);
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x0006DBE4 File Offset: 0x0006BDE4
		[return: TupleElementNames(new string[]
		{
			"startOffset",
			"endOffset"
		})]
		internal ValueTuple<float, float> GetFreeSegment(int segmentIndex)
		{
			return this._freeSegments[segmentIndex];
		}

		// Token: 0x04000AC3 RID: 2755
		public const float MinimumSpawnPathOffset = 1f;

		// Token: 0x04000AC4 RID: 2756
		public readonly Scene Scene;

		// Token: 0x04000AC5 RID: 2757
		public readonly Path Path;

		// Token: 0x04000AC6 RID: 2758
		public readonly bool IsInverted;

		// Token: 0x04000AC7 RID: 2759
		public readonly float PivotOffset;

		// Token: 0x04000AC8 RID: 2760
		public readonly float PathLength;

		// Token: 0x04000AC9 RID: 2761
		public readonly SpawnPathData.SnapMethod SnapType;

		// Token: 0x04000ACA RID: 2762
		[TupleElementNames(new string[]
		{
			"startOffset",
			"endOffset"
		})]
		private readonly MBList<ValueTuple<float, float>> _freeSegments = new MBList<ValueTuple<float, float>>();

		// Token: 0x02000524 RID: 1316
		public enum SnapMethod
		{
			// Token: 0x04001D53 RID: 7507
			DontSnap,
			// Token: 0x04001D54 RID: 7508
			SnapToTerrain,
			// Token: 0x04001D55 RID: 7509
			SnapToWaterLevel
		}

		// Token: 0x02000525 RID: 1317
		public enum SearchDirection
		{
			// Token: 0x04001D57 RID: 7511
			Forward,
			// Token: 0x04001D58 RID: 7512
			Backward
		}
	}
}
