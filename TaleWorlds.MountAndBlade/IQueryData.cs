using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200017A RID: 378
	public interface IQueryData
	{
		// Token: 0x06001421 RID: 5153
		void Expire();

		// Token: 0x06001422 RID: 5154
		void Evaluate(float currentTime);

		// Token: 0x06001423 RID: 5155
		void SetSyncGroup(IQueryData[] syncGroup);
	}
}
