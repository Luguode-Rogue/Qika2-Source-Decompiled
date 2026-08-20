using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.Missions.Handlers;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000278 RID: 632
	public class BattleDeploymentMissionController : DeploymentMissionController
	{
		// Token: 0x0600239A RID: 9114 RVA: 0x0007EF47 File Offset: 0x0007D147
		public BattleDeploymentMissionController(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x0007EF50 File Offset: 0x0007D150
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._battleDeploymentHandler = base.Mission.GetMissionBehavior<BattleDeploymentHandler>();
			this.MissionAgentSpawnLogic = base.Mission.GetMissionBehavior<DefaultBattleMissionAgentSpawnLogic>();
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x0007EF7C File Offset: 0x0007D17C
		protected override void OnAfterStart()
		{
			for (int i = 0; i < 2; i++)
			{
				this.MissionAgentSpawnLogic.SetSpawnTroops((BattleSideEnum)i, false, false);
			}
			this.MissionAgentSpawnLogic.SetReinforcementsSpawnEnabled(false, true);
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x0007EFB0 File Offset: 0x0007D1B0
		protected override void OnSetupTeamsOfSide(BattleSideEnum battleSide)
		{
			this.MissionAgentSpawnLogic.SetSpawnTroops(battleSide, true, true);
			base.SetupAgentAIStatesForSide(battleSide);
			this.MissionAgentSpawnLogic.OnSideDeploymentOver(battleSide);
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x0007EFD3 File Offset: 0x0007D1D3
		protected override void OnSetupTeamsFinished()
		{
			this._battleDeploymentHandler.HandleGeneralsDeploymentFrames();
			base.Mission.IsTeleportingAgents = true;
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x0007EFEC File Offset: 0x0007D1EC
		protected override void BeforeDeploymentFinished()
		{
			base.Mission.IsTeleportingAgents = false;
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x0007EFFA File Offset: 0x0007D1FA
		protected override void AfterDeploymentFinished()
		{
			this.MissionAgentSpawnLogic.SetReinforcementsSpawnEnabled(true, true);
			base.Mission.RemoveMissionBehavior(this._battleDeploymentHandler);
		}

		// Token: 0x04000DAA RID: 3498
		protected DefaultBattleMissionAgentSpawnLogic MissionAgentSpawnLogic;

		// Token: 0x04000DAB RID: 3499
		private BattleDeploymentHandler _battleDeploymentHandler;
	}
}
