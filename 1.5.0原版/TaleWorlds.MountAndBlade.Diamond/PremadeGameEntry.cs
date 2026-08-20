using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000153 RID: 339
	[Serializable]
	public class PremadeGameEntry
	{
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x0000DE81 File Offset: 0x0000C081
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x0000DE89 File Offset: 0x0000C089
		[JsonProperty]
		public Guid Id { get; private set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0000DE92 File Offset: 0x0000C092
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x0000DE9A File Offset: 0x0000C09A
		[JsonProperty]
		public string Name { get; private set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x0000DEA3 File Offset: 0x0000C0A3
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x0000DEAB File Offset: 0x0000C0AB
		[JsonProperty]
		public string Region { get; private set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x0000DEB4 File Offset: 0x0000C0B4
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x0000DEBC File Offset: 0x0000C0BC
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0000DEC5 File Offset: 0x0000C0C5
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0000DECD File Offset: 0x0000C0CD
		[JsonProperty]
		public string MapName { get; private set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0000DED6 File Offset: 0x0000C0D6
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0000DEDE File Offset: 0x0000C0DE
		[JsonProperty]
		public string FactionA { get; private set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0000DEE7 File Offset: 0x0000C0E7
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0000DEEF File Offset: 0x0000C0EF
		[JsonProperty]
		public string FactionB { get; private set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0000DF00 File Offset: 0x0000C100
		[JsonProperty]
		public bool IsPasswordProtected { get; private set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0000DF09 File Offset: 0x0000C109
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0000DF11 File Offset: 0x0000C111
		[JsonProperty]
		public PremadeGameType PremadeGameType { get; private set; }

		// Token: 0x0600097C RID: 2428 RVA: 0x0000DF1A File Offset: 0x0000C11A
		public PremadeGameEntry()
		{
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0000DF24 File Offset: 0x0000C124
		public PremadeGameEntry(Guid id, string name, string region, string gameType, string mapName, string factionA, string factionB, bool isPasswordProtected, PremadeGameType premadeGameType)
		{
			this.Id = id;
			this.Name = name;
			this.Region = region;
			this.GameType = gameType;
			this.MapName = mapName;
			this.FactionA = factionA;
			this.FactionB = factionB;
			this.IsPasswordProtected = isPasswordProtected;
			this.PremadeGameType = premadeGameType;
		}
	}
}
