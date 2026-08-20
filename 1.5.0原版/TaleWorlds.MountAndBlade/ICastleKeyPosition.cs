using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200034B RID: 843
	public interface ICastleKeyPosition
	{
		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06002FBE RID: 12222
		// (set) Token: 0x06002FBF RID: 12223
		IPrimarySiegeWeapon AttackerSiegeWeapon { get; set; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002FC0 RID: 12224
		TacticalPosition MiddlePosition { get; }

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002FC1 RID: 12225
		TacticalPosition WaitPosition { get; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002FC2 RID: 12226
		WorldFrame MiddleFrame { get; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002FC3 RID: 12227
		WorldFrame DefenseWaitFrame { get; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06002FC4 RID: 12228
		FormationAI.BehaviorSide DefenseSide { get; }

		// Token: 0x06002FC5 RID: 12229
		Vec3 GetPosition();
	}
}
