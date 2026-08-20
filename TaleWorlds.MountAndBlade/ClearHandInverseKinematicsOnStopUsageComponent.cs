using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200036F RID: 879
	public class ClearHandInverseKinematicsOnStopUsageComponent : UsableMissionObjectComponent
	{
		// Token: 0x060032B5 RID: 12981 RVA: 0x000CF819 File Offset: 0x000CDA19
		protected internal override void OnUseStopped(Agent userAgent, bool isSuccessful = true)
		{
			userAgent.ClearHandInverseKinematics();
		}
	}
}
