using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000107 RID: 263
	[Serializable]
	public class NotEnoughPlayersInfo
	{
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x000070D0 File Offset: 0x000052D0
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x000070D8 File Offset: 0x000052D8
		[JsonProperty]
		public int CurrentPlayerCount { get; private set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x000070E1 File Offset: 0x000052E1
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x000070E9 File Offset: 0x000052E9
		[JsonProperty]
		public int RequiredPlayerCount { get; private set; }

		// Token: 0x06000598 RID: 1432 RVA: 0x000070F2 File Offset: 0x000052F2
		public NotEnoughPlayersInfo(int currentPlayerCount, int requiredPlayerCount)
		{
			this.CurrentPlayerCount = currentPlayerCount;
			this.RequiredPlayerCount = requiredPlayerCount;
		}
	}
}
