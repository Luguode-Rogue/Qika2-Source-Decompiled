using System;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003AE RID: 942
	public class KingdomState : GameState
	{
		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x060036E4 RID: 14052 RVA: 0x000DF160 File Offset: 0x000DD360
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x060036E5 RID: 14053 RVA: 0x000DF163 File Offset: 0x000DD363
		// (set) Token: 0x060036E6 RID: 14054 RVA: 0x000DF16B File Offset: 0x000DD36B
		public Army InitialSelectedArmy { get; private set; }

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x060036E7 RID: 14055 RVA: 0x000DF174 File Offset: 0x000DD374
		// (set) Token: 0x060036E8 RID: 14056 RVA: 0x000DF17C File Offset: 0x000DD37C
		public Settlement InitialSelectedSettlement { get; private set; }

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x060036E9 RID: 14057 RVA: 0x000DF185 File Offset: 0x000DD385
		// (set) Token: 0x060036EA RID: 14058 RVA: 0x000DF18D File Offset: 0x000DD38D
		public Clan InitialSelectedClan { get; private set; }

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x060036EB RID: 14059 RVA: 0x000DF196 File Offset: 0x000DD396
		// (set) Token: 0x060036EC RID: 14060 RVA: 0x000DF19E File Offset: 0x000DD39E
		public PolicyObject InitialSelectedPolicy { get; private set; }

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x060036ED RID: 14061 RVA: 0x000DF1A7 File Offset: 0x000DD3A7
		// (set) Token: 0x060036EE RID: 14062 RVA: 0x000DF1AF File Offset: 0x000DD3AF
		public Kingdom InitialSelectedKingdom { get; private set; }

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x060036EF RID: 14063 RVA: 0x000DF1B8 File Offset: 0x000DD3B8
		// (set) Token: 0x060036F0 RID: 14064 RVA: 0x000DF1C0 File Offset: 0x000DD3C0
		public KingdomDecision InitialSelectedDecision { get; private set; }

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x060036F1 RID: 14065 RVA: 0x000DF1C9 File Offset: 0x000DD3C9
		// (set) Token: 0x060036F2 RID: 14066 RVA: 0x000DF1D1 File Offset: 0x000DD3D1
		public IKingdomStateHandler Handler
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

		// Token: 0x060036F3 RID: 14067 RVA: 0x000DF1DA File Offset: 0x000DD3DA
		public KingdomState()
		{
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x000DF1E2 File Offset: 0x000DD3E2
		public KingdomState(KingdomDecision initialSelectedDecision)
		{
			this.InitialSelectedDecision = initialSelectedDecision;
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x000DF1F1 File Offset: 0x000DD3F1
		public KingdomState(Army initialSelectedArmy)
		{
			this.InitialSelectedArmy = initialSelectedArmy;
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x000DF200 File Offset: 0x000DD400
		public KingdomState(Settlement initialSelectedSettlement)
		{
			this.InitialSelectedSettlement = initialSelectedSettlement;
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x000DF210 File Offset: 0x000DD410
		public KingdomState(IFaction initialSelectedFaction)
		{
			Clan initialSelectedClan;
			if ((initialSelectedClan = (initialSelectedFaction as Clan)) != null)
			{
				this.InitialSelectedClan = initialSelectedClan;
				return;
			}
			Kingdom initialSelectedKingdom;
			if ((initialSelectedKingdom = (initialSelectedFaction as Kingdom)) != null)
			{
				this.InitialSelectedKingdom = initialSelectedKingdom;
			}
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x000DF246 File Offset: 0x000DD446
		public KingdomState(PolicyObject initialSelectedPolicy)
		{
			this.InitialSelectedPolicy = initialSelectedPolicy;
		}

		// Token: 0x04000F68 RID: 3944
		private IKingdomStateHandler _handler;
	}
}
