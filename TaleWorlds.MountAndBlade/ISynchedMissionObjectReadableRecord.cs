using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000368 RID: 872
	public interface ISynchedMissionObjectReadableRecord
	{
		// Token: 0x0600324D RID: 12877
		bool ReadFromNetwork(ref bool bufferReadValid);
	}
}
