using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000351 RID: 849
	public class PathLastNodeFixer : UsableMissionObjectComponent
	{
		// Token: 0x06003018 RID: 12312 RVA: 0x000BE19C File Offset: 0x000BC39C
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			Path pathWithName = this._scene.GetPathWithName(this.PathHolder.PathEntity);
			this.Update(pathWithName);
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x000BE1CE File Offset: 0x000BC3CE
		protected internal override void OnAdded(Scene scene)
		{
			base.OnAdded(scene);
			this._scene = scene;
			this.Update();
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x000BE1E4 File Offset: 0x000BC3E4
		public void Update()
		{
			Path pathWithName = this._scene.GetPathWithName(this.PathHolder.PathEntity);
			this.Update(pathWithName);
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x000BE20F File Offset: 0x000BC40F
		private void Update(Path path)
		{
			path != null;
		}

		// Token: 0x040013B0 RID: 5040
		public IPathHolder PathHolder;

		// Token: 0x040013B1 RID: 5041
		private Scene _scene;
	}
}
