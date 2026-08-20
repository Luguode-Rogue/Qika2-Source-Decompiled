using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002BE RID: 702
	public enum MultiplayerPollRejectReason
	{
		// Token: 0x04000F74 RID: 3956
		NotEnoughPlayersToOpenPoll,
		// Token: 0x04000F75 RID: 3957
		HasOngoingPoll,
		// Token: 0x04000F76 RID: 3958
		TooManyPollRequests,
		// Token: 0x04000F77 RID: 3959
		KickPollTargetNotSynced,
		// Token: 0x04000F78 RID: 3960
		Count
	}
}
