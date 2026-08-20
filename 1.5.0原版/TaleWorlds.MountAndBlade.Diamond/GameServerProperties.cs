using System;
using System.Collections.Generic;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200012D RID: 301
	[Serializable]
	public class GameServerProperties
	{
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x0000BC85 File Offset: 0x00009E85
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x0000BC8D File Offset: 0x00009E8D
		public string Name { get; set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0000BC96 File Offset: 0x00009E96
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x0000BC9E File Offset: 0x00009E9E
		public string Address { get; set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0000BCA7 File Offset: 0x00009EA7
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x0000BCAF File Offset: 0x00009EAF
		public int Port { get; set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0000BCB8 File Offset: 0x00009EB8
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x0000BCC0 File Offset: 0x00009EC0
		public string Region { get; set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x0000BCC9 File Offset: 0x00009EC9
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x0000BCD1 File Offset: 0x00009ED1
		public string GameModule { get; set; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0000BCDA File Offset: 0x00009EDA
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x0000BCE2 File Offset: 0x00009EE2
		public string GameType { get; set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0000BCEB File Offset: 0x00009EEB
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x0000BCF3 File Offset: 0x00009EF3
		public string Map { get; set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0000BCFC File Offset: 0x00009EFC
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x0000BD04 File Offset: 0x00009F04
		public string UniqueMapId { get; set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x0000BD0D File Offset: 0x00009F0D
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x0000BD15 File Offset: 0x00009F15
		public string GamePassword { get; set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0000BD1E File Offset: 0x00009F1E
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x0000BD26 File Offset: 0x00009F26
		public string AdminPassword { get; set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0000BD2F File Offset: 0x00009F2F
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x0000BD37 File Offset: 0x00009F37
		public int MaxPlayerCount { get; set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x0000BD40 File Offset: 0x00009F40
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x0000BD48 File Offset: 0x00009F48
		public bool PasswordProtected { get; set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0000BD51 File Offset: 0x00009F51
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x0000BD59 File Offset: 0x00009F59
		public bool IsOfficial { get; set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0000BD62 File Offset: 0x00009F62
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0000BD6A File Offset: 0x00009F6A
		public bool ByOfficialProvider { get; set; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0000BD73 File Offset: 0x00009F73
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x0000BD7B File Offset: 0x00009F7B
		public bool CrossplayEnabled { get; set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0000BD84 File Offset: 0x00009F84
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x0000BD8C File Offset: 0x00009F8C
		public int Permission { get; set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x0000BD95 File Offset: 0x00009F95
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x0000BD9D File Offset: 0x00009F9D
		public PlayerId HostId { get; set; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0000BDA6 File Offset: 0x00009FA6
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x0000BDAE File Offset: 0x00009FAE
		public string HostName { get; set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0000BDB7 File Offset: 0x00009FB7
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x0000BDBF File Offset: 0x00009FBF
		public List<ModuleInfoModel> LoadedModules { get; set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x0000BDD0 File Offset: 0x00009FD0
		public bool AllowsOptionalModules { get; set; }

		// Token: 0x060007EC RID: 2028 RVA: 0x0000BDD9 File Offset: 0x00009FD9
		public GameServerProperties()
		{
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0000BDE4 File Offset: 0x00009FE4
		public GameServerProperties(string name, string address, int port, string region, string gameModule, string gameType, string map, string uniqueMapId, string gamePassword, string adminPassword, int maxPlayerCount, bool isOfficial, bool byOfficialProvider, bool crossplayEnabled, PlayerId hostId, string hostName, List<ModuleInfoModel> loadedModules, bool allowsOptionalModules, int permission)
		{
			this.Name = name;
			this.Address = address;
			this.Port = port;
			this.Region = region;
			this.GameModule = gameModule;
			this.GameType = gameType;
			this.Map = map;
			this.GamePassword = gamePassword;
			this.UniqueMapId = uniqueMapId;
			this.AdminPassword = adminPassword;
			this.MaxPlayerCount = maxPlayerCount;
			this.IsOfficial = isOfficial;
			this.ByOfficialProvider = byOfficialProvider;
			this.CrossplayEnabled = crossplayEnabled;
			this.HostId = hostId;
			this.HostName = hostName;
			this.LoadedModules = loadedModules;
			this.AllowsOptionalModules = allowsOptionalModules;
			this.PasswordProtected = (gamePassword != null);
			this.Permission = permission;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0000BE98 File Offset: 0x0000A098
		public void CheckAndReplaceProxyAddress(IReadOnlyDictionary<string, string> proxyAddressMap)
		{
			string address;
			if (proxyAddressMap != null && proxyAddressMap.TryGetValue(this.Address, out address))
			{
				this.Address = address;
			}
		}
	}
}
