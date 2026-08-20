using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000117 RID: 279
	[Flags]
	public enum Features
	{
		// Token: 0x0400026C RID: 620
		None = 0,
		// Token: 0x0400026D RID: 621
		Matchmaking = 1,
		// Token: 0x0400026E RID: 622
		CustomGame = 2,
		// Token: 0x0400026F RID: 623
		Party = 4,
		// Token: 0x04000270 RID: 624
		Clan = 8,
		// Token: 0x04000271 RID: 625
		BannerlordFriendList = 16,
		// Token: 0x04000272 RID: 626
		TextChat = 32,
		// Token: 0x04000273 RID: 627
		All = -1
	}
}
