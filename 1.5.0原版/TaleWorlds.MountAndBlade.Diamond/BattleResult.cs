using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.Library;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000FB RID: 251
	[Serializable]
	public class BattleResult
	{
		// Token: 0x060004FB RID: 1275 RVA: 0x000058D0 File Offset: 0x00003AD0
		public BattleResult()
		{
			this.PlayerEntries = new Dictionary<string, BattlePlayerEntry>();
			this.IsCancelled = false;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000058EC File Offset: 0x00003AEC
		public void AddOrUpdatePlayerEntry(PlayerId playerId, int teamNo, string gameMode, Guid party, int overriddenInitialPlayTime = -1)
		{
			BattlePlayerEntry battlePlayerEntry;
			if (this.PlayerEntries.TryGetValue(playerId.ToString(), out battlePlayerEntry))
			{
				battlePlayerEntry.TeamNo = teamNo;
				battlePlayerEntry.Party = party;
				battlePlayerEntry.GameType = gameMode;
				if (battlePlayerEntry.Disconnected)
				{
					battlePlayerEntry.Disconnected = false;
					battlePlayerEntry.LastJoinTime = DateTime.Now;
					return;
				}
			}
			else
			{
				BattlePlayerStatsBase playerStats = this.CreatePlayerBattleStats(gameMode);
				battlePlayerEntry = new BattlePlayerEntry();
				battlePlayerEntry.PlayerId = playerId;
				battlePlayerEntry.TeamNo = teamNo;
				battlePlayerEntry.Party = party;
				battlePlayerEntry.GameType = gameMode;
				battlePlayerEntry.PlayerStats = playerStats;
				battlePlayerEntry.LastJoinTime = DateTime.Now;
				battlePlayerEntry.PlayTime = ((overriddenInitialPlayTime != -1) ? overriddenInitialPlayTime : 0);
				battlePlayerEntry.Disconnected = false;
				this.PlayerEntries.Add(playerId.ToString(), battlePlayerEntry);
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000059B6 File Offset: 0x00003BB6
		public bool TryGetPlayerEntry(PlayerId playerId, out BattlePlayerEntry battlePlayerEntry)
		{
			return this.PlayerEntries.TryGetValue(playerId.ToString(), out battlePlayerEntry);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000059D4 File Offset: 0x00003BD4
		public void HandlePlayerDisconnect(PlayerId playerId)
		{
			BattlePlayerEntry battlePlayerEntry;
			if (this.PlayerEntries.TryGetValue(playerId.ToString(), out battlePlayerEntry))
			{
				battlePlayerEntry.Disconnected = true;
				battlePlayerEntry.PlayTime += (int)(DateTime.Now - battlePlayerEntry.LastJoinTime).TotalSeconds;
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00005A2C File Offset: 0x00003C2C
		public void DebugPrint()
		{
			Debug.Print("-----PRINTING BATTLE RESULT-----", 0, Debug.DebugColor.White, 17592186044416UL);
			foreach (BattlePlayerEntry battlePlayerEntry in this.PlayerEntries.Values)
			{
				Debug.Print("Player: " + battlePlayerEntry.PlayerId + "[DEBUG] ", 0, Debug.DebugColor.White, 17592186044416UL);
				Debug.Print("Kill: " + battlePlayerEntry.PlayerStats.Kills + "[DEBUG] ", 0, Debug.DebugColor.White, 17592186044416UL);
				Debug.Print("Death: " + battlePlayerEntry.PlayerStats.Deaths + "[DEBUG] ", 0, Debug.DebugColor.White, 17592186044416UL);
				Debug.Print("----", 0, Debug.DebugColor.White, 17592186044416UL);
			}
			Debug.Print("-----PRINTING OVER-----", 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00005B50 File Offset: 0x00003D50
		public void SetBattleFinished(int winnerTeamNo, bool isPremadeGame, PremadeGameType premadeGameType)
		{
			this.WinnerTeamNo = winnerTeamNo;
			this.IsPremadeGame = isPremadeGame;
			this.PremadeGameType = premadeGameType;
			foreach (BattlePlayerEntry battlePlayerEntry in this.PlayerEntries.Values)
			{
				battlePlayerEntry.Won = (battlePlayerEntry.TeamNo == winnerTeamNo);
				if (!battlePlayerEntry.Disconnected)
				{
					battlePlayerEntry.PlayTime += (int)(DateTime.Now - battlePlayerEntry.LastJoinTime).TotalSeconds;
				}
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00005BF4 File Offset: 0x00003DF4
		public void SetBattleCancelled()
		{
			this.IsCancelled = true;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00005C00 File Offset: 0x00003E00
		private BattlePlayerStatsBase CreatePlayerBattleStats(string gameType)
		{
			if (gameType == "Skirmish")
			{
				return new BattlePlayerStatsSkirmish();
			}
			if (gameType == "Captain")
			{
				return new BattlePlayerStatsCaptain();
			}
			if (gameType == "Siege")
			{
				return new BattlePlayerStatsSiege();
			}
			if (gameType == "TeamDeathmatch")
			{
				return new BattlePlayerStatsTeamDeathmatch();
			}
			if (gameType == "Duel")
			{
				return new BattlePlayerStatsDuel();
			}
			if (gameType == "Battle")
			{
				return new BattlePlayerStatsBattle();
			}
			return new BattlePlayerStatsBase();
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00005C84 File Offset: 0x00003E84
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x00005C8C File Offset: 0x00003E8C
		[JsonProperty]
		public bool IsCancelled { get; private set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00005C95 File Offset: 0x00003E95
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x00005C9D File Offset: 0x00003E9D
		[JsonProperty]
		public int WinnerTeamNo { get; private set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00005CA6 File Offset: 0x00003EA6
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x00005CAE File Offset: 0x00003EAE
		[JsonProperty]
		public bool IsPremadeGame { get; private set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00005CB7 File Offset: 0x00003EB7
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x00005CBF File Offset: 0x00003EBF
		[JsonProperty]
		public PremadeGameType PremadeGameType { get; private set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00005CC8 File Offset: 0x00003EC8
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00005CD0 File Offset: 0x00003ED0
		[JsonProperty]
		public Dictionary<string, BattlePlayerEntry> PlayerEntries { get; private set; }
	}
}
