using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000264 RID: 612
	public interface IFlagRemoved : IMissionBehavior
	{
		// Token: 0x060022C0 RID: 8896
		void OnFlagsRemoved(int remainingFlagIndex);
	}
}
