using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000114 RID: 276
	public enum DisconnectType
	{
		// Token: 0x0400025D RID: 605
		QuitFromGame,
		// Token: 0x0400025E RID: 606
		TimedOut,
		// Token: 0x0400025F RID: 607
		KickedByHost,
		// Token: 0x04000260 RID: 608
		KickedByPoll,
		// Token: 0x04000261 RID: 609
		BannedByPoll,
		// Token: 0x04000262 RID: 610
		Inactivity,
		// Token: 0x04000263 RID: 611
		DisconnectedFromLobby,
		// Token: 0x04000264 RID: 612
		GameEnded,
		// Token: 0x04000265 RID: 613
		ServerNotResponding,
		// Token: 0x04000266 RID: 614
		KickedDueToFriendlyDamage,
		// Token: 0x04000267 RID: 615
		PlayStateMismatch,
		// Token: 0x04000268 RID: 616
		Unknown
	}
}
