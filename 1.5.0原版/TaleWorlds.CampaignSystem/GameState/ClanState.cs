using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003A3 RID: 931
	public class ClanState : GameState
	{
		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x0600369E RID: 13982 RVA: 0x000DEEFD File Offset: 0x000DD0FD
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x0600369F RID: 13983 RVA: 0x000DEF00 File Offset: 0x000DD100
		// (set) Token: 0x060036A0 RID: 13984 RVA: 0x000DEF08 File Offset: 0x000DD108
		public Hero InitialSelectedHero { get; private set; }

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x060036A1 RID: 13985 RVA: 0x000DEF11 File Offset: 0x000DD111
		// (set) Token: 0x060036A2 RID: 13986 RVA: 0x000DEF19 File Offset: 0x000DD119
		public PartyBase InitialSelectedParty { get; private set; }

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x060036A3 RID: 13987 RVA: 0x000DEF22 File Offset: 0x000DD122
		// (set) Token: 0x060036A4 RID: 13988 RVA: 0x000DEF2A File Offset: 0x000DD12A
		public Settlement InitialSelectedSettlement { get; private set; }

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x060036A5 RID: 13989 RVA: 0x000DEF33 File Offset: 0x000DD133
		// (set) Token: 0x060036A6 RID: 13990 RVA: 0x000DEF3B File Offset: 0x000DD13B
		public Workshop InitialSelectedWorkshop { get; private set; }

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x060036A7 RID: 13991 RVA: 0x000DEF44 File Offset: 0x000DD144
		// (set) Token: 0x060036A8 RID: 13992 RVA: 0x000DEF4C File Offset: 0x000DD14C
		public Alley InitialSelectedAlley { get; private set; }

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x060036A9 RID: 13993 RVA: 0x000DEF55 File Offset: 0x000DD155
		// (set) Token: 0x060036AA RID: 13994 RVA: 0x000DEF5D File Offset: 0x000DD15D
		public IClanStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x000DEF66 File Offset: 0x000DD166
		public ClanState()
		{
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x000DEF6E File Offset: 0x000DD16E
		public ClanState(Hero initialSelectedHero)
		{
			this.InitialSelectedHero = initialSelectedHero;
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x000DEF7D File Offset: 0x000DD17D
		public ClanState(PartyBase initialSelectedParty)
		{
			this.InitialSelectedParty = initialSelectedParty;
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x000DEF8C File Offset: 0x000DD18C
		public ClanState(Settlement initialSelectedSettlement)
		{
			this.InitialSelectedSettlement = initialSelectedSettlement;
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x000DEF9B File Offset: 0x000DD19B
		public ClanState(Workshop initialSelectedWorkshop)
		{
			this.InitialSelectedWorkshop = initialSelectedWorkshop;
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x000DEFAA File Offset: 0x000DD1AA
		public ClanState(Alley initialSelectedAlley)
		{
			this.InitialSelectedAlley = initialSelectedAlley;
		}

		// Token: 0x04000F57 RID: 3927
		private IClanStateHandler _handler;
	}
}
