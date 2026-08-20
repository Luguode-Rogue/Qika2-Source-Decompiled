using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200037C RID: 892
	public class ResetGravityExclusionAndEntityAttachmentOnStopUsageComponent : UsableMissionObjectComponent
	{
		// Token: 0x060032DB RID: 13019 RVA: 0x000CFAEC File Offset: 0x000CDCEC
		public ResetGravityExclusionAndEntityAttachmentOnStopUsageComponent(Action<Agent> onUseAction)
		{
			this.OnUseAction = onUseAction;
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x000CFAFB File Offset: 0x000CDCFB
		protected internal override void OnUse(Agent userAgent)
		{
			this.OnUseAction(userAgent);
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x000CFB09 File Offset: 0x000CDD09
		protected internal override void OnUseStopped(Agent userAgent, bool isSuccessful = true)
		{
			userAgent.SetExcludedFromGravity(false, false);
			userAgent.SetForceAttachedEntity(WeakGameEntity.Invalid);
		}

		// Token: 0x0400158E RID: 5518
		public Action<Agent> OnUseAction;
	}
}
