using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200034C RID: 844
	public interface IPrimarySiegeWeapon
	{
		// Token: 0x06002FC6 RID: 12230
		bool HasCompletedAction();

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002FC7 RID: 12231
		float SiegeWeaponPriority { get; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002FC8 RID: 12232
		int OverTheWallNavMeshID { get; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06002FC9 RID: 12233
		bool HoldLadders { get; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06002FCA RID: 12234
		bool SendLadders { get; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06002FCB RID: 12235
		MissionObject TargetCastlePosition { get; }

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06002FCC RID: 12236
		FormationAI.BehaviorSide WeaponSide { get; }

		// Token: 0x06002FCD RID: 12237
		bool GetNavmeshFaceIds(out List<int> navmeshFaceIds);
	}
}
