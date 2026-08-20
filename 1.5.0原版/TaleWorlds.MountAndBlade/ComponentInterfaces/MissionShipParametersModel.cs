using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x020003F9 RID: 1017
	public abstract class MissionShipParametersModel : MBGameModel<MissionShipParametersModel>
	{
		// Token: 0x060037D8 RID: 14296
		public abstract int CalculateMainDeckCrewSize(IShipOrigin shipOrigin, Agent formationUnit);

		// Token: 0x060037D9 RID: 14297
		public abstract float CalculateWindBonus(IShipOrigin shipOrigin, Agent captain, float baseSailForceMagnitude);

		// Token: 0x060037DA RID: 14298
		public abstract float CalculateOarForceMultiplier(Agent pilotAgent, float baseOarForce);
	}
}
