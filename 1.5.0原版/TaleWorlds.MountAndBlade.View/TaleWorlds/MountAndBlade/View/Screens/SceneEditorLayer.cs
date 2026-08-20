using System;
using TaleWorlds.Engine;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade.View.Screens
{
	// Token: 0x0200005A RID: 90
	public class SceneEditorLayer : ScreenLayer
	{
		// Token: 0x06000366 RID: 870 RVA: 0x00019E11 File Offset: 0x00018011
		public SceneEditorLayer() : base("SceneEditorLayer", -100)
		{
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00019E20 File Offset: 0x00018020
		protected override void OnActivate()
		{
			base.OnActivate();
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00019E28 File Offset: 0x00018028
		protected override void Tick(float dt)
		{
			base.Tick(dt);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00019E31 File Offset: 0x00018031
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00019E3C File Offset: 0x0001803C
		protected override void RefreshGlobalOrder(ref int currentOrder)
		{
			SceneView editorSceneView = MBEditor.GetEditorSceneView();
			if (editorSceneView != null)
			{
				editorSceneView.SetRenderOrder(currentOrder);
				currentOrder++;
			}
		}
	}
}
