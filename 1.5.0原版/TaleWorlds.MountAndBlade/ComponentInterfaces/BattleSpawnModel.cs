using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x02000401 RID: 1025
	public abstract class BattleSpawnModel : MBGameModel<BattleSpawnModel>
	{
		// Token: 0x06003820 RID: 14368 RVA: 0x000E7907 File Offset: 0x000E5B07
		public virtual void OnMissionStart()
		{
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x000E7909 File Offset: 0x000E5B09
		public virtual void OnMissionEnd()
		{
		}

		// Token: 0x06003822 RID: 14370
		[return: TupleElementNames(new string[]
		{
			"origin",
			"formationIndex"
		})]
		public abstract List<ValueTuple<IAgentOriginBase, int>> GetInitialSpawnAssignments(BattleSideEnum battleSide, List<IAgentOriginBase> troopOrigins);

		// Token: 0x06003823 RID: 14371
		[return: TupleElementNames(new string[]
		{
			"origin",
			"formationIndex"
		})]
		public abstract List<ValueTuple<IAgentOriginBase, int>> GetReinforcementAssignments(BattleSideEnum battleSide, List<IAgentOriginBase> troopOrigins);
	}
}
