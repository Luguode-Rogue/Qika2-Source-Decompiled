using System;

namespace TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer
{
	// Token: 0x0200008C RID: 140
	public class DeploymentView : MissionView
	{
		// Token: 0x0600053A RID: 1338 RVA: 0x000265E4 File Offset: 0x000247E4
		public override void AfterStart()
		{
			base.AfterStart();
			this._deploymentHandler = base.Mission.GetMissionBehavior<DeploymentHandler>();
			this.CreateWidgets();
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00026603 File Offset: 0x00024803
		public override void OnRemoveBehavior()
		{
			this.RemoveWidgets();
			base.OnRemoveBehavior();
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00026611 File Offset: 0x00024811
		protected virtual void CreateWidgets()
		{
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00026613 File Offset: 0x00024813
		protected virtual void RemoveWidgets()
		{
		}

		// Token: 0x040002ED RID: 749
		private DeploymentHandler _deploymentHandler;
	}
}
