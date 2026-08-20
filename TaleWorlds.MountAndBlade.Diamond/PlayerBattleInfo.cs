using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000141 RID: 321
	[Serializable]
	public class PlayerBattleInfo
	{
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0000CC50 File Offset: 0x0000AE50
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x0000CC58 File Offset: 0x0000AE58
		public PlayerId PlayerId { get; set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x0000CC61 File Offset: 0x0000AE61
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x0000CC69 File Offset: 0x0000AE69
		public string Name { get; set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x0000CC72 File Offset: 0x0000AE72
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x0000CC7A File Offset: 0x0000AE7A
		public int TeamNo { get; set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x0000CC83 File Offset: 0x0000AE83
		public bool Fled
		{
			get
			{
				return this._state == PlayerBattleInfo.State.Fled;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x0000CC8E File Offset: 0x0000AE8E
		public bool Disconnected
		{
			get
			{
				return this._state == PlayerBattleInfo.State.Disconnected;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x0000CC99 File Offset: 0x0000AE99
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x0000CCA1 File Offset: 0x0000AEA1
		public BattleJoinType JoinType { get; set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0000CCAA File Offset: 0x0000AEAA
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x0000CCB2 File Offset: 0x0000AEB2
		public int PeerIndex { get; set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x0000CCBB File Offset: 0x0000AEBB
		public PlayerBattleInfo.State CurrentState
		{
			get
			{
				return this._state;
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0000CCC3 File Offset: 0x0000AEC3
		public PlayerBattleInfo()
		{
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0000CCCB File Offset: 0x0000AECB
		public PlayerBattleInfo(PlayerId playerId, string name, int teamNo)
		{
			this.PlayerId = playerId;
			this.Name = name;
			this.TeamNo = teamNo;
			this.PeerIndex = -1;
			this._state = PlayerBattleInfo.State.AssignedToBattle;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0000CCF6 File Offset: 0x0000AEF6
		public PlayerBattleInfo(PlayerId playerId, string name, int teamNo, int peerIndex, PlayerBattleInfo.State state)
		{
			this.PlayerId = playerId;
			this.Name = name;
			this.TeamNo = teamNo;
			this.PeerIndex = peerIndex;
			this._state = state;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0000CD23 File Offset: 0x0000AF23
		public void Flee()
		{
			if (this._state != PlayerBattleInfo.State.Disconnected && this._state != PlayerBattleInfo.State.AtBattle)
			{
				throw new Exception("PlayerBattleInfo incorrect state, expected AtBattle or Disconnected; got " + this._state);
			}
			this._state = PlayerBattleInfo.State.Fled;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0000CD59 File Offset: 0x0000AF59
		public void Disconnect()
		{
			if (this._state != PlayerBattleInfo.State.AtBattle)
			{
				throw new Exception("PlayerBattleInfo incorrect state, expected AtBattle got " + this._state);
			}
			this._state = PlayerBattleInfo.State.Disconnected;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0000CD86 File Offset: 0x0000AF86
		public void Initialize(int peerIndex)
		{
			if (this._state != PlayerBattleInfo.State.AssignedToBattle)
			{
				throw new Exception("PlayerBattleInfo incorrect state, expected AssignedToBattle got " + this._state);
			}
			this.PeerIndex = peerIndex;
			this._state = PlayerBattleInfo.State.AtBattle;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0000CDBA File Offset: 0x0000AFBA
		public void RejoinBattle(int teamNo)
		{
			if (this._state != PlayerBattleInfo.State.Disconnected)
			{
				throw new Exception("PlayerBattleInfo incorrect state, expected Disconnected got " + this._state);
			}
			this.TeamNo = teamNo;
			this.PeerIndex = -1;
			this._state = PlayerBattleInfo.State.AssignedToBattle;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0000CDF5 File Offset: 0x0000AFF5
		public PlayerBattleInfo Clone()
		{
			return new PlayerBattleInfo(this.PlayerId, this.Name, this.TeamNo, this.PeerIndex, this._state);
		}

		// Token: 0x040003BA RID: 954
		private PlayerBattleInfo.State _state;

		// Token: 0x020001D9 RID: 473
		public enum State
		{
			// Token: 0x04000700 RID: 1792
			Created,
			// Token: 0x04000701 RID: 1793
			AssignedToBattle,
			// Token: 0x04000702 RID: 1794
			AtBattle,
			// Token: 0x04000703 RID: 1795
			Disconnected,
			// Token: 0x04000704 RID: 1796
			Fled
		}
	}
}
