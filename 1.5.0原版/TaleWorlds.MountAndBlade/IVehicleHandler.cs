using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000269 RID: 617
	public interface IVehicleHandler : IMissionBehavior
	{
		// Token: 0x060022CE RID: 8910
		bool IsAgentInVehicle(Agent agent, out WeakGameEntity vehicleEntity);
	}
}
