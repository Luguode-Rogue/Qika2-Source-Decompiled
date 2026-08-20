using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData
{
	// Token: 0x02000175 RID: 373
	public class MatchHistoryData : MultiplayerLocalData
	{
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x00010C83 File Offset: 0x0000EE83
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x00010C8B File Offset: 0x0000EE8B
		public string MatchId { get; set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x00010C94 File Offset: 0x0000EE94
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x00010C9C File Offset: 0x0000EE9C
		public string MatchType { get; set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00010CA5 File Offset: 0x0000EEA5
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x00010CAD File Offset: 0x0000EEAD
		public string GameType { get; set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00010CB6 File Offset: 0x0000EEB6
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00010CBE File Offset: 0x0000EEBE
		public string Map { get; set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00010CC7 File Offset: 0x0000EEC7
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00010CCF File Offset: 0x0000EECF
		public DateTime MatchDate { get; set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00010CD8 File Offset: 0x0000EED8
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x00010CE0 File Offset: 0x0000EEE0
		public int WinnerTeam { get; set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00010CE9 File Offset: 0x0000EEE9
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x00010CF1 File Offset: 0x0000EEF1
		public string Faction1 { get; set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00010CFA File Offset: 0x0000EEFA
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x00010D02 File Offset: 0x0000EF02
		public string Faction2 { get; set; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00010D0B File Offset: 0x0000EF0B
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x00010D13 File Offset: 0x0000EF13
		public int DefenderScore { get; set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00010D1C File Offset: 0x0000EF1C
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x00010D24 File Offset: 0x0000EF24
		public int AttackerScore { get; set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00010D2D File Offset: 0x0000EF2D
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x00010D35 File Offset: 0x0000EF35
		public List<PlayerInfo> Players { get; set; }

		// Token: 0x06000A6C RID: 2668 RVA: 0x00010D3E File Offset: 0x0000EF3E
		public MatchHistoryData()
		{
			this.Players = new List<PlayerInfo>();
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00010D54 File Offset: 0x0000EF54
		public override bool HasSameContentWith(MultiplayerLocalData other)
		{
			MatchHistoryData matchHistoryData;
			if ((matchHistoryData = (other as MatchHistoryData)) == null)
			{
				return false;
			}
			bool flag = this.MatchId == matchHistoryData.MatchId && this.MatchType == matchHistoryData.MatchType && this.GameType == matchHistoryData.GameType && this.Map == matchHistoryData.Map && this.MatchDate == matchHistoryData.MatchDate && this.WinnerTeam == matchHistoryData.WinnerTeam && this.Faction1 == matchHistoryData.Faction1 && this.Faction2 == matchHistoryData.Faction2 && this.DefenderScore == matchHistoryData.DefenderScore && this.AttackerScore == matchHistoryData.AttackerScore;
			if (!flag)
			{
				return false;
			}
			if (this.Players != null || matchHistoryData.Players != null)
			{
				List<PlayerInfo> players = this.Players;
				int? num = (players != null) ? new int?(players.Count) : null;
				List<PlayerInfo> players2 = matchHistoryData.Players;
				int? num2 = (players2 != null) ? new int?(players2.Count) : null;
				if (!(num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null)))
				{
					return flag;
				}
			}
			for (int i = 0; i < this.Players.Count; i++)
			{
				PlayerInfo playerInfo = this.Players[i];
				PlayerInfo other2 = matchHistoryData.Players[i];
				if (!playerInfo.HasSameContentWith(other2))
				{
					return false;
				}
			}
			return flag;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00010EE8 File Offset: 0x0000F0E8
		private PlayerInfo TryGetPlayer(string id)
		{
			foreach (PlayerInfo playerInfo in this.Players)
			{
				if (playerInfo.PlayerId == id)
				{
					return playerInfo;
				}
			}
			return null;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00010F4C File Offset: 0x0000F14C
		public void AddOrUpdatePlayer(string id, string username, int forcedIndex, int teamNo)
		{
			PlayerInfo playerInfo = this.TryGetPlayer(id);
			if (playerInfo == null)
			{
				this.Players.Add(new PlayerInfo
				{
					PlayerId = id,
					Username = username,
					ForcedIndex = forcedIndex,
					TeamNo = teamNo
				});
				return;
			}
			playerInfo.TeamNo = teamNo;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00010F9C File Offset: 0x0000F19C
		public bool TryUpdatePlayerStats(string id, int kill, int death, int assist)
		{
			PlayerInfo playerInfo = this.TryGetPlayer(id);
			if (playerInfo != null)
			{
				playerInfo.Kill = kill;
				playerInfo.Death = death;
				playerInfo.Assist = assist;
				return true;
			}
			return false;
		}
	}
}
