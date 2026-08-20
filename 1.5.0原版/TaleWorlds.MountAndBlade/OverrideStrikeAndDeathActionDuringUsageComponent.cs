using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200037A RID: 890
	public class OverrideStrikeAndDeathActionDuringUsageComponent : UsableMissionObjectComponent
	{
		// Token: 0x060032D5 RID: 13013 RVA: 0x000CF9CC File Offset: 0x000CDBCC
		public OverrideStrikeAndDeathActionDuringUsageComponent(in ActionIndexCache strikeAction, in ActionIndexCache deathAction)
		{
			this._strikeAction = strikeAction;
			this._deathAction = deathAction;
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x000CFA02 File Offset: 0x000CDC02
		protected internal override void OnUse(Agent userAgent)
		{
			userAgent.SetOverridenStrikeAndDeathAction(this._strikeAction, this._deathAction);
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x000CFA16 File Offset: 0x000CDC16
		protected internal override void OnUseStopped(Agent userAgent, bool isSuccessful = true)
		{
			userAgent.SetOverridenStrikeAndDeathAction(ActionIndexCache.act_none, ActionIndexCache.act_none);
		}

		// Token: 0x0400158A RID: 5514
		private readonly ActionIndexCache _strikeAction = ActionIndexCache.act_none;

		// Token: 0x0400158B RID: 5515
		private readonly ActionIndexCache _deathAction = ActionIndexCache.act_none;
	}
}
