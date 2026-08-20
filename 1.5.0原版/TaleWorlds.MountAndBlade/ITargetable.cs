using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000377 RID: 887
	public interface ITargetable
	{
		// Token: 0x060032CA RID: 13002
		TargetFlags GetTargetFlags();

		// Token: 0x060032CB RID: 13003
		float GetTargetValue(List<Vec3> referencePositions);

		// Token: 0x060032CC RID: 13004
		WeakGameEntity GetTargetEntity();

		// Token: 0x060032CD RID: 13005
		Vec3 GetTargetingOffset();

		// Token: 0x060032CE RID: 13006
		BattleSideEnum GetSide();

		// Token: 0x060032CF RID: 13007
		Vec3 GetTargetGlobalVelocity();

		// Token: 0x060032D0 RID: 13008
		bool IsDestructable();

		// Token: 0x060032D1 RID: 13009
		WeakGameEntity Entity();

		// Token: 0x060032D2 RID: 13010
		ValueTuple<Vec3, Vec3> ComputeGlobalPhysicsBoundingBoxMinMax();
	}
}
