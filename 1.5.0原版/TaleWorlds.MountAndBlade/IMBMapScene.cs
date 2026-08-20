using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001BC RID: 444
	[ScriptingInterfaceBase]
	internal interface IMBMapScene
	{
		// Token: 0x06001930 RID: 6448
		[EngineMethod("get_accessible_point_near_position", false, null, false)]
		Vec3 GetAccessiblePointNearPosition(UIntPtr scenePointer, Vec2 position, bool isRegionMap0, float radius);

		// Token: 0x06001931 RID: 6449
		[EngineMethod("get_nearest_nav_mesh_face_center_position_for_position", false, null, false)]
		Vec2 GetNearestFaceCenterPositionForPosition(UIntPtr scenePointer, Vec3 position, bool isRegionMap0, int[] excludedFaceIds, int excludedFaceIdCount, float heightLimit);

		// Token: 0x06001932 RID: 6450
		[EngineMethod("get_nearest_nav_mesh_face_center_position_between_regions_using_path", false, null, false)]
		Vec2 GetNearestFaceCenterForPositionWithPath(UIntPtr scenePointer, int startFaceIndex, bool targetRegionMap0, float distMax, int[] excludedFaceIds, int excludedFaceIdCount);

		// Token: 0x06001933 RID: 6451
		[EngineMethod("remove_zero_corner_bodies", false, null, false)]
		void RemoveZeroCornerBodies(UIntPtr scenePointer);

		// Token: 0x06001934 RID: 6452
		[EngineMethod("load_atmosphere_data", false, null, false)]
		void LoadAtmosphereData(UIntPtr scenePointer);

		// Token: 0x06001935 RID: 6453
		[EngineMethod("tick_step_sound", false, null, false)]
		void TickStepSound(UIntPtr scenePointer, UIntPtr visualsPointer, int faceIndexTerrainType, TerrainTypeSoundSlot soundType, int partySize);

		// Token: 0x06001936 RID: 6454
		[EngineMethod("tick_ambient_sounds", false, null, false)]
		void TickAmbientSounds(UIntPtr scenePointer, int terrainType);

		// Token: 0x06001937 RID: 6455
		[EngineMethod("tick_visuals", false, null, false)]
		void TickVisuals(UIntPtr scenePointer, float tod, UIntPtr[] ticked_map_meshes, int tickedMapMeshesCount);

		// Token: 0x06001938 RID: 6456
		[EngineMethod("validate_terrain_sound_ids", false, null, false)]
		void ValidateTerrainSoundIds();

		// Token: 0x06001939 RID: 6457
		[EngineMethod("set_political_color", false, null, false)]
		void SetPoliticalColor(UIntPtr scenePointer, string value);

		// Token: 0x0600193A RID: 6458
		[EngineMethod("set_frame_for_atmosphere", false, null, false)]
		void SetFrameForAtmosphere(UIntPtr scenePointer, float tod, float cameraElevation, bool forceLoadTextures);

		// Token: 0x0600193B RID: 6459
		[EngineMethod("get_color_grade_grid_data", false, null, false)]
		void GetColorGradeGridData(UIntPtr scenePointer, byte[] snowData, string textureName);

		// Token: 0x0600193C RID: 6460
		[EngineMethod("get_battle_scene_index_map_resolution", false, null, false)]
		void GetBattleSceneIndexMapResolution(UIntPtr scenePointer, ref int width, ref int height);

		// Token: 0x0600193D RID: 6461
		[EngineMethod("get_battle_scene_index_map", false, null, false)]
		void GetBattleSceneIndexMap(UIntPtr scenePointer, byte[] indexData);

		// Token: 0x0600193E RID: 6462
		[EngineMethod("set_terrain_dynamic_params", false, null, false)]
		void SetTerrainDynamicParams(UIntPtr scenePointer, Vec3 dynamic_params);

		// Token: 0x0600193F RID: 6463
		[EngineMethod("set_season_time_factor", false, null, false)]
		void SetSeasonTimeFactor(UIntPtr scenePointer, float seasonTimeFactor);

		// Token: 0x06001940 RID: 6464
		[EngineMethod("get_season_time_factor", false, null, false)]
		float GetSeasonTimeFactor(UIntPtr scenePointer);

		// Token: 0x06001941 RID: 6465
		[EngineMethod("get_mouse_visible", false, null, false)]
		bool GetMouseVisible();

		// Token: 0x06001942 RID: 6466
		[EngineMethod("send_mouse_key_down_event", false, null, false)]
		void SendMouseKeyEvent(int keyId, bool isDown);

		// Token: 0x06001943 RID: 6467
		[EngineMethod("set_mouse_visible", false, null, false)]
		void SetMouseVisible(bool value);

		// Token: 0x06001944 RID: 6468
		[EngineMethod("set_mouse_pos", false, null, false)]
		void SetMousePos(int posX, int posY);
	}
}
