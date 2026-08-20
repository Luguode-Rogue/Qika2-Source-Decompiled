using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.TournamentGames
{
	// Token: 0x020002E7 RID: 743
	public class TournamentParticipant
	{
		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002876 RID: 10358 RVA: 0x000A8B8C File Offset: 0x000A6D8C
		// (set) Token: 0x06002877 RID: 10359 RVA: 0x000A8B94 File Offset: 0x000A6D94
		public int Score { get; private set; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x000A8B9D File Offset: 0x000A6D9D
		// (set) Token: 0x06002879 RID: 10361 RVA: 0x000A8BA5 File Offset: 0x000A6DA5
		public CharacterObject Character { get; private set; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x000A8BAE File Offset: 0x000A6DAE
		// (set) Token: 0x0600287B RID: 10363 RVA: 0x000A8BB6 File Offset: 0x000A6DB6
		public UniqueTroopDescriptor Descriptor { get; private set; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x000A8BBF File Offset: 0x000A6DBF
		// (set) Token: 0x0600287D RID: 10365 RVA: 0x000A8BC7 File Offset: 0x000A6DC7
		public TournamentTeam Team { get; private set; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x000A8BD0 File Offset: 0x000A6DD0
		// (set) Token: 0x0600287F RID: 10367 RVA: 0x000A8BD8 File Offset: 0x000A6DD8
		public Equipment MatchEquipment { get; set; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06002880 RID: 10368 RVA: 0x000A8BE1 File Offset: 0x000A6DE1
		// (set) Token: 0x06002881 RID: 10369 RVA: 0x000A8BE9 File Offset: 0x000A6DE9
		public bool IsAssigned { get; set; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06002882 RID: 10370 RVA: 0x000A8BF2 File Offset: 0x000A6DF2
		public bool IsPlayer
		{
			get
			{
				CharacterObject character = this.Character;
				return character != null && character.IsPlayerCharacter;
			}
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x000A8C05 File Offset: 0x000A6E05
		public TournamentParticipant(CharacterObject character, UniqueTroopDescriptor descriptor = default(UniqueTroopDescriptor))
		{
			this.Character = character;
			this.Descriptor = (descriptor.IsValid ? descriptor : new UniqueTroopDescriptor(Game.Current.NextUniqueTroopSeed));
			this.Team = null;
			this.IsAssigned = false;
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x000A8C43 File Offset: 0x000A6E43
		public void SetTeam(TournamentTeam team)
		{
			this.Team = team;
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x000A8C4C File Offset: 0x000A6E4C
		public int AddScore(int score)
		{
			this.Score += score;
			return this.Score;
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x000A8C62 File Offset: 0x000A6E62
		public void ResetScore()
		{
			this.Score = 0;
		}
	}
}
