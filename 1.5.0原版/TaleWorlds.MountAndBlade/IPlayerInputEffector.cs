using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000268 RID: 616
	public interface IPlayerInputEffector : IMissionBehavior
	{
		// Token: 0x060022CD RID: 8909
		Agent.EventControlFlag OnCollectPlayerEventControlFlags();
	}
}
