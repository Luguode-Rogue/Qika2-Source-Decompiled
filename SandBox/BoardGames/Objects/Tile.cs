using System;
using TaleWorlds.Engine;

namespace SandBox.BoardGames.Objects
{
	// Token: 0x02000103 RID: 259
	public class Tile : ScriptComponentBehavior
	{
		// Token: 0x06000CF5 RID: 3317 RVA: 0x0005EFD8 File Offset: 0x0005D1D8
		protected override void OnInit()
		{
			base.OnInit();
			base.GameEntity.RemoveMultiMesh(base.GameEntity.GetMetaMesh(0));
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0005F00C File Offset: 0x0005D20C
		public void SetVisibility(bool visible)
		{
			base.GameEntity.SetVisibilityExcludeParents(visible);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0005F028 File Offset: 0x0005D228
		protected override bool MovesEntity()
		{
			return false;
		}

		// Token: 0x04000598 RID: 1432
		public MetaMesh TileMesh;
	}
}
