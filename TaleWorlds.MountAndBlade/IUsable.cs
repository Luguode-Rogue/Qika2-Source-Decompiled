using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000379 RID: 889
	public interface IUsable
	{
		// Token: 0x060032D3 RID: 13011
		void OnUse(Agent userAgent, sbyte agentBoneIndex);

		// Token: 0x060032D4 RID: 13012
		void OnUseStopped(Agent userAgent, bool isSuccessful, int preferenceIndex);
	}
}
