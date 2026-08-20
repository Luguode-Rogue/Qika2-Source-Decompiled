using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Library;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200011C RID: 284
	[Serializable]
	public class GameServerEntry
	{
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x000080E8 File Offset: 0x000062E8
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x000080F0 File Offset: 0x000062F0
		[JsonProperty]
		public CustomBattleId Id { get; private set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x000080F9 File Offset: 0x000062F9
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x00008101 File Offset: 0x00006301
		[JsonProperty]
		public string Address { get; private set; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0000810A File Offset: 0x0000630A
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x00008112 File Offset: 0x00006312
		[JsonProperty]
		public int Port { get; private set; }

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0000811B File Offset: 0x0000631B
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x00008123 File Offset: 0x00006323
		[JsonProperty]
		public string Region { get; private set; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0000812C File Offset: 0x0000632C
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00008134 File Offset: 0x00006334
		[JsonProperty]
		public int PlayerCount { get; private set; }

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0000813D File Offset: 0x0000633D
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00008145 File Offset: 0x00006345
		[JsonProperty]
		public int MaxPlayerCount { get; private set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0000814E File Offset: 0x0000634E
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x00008156 File Offset: 0x00006356
		[JsonProperty]
		public string ServerName { get; private set; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0000815F File Offset: 0x0000635F
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00008167 File Offset: 0x00006367
		[JsonProperty]
		public string GameModule { get; private set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00008170 File Offset: 0x00006370
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00008178 File Offset: 0x00006378
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x00008181 File Offset: 0x00006381
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x00008189 File Offset: 0x00006389
		[JsonProperty]
		public string Map { get; private set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00008192 File Offset: 0x00006392
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0000819A File Offset: 0x0000639A
		[JsonProperty]
		public string UniqueMapId { get; private set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x000081A3 File Offset: 0x000063A3
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x000081AB File Offset: 0x000063AB
		[JsonProperty]
		public int Ping { get; private set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x000081B4 File Offset: 0x000063B4
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x000081BC File Offset: 0x000063BC
		[JsonProperty]
		public bool IsOfficial { get; private set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x000081C5 File Offset: 0x000063C5
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x000081CD File Offset: 0x000063CD
		[JsonProperty]
		public bool ByOfficialProvider { get; private set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x000081D6 File Offset: 0x000063D6
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x000081DE File Offset: 0x000063DE
		[JsonProperty]
		public bool PasswordProtected { get; private set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x000081E7 File Offset: 0x000063E7
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x000081EF File Offset: 0x000063EF
		[JsonProperty]
		public int Permission { get; private set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x000081F8 File Offset: 0x000063F8
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00008200 File Offset: 0x00006400
		[JsonProperty]
		public bool CrossplayEnabled { get; private set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00008209 File Offset: 0x00006409
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x00008211 File Offset: 0x00006411
		[JsonProperty]
		public PlayerId HostId { get; private set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0000821A File Offset: 0x0000641A
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00008222 File Offset: 0x00006422
		[JsonProperty]
		public string HostName { get; private set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0000822B File Offset: 0x0000642B
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00008233 File Offset: 0x00006433
		[JsonProperty]
		public List<ModuleInfoModel> LoadedModules { get; private set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0000823C File Offset: 0x0000643C
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00008244 File Offset: 0x00006444
		[JsonProperty]
		public bool AllowsOptionalModules { get; private set; }

		// Token: 0x06000660 RID: 1632 RVA: 0x0000824D File Offset: 0x0000644D
		public GameServerEntry()
		{
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00008258 File Offset: 0x00006458
		public GameServerEntry(CustomBattleId id, string serverName, string address, int port, string region, string gameModule, string gameType, string map, string uniqueMapId, int playerCount, int maxPlayerCount, bool isOfficial, bool byOfficialProvider, bool crossplayEnabled, PlayerId hostId, string hostName, List<ModuleInfoModel> loadedModules, bool allowsOptionalModules, bool passwordProtected = false, int permission = 0)
		{
			this.Id = id;
			this.ServerName = serverName;
			this.Address = address;
			this.GameModule = gameModule;
			this.GameType = gameType;
			this.Map = map;
			this.UniqueMapId = uniqueMapId;
			this.PlayerCount = playerCount;
			this.MaxPlayerCount = maxPlayerCount;
			this.Port = port;
			this.Region = region;
			this.IsOfficial = isOfficial;
			this.ByOfficialProvider = byOfficialProvider;
			this.CrossplayEnabled = crossplayEnabled;
			this.HostId = hostId;
			this.HostName = hostName;
			this.LoadedModules = loadedModules;
			this.AllowsOptionalModules = allowsOptionalModules;
			this.PasswordProtected = passwordProtected;
			this.Permission = permission;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00008308 File Offset: 0x00006508
		public static void FilterGameServerEntriesBasedOnCrossplay(ref List<GameServerEntry> serverList, bool hasCrossplayPrivilege)
		{
			bool flag = ApplicationPlatform.CurrentPlatform == Platform.GDKDesktop;
			if (flag && !hasCrossplayPrivilege)
			{
				serverList.RemoveAll((GameServerEntry s) => s.CrossplayEnabled);
				return;
			}
			if (!flag)
			{
				serverList.RemoveAll((GameServerEntry s) => !s.CrossplayEnabled);
			}
		}
	}
}
