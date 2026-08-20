using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000106 RID: 262
	[Serializable]
	public class ClanHomeInfo
	{
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x00007001 File Offset: 0x00005201
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x00007009 File Offset: 0x00005209
		[JsonProperty]
		public bool IsInClan { get; private set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00007012 File Offset: 0x00005212
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0000701A File Offset: 0x0000521A
		[JsonProperty]
		public bool CanCreateClan { get; private set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00007023 File Offset: 0x00005223
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0000702B File Offset: 0x0000522B
		[JsonProperty]
		public ClanInfo ClanInfo { get; private set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00007034 File Offset: 0x00005234
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0000703C File Offset: 0x0000523C
		[JsonProperty]
		public NotEnoughPlayersInfo NotEnoughPlayersInfo { get; private set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00007045 File Offset: 0x00005245
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0000704D File Offset: 0x0000524D
		[JsonProperty]
		public PlayerNotEligibleInfo[] PlayerNotEligibleInfos { get; private set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00007056 File Offset: 0x00005256
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x0000705E File Offset: 0x0000525E
		[JsonProperty]
		public ClanPlayerInfo[] ClanPlayerInfos { get; private set; }

		// Token: 0x0600058F RID: 1423 RVA: 0x00007067 File Offset: 0x00005267
		public ClanHomeInfo(bool isInClan, bool canCreateClan, ClanInfo clanInfo, NotEnoughPlayersInfo notEnoughPlayersInfo, PlayerNotEligibleInfo[] playerNotEligibleInfos, ClanPlayerInfo[] clanPlayerInfos)
		{
			this.IsInClan = isInClan;
			this.CanCreateClan = canCreateClan;
			this.ClanInfo = clanInfo;
			this.NotEnoughPlayersInfo = notEnoughPlayersInfo;
			this.PlayerNotEligibleInfos = playerNotEligibleInfos;
			this.ClanPlayerInfos = clanPlayerInfos;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0000709C File Offset: 0x0000529C
		public static ClanHomeInfo CreateInClanInfo(ClanInfo clanInfo, ClanPlayerInfo[] clanPlayerInfos)
		{
			return new ClanHomeInfo(true, false, clanInfo, null, null, clanPlayerInfos);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x000070A9 File Offset: 0x000052A9
		public static ClanHomeInfo CreateCanCreateClanInfo()
		{
			return new ClanHomeInfo(false, true, null, null, null, null);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000070B6 File Offset: 0x000052B6
		public static ClanHomeInfo CreateCantCreateClanInfo(NotEnoughPlayersInfo notEnoughPlayersInfo, PlayerNotEligibleInfo[] playerNotEligibleInfos)
		{
			return new ClanHomeInfo(false, false, null, notEnoughPlayersInfo, playerNotEligibleInfos, null);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x000070C3 File Offset: 0x000052C3
		public static ClanHomeInfo CreateInvalidStateClanInfo()
		{
			return new ClanHomeInfo(false, false, null, null, null, null);
		}
	}
}
