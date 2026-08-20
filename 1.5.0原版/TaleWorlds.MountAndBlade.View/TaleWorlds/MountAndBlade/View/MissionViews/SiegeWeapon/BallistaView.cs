using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.View.MissionViews.SiegeWeapon
{
	// Token: 0x020000A1 RID: 161
	public class BallistaView : RangedSiegeWeaponView
	{
		// Token: 0x06000584 RID: 1412 RVA: 0x00027FC1 File Offset: 0x000261C1
		protected override void OnAdded(Scene scene)
		{
			base.OnAdded(scene);
			this.UsesMouseForAiming = true;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00027FD1 File Offset: 0x000261D1
		protected override void StartUsingWeaponCamera()
		{
			base.StartUsingWeaponCamera();
			base.MissionScreen.SetExtraCameraParameters(true, 1.5f);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00027FEA File Offset: 0x000261EA
		protected override void HandleUserCameraRotation(float dt)
		{
		}
	}
}
