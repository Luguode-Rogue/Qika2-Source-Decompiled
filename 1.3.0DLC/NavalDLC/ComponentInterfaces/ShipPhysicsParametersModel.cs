using System;
using TaleWorlds.Core;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x02000159 RID: 345
	public abstract class ShipPhysicsParametersModel : MBGameModel<ShipPhysicsParametersModel>
	{
		// Token: 0x060016B2 RID: 5810
		public abstract float GetWaterDensity();

		// Token: 0x060016B3 RID: 5811
		public abstract float GetAirDensity();
	}
}
