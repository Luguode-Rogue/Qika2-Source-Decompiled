using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200012F RID: 303
	public enum CustomGameJoinResponse
	{
		// Token: 0x0400034E RID: 846
		Success,
		// Token: 0x0400034F RID: 847
		IncorrectPlayerState,
		// Token: 0x04000350 RID: 848
		ServerCapacityIsFull,
		// Token: 0x04000351 RID: 849
		ErrorOnGameServer,
		// Token: 0x04000352 RID: 850
		GameServerAccessError,
		// Token: 0x04000353 RID: 851
		CustomGameServerNotAvailable,
		// Token: 0x04000354 RID: 852
		CustomGameServerFinishing,
		// Token: 0x04000355 RID: 853
		IncorrectPassword,
		// Token: 0x04000356 RID: 854
		PlayerBanned,
		// Token: 0x04000357 RID: 855
		HostReplyTimedOut,
		// Token: 0x04000358 RID: 856
		NoPlayerDataFound,
		// Token: 0x04000359 RID: 857
		UnspecifiedError,
		// Token: 0x0400035A RID: 858
		NoPlayersCanJoin,
		// Token: 0x0400035B RID: 859
		AlreadyRequestedWaitingForServerResponse,
		// Token: 0x0400035C RID: 860
		RequesterIsNotPartyLeader,
		// Token: 0x0400035D RID: 861
		NotAllPlayersReady,
		// Token: 0x0400035E RID: 862
		NotAllPlayersModulesMatchWithServer
	}
}
