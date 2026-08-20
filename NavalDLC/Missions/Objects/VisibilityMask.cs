using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000AF RID: 175
	public class VisibilityMask : ScriptComponentBehavior
	{
		// Token: 0x06000D5E RID: 3422 RVA: 0x00069AB4 File Offset: 0x00067CB4
		private void UpdateVisibility()
		{
			if (this.distance <= 0f)
			{
				if (!this.currentlyVisible)
				{
					base.GameEntity.SetVisibilityExcludeParents(true);
					this.currentlyVisible = true;
				}
				return;
			}
			Vec3 lastFinalRenderCameraPositionOfScene = base.GameEntity.GetLastFinalRenderCameraPositionOfScene();
			Vec3 origin = base.GameEntity.GetGlobalFrame().origin;
			bool flag = origin.DistanceSquared(lastFinalRenderCameraPositionOfScene) <= this.distance * this.distance;
			if (flag != this.currentlyVisible)
			{
				base.GameEntity.SetVisibilityExcludeParents(flag);
				this.currentlyVisible = flag;
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00069B4A File Offset: 0x00067D4A
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00069B5E File Offset: 0x00067D5E
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00069B68 File Offset: 0x00067D68
		protected override void OnTick(float dt)
		{
			this.UpdateVisibility();
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00069B70 File Offset: 0x00067D70
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.UpdateVisibility();
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00069B7F File Offset: 0x00067D7F
		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "distance")
			{
				this.distance = MathF.Max(0f, this.distance);
			}
		}

		// Token: 0x04000844 RID: 2116
		[EditableScriptComponentVariable(true, "Distance")]
		public float distance = 50f;

		// Token: 0x04000845 RID: 2117
		private bool currentlyVisible = true;
	}
}
