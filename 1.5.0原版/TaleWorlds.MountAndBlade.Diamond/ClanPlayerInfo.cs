using System;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000109 RID: 265
	[Serializable]
	public class ClanPlayerInfo
	{
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00007140 File Offset: 0x00005340
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x00007148 File Offset: 0x00005348
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00007151 File Offset: 0x00005351
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x00007159 File Offset: 0x00005359
		[JsonProperty]
		public string PlayerName { get; private set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00007162 File Offset: 0x00005362
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0000716A File Offset: 0x0000536A
		[JsonProperty]
		public AnotherPlayerState State { get; private set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x00007173 File Offset: 0x00005373
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x0000717B File Offset: 0x0000537B
		[JsonProperty]
		public string ActiveBadgeId { get; private set; }

		// Token: 0x060005A6 RID: 1446 RVA: 0x00007184 File Offset: 0x00005384
		public ClanPlayerInfo(PlayerId playerId, string playerName, AnotherPlayerState anotherPlayerState, string activeBadgeId)
		{
			this.PlayerId = playerId;
			this.PlayerName = playerName;
			this.ActiveBadgeId = activeBadgeId;
			this.State = anotherPlayerState;
		}
	}
}
