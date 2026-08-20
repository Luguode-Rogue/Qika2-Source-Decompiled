using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001AC RID: 428
	[ScriptingInterfaceBase]
	internal interface IMBEditor
	{
		// Token: 0x06001813 RID: 6163
		[EngineMethod("is_edit_mode", false, null, false)]
		bool IsEditMode();

		// Token: 0x06001814 RID: 6164
		[EngineMethod("is_edit_mode_enabled", false, null, false)]
		bool IsEditModeEnabled();

		// Token: 0x06001815 RID: 6165
		[EngineMethod("update_scene_tree", false, null, false)]
		void UpdateSceneTree(bool do_next_frame);

		// Token: 0x06001816 RID: 6166
		[EngineMethod("is_entity_selected", false, null, false)]
		bool IsEntitySelected(UIntPtr entityId);

		// Token: 0x06001817 RID: 6167
		[EngineMethod("add_editor_warning", false, null, false)]
		void AddEditorWarning(string msg);

		// Token: 0x06001818 RID: 6168
		[EngineMethod("render_editor_mesh", false, null, false)]
		void RenderEditorMesh(UIntPtr metaMeshId, ref MatrixFrame frame);

		// Token: 0x06001819 RID: 6169
		[EngineMethod("apply_delta_to_editor_camera", false, null, false)]
		void ApplyDeltaToEditorCamera(in Vec3 delta);

		// Token: 0x0600181A RID: 6170
		[EngineMethod("enter_edit_mode", false, null, false)]
		void EnterEditMode(UIntPtr sceneWidgetPointer, ref MatrixFrame initialCameraFrame, float initialCameraElevation, float initialCameraBearing);

		// Token: 0x0600181B RID: 6171
		[EngineMethod("tick_edit_mode", false, null, false)]
		void TickEditMode(float dt);

		// Token: 0x0600181C RID: 6172
		[EngineMethod("leave_edit_mode", false, null, false)]
		void LeaveEditMode();

		// Token: 0x0600181D RID: 6173
		[EngineMethod("enter_edit_mission_mode", false, null, false)]
		void EnterEditMissionMode(UIntPtr missionPointer);

		// Token: 0x0600181E RID: 6174
		[EngineMethod("leave_edit_mission_mode", false, null, false)]
		void LeaveEditMissionMode();

		// Token: 0x0600181F RID: 6175
		[EngineMethod("activate_scene_editor_presentation", false, null, false)]
		void ActivateSceneEditorPresentation();

		// Token: 0x06001820 RID: 6176
		[EngineMethod("deactivate_scene_editor_presentation", false, null, false)]
		void DeactivateSceneEditorPresentation();

		// Token: 0x06001821 RID: 6177
		[EngineMethod("tick_scene_editor_presentation", false, null, false)]
		void TickSceneEditorPresentation(float dt);

		// Token: 0x06001822 RID: 6178
		[EngineMethod("get_editor_scene_view", false, null, false)]
		SceneView GetEditorSceneView();

		// Token: 0x06001823 RID: 6179
		[EngineMethod("helpers_enabled", false, null, false)]
		bool HelpersEnabled();

		// Token: 0x06001824 RID: 6180
		[EngineMethod("border_helpers_enabled", false, null, false)]
		bool BorderHelpersEnabled();

		// Token: 0x06001825 RID: 6181
		[EngineMethod("zoom_to_position", false, null, false)]
		void ZoomToPosition(Vec3 pos);

		// Token: 0x06001826 RID: 6182
		[EngineMethod("add_entity_warning", false, null, false)]
		void AddEntityWarning(UIntPtr entityId, string msg);

		// Token: 0x06001827 RID: 6183
		[EngineMethod("add_nav_mesh_warning", false, null, false)]
		void AddNavMeshWarning(UIntPtr sceneId, in PathFaceRecord record, string msg);

		// Token: 0x06001828 RID: 6184
		[EngineMethod("get_all_prefabs_and_child_with_tag", false, null, false)]
		string GetAllPrefabsAndChildWithTag(string tag);

		// Token: 0x06001829 RID: 6185
		[EngineMethod("set_upgrade_level_visibility", false, null, false)]
		void SetUpgradeLevelVisibility(string cumulated_string);

		// Token: 0x0600182A RID: 6186
		[EngineMethod("set_level_visibility", false, null, false)]
		void SetLevelVisibility(string cumulated_string);

		// Token: 0x0600182B RID: 6187
		[EngineMethod("toggle_enable_editor_physics", false, null, false)]
		void ToggleEnableEditorPhysics();

		// Token: 0x0600182C RID: 6188
		[EngineMethod("exit_edit_mode", false, null, false)]
		void ExitEditMode();

		// Token: 0x0600182D RID: 6189
		[EngineMethod("is_replay_manager_recording", false, null, false)]
		bool IsReplayManagerRecording();

		// Token: 0x0600182E RID: 6190
		[EngineMethod("is_replay_manager_rendering", false, null, false)]
		bool IsReplayManagerRendering();

		// Token: 0x0600182F RID: 6191
		[EngineMethod("is_replay_manager_replaying", false, null, false)]
		bool IsReplayManagerReplaying();
	}
}
