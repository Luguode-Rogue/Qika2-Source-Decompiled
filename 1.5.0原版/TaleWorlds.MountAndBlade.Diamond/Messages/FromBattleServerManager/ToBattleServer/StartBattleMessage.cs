using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.PlayerServices;

namespace Messages.FromBattleServerManager.ToBattleServer
{
	// Token: 0x020000E7 RID: 231
	[MessageDescription("BattleServerManager", "BattleServer", true)]
	[Serializable]
	public class StartBattleMessage : Message
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00004E68 File Offset: 0x00003068
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x00004E70 File Offset: 0x00003070
		[JsonProperty]
		public string SceneName { get; private set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00004E79 File Offset: 0x00003079
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x00004E81 File Offset: 0x00003081
		[JsonProperty]
		public string GameType { get; private set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00004E8A File Offset: 0x0000308A
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00004E92 File Offset: 0x00003092
		[JsonProperty]
		public Guid BattleId { get; private set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00004E9B File Offset: 0x0000309B
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00004EA3 File Offset: 0x000030A3
		[JsonProperty]
		public string Faction1 { get; private set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00004EAC File Offset: 0x000030AC
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00004EB4 File Offset: 0x000030B4
		[JsonProperty]
		public string Faction2 { get; private set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00004EBD File Offset: 0x000030BD
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00004EC5 File Offset: 0x000030C5
		[JsonProperty]
		public int MinRequiredPlayerCountToStartBattle { get; private set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00004ECE File Offset: 0x000030CE
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00004ED6 File Offset: 0x000030D6
		[JsonProperty]
		public int BattleSize { get; private set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00004EDF File Offset: 0x000030DF
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x00004EE7 File Offset: 0x000030E7
		[JsonProperty]
		public int RoundThreshold { get; private set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00004EF0 File Offset: 0x000030F0
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x00004EF8 File Offset: 0x000030F8
		[JsonProperty]
		public float MoraleThreshold { get; private set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00004F01 File Offset: 0x00003101
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x00004F09 File Offset: 0x00003109
		[JsonProperty]
		public bool UseAnalytics { get; private set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00004F12 File Offset: 0x00003112
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00004F1A File Offset: 0x0000311A
		[JsonProperty]
		public bool CaptureMovementData { get; private set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00004F23 File Offset: 0x00003123
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x00004F2B File Offset: 0x0000312B
		[JsonProperty]
		public string AnalyticsServiceAddress { get; private set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00004F34 File Offset: 0x00003134
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x00004F3C File Offset: 0x0000313C
		[JsonProperty]
		public int MaxFriendlyKillCount { get; private set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00004F45 File Offset: 0x00003145
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00004F4D File Offset: 0x0000314D
		[JsonProperty]
		public float MaxFriendlyDamage { get; private set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x00004F56 File Offset: 0x00003156
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00004F5E File Offset: 0x0000315E
		[JsonProperty]
		public float MaxFriendlyDamagePerSingleRound { get; private set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00004F67 File Offset: 0x00003167
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00004F6F File Offset: 0x0000316F
		[JsonProperty]
		public float RoundFriendlyDamageLimit { get; private set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00004F78 File Offset: 0x00003178
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00004F80 File Offset: 0x00003180
		[JsonProperty]
		public int MaxRoundsOverLimitCount { get; private set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00004F89 File Offset: 0x00003189
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00004F91 File Offset: 0x00003191
		[JsonProperty]
		public bool IsPremadeGame { get; private set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00004F9A File Offset: 0x0000319A
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00004FA2 File Offset: 0x000031A2
		[JsonProperty]
		public string[] ProfanityList { get; private set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00004FAB File Offset: 0x000031AB
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x00004FB3 File Offset: 0x000031B3
		[JsonProperty]
		public PremadeGameType PremadeGameType { get; private set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00004FBC File Offset: 0x000031BC
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00004FC4 File Offset: 0x000031C4
		[JsonProperty]
		public string[] AllowList { get; private set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00004FCD File Offset: 0x000031CD
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00004FD5 File Offset: 0x000031D5
		[JsonProperty]
		public PlayerId[] AssignedPlayers { get; private set; }

		// Token: 0x06000464 RID: 1124 RVA: 0x00004FDE File Offset: 0x000031DE
		public StartBattleMessage()
		{
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00004FE8 File Offset: 0x000031E8
		public StartBattleMessage(Guid battleId, string sceneName, string gameType, string faction1, string faction2, int minRequiredPlayerCountToStartBattle, int battleSize, int roundThreshold, float moraleThreshold, bool useAnalytics, bool captureMovementData, string analyticsServiceAddress, int maxFriendlyKillCount, float maxFriendlyDamage, float maxFriendlyDamagePerSingleRound, float roundFriendlyDamageLimit, int maxRoundsOverLimitCount, bool isPremadeGame, PremadeGameType premadeGameType, string[] profanityList, string[] allowList, PlayerId[] assignedPlayers)
		{
			this.SceneName = sceneName;
			this.GameType = gameType;
			this.BattleId = battleId;
			this.Faction1 = faction1;
			this.Faction2 = faction2;
			this.MinRequiredPlayerCountToStartBattle = minRequiredPlayerCountToStartBattle;
			this.BattleSize = battleSize;
			this.UseAnalytics = useAnalytics;
			this.CaptureMovementData = captureMovementData;
			this.AnalyticsServiceAddress = analyticsServiceAddress;
			this.RoundThreshold = roundThreshold;
			this.MoraleThreshold = moraleThreshold;
			this.MaxFriendlyKillCount = maxFriendlyKillCount;
			this.MaxFriendlyDamage = maxFriendlyDamage;
			this.MaxFriendlyDamagePerSingleRound = maxFriendlyDamagePerSingleRound;
			this.RoundFriendlyDamageLimit = roundFriendlyDamageLimit;
			this.MaxRoundsOverLimitCount = maxRoundsOverLimitCount;
			this.IsPremadeGame = isPremadeGame;
			this.PremadeGameType = premadeGameType;
			this.ProfanityList = profanityList;
			this.AllowList = allowList;
			this.AssignedPlayers = assignedPlayers;
		}
	}
}
