using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000210 RID: 528
	public class BattleSpawnPathSelector
	{
		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001EAC RID: 7852 RVA: 0x00069F52 File Offset: 0x00068152
		// (set) Token: 0x06001EAD RID: 7853 RVA: 0x00069F5A File Offset: 0x0006815A
		public bool IsInitialized { get; private set; }

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001EAE RID: 7854 RVA: 0x00069F63 File Offset: 0x00068163
		public Path InitialPath
		{
			get
			{
				return this._initialPath;
			}
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x00069F6B File Offset: 0x0006816B
		public BattleSpawnPathSelector(Mission mission)
		{
			this.IsInitialized = false;
			this._initialPath = null;
			this._mission = mission;
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x00069F88 File Offset: 0x00068188
		public void Initialize()
		{
			float num;
			float num2;
			bool flag;
			Path path = BattleSpawnPathSelector.FindBestInitialPath(this._mission, out num, out num2, out flag);
			if (path != null)
			{
				this._initialPath = path;
				this._battleSideSelectors = new BattleSideSpawnPathSelector[2];
				this._battleSideSelectors[0] = new BattleSideSpawnPathSelector(this._mission, path, num, flag);
				float initialPivotOffset = MathF.Clamp(num2 - num, 1f, num2 - 1f);
				this._battleSideSelectors[1] = new BattleSideSpawnPathSelector(this._mission, path, initialPivotOffset, !flag);
				this.IsInitialized = true;
				return;
			}
			this._initialPath = null;
			this.IsInitialized = false;
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x0006A020 File Offset: 0x00068220
		public bool HasPath(Path path)
		{
			if (!this.IsInitialized)
			{
				Debug.FailedAssert("BattleSpawnPathSelector must be initialized.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Deployment\\BattleSpawnPathSelector.cs", "HasPath", 68);
				return false;
			}
			BattleSideSpawnPathSelector battleSideSpawnPathSelector = this._battleSideSelectors[1];
			BattleSideSpawnPathSelector battleSideSpawnPathSelector2 = this._battleSideSelectors[0];
			return path != null && (this._initialPath.Pointer == path.Pointer || battleSideSpawnPathSelector.HasReinforcementPath(path) || battleSideSpawnPathSelector2.HasReinforcementPath(path));
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x0006A094 File Offset: 0x00068294
		public bool GetInitialPathDataOfSide(BattleSideEnum side, out SpawnPathData pathPathData)
		{
			if (!this.IsInitialized)
			{
				Debug.FailedAssert("BattleSpawnPathSelector must be initialized.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Deployment\\BattleSpawnPathSelector.cs", "GetInitialPathDataOfSide", 82);
				pathPathData = null;
				return false;
			}
			pathPathData = this._battleSideSelectors[(int)side].InitialSpawnPath;
			return pathPathData.IsValid;
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x0006A0CF File Offset: 0x000682CF
		[return: TupleElementNames(new string[]
		{
			"pathData",
			"startOffset"
		})]
		public MBReadOnlyList<ValueTuple<SpawnPathData, float>> GetReinforcementPathsDataOfSide(BattleSideEnum side)
		{
			if (!this.IsInitialized)
			{
				Debug.FailedAssert("BattleSpawnPathSelector must be initialized.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Deployment\\BattleSpawnPathSelector.cs", "GetReinforcementPathsDataOfSide", 96);
				return null;
			}
			return this._battleSideSelectors[(int)side].ReinforcementPaths;
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x0006A100 File Offset: 0x00068300
		public static Path FindBestInitialPath(Mission mission, out float pathPivotOffset, out float pathLength, out bool isPathInverted)
		{
			pathPivotOffset = 0f;
			isPathInverted = false;
			pathLength = 0f;
			MBList<Path> allSpawnPaths = MBSceneUtilities.GetAllSpawnPaths(mission.Scene);
			if (allSpawnPaths.IsEmpty<Path>())
			{
				return null;
			}
			int num = 2;
			foreach (Path path in allSpawnPaths)
			{
				num = MathF.Max(path.NumberOfPoints, num);
			}
			Path path2 = null;
			if (mission.HasSceneMapPatch())
			{
				Path path3 = null;
				bool flag = false;
				float num2 = float.MinValue;
				MatrixFrame[] array = new MatrixFrame[num];
				Vec3 vec;
				mission.GetPatchSceneEncounterPosition(out vec);
				Vec2 asVec = vec.AsVec2;
				Vec2 vec2;
				mission.GetPatchSceneEncounterDirection(out vec2);
				foreach (Path path4 in allSpawnPaths)
				{
					if (path4.NumberOfPoints > 1)
					{
						path4.GetPoints(array);
						float num3 = 0f;
						for (int i = 1; i < path4.NumberOfPoints; i++)
						{
							Vec2 asVec2 = array[i - 1].origin.AsVec2;
							Vec2 v = (array[i].origin.AsVec2 - asVec2).Normalized();
							float num4 = vec2.DotProduct(v);
							float num5 = 1000f / (1f + asVec2.Distance(asVec));
							num3 += num5 * num4;
						}
						num3 /= (float)(path4.NumberOfPoints - 1);
						bool flag2 = false;
						if (num3 < 0f)
						{
							num3 = -num3;
							flag2 = true;
						}
						if (num3 >= num2)
						{
							path3 = path4;
							num2 = num3;
							flag = flag2;
						}
					}
				}
				if (path3 != null)
				{
					path3.GetPoints(array);
					float num6 = array[0].origin.AsVec2.DistanceSquared(asVec);
					float value = 0f;
					float num7 = 0f;
					for (int j = 1; j < path3.NumberOfPoints; j++)
					{
						float num8 = array[j].origin.AsVec2.DistanceSquared(asVec);
						num7 += path3.GetArcLength(j - 1);
						if (num8 < num6)
						{
							num6 = num8;
							value = num7;
						}
					}
					path2 = path3;
					pathLength = path2.GetTotalLength();
					pathPivotOffset = MathF.Clamp(value, 1f, pathLength - 1f);
					isPathInverted = flag;
				}
			}
			else
			{
				Path randomElement = allSpawnPaths.GetRandomElement<Path>();
				if (randomElement.NumberOfPoints > 1)
				{
					path2 = randomElement;
					float num9 = 0.37f + MBRandom.RandomFloat * 0.26f;
					pathLength = path2.GetTotalLength();
					pathPivotOffset = MathF.Clamp(pathLength * num9, 1f, pathLength - 1f);
					isPathInverted = false;
				}
			}
			return path2;
		}

		// Token: 0x04000A86 RID: 2694
		private readonly Mission _mission;

		// Token: 0x04000A87 RID: 2695
		private Path _initialPath;

		// Token: 0x04000A88 RID: 2696
		private BattleSideSpawnPathSelector[] _battleSideSelectors;
	}
}
