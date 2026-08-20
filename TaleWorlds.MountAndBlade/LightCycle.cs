using System;
using System.Collections.Generic;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000337 RID: 823
	public class LightCycle : ScriptComponentBehavior
	{
		// Token: 0x06002E81 RID: 11905 RVA: 0x000B416C File Offset: 0x000B236C
		private void SetVisibility()
		{
			Light light = base.GameEntity.GetLight();
			float timeOfDay = base.Scene.TimeOfDay;
			this.visibility = (timeOfDay < 6f || timeOfDay > 20f || base.Scene.IsAtmosphereIndoor || this.alwaysBurn);
			if (light != null)
			{
				light.SetVisibility(this.visibility);
			}
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				weakGameEntity.SetVisibilityExcludeParents(this.visibility);
			}
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x000B4224 File Offset: 0x000B2424
		protected internal override void OnInit()
		{
			base.OnInit();
			this.SetVisibility();
			if (!this.visibility)
			{
				List<WeakGameEntity> list = new List<WeakGameEntity>();
				base.GameEntity.GetChildrenRecursive(ref list);
				for (int i = list.Count - 1; i >= 0; i--)
				{
					base.Scene.RemoveEntity(list[i], 0);
				}
				base.GameEntity.RemoveScriptComponent(base.ScriptComponent.Pointer, 0);
			}
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x000B429B File Offset: 0x000B249B
		protected internal override void OnEditorTick(float dt)
		{
			this.SetVisibility();
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x000B42A3 File Offset: 0x000B24A3
		protected internal override bool MovesEntity()
		{
			return false;
		}

		// Token: 0x0400126A RID: 4714
		public bool alwaysBurn;

		// Token: 0x0400126B RID: 4715
		private bool visibility;
	}
}
