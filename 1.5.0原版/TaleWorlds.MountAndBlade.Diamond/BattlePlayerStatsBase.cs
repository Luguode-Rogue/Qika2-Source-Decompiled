using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F3 RID: 243
	[JsonConverter(typeof(BattlePlayerStatsBaseJsonConverter))]
	[Serializable]
	public class BattlePlayerStatsBase
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000055FE File Offset: 0x000037FE
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x00005606 File Offset: 0x00003806
		public string GameType { get; set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000560F File Offset: 0x0000380F
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x00005617 File Offset: 0x00003817
		public int Kills { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00005620 File Offset: 0x00003820
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x00005628 File Offset: 0x00003828
		public int Assists { get; set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00005631 File Offset: 0x00003831
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x00005639 File Offset: 0x00003839
		public int Deaths { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00005642 File Offset: 0x00003842
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0000564A File Offset: 0x0000384A
		public int PlayTime { get; set; }
	}
}
