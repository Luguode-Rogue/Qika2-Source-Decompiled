using System;
using System.Collections.Generic;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000156 RID: 342
	public interface IPointDefendable
	{
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060011FC RID: 4604
		IEnumerable<DefencePoint> DefencePoints { get; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060011FD RID: 4605
		FormationAI.BehaviorSide DefenseSide { get; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060011FE RID: 4606
		WorldFrame MiddleFrame { get; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060011FF RID: 4607
		WorldFrame DefenseWaitFrame { get; }
	}
}
