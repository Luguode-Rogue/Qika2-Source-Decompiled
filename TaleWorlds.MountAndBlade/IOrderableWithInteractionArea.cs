using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000376 RID: 886
	public interface IOrderableWithInteractionArea : IOrderable
	{
		// Token: 0x060032C9 RID: 13001
		bool IsPointInsideInteractionArea(Vec3 point);
	}
}
