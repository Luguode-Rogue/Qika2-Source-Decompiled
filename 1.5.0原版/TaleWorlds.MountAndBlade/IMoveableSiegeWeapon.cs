using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000356 RID: 854
	public interface IMoveableSiegeWeapon
	{
		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x0600312D RID: 12589
		SiegeWeaponMovementComponent MovementComponent { get; }

		// Token: 0x0600312E RID: 12590
		void HighlightPath();

		// Token: 0x0600312F RID: 12591
		void SwitchGhostEntityMovementMode(bool isGhostEnabled);

		// Token: 0x06003130 RID: 12592
		MatrixFrame GetInitialFrame();
	}
}
