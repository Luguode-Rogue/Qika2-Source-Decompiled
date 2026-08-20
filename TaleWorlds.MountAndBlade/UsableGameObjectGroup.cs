using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200037F RID: 895
	public class UsableGameObjectGroup : ScriptComponentBehavior, IVisible
	{
		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x0600332E RID: 13102 RVA: 0x000D30F8 File Offset: 0x000D12F8
		// (set) Token: 0x0600332F RID: 13103 RVA: 0x000D3114 File Offset: 0x000D1314
		public bool IsVisible
		{
			get
			{
				return base.GameEntity.IsVisibleIncludeParents();
			}
			set
			{
				base.GameEntity.SetVisibilityExcludeParents(value);
			}
		}
	}
}
