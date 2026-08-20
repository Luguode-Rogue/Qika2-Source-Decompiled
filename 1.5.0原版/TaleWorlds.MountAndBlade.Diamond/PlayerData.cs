using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000146 RID: 326
	[Serializable]
	public class PlayerData
	{
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x0000CF2A File Offset: 0x0000B12A
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x0000CF32 File Offset: 0x0000B132
		public PlayerId PlayerId { get; set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x0000CF3B File Offset: 0x0000B13B
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x0000CF43 File Offset: 0x0000B143
		public PlayerId OwnerPlayerId { get; set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0000CF4C File Offset: 0x0000B14C
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x0000CF54 File Offset: 0x0000B154
		public string Sigil { get; set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0000CF5D File Offset: 0x0000B15D
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x0000CF65 File Offset: 0x0000B165
		public BodyProperties BodyProperties
		{
			get
			{
				return this._bodyProperties;
			}
			set
			{
				this.SetBodyProperties(value);
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0000CF6E File Offset: 0x0000B16E
		private void SetBodyProperties(BodyProperties bodyProperties)
		{
			this._bodyProperties = bodyProperties.ClampForMultiplayer();
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x0000CF7D File Offset: 0x0000B17D
		[JsonIgnore]
		public int ShownBadgeIndex
		{
			get
			{
				Badge byId = BadgeManager.GetById(this.ShownBadgeId);
				if (byId == null)
				{
					return -1;
				}
				return byId.Index;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0000CF95 File Offset: 0x0000B195
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0000CF9D File Offset: 0x0000B19D
		public PlayerStatsBase[] Stats { get; set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0000CFA6 File Offset: 0x0000B1A6
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x0000CFAE File Offset: 0x0000B1AE
		public int Race { get; set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x0000CFB7 File Offset: 0x0000B1B7
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x0000CFBF File Offset: 0x0000B1BF
		public bool IsFemale { get; set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0000CFC8 File Offset: 0x0000B1C8
		[JsonIgnore]
		public int KillCount
		{
			get
			{
				int num = 0;
				if (this.Stats != null)
				{
					foreach (PlayerStatsBase playerStatsBase in this.Stats)
					{
						num += playerStatsBase.KillCount;
					}
				}
				return num;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0000D004 File Offset: 0x0000B204
		[JsonIgnore]
		public int DeathCount
		{
			get
			{
				int num = 0;
				if (this.Stats != null)
				{
					foreach (PlayerStatsBase playerStatsBase in this.Stats)
					{
						num += playerStatsBase.DeathCount;
					}
				}
				return num;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0000D040 File Offset: 0x0000B240
		[JsonIgnore]
		public int AssistCount
		{
			get
			{
				int num = 0;
				if (this.Stats != null)
				{
					foreach (PlayerStatsBase playerStatsBase in this.Stats)
					{
						num += playerStatsBase.AssistCount;
					}
				}
				return num;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0000D07C File Offset: 0x0000B27C
		[JsonIgnore]
		public int WinCount
		{
			get
			{
				int num = 0;
				if (this.Stats != null)
				{
					foreach (PlayerStatsBase playerStatsBase in this.Stats)
					{
						num += playerStatsBase.WinCount;
					}
				}
				return num;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x0000D0B8 File Offset: 0x0000B2B8
		[JsonIgnore]
		public int LoseCount
		{
			get
			{
				int num = 0;
				if (this.Stats != null)
				{
					foreach (PlayerStatsBase playerStatsBase in this.Stats)
					{
						num += playerStatsBase.LoseCount;
					}
				}
				return num;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x0000D0F2 File Offset: 0x0000B2F2
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x0000D0FA File Offset: 0x0000B2FA
		public int Experience { get; set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x0000D103 File Offset: 0x0000B303
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x0000D10B File Offset: 0x0000B30B
		public string LastPlayerName { get; set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0000D114 File Offset: 0x0000B314
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x0000D11C File Offset: 0x0000B31C
		public string Username { get; set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0000D125 File Offset: 0x0000B325
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x0000D12D File Offset: 0x0000B32D
		public int UserId { get; set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x0000D136 File Offset: 0x0000B336
		// (set) Token: 0x060008D5 RID: 2261 RVA: 0x0000D13E File Offset: 0x0000B33E
		public bool IsUsingClanSigil { get; set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x0000D147 File Offset: 0x0000B347
		// (set) Token: 0x060008D7 RID: 2263 RVA: 0x0000D14F File Offset: 0x0000B34F
		public string LastRegion { get; set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0000D158 File Offset: 0x0000B358
		// (set) Token: 0x060008D9 RID: 2265 RVA: 0x0000D160 File Offset: 0x0000B360
		public string[] LastGameTypes { get; set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x0000D169 File Offset: 0x0000B369
		// (set) Token: 0x060008DB RID: 2267 RVA: 0x0000D171 File Offset: 0x0000B371
		public DateTime? LastLogin { get; set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x0000D17A File Offset: 0x0000B37A
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x0000D182 File Offset: 0x0000B382
		public int Playtime { get; set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x0000D18B File Offset: 0x0000B38B
		// (set) Token: 0x060008DF RID: 2271 RVA: 0x0000D193 File Offset: 0x0000B393
		public string ShownBadgeId { get; set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0000D19C File Offset: 0x0000B39C
		// (set) Token: 0x060008E1 RID: 2273 RVA: 0x0000D1A4 File Offset: 0x0000B3A4
		public int Gold { get; set; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x0000D1AD File Offset: 0x0000B3AD
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x0000D1B5 File Offset: 0x0000B3B5
		public bool IsMuted { get; set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		[JsonIgnore]
		public int Level
		{
			get
			{
				return new PlayerDataExperience(this.Experience).Level;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		[JsonIgnore]
		public int ExperienceToNextLevel
		{
			get
			{
				return new PlayerDataExperience(this.Experience).ExperienceToNextLevel;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0000D200 File Offset: 0x0000B400
		[JsonIgnore]
		public int ExperienceInCurrentLevel
		{
			get
			{
				return new PlayerDataExperience(this.Experience).ExperienceInCurrentLevel;
			}
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0000D228 File Offset: 0x0000B428
		public void FillWith(PlayerId playerId, PlayerId ownerPlayerId, BodyProperties bodyProperties, bool isFemale, string sigil, int experience, string lastPlayerName, string username, int userId, string lastRegion, string[] lastGameTypes, DateTime? lastLogin, int playtime, string shownBadgeId, int gold, PlayerStatsBase[] stats, bool shouldLog, bool isUsingClanSigil)
		{
			this.PlayerId = playerId;
			this.OwnerPlayerId = ownerPlayerId;
			this.BodyProperties = bodyProperties;
			this.IsFemale = isFemale;
			this.Sigil = sigil;
			this.IsUsingClanSigil = isUsingClanSigil;
			this.Experience = experience;
			this.LastPlayerName = lastPlayerName;
			this.Username = username;
			this.UserId = userId;
			this.LastRegion = lastRegion;
			this.LastGameTypes = lastGameTypes;
			this.LastLogin = lastLogin;
			this.Playtime = playtime;
			this.ShownBadgeId = shownBadgeId;
			this.Gold = gold;
			this.Stats = stats;
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0000D2BC File Offset: 0x0000B4BC
		public void FillWithNewPlayer(PlayerId playerId, PlayerId ownerPlayerId, string[] gameTypes)
		{
			this.Stats = new PlayerStatsBase[0];
			this.PlayerId = playerId;
			this.OwnerPlayerId = ownerPlayerId;
			this.Sigil = "11.8.1.4345.4345.770.774.1.0.0.158.7.5.512.512.770.769.1.0.0";
			this.IsUsingClanSigil = false;
			this.LastGameTypes = gameTypes;
			this.Username = null;
			this.UserId = -1;
			this.Gold = 0;
			BodyProperties bodyProperties;
			if (BodyProperties.FromString("<BodyProperties version='4' age='36.35' weight='0.1025' build='0.7'  key='001C380CC000234B88E68BBA1372B7578B7BB5D788BC567878966669835754B604F926450F67798C000000000000000000000000000000000000000000DC10C4' />", out bodyProperties))
			{
				this.BodyProperties = bodyProperties;
			}
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0000D326 File Offset: 0x0000B526
		public bool HasGameStats(string gameType)
		{
			return this.GetGameStats(gameType) != null;
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0000D334 File Offset: 0x0000B534
		public PlayerStatsBase GetGameStats(string gameType)
		{
			if (this.Stats != null)
			{
				foreach (PlayerStatsBase playerStatsBase in this.Stats)
				{
					if (playerStatsBase.GameType == gameType)
					{
						return playerStatsBase;
					}
				}
			}
			return null;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0000D374 File Offset: 0x0000B574
		public void UpdateGameStats(PlayerStatsBase playerGameTypeStats)
		{
			bool flag = false;
			if (this.Stats != null)
			{
				for (int i = 0; i < this.Stats.Length; i++)
				{
					if (this.Stats[i].GameType == playerGameTypeStats.GameType)
					{
						this.Stats[i] = playerGameTypeStats;
						flag = true;
					}
				}
			}
			if (!flag)
			{
				List<PlayerStatsBase> list = new List<PlayerStatsBase>();
				if (this.Stats != null)
				{
					list.AddRange(this.Stats);
				}
				list.Add(playerGameTypeStats);
				this.Stats = list.ToArray();
			}
		}

		// Token: 0x040003C6 RID: 966
		private const string DefaultBodyProperties1 = "<BodyProperties version='4' age='36.35' weight='0.1025' build='0.7'  key='001C380CC000234B88E68BBA1372B7578B7BB5D788BC567878966669835754B604F926450F67798C000000000000000000000000000000000000000000DC10C4' />";

		// Token: 0x040003C7 RID: 967
		private const string DefaultBodyProperties2 = "<BodyProperties version='4' age='46.35' weight='0.1025' build='0.7'  key='001C380CC000234B88E68BBA1372B7578B7BB5D788BC567878966669835754B604F926450F67798C000000000000000000000000000000000000000000DC10C4' />";

		// Token: 0x040003C8 RID: 968
		public const string DefaultSigil = "11.8.1.4345.4345.770.774.1.0.0.158.7.5.512.512.770.769.1.0.0";

		// Token: 0x040003CC RID: 972
		private BodyProperties _bodyProperties;
	}
}
