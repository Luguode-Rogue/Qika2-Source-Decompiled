using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200020F RID: 527
	public class BattleSideSpawnPathSelector
	{
		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x0006960D File Offset: 0x0006780D
		public SpawnPathData InitialSpawnPath
		{
			get
			{
				return this._initialSpawnPath;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x00069615 File Offset: 0x00067815
		[TupleElementNames(new string[]
		{
			"pathData",
			"startOffset"
		})]
		public MBReadOnlyList<ValueTuple<SpawnPathData, float>> ReinforcementPaths
		{
			[return: TupleElementNames(new string[]
			{
				"pathData",
				"startOffset"
			})]
			get
			{
				return this._reinforcementSpawnPaths;
			}
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x00069620 File Offset: 0x00067820
		public BattleSideSpawnPathSelector(Mission mission, Path initialPath, float initialPivotOffset, bool initialPathIsInverted)
		{
			this._mission = mission;
			this._pathSnapMethod = (mission.IsNavalBattle ? SpawnPathData.SnapMethod.SnapToWaterLevel : (mission.IsFieldBattle ? SpawnPathData.SnapMethod.SnapToTerrain : SpawnPathData.SnapMethod.DontSnap));
			this._initialSpawnPath = SpawnPathData.Create(this._mission.Scene, initialPath, initialPivotOffset, initialPathIsInverted, this._pathSnapMethod);
			this._reinforcementSpawnPaths = new MBList<ValueTuple<SpawnPathData, float>>();
			this._tempPathPoints = new MatrixFrame[200];
			this.FindReinforcementPaths();
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x000696A4 File Offset: 0x000678A4
		public bool HasReinforcementPath(Path path)
		{
			return path != null && this._reinforcementSpawnPaths.Exists(([TupleElementNames(new string[]
			{
				"pathData",
				"startOffset"
			})] ValueTuple<SpawnPathData, float> pdt) => pdt.Item1.Path.Pointer == path.Pointer);
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000696E8 File Offset: 0x000678E8
		private void FindReinforcementPaths()
		{
			this._reinforcementSpawnPaths.Clear();
			MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate> mblist = new MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate>();
			float pathLength = this._initialSpawnPath.PathLength;
			float pivotOffset = pathLength * 0.5f;
			float reinforcementOffset = -pathLength * 0.5f;
			BattleSideSpawnPathSelector.ReinforcementPathCandidate reinforcementPathCandidate = new BattleSideSpawnPathSelector.ReinforcementPathCandidate(0f, this._initialSpawnPath.Path, pivotOffset, reinforcementOffset, this._initialSpawnPath.IsInverted);
			mblist.Add(reinforcementPathCandidate);
			MBList<Path> allSpawnPaths = MBSceneUtilities.GetAllSpawnPaths(this._mission.Scene);
			if (allSpawnPaths.Count > 1)
			{
				this._initialSpawnPath.Path.GetPoints(this._tempPathPoints);
				Vec2 vec;
				Vec2 vec2;
				this.GetPathBaseFrameData(this._tempPathPoints, this._initialSpawnPath.Path.NumberOfPoints, this._initialSpawnPath.IsInverted, out vec, out vec2);
				Vec2 asVec = this._initialSpawnPath.GetCenterFrame().origin.AsVec2;
				MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate> mblist2 = new MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate>();
				MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate> mblist3 = new MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate>();
				foreach (Path path in allSpawnPaths)
				{
					if (!(path.Pointer == reinforcementPathCandidate.Path.Pointer))
					{
						path.GetPoints(this._tempPathPoints);
						float maxValue = float.MaxValue;
						float num = 0f;
						float reinforcementOffset2 = 0f;
						float num2 = path.GetTotalLength() * 0.5f;
						if (this.IsValidReinforcementCandidate(vec, asVec, path, this._tempPathPoints, num2, false, out maxValue, out num, out reinforcementOffset2))
						{
							if (num > 1E-05f)
							{
								mblist2.Add(new BattleSideSpawnPathSelector.ReinforcementPathCandidate(maxValue, path, num2, reinforcementOffset2, false));
							}
							else if (num < -1E-05f)
							{
								mblist3.Add(new BattleSideSpawnPathSelector.ReinforcementPathCandidate(maxValue, path, num2, reinforcementOffset2, false));
							}
						}
						if (this.IsValidReinforcementCandidate(vec, asVec, path, this._tempPathPoints, num2, true, out maxValue, out num, out reinforcementOffset2))
						{
							if (num > 0.001f)
							{
								mblist2.Add(new BattleSideSpawnPathSelector.ReinforcementPathCandidate(maxValue, path, num2, reinforcementOffset2, true));
							}
							else if (num < -0.001f)
							{
								mblist3.Add(new BattleSideSpawnPathSelector.ReinforcementPathCandidate(maxValue, path, num2, reinforcementOffset2, true));
							}
						}
					}
				}
				if (mblist2.Count > 0 || mblist3.Count > 0)
				{
					mblist2.Sort((BattleSideSpawnPathSelector.ReinforcementPathCandidate left, BattleSideSpawnPathSelector.ReinforcementPathCandidate right) => right.Cost.CompareTo(left.Cost));
					mblist3.Sort((BattleSideSpawnPathSelector.ReinforcementPathCandidate left, BattleSideSpawnPathSelector.ReinforcementPathCandidate right) => right.Cost.CompareTo(left.Cost));
					int num3 = 2;
					MBList<UIntPtr> mblist4 = new MBList<UIntPtr>();
					MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate>[] array = new MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate>[]
					{
						mblist2,
						mblist3
					};
					int num4 = 0;
					while (num3 > 0 && (mblist2.Count > 0 || mblist3.Count > 0))
					{
						MBList<BattleSideSpawnPathSelector.ReinforcementPathCandidate> mblist5 = array[num4];
						if (mblist5.Count > 0)
						{
							int index = mblist5.Count - 1;
							BattleSideSpawnPathSelector.ReinforcementPathCandidate reinforcementPathCandidate2 = mblist5[index];
							mblist5.RemoveAt(index);
							if (!mblist4.Contains(reinforcementPathCandidate2.Path.Pointer))
							{
								mblist.Add(reinforcementPathCandidate2);
								mblist4.Add(reinforcementPathCandidate2.Path.Pointer);
								num3--;
							}
						}
						num4 = (num4 + 1) % array.Length;
					}
				}
			}
			foreach (BattleSideSpawnPathSelector.ReinforcementPathCandidate reinforcementPathCandidate3 in mblist)
			{
				SpawnPathData item = SpawnPathData.Create(this._initialSpawnPath.Scene, reinforcementPathCandidate3.Path, reinforcementPathCandidate3.PivotOffset, reinforcementPathCandidate3.IsInverted, this._pathSnapMethod);
				this._reinforcementSpawnPaths.Add(new ValueTuple<SpawnPathData, float>(item, reinforcementPathCandidate3.ReinforcementOffset));
			}
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x00069AC4 File Offset: 0x00067CC4
		private void GetPathBaseFrameData(MatrixFrame[] pathPoints, int pathPointCount, bool isInverted, out Vec2 mainPathBasePosition, out Vec2 mainPathForward)
		{
			MatrixFrame matrixFrame;
			MatrixFrame matrixFrame2;
			if (isInverted)
			{
				matrixFrame = pathPoints[pathPointCount - 1];
				matrixFrame2 = pathPoints[pathPointCount - 2];
			}
			else
			{
				matrixFrame = pathPoints[0];
				matrixFrame2 = pathPoints[1];
			}
			mainPathForward = (matrixFrame2.origin - matrixFrame.origin).AsVec2.Normalized();
			mainPathBasePosition = matrixFrame.origin.AsVec2;
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x00069B38 File Offset: 0x00067D38
		private bool IsValidReinforcementCandidate(in Vec2 mainPathBasePosition, in Vec2 mainPathCenterPosition, Path candidatePath, MatrixFrame[] candidatePathPoints, float candidatePathPivotOffset, bool isCandidatePathInverted, out float cost, out float arcLength, out float reinforcementOffset)
		{
			cost = float.MaxValue;
			arcLength = 0f;
			reinforcementOffset = 0f;
			int numberOfPoints = candidatePath.NumberOfPoints;
			Vec2 v = mainPathCenterPosition;
			Vec2 vec = mainPathBasePosition - v;
			float length = vec.Length;
			float mainBaseAngle = MathF.Atan2(vec.y, vec.x);
			float totalLength = candidatePath.GetTotalLength();
			float b = isCandidatePathInverted ? (totalLength * 0.5f) : 0f;
			float b2 = isCandidatePathInverted ? totalLength : (totalLength * 0.5f);
			float num = 0f;
			float maxValue = float.MaxValue;
			float maxValue2 = float.MaxValue;
			float num2 = 0f;
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < numberOfPoints - 1; i++)
			{
				Vec2 asVec = candidatePathPoints[i].origin.AsVec2;
				Vec2 asVec2 = candidatePathPoints[i + 1].origin.AsVec2;
				float length2 = (asVec2 - asVec).Length;
				if (length2 > 0.001f)
				{
					float num3 = num;
					float num4 = num + length2;
					float num5 = MathF.Max(num3, b);
					float num6 = MathF.Min(num4, b2);
					if (num5 < num6)
					{
						float localStartT = (num5 - num3) / length2;
						float localEndT = (num6 - num3) / length2;
						this.EvaluateSegmentAgainstReferenceCircle(asVec, asVec2, length2, num3, localStartT, localEndT, v, length, mainBaseAngle, ref maxValue, ref maxValue2, ref num2, ref flag, ref flag2);
					}
					num = num4;
				}
			}
			float num7 = MathF.Abs(maxValue2);
			if (flag2 && maxValue <= 50f && num7 >= 40f && num7 <= 200f)
			{
				arcLength = maxValue2;
				cost = maxValue + num7 * 0.25f;
				if (flag)
				{
					cost += 5f;
				}
				reinforcementOffset = (isCandidatePathInverted ? (candidatePathPivotOffset - num2) : (num2 - candidatePathPivotOffset));
				return true;
			}
			return false;
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x00069D04 File Offset: 0x00067F04
		private void EvaluateSegmentAgainstReferenceCircle(in Vec2 segmentStart, in Vec2 segmentEnd, float segmentLength, float segmentStartOffset, float localStartT, float localEndT, in Vec2 circleCenter, float circleRadius, float mainBaseAngle, ref float bestDistanceToCircle, ref float bestArcLength, ref float bestOffset, ref bool bestPointIsInsideCircle, ref bool foundCandidate)
		{
			Vec2 vec = segmentEnd - segmentStart;
			float num = Vec2.DotProduct(vec, vec);
			if (num > 0.001f)
			{
				int num2 = 0;
				this._tempCandidatePointOffsetsOnSegment[num2++] = localStartT;
				this._tempCandidatePointOffsetsOnSegment[num2++] = localEndT;
				Vec2 vec2 = circleCenter - segmentStart;
				float num3 = Vec2.DotProduct(vec2, vec) / num;
				if (num3 >= localStartT && num3 <= localEndT)
				{
					this._tempCandidatePointOffsetsOnSegment[num2++] = num3;
				}
				Vec2 vec3 = -vec2;
				float num4 = num;
				float num5 = 2f * Vec2.DotProduct(vec3, vec);
				float num6 = Vec2.DotProduct(vec3, vec3) - circleRadius * circleRadius;
				float num7 = num5 * num5 - 4f * num4 * num6;
				if (num7 >= 0f)
				{
					float num8 = MathF.Sqrt(num7);
					float num9 = 1f / (2f * num4);
					float num10 = (-num5 - num8) * num9;
					float num11 = (-num5 + num8) * num9;
					if (num10 >= localStartT && num10 <= localEndT)
					{
						this._tempCandidatePointOffsetsOnSegment[num2++] = num10;
					}
					if (num11 >= localStartT && num11 <= localEndT)
					{
						this._tempCandidatePointOffsetsOnSegment[num2++] = num11;
					}
				}
				for (int i = 0; i < num2; i++)
				{
					float num12 = this._tempCandidatePointOffsetsOnSegment[i];
					Vec2 vec4 = segmentStart + vec * num12 - circleCenter;
					float length = vec4.Length;
					if (length > 0.001f)
					{
						float num13 = MathF.Abs(length - circleRadius);
						float toAngle = MathF.Atan2(vec4.y, vec4.x);
						float num14 = MBMath.GetSmallestDifferenceBetweenTwoAngles(mainBaseAngle, toAngle) * circleRadius;
						float num15 = MathF.Abs(num14);
						bool flag = length < circleRadius;
						bool flag2 = false;
						if (!foundCandidate)
						{
							flag2 = true;
						}
						else if (num13 < bestDistanceToCircle - 0.001f)
						{
							flag2 = true;
						}
						else if (MathF.Abs(num13 - bestDistanceToCircle) <= 0.001f)
						{
							float num16 = MathF.Abs(bestArcLength);
							if (num15 < num16 - 0.001f)
							{
								flag2 = true;
							}
							else if (MathF.Abs(num15 - num16) <= 0.001f && bestPointIsInsideCircle && !flag)
							{
								flag2 = true;
							}
						}
						if (flag2)
						{
							foundCandidate = true;
							bestDistanceToCircle = num13;
							bestArcLength = num14;
							bestOffset = segmentStartOffset + num12 * segmentLength;
							bestPointIsInsideCircle = flag;
						}
					}
				}
			}
		}

		// Token: 0x04000A7D RID: 2685
		public const int MaxNeighborCount = 2;

		// Token: 0x04000A7E RID: 2686
		private const int MaxPointsOnPath = 200;

		// Token: 0x04000A7F RID: 2687
		private readonly Mission _mission;

		// Token: 0x04000A80 RID: 2688
		private readonly SpawnPathData _initialSpawnPath;

		// Token: 0x04000A81 RID: 2689
		private readonly SpawnPathData.SnapMethod _pathSnapMethod;

		// Token: 0x04000A82 RID: 2690
		[TupleElementNames(new string[]
		{
			"pathData",
			"startOffset"
		})]
		private readonly MBList<ValueTuple<SpawnPathData, float>> _reinforcementSpawnPaths;

		// Token: 0x04000A83 RID: 2691
		private readonly MatrixFrame[] _tempPathPoints;

		// Token: 0x04000A84 RID: 2692
		private float[] _tempCandidatePointOffsetsOnSegment = new float[5];

		// Token: 0x0200051C RID: 1308
		private struct ReinforcementPathCandidate
		{
			// Token: 0x06003C5F RID: 15455 RVA: 0x000F24F8 File Offset: 0x000F06F8
			public ReinforcementPathCandidate(float cost, Path path, float pivotOffset, float reinforcementOffset, bool isInverted)
			{
				this.Cost = cost;
				this.Path = path;
				this.PivotOffset = pivotOffset;
				this.ReinforcementOffset = reinforcementOffset;
				this.IsInverted = isInverted;
			}

			// Token: 0x04001D44 RID: 7492
			public readonly float Cost;

			// Token: 0x04001D45 RID: 7493
			public readonly Path Path;

			// Token: 0x04001D46 RID: 7494
			public readonly float PivotOffset;

			// Token: 0x04001D47 RID: 7495
			public readonly float ReinforcementOffset;

			// Token: 0x04001D48 RID: 7496
			public readonly bool IsInverted;
		}
	}
}
