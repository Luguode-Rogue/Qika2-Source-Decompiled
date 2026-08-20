using System;
using System.Collections.Generic;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000F0 RID: 240
	public class BattlePeer
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x000053FC File Offset: 0x000035FC
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x00005404 File Offset: 0x00003604
		public int Index { get; private set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000540D File Offset: 0x0000360D
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x00005415 File Offset: 0x00003615
		public string Name { get; private set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0000541E File Offset: 0x0000361E
		public PlayerId PlayerId
		{
			get
			{
				return this.PlayerData.PlayerId;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000542B File Offset: 0x0000362B
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00005433 File Offset: 0x00003633
		public int TeamNo { get; private set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000543C File Offset: 0x0000363C
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00005444 File Offset: 0x00003644
		public BattleJoinType BattleJoinType { get; private set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000544D File Offset: 0x0000364D
		public bool Quit
		{
			get
			{
				return this.QuitType > BattlePeerQuitType.None;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00005458 File Offset: 0x00003658
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x00005460 File Offset: 0x00003660
		public PlayerData PlayerData { get; private set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00005469 File Offset: 0x00003669
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x00005471 File Offset: 0x00003671
		public Dictionary<string, List<string>> UsedCosmetics { get; private set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0000547A File Offset: 0x0000367A
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00005482 File Offset: 0x00003682
		public int SessionKey { get; private set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0000548B File Offset: 0x0000368B
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x00005493 File Offset: 0x00003693
		public BattlePeerQuitType QuitType { get; private set; }

		// Token: 0x060004A7 RID: 1191 RVA: 0x0000549C File Offset: 0x0000369C
		public BattlePeer(string name, PlayerData playerData, Dictionary<string, List<string>> usedCosmetics, int teamNo, BattleJoinType battleJoinType)
		{
			this.Index = -1;
			this.Name = name;
			this.PlayerData = playerData;
			this.UsedCosmetics = usedCosmetics;
			this.TeamNo = teamNo;
			this.BattleJoinType = battleJoinType;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000054D0 File Offset: 0x000036D0
		internal void Flee()
		{
			this.QuitType = BattlePeerQuitType.Fled;
			this.Index = -1;
			this.SessionKey = 0;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000054E7 File Offset: 0x000036E7
		internal void SetPlayerDisconnectdFromLobby()
		{
			this.QuitType = BattlePeerQuitType.DisconnectedFromLobby;
			this.Index = -1;
			this.SessionKey = 0;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000054FE File Offset: 0x000036FE
		internal void SetPlayerDisconnectdFromGameSession()
		{
			this.QuitType = BattlePeerQuitType.DisconnectedFromGameSession;
			this.Index = -1;
			this.SessionKey = 0;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00005515 File Offset: 0x00003715
		public void Rejoin(int teamNo)
		{
			this.QuitType = BattlePeerQuitType.None;
			this.TeamNo = teamNo;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00005525 File Offset: 0x00003725
		public void InitializeSession(int index, int sessionKey)
		{
			this.Index = index;
			this.SessionKey = sessionKey;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00005535 File Offset: 0x00003735
		internal void SetPlayerKickedDueToFriendlyDamage()
		{
			this.QuitType = BattlePeerQuitType.KickedDueToFriendlyDamage;
			this.Index = -1;
			this.SessionKey = 0;
		}
	}
}
