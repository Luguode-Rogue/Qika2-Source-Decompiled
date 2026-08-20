using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000260 RID: 608
	public interface IMissionAgentSpawnLogic : IMissionBehavior
	{
		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060022AF RID: 8879
		BattleSideEnum PlayerSide { get; }

		// Token: 0x060022B0 RID: 8880
		void StartSpawner(BattleSideEnum side);

		// Token: 0x060022B1 RID: 8881
		void StopSpawner(BattleSideEnum side);

		// Token: 0x060022B2 RID: 8882
		bool IsSideSpawnEnabled(BattleSideEnum side);

		// Token: 0x060022B3 RID: 8883
		bool IsSideDepleted(BattleSideEnum side);

		// Token: 0x060022B4 RID: 8884
		float GetReinforcementInterval(BattleSideEnum side = BattleSideEnum.None);

		// Token: 0x060022B5 RID: 8885
		IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side);

		// Token: 0x060022B6 RID: 8886
		bool GetSpawnHorses(BattleSideEnum side);

		// Token: 0x060022B7 RID: 8887
		int GetNumberOfPlayerControllableTroops();
	}
}
