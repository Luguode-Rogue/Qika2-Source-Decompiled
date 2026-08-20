using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001C7 RID: 455
	public class MBEditor
	{
		// Token: 0x06001B8A RID: 7050 RVA: 0x000602E8 File Offset: 0x0005E4E8
		[MBCallback(null, false)]
		internal static void SetEditorScene(Scene scene)
		{
			if (MBEditor._editorScene != null)
			{
				if (MBEditor._agentRendererSceneController != null)
				{
					MBAgentRendererSceneController.DestructAgentRendererSceneController(MBEditor._editorScene, MBEditor._agentRendererSceneController, false);
				}
				MBEditor._editorScene.ClearAll();
			}
			MBEditor._editorScene = scene;
			MBEditor._agentRendererSceneController = MBAgentRendererSceneController.CreateNewAgentRendererSceneController(MBEditor._editorScene);
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x00060338 File Offset: 0x0005E538
		[MBCallback(null, false)]
		internal static void CloseEditorScene()
		{
			if (MBEditor._agentRendererSceneController != null)
			{
				MBAgentRendererSceneController.DestructAgentRendererSceneController(MBEditor._editorScene, MBEditor._agentRendererSceneController, false);
			}
			MBEditor._agentRendererSceneController = null;
			MBEditor._editorScene = null;
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x0006035D File Offset: 0x0005E55D
		[MBCallback(null, false)]
		internal static void DestroyEditor(Scene scene)
		{
			MBAgentRendererSceneController.DestructAgentRendererSceneController(MBEditor._editorScene, MBEditor._agentRendererSceneController, false);
			MBEditor._editorScene.ClearAll();
			MBEditor._editorScene = null;
			MBEditor._agentRendererSceneController = null;
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001B8D RID: 7053 RVA: 0x00060385 File Offset: 0x0005E585
		public static bool IsEditModeOn
		{
			get
			{
				return MBAPI.IMBEditor.IsEditMode();
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x00060391 File Offset: 0x0005E591
		public static bool EditModeEnabled
		{
			get
			{
				return MBAPI.IMBEditor.IsEditModeEnabled();
			}
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x0006039D File Offset: 0x0005E59D
		public static void UpdateSceneTree(bool doNextFrame)
		{
			MBAPI.IMBEditor.UpdateSceneTree(doNextFrame);
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x000603AA File Offset: 0x0005E5AA
		public static bool IsEntitySelected(GameEntity entity)
		{
			return MBAPI.IMBEditor.IsEntitySelected(entity.Pointer);
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x000603BC File Offset: 0x0005E5BC
		public static bool IsEntitySelected(WeakGameEntity entity)
		{
			return MBAPI.IMBEditor.IsEntitySelected(entity.Pointer);
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x000603CF File Offset: 0x0005E5CF
		public static void RenderEditorMesh(MetaMesh mesh, MatrixFrame frame)
		{
			MBAPI.IMBEditor.RenderEditorMesh(mesh.Pointer, ref frame);
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x000603E3 File Offset: 0x0005E5E3
		public static void ApplyDeltaToEditorCamera(Vec3 delta)
		{
			MBAPI.IMBEditor.ApplyDeltaToEditorCamera(delta);
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x000603F1 File Offset: 0x0005E5F1
		public static void EnterEditMode(SceneView sceneView, MatrixFrame initialCameraFrame, float initialCameraElevation, float initialCameraBearing)
		{
			MBAPI.IMBEditor.EnterEditMode(sceneView.Pointer, ref initialCameraFrame, initialCameraElevation, initialCameraBearing);
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x00060407 File Offset: 0x0005E607
		public static void TickEditMode(float dt)
		{
			MBAPI.IMBEditor.TickEditMode(dt);
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x00060414 File Offset: 0x0005E614
		public static void LeaveEditMode()
		{
			MBAPI.IMBEditor.LeaveEditMode();
			MBAgentRendererSceneController.DestructAgentRendererSceneController(MBEditor._editorScene, MBEditor._agentRendererSceneController, false);
			MBEditor._agentRendererSceneController = null;
			MBEditor._editorScene = null;
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x0006043C File Offset: 0x0005E63C
		public static void EnterEditMissionMode(Mission mission)
		{
			MBAPI.IMBEditor.EnterEditMissionMode(mission.Pointer);
			MBEditor._isEditorMissionOn = true;
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x00060454 File Offset: 0x0005E654
		public static void LeaveEditMissionMode()
		{
			MBAPI.IMBEditor.LeaveEditMissionMode();
			MBEditor._isEditorMissionOn = false;
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x00060466 File Offset: 0x0005E666
		public static bool IsEditorMissionOn()
		{
			return MBEditor._isEditorMissionOn && MBEditor.IsEditModeOn;
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x00060478 File Offset: 0x0005E678
		public static void ActivateSceneEditorPresentation()
		{
			Monster.GetBoneIndexWithId = new Func<string, string, sbyte>(MBActionSet.GetBoneIndexWithId);
			Monster.GetBoneHasParentBone = new Func<string, sbyte, bool>(MBActionSet.GetBoneHasParentBone);
			MBObjectManager.Init();
			MBObjectManager.Instance.RegisterType<Monster>("Monster", "Monsters", 2U, true, false);
			MBObjectManager.Instance.LoadXML("Monsters", true);
			MBAPI.IMBEditor.ActivateSceneEditorPresentation();
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x000604DE File Offset: 0x0005E6DE
		public static void DeactivateSceneEditorPresentation()
		{
			MBAPI.IMBEditor.DeactivateSceneEditorPresentation();
			MBObjectManager.Instance.Destroy();
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x000604F4 File Offset: 0x0005E6F4
		public static void TickSceneEditorPresentation(float dt)
		{
			MBAPI.IMBEditor.TickSceneEditorPresentation(dt);
			LoadingWindow.DisableGlobalLoadingWindow();
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x00060506 File Offset: 0x0005E706
		public static SceneView GetEditorSceneView()
		{
			return MBAPI.IMBEditor.GetEditorSceneView();
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x00060512 File Offset: 0x0005E712
		public static bool HelpersEnabled()
		{
			return MBAPI.IMBEditor.HelpersEnabled();
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x0006051E File Offset: 0x0005E71E
		public static bool BorderHelpersEnabled()
		{
			return MBAPI.IMBEditor.BorderHelpersEnabled();
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x0006052A File Offset: 0x0005E72A
		public static void ZoomToPosition(Vec3 pos)
		{
			MBAPI.IMBEditor.ZoomToPosition(pos);
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x00060537 File Offset: 0x0005E737
		public static bool IsReplayManagerReplaying()
		{
			return MBAPI.IMBEditor.IsReplayManagerReplaying();
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x00060543 File Offset: 0x0005E743
		public static bool IsReplayManagerRendering()
		{
			return MBAPI.IMBEditor.IsReplayManagerRendering();
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x0006054F File Offset: 0x0005E74F
		public static bool IsReplayManagerRecording()
		{
			return MBAPI.IMBEditor.IsReplayManagerRecording();
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x0006055B File Offset: 0x0005E75B
		public static void AddEditorWarning(string msg)
		{
			MBAPI.IMBEditor.AddEditorWarning(msg);
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x00060568 File Offset: 0x0005E768
		public static void AddEntityWarning(WeakGameEntity entityId, string msg)
		{
			MBAPI.IMBEditor.AddEntityWarning(entityId.Pointer, msg);
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x0006057C File Offset: 0x0005E77C
		public static void AddNavMeshWarning(Scene scene, PathFaceRecord record, string msg)
		{
			MBAPI.IMBEditor.AddNavMeshWarning(scene.Pointer, record, msg);
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x00060591 File Offset: 0x0005E791
		public static string GetAllPrefabsAndChildWithTag(string tag)
		{
			return MBAPI.IMBEditor.GetAllPrefabsAndChildWithTag(tag);
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x0006059E File Offset: 0x0005E79E
		public static void ExitEditMode()
		{
			MBAPI.IMBEditor.ExitEditMode();
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x000605AC File Offset: 0x0005E7AC
		public static void SetUpgradeLevelVisibility(List<string> levels)
		{
			string text = "";
			for (int i = 0; i < levels.Count - 1; i++)
			{
				text = text + levels[i] + "|";
			}
			text += levels[levels.Count - 1];
			MBAPI.IMBEditor.SetUpgradeLevelVisibility(text);
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x00060605 File Offset: 0x0005E805
		public static void SetLevelVisibility(List<string> levels)
		{
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x00060607 File Offset: 0x0005E807
		public static void ToggleEnableEditorPhysics()
		{
			MBAPI.IMBEditor.ToggleEnableEditorPhysics();
		}

		// Token: 0x04000917 RID: 2327
		public static Scene _editorScene;

		// Token: 0x04000918 RID: 2328
		private static MBAgentRendererSceneController _agentRendererSceneController;

		// Token: 0x04000919 RID: 2329
		public static bool _isEditorMissionOn;
	}
}
