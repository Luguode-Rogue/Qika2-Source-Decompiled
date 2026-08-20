using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200025F RID: 607
	public interface IBattleMissionAgentSpawnLogic : IMissionAgentSpawnLogic, IMissionBehavior
	{
		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x060022A8 RID: 8872
		int TotalSpawnNumber { get; }

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x060022A9 RID: 8873
		int BattleSize { get; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x060022AA RID: 8874
		int NumberOfAgents { get; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x060022AB RID: 8875
		MissionSpawnPhase DefenderActivePhase { get; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x060022AC RID: 8876
		MissionSpawnPhase AttackerActivePhase { get; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x060022AD RID: 8877
		ref readonly MissionSpawnSettings SpawnSettings { get; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x060022AE RID: 8878
		IMissionDeploymentPlan DeploymentPlan { get; }
	}
}
