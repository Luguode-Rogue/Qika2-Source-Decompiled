using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x020003F7 RID: 1015
	public class DefaultSiegeEngineCalculationModel : MissionSiegeEngineCalculationModel
	{
		// Token: 0x060037CA RID: 14282 RVA: 0x000E76AB File Offset: 0x000E58AB
		public override float CalculateReloadSpeed(Agent userAgent, float baseSpeed)
		{
			return baseSpeed;
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x000E76AE File Offset: 0x000E58AE
		public override int CalculateShipSiegeWeaponAmmoCount(IShipOrigin shipOrigin, Agent captain, RangedSiegeWeapon weapon)
		{
			return weapon.AmmoCount;
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x000E76B6 File Offset: 0x000E58B6
		public override int CalculateDamage(Agent attackerAgent, float baseDamage)
		{
			return (int)baseDamage;
		}
	}
}
