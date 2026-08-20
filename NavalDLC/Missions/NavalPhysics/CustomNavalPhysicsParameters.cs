using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000C1 RID: 193
	public class CustomNavalPhysicsParameters : ScriptComponentBehavior
	{
		// Token: 0x06000EA2 RID: 3746 RVA: 0x00071C78 File Offset: 0x0006FE78
		protected override void OnInit()
		{
			base.OnInit();
			base.GameEntity.GetFirstScriptOfType<NavalPhysics>().SetContinuousDriftSpeed(this.ContinuousDriftSpeed);
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00071CA4 File Offset: 0x0006FEA4
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			NavalPhysics firstScriptOfType = base.GameEntity.GetFirstScriptOfType<NavalPhysics>();
			if (firstScriptOfType == null)
			{
				return;
			}
			firstScriptOfType.SetContinuousDriftSpeed(this.ContinuousDriftSpeed);
		}

		// Token: 0x0400093B RID: 2363
		public bool BehaveLikeShip;

		// Token: 0x0400093C RID: 2364
		public float FloatingForceMultiplier = 1f;

		// Token: 0x0400093D RID: 2365
		public float LinearFrictionMultiplierRight = 1f;

		// Token: 0x0400093E RID: 2366
		public float LinearFrictionMultiplierLeft = 1f;

		// Token: 0x0400093F RID: 2367
		public float LinearFrictionMultiplierForward = 1f;

		// Token: 0x04000940 RID: 2368
		public float LinearFrictionMultiplierBackward = 1f;

		// Token: 0x04000941 RID: 2369
		public float LinearFrictionMultiplierUp = 1f;

		// Token: 0x04000942 RID: 2370
		public float LinearFrictionMultiplierDown = 1f;

		// Token: 0x04000943 RID: 2371
		public Vec3 AngularFrictionMultiplier = Vec3.One;

		// Token: 0x04000944 RID: 2372
		public float ContinuousDriftSpeed;
	}
}
