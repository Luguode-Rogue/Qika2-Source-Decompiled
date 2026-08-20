using System;

namespace TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges
{
	// Token: 0x0200016D RID: 365
	public abstract class GameBadgeTracker
	{
		// Token: 0x06000A18 RID: 2584 RVA: 0x00010376 File Offset: 0x0000E576
		public virtual void OnPlayerJoin(PlayerData playerData)
		{
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00010378 File Offset: 0x0000E578
		public virtual void OnKill(KillData killData)
		{
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0001037A File Offset: 0x0000E57A
		public virtual void OnStartingNextBattle()
		{
		}
	}
}
