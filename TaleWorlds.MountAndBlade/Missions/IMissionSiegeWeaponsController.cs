using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Missions
{
	// Token: 0x020003E5 RID: 997
	public interface IMissionSiegeWeaponsController
	{
		// Token: 0x06003739 RID: 14137
		int GetMaxDeployableWeaponCount(Type t);

		// Token: 0x0600373A RID: 14138
		IEnumerable<IMissionSiegeWeapon> GetSiegeWeapons();

		// Token: 0x0600373B RID: 14139
		void OnWeaponDeployed(SiegeWeapon missionWeapon);

		// Token: 0x0600373C RID: 14140
		void OnWeaponUndeployed(SiegeWeapon missionWeapon);
	}
}
