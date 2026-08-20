using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000139 RID: 313
	public enum MBLoginErrorCode
	{
		// Token: 0x0400037E RID: 894
		None,
		// Token: 0x0400037F RID: 895
		CouldNotLogin,
		// Token: 0x04000380 RID: 896
		VersionMismatch,
		// Token: 0x04000381 RID: 897
		IncorrectPassword,
		// Token: 0x04000382 RID: 898
		FamilyShareNotAllowed,
		// Token: 0x04000383 RID: 899
		BannedFromGame,
		// Token: 0x04000384 RID: 900
		NoAuthenticationToken,
		// Token: 0x04000385 RID: 901
		AuthTokenExpired,
		// Token: 0x04000386 RID: 902
		BannedFromHostingServers,
		// Token: 0x04000387 RID: 903
		CustomBattleServerIncompatibleVersion,
		// Token: 0x04000388 RID: 904
		ReachedMaxNumberofCustomBattleServers,
		// Token: 0x04000389 RID: 905
		CouldNotDestroyOldSession,
		// Token: 0x0400038A RID: 906
		LoggingInDisabled
	}
}
