using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x020003FA RID: 1018
	public abstract class MissionSiegeEngineCalculationModel : MBGameModel<MissionSiegeEngineCalculationModel>
	{
		// Token: 0x060037DC RID: 14300
		public abstract float CalculateReloadSpeed(Agent userAgent, float baseSpeed);

		// Token: 0x060037DD RID: 14301
		public abstract int CalculateShipSiegeWeaponAmmoCount(IShipOrigin shipOrigin, Agent captain, RangedSiegeWeapon weapon);

		// Token: 0x060037DE RID: 14302
		public abstract int CalculateDamage(Agent attackerAgent, float baseDamage);
	}
}
