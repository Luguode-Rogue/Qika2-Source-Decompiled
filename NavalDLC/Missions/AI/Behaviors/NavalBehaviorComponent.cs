using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000FD RID: 253
	public abstract class NavalBehaviorComponent : BehaviorComponent
	{
		// Token: 0x06001302 RID: 4866 RVA: 0x0008BB80 File Offset: 0x00089D80
		public NavalBehaviorComponent(Formation formation) : base(formation)
		{
		}

		// Token: 0x06001303 RID: 4867
		public abstract void RefreshShipReferences();
	}
}
