using System;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200010E RID: 270
	[Serializable]
	public class ClanPlayer
	{
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x000073AA File Offset: 0x000055AA
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x000073B2 File Offset: 0x000055B2
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x000073BB File Offset: 0x000055BB
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x000073C3 File Offset: 0x000055C3
		[JsonProperty]
		public Guid ClanId { get; private set; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x000073CC File Offset: 0x000055CC
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x000073D4 File Offset: 0x000055D4
		[JsonProperty]
		public ClanPlayerRole Role { get; private set; }

		// Token: 0x060005D4 RID: 1492 RVA: 0x000073DD File Offset: 0x000055DD
		public ClanPlayer(PlayerId playerId, Guid clanId, ClanPlayerRole role)
		{
			this.PlayerId = playerId;
			this.ClanId = clanId;
			this.Role = role;
		}
	}
}
