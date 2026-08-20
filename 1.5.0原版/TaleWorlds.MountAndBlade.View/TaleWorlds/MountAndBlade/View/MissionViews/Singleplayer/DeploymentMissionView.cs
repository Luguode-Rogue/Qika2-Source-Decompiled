using System;
using TaleWorlds.MountAndBlade.View.MissionViews.Order;

namespace TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer
{
	// Token: 0x0200008A RID: 138
	public class DeploymentMissionView : MissionView
	{
		// Token: 0x06000532 RID: 1330 RVA: 0x00026506 File Offset: 0x00024706
		public override void AfterStart()
		{
			this._orderTroopPlacer = base.Mission.GetMissionBehavior<OrderTroopPlacer>();
			this._deploymentBoundaryMarkerHandler = base.Mission.GetMissionBehavior<MissionDeploymentBoundaryMarker>();
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0002652A File Offset: 0x0002472A
		public override void OnDeploymentPlanMade(Team team, bool isFirstPlan)
		{
			if (team == base.Mission.PlayerTeam && base.Mission.DeploymentPlan.HasDeploymentBoundaries(base.Mission.PlayerTeam))
			{
				OrderTroopPlacer orderTroopPlacer = this._orderTroopPlacer;
				if (orderTroopPlacer == null)
				{
					return;
				}
				orderTroopPlacer.RestrictOrdersToDeploymentBoundaries(true);
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00026568 File Offset: 0x00024768
		public override void OnDeploymentFinished()
		{
			if (this._deploymentBoundaryMarkerHandler != null)
			{
				if (base.Mission.DeploymentPlan.HasDeploymentBoundaries(base.Mission.PlayerTeam))
				{
					OrderTroopPlacer orderTroopPlacer = this._orderTroopPlacer;
					if (orderTroopPlacer != null)
					{
						orderTroopPlacer.RestrictOrdersToDeploymentBoundaries(false);
					}
				}
				base.Mission.RemoveMissionBehavior(this._deploymentBoundaryMarkerHandler);
			}
			if (!base.Mission.HasMissionBehavior<MissionBoundaryWallView>())
			{
				MissionBoundaryWallView missionView = new MissionBoundaryWallView();
				base.MissionScreen.AddMissionView(missionView);
			}
		}

		// Token: 0x040002EB RID: 747
		protected OrderTroopPlacer _orderTroopPlacer;

		// Token: 0x040002EC RID: 748
		protected MissionDeploymentBoundaryMarker _deploymentBoundaryMarkerHandler;
	}
}
