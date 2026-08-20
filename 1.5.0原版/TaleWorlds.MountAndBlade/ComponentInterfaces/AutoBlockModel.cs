using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x02000405 RID: 1029
	public abstract class AutoBlockModel : MBGameModel<AutoBlockModel>
	{
		// Token: 0x0600383E RID: 14398
		public abstract Agent.UsageDirection GetBlockDirection(Mission mission);
	}
}
