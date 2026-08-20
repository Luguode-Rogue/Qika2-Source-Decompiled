using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000267 RID: 615
	public interface IBattlePowerCalculationLogic : IMissionBehavior
	{
		// Token: 0x060022CC RID: 8908
		float GetTotalTeamPower(Team team);
	}
}
