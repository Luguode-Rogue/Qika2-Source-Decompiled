using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001CF RID: 463
	public static class MBMapScene
	{
		// Token: 0x06001BEA RID: 7146 RVA: 0x00060FCF File Offset: 0x0005F1CF
		public static Vec2 GetNearestFaceCenterForPosition(Scene mapScene, Vec2 position, bool isRegionMap0, int[] excludedFaceIds)
		{
			return MBAPI.IMBMapScene.GetNearestFaceCenterPositionForPosition(mapScene.Pointer, position.ToVec3(0f), isRegionMap0, excludedFaceIds, excludedFaceIds.Length, float.MaxValue);
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x00060FF7 File Offset: 0x0005F1F7
		public static Vec2 GetNearestFaceCenterForPositionWithPath(Scene mapScene, PathFaceRecord pathFaceRecord, bool targetRegionMap0, float maxDist, int[] excludedFaceIds)
		{
			return MBAPI.IMBMapScene.GetNearestFaceCenterForPositionWithPath(mapScene.Pointer, pathFaceRecord.FaceIndex, targetRegionMap0, maxDist, excludedFaceIds, excludedFaceIds.Length);
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x00061018 File Offset: 0x0005F218
		public static Vec2 GetAccessiblePointNearPosition(Scene mapScene, Vec2 position, bool isRegionMap1, float radius)
		{
			return MBAPI.IMBMapScene.GetAccessiblePointNearPosition(mapScene.Pointer, position, isRegionMap1, radius).AsVec2;
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x00061040 File Offset: 0x0005F240
		public static void RemoveZeroCornerBodies(Scene mapScene)
		{
			MBAPI.IMBMapScene.RemoveZeroCornerBodies(mapScene.Pointer);
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x00061052 File Offset: 0x0005F252
		public static void LoadAtmosphereData(Scene mapScene)
		{
			MBAPI.IMBMapScene.LoadAtmosphereData(mapScene.Pointer);
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x00061064 File Offset: 0x0005F264
		public static void TickStepSound(Scene mapScene, MBAgentVisuals visuals, int terrainType, TerrainTypeSoundSlot soundType, int partySize)
		{
			MBAPI.IMBMapScene.TickStepSound(mapScene.Pointer, visuals.Pointer, terrainType, soundType, partySize);
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x00061080 File Offset: 0x0005F280
		public static void TickAmbientSounds(Scene mapScene, int terrainType)
		{
			MBAPI.IMBMapScene.TickAmbientSounds(mapScene.Pointer, terrainType);
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x00061093 File Offset: 0x0005F293
		public static bool GetMouseVisible()
		{
			return MBAPI.IMBMapScene.GetMouseVisible();
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0006109F File Offset: 0x0005F29F
		public static bool GetApplyRainColorGrade()
		{
			return MBMapScene.ApplyRainColorGrade;
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x000610A6 File Offset: 0x0005F2A6
		public static void SendMouseKeyEvent(int mouseKeyId, bool isDown)
		{
			MBAPI.IMBMapScene.SendMouseKeyEvent(mouseKeyId, isDown);
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x000610B4 File Offset: 0x0005F2B4
		public static void SetMousePos(int posX, int posY)
		{
			MBAPI.IMBMapScene.SetMousePos(posX, posY);
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x000610C4 File Offset: 0x0005F2C4
		public static void TickVisuals(Scene mapScene, float tod, Mesh[] tickedMapMeshes)
		{
			for (int i = 0; i < tickedMapMeshes.Length; i++)
			{
				MBMapScene._tickedMapMeshesCachedArray[i] = tickedMapMeshes[i].Pointer;
			}
			MBAPI.IMBMapScene.TickVisuals(mapScene.Pointer, tod, MBMapScene._tickedMapMeshesCachedArray, tickedMapMeshes.Length);
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x00061107 File Offset: 0x0005F307
		public static void ValidateTerrainSoundIds()
		{
			MBAPI.IMBMapScene.ValidateTerrainSoundIds();
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x00061113 File Offset: 0x0005F313
		public static void GetGlobalIlluminationOfString(Scene mapScene, string value)
		{
			MBAPI.IMBMapScene.SetPoliticalColor(mapScene.Pointer, value);
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x00061126 File Offset: 0x0005F326
		public static void GetColorGradeGridData(Scene mapScene, byte[] gridData, string textureName)
		{
			MBAPI.IMBMapScene.GetColorGradeGridData(mapScene.Pointer, gridData, textureName);
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x0006113C File Offset: 0x0005F33C
		public static void GetBattleSceneIndexMap(Scene mapScene, ref byte[] indexData, ref int width, ref int height)
		{
			MBAPI.IMBMapScene.GetBattleSceneIndexMapResolution(mapScene.Pointer, ref width, ref height);
			int num = width * height * 2;
			if (indexData == null || indexData.Length != num)
			{
				indexData = new byte[num];
			}
			MBAPI.IMBMapScene.GetBattleSceneIndexMap(mapScene.Pointer, indexData);
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00061188 File Offset: 0x0005F388
		public static void SetFrameForAtmosphere(Scene mapScene, float tod, float cameraElevation, bool forceLoadTextures)
		{
			MBAPI.IMBMapScene.SetFrameForAtmosphere(mapScene.Pointer, tod, cameraElevation, forceLoadTextures);
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0006119D File Offset: 0x0005F39D
		public static void SetTerrainDynamicParams(Scene mapScene, Vec3 dynamic_params)
		{
			MBAPI.IMBMapScene.SetTerrainDynamicParams(mapScene.Pointer, dynamic_params);
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x000611B0 File Offset: 0x0005F3B0
		public static void SetSeasonTimeFactor(Scene mapScene, float seasonTimeFactor)
		{
			MBAPI.IMBMapScene.SetSeasonTimeFactor(mapScene.Pointer, seasonTimeFactor);
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000611C3 File Offset: 0x0005F3C3
		public static float GetSeasonTimeFactor(Scene mapScene)
		{
			return MBAPI.IMBMapScene.GetSeasonTimeFactor(mapScene.Pointer);
		}

		// Token: 0x04000926 RID: 2342
		public static bool ApplyRainColorGrade;

		// Token: 0x04000927 RID: 2343
		private static UIntPtr[] _tickedMapMeshesCachedArray = new UIntPtr[1024];
	}
}
