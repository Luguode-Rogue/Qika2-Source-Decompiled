using System;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000108 RID: 264
	[Serializable]
	public class PlayerNotEligibleInfo
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00007108 File Offset: 0x00005308
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x00007110 File Offset: 0x00005310
		[JsonProperty]
		public PlayerId PlayerId { get; private set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00007119 File Offset: 0x00005319
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00007121 File Offset: 0x00005321
		[JsonProperty]
		public PlayerNotEligibleError[] Errors { get; private set; }

		// Token: 0x0600059D RID: 1437 RVA: 0x0000712A File Offset: 0x0000532A
		public PlayerNotEligibleInfo(PlayerId playerId, PlayerNotEligibleError[] errors)
		{
			this.PlayerId = playerId;
			this.Errors = errors;
		}
	}
}
