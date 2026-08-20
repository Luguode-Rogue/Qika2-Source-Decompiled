using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade.View.Screens
{
	// Token: 0x02000059 RID: 89
	[GameStateScreen(typeof(EditorState))]
	public class SceneEditorScreen : ScreenBase, IGameStateListener
	{
		// Token: 0x0600035D RID: 861 RVA: 0x00019D4B File Offset: 0x00017F4B
		public SceneEditorScreen(EditorState editorState)
		{
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00019D54 File Offset: 0x00017F54
		protected override void OnInitialize()
		{
			base.OnInitialize();
			this._editorLayer = new SceneEditorLayer();
			this._editorLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.Invalid);
			base.AddLayer(this._editorLayer);
			ManagedParameters.Instance.Initialize(ModuleHelper.GetXmlPath("Native", "managed_core_parameters"));
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00019DA9 File Offset: 0x00017FA9
		protected override void OnActivate()
		{
			base.OnActivate();
			MouseManager.ActivateMouseCursor(CursorType.System);
			MBEditor.ActivateSceneEditorPresentation();
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00019DBC File Offset: 0x00017FBC
		protected override void OnDeactivate()
		{
			MBEditor.DeactivateSceneEditorPresentation();
			MouseManager.ActivateMouseCursor(CursorType.Default);
			base.OnDeactivate();
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00019DD0 File Offset: 0x00017FD0
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			if (this._editorLayer != null)
			{
				bool mouseVisible = Screen.GetMouseVisible();
				this._editorLayer.InputRestrictions.SetMouseVisibility(mouseVisible);
			}
			MBEditor.TickSceneEditorPresentation(dt);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00019E09 File Offset: 0x00018009
		void IGameStateListener.OnActivate()
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00019E0B File Offset: 0x0001800B
		void IGameStateListener.OnDeactivate()
		{
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00019E0D File Offset: 0x0001800D
		void IGameStateListener.OnInitialize()
		{
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00019E0F File Offset: 0x0001800F
		void IGameStateListener.OnFinalize()
		{
		}

		// Token: 0x040001CB RID: 459
		private SceneEditorLayer _editorLayer;
	}
}
