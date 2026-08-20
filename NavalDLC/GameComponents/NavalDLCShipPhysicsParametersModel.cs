using System;
using NavalDLC.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200013A RID: 314
	public class NavalDLCShipPhysicsParametersModel : ShipPhysicsParametersModel
	{
		// Token: 0x06001575 RID: 5493 RVA: 0x00097715 File Offset: 0x00095915
		public override float GetWaterDensity()
		{
			return 1020f;
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0009771C File Offset: 0x0009591C
		public override float GetAirDensity()
		{
			return 1.225f;
		}
	}
}
