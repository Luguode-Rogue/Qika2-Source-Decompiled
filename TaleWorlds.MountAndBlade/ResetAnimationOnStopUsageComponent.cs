using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200037B RID: 891
	public class ResetAnimationOnStopUsageComponent : UsableMissionObjectComponent
	{
		// Token: 0x060032D8 RID: 13016 RVA: 0x000CFA28 File Offset: 0x000CDC28
		public ResetAnimationOnStopUsageComponent(ActionIndexCache successfulResetActionCode, bool alwaysResetWithAction)
		{
			this._successfulResetAction = successfulResetActionCode;
			this._alwaysResetWithAction = alwaysResetWithAction;
		}

		// Token: 0x060032D9 RID: 13017 RVA: 0x000CFA3E File Offset: 0x000CDC3E
		public void UpdateSuccessfulResetAction(ActionIndexCache successfulResetActionCode)
		{
			this._successfulResetAction = successfulResetActionCode;
		}

		// Token: 0x060032DA RID: 13018 RVA: 0x000CFA48 File Offset: 0x000CDC48
		protected internal override void OnUseStopped(Agent userAgent, bool isSuccessful = true)
		{
			ActionIndexCache action = (isSuccessful || this._alwaysResetWithAction) ? this._successfulResetAction : ActionIndexCache.act_none;
			float blendInPeriod = (userAgent.Mission.Mode == MissionMode.Deployment) ? 0f : -0.2f;
			if (action == ActionIndexCache.act_none)
			{
				userAgent.SetActionChannel(1, action, false, (AnimFlags)72UL, 0f, 1f, blendInPeriod, 0.4f, 0f, false, -0.2f, 0, true);
			}
			userAgent.SetActionChannel(0, action, false, (AnimFlags)72UL, 0f, 1f, blendInPeriod, 0.4f, 0f, false, -0.2f, 0, true);
		}

		// Token: 0x0400158C RID: 5516
		private ActionIndexCache _successfulResetAction;

		// Token: 0x0400158D RID: 5517
		private readonly bool _alwaysResetWithAction;
	}
}
