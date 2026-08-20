using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000468 RID: 1128
	public class TradeAgreementsCampaignBehavior : CampaignBehaviorBase, ITradeAgreementsCampaignBehavior
	{
		// Token: 0x0600490C RID: 18700 RVA: 0x0016D964 File Offset: 0x0016BB64
		public override void RegisterEvents()
		{
			CampaignEvents.KingdomDestroyedEvent.AddNonSerializedListener(this, new Action<Kingdom>(this.OnKingdomDestroyed));
			CampaignEvents.WarDeclared.AddNonSerializedListener(this, new Action<IFaction, IFaction, DeclareWarAction.DeclareWarDetail>(this.WarDeclared));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.SettlementEntered));
		}

		// Token: 0x0600490D RID: 18701 RVA: 0x0016D9B8 File Offset: 0x0016BBB8
		private void SettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			int index;
			if (party != null && party.IsActive && party.MapFaction != null && party.IsCaravan && settlement.IsTown && party.MapFaction != settlement.MapFaction && settlement.MapFaction.IsKingdomFaction && party.MapFaction.IsKingdomFaction && party.IsPartyTradeActive && !party.IsCurrentlyUsedByAQuest && this.TryGetTradeAgreement((Kingdom)settlement.MapFaction, (Kingdom)party.MapFaction, out index) && !party.IsFleeing())
			{
				Kingdom kingdom = (Kingdom)settlement.MapFaction;
				this._tradeAgreements[index] = this._tradeAgreements[index].AddGainedGoldToKingdom(kingdom, Campaign.Current.Models.TradeAgreementModel.GetProfitPerCaravanVisit(party));
			}
		}

		// Token: 0x0600490E RID: 18702 RVA: 0x0016DAA0 File Offset: 0x0016BCA0
		public void OnTradeAgreementOfferedToPlayer(Kingdom fromKingdom)
		{
			if (!Clan.PlayerClan.IsUnderMercenaryService)
			{
				KingdomDecision kingdomDecision = Clan.PlayerClan.Kingdom.UnresolvedDecisions.FirstOrDefault(delegate(KingdomDecision s)
				{
					TradeAgreementDecision tradeAgreementDecision;
					return (tradeAgreementDecision = (s as TradeAgreementDecision)) != null && tradeAgreementDecision.TargetKingdom == fromKingdom;
				});
				if (kingdomDecision != null)
				{
					Clan.PlayerClan.Kingdom.RemoveDecision(kingdomDecision);
				}
				Clan.PlayerClan.Kingdom.AddDecision(new TradeAgreementDecision(TradeAgreementDecision.GetProposerClanForPlayerKingdom(fromKingdom), fromKingdom), true);
				return;
			}
			this.AcceptOffer(fromKingdom);
		}

		// Token: 0x0600490F RID: 18703 RVA: 0x0016DB2D File Offset: 0x0016BD2D
		private void AcceptOffer(Kingdom fromKingdom)
		{
			this.MakeTradeAgreement(fromKingdom, Clan.PlayerClan.Kingdom, Campaign.Current.Models.TradeAgreementModel.GetTradeAgreementDurationInYears(fromKingdom, Clan.PlayerClan.Kingdom));
		}

		// Token: 0x06004910 RID: 18704 RVA: 0x0016DB60 File Offset: 0x0016BD60
		private void WarDeclared(IFaction faction1, IFaction faction2, DeclareWarAction.DeclareWarDetail detail)
		{
			Kingdom kingdom;
			Kingdom kingdom2;
			if ((kingdom = (faction1 as Kingdom)) != null && (kingdom2 = (faction2 as Kingdom)) != null && this.HasTradeAgreement(kingdom, kingdom2))
			{
				this.EndTradeAgreement(kingdom, kingdom2);
				this.ApplyBrokenTradeAgreementPenalty(kingdom, kingdom2, detail);
			}
		}

		// Token: 0x06004911 RID: 18705 RVA: 0x0016DB9C File Offset: 0x0016BD9C
		private void ApplyBrokenTradeAgreementPenalty(Kingdom kingdom, Kingdom otherKingdom, DeclareWarAction.DeclareWarDetail detail)
		{
			Hero hero = (detail == DeclareWarAction.DeclareWarDetail.CausedByPlayerHostility) ? Hero.MainHero : kingdom.Leader;
			ChangeRelationAction.ApplyRelationChangeBetweenHeroes(hero, otherKingdom.Leader, -50, true);
			if (hero == Hero.MainHero)
			{
				TraitLevelingHelper.OnTradeAgreementBroken();
			}
		}

		// Token: 0x06004912 RID: 18706 RVA: 0x0016DBCA File Offset: 0x0016BDCA
		private void OnKingdomDestroyed(Kingdom kingdom)
		{
			this.EndTradeAgreementsOfKingdom(kingdom);
		}

		// Token: 0x06004913 RID: 18707 RVA: 0x0016DBD3 File Offset: 0x0016BDD3
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<TradeAgreementsCampaignBehavior.TradeAgreement>>("_tradeAgreements", ref this._tradeAgreements);
		}

		// Token: 0x06004914 RID: 18708 RVA: 0x0016DBE8 File Offset: 0x0016BDE8
		public void MakeTradeAgreement(Kingdom kingdom1, Kingdom kingdom2, CampaignTime duration)
		{
			Debug.Print(string.Format("Trade agreement signed between {0} and {1}", kingdom1.Name, kingdom2.Name), 0, Debug.DebugColor.White, 17592186044416UL);
			TradeAgreementsCampaignBehavior.TradeAgreement item = new TradeAgreementsCampaignBehavior.TradeAgreement(kingdom1, kingdom2, CampaignTime.Now + duration);
			this._tradeAgreements.Add(item);
			CampaignEventDispatcher.Instance.OnTradeAgreementSigned(kingdom1, kingdom2);
		}

		// Token: 0x06004915 RID: 18709 RVA: 0x0016DC48 File Offset: 0x0016BE48
		public void EndTradeAgreementsOfKingdom(Kingdom kingdom)
		{
			this._tradeAgreements.RemoveAll((TradeAgreementsCampaignBehavior.TradeAgreement t) => t.Kingdom1 == kingdom || t.Kingdom2 == kingdom);
		}

		// Token: 0x06004916 RID: 18710 RVA: 0x0016DC7A File Offset: 0x0016BE7A
		public void EndTradeAgreement(Kingdom kingdom1, Kingdom kingdom2)
		{
			this.RemoveTradeAgreement(kingdom1, kingdom2);
		}

		// Token: 0x06004917 RID: 18711 RVA: 0x0016DC84 File Offset: 0x0016BE84
		private bool HasTradeAgreement(Kingdom kingdom1, Kingdom kingdom2)
		{
			TradeAgreementsCampaignBehavior.TradeAgreement tradeAgreement;
			return this.HasTradeAgreement(kingdom1, kingdom2, out tradeAgreement);
		}

		// Token: 0x06004918 RID: 18712 RVA: 0x0016DC9C File Offset: 0x0016BE9C
		public bool HasTradeAgreement(Kingdom kingdom1, Kingdom kingdom2, out TradeAgreementsCampaignBehavior.TradeAgreement tradeAgreement)
		{
			bool result = false;
			tradeAgreement = default(TradeAgreementsCampaignBehavior.TradeAgreement);
			int index;
			if (this.TryGetTradeAgreement(kingdom1, kingdom2, out index))
			{
				tradeAgreement = this._tradeAgreements[index];
				if (tradeAgreement.EndTime.IsPast)
				{
					this.EndTradeAgreement(kingdom1, kingdom2);
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x0016DCF0 File Offset: 0x0016BEF0
		public CampaignTime GetTradeAgreementEndDate(Kingdom kingdom1, Kingdom kingdom2)
		{
			int index;
			if (!this.TryGetTradeAgreement(kingdom1, kingdom2, out index))
			{
				Debug.FailedAssert("Cant find trade agreement", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\CampaignBehaviors\\TradeAgreementsCampaignBehavior.cs", "GetTradeAgreementEndDate", 236);
				return CampaignTime.Zero;
			}
			return this._tradeAgreements[index].EndTime;
		}

		// Token: 0x0600491A RID: 18714 RVA: 0x0016DD3C File Offset: 0x0016BF3C
		private bool TryGetTradeAgreement(Kingdom kingdom1, Kingdom kingdom2, out int index)
		{
			index = -1;
			bool result = false;
			for (int i = 0; i < this._tradeAgreements.Count; i++)
			{
				TradeAgreementsCampaignBehavior.TradeAgreement tradeAgreement = this._tradeAgreements[i];
				if ((tradeAgreement.Kingdom1 == kingdom1 && tradeAgreement.Kingdom2 == kingdom2) || (tradeAgreement.Kingdom2 == kingdom1 && tradeAgreement.Kingdom1 == kingdom2))
				{
					result = true;
					index = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600491B RID: 18715 RVA: 0x0016DDA0 File Offset: 0x0016BFA0
		private void RemoveTradeAgreement(Kingdom kingdom1, Kingdom kingdom2)
		{
			int num = this._tradeAgreements.Count - 1;
			while (-1 < num)
			{
				TradeAgreementsCampaignBehavior.TradeAgreement tradeAgreement = this._tradeAgreements[num];
				if ((tradeAgreement.Kingdom1 == kingdom1 && tradeAgreement.Kingdom2 == kingdom2) || (tradeAgreement.Kingdom2 == kingdom1 && tradeAgreement.Kingdom1 == kingdom2))
				{
					this._tradeAgreements.RemoveAt(num);
					return;
				}
				num--;
			}
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x0016DE04 File Offset: 0x0016C004
		public void OnTradeGoldDistributedInKingdom(Kingdom kingdom1, Kingdom kingdom2, Clan clan, int share)
		{
			int index;
			if (this.TryGetTradeAgreement(kingdom1, kingdom2, out index))
			{
				this._tradeAgreements[index] = this._tradeAgreements[index].OnGoldSharedInKingdom(clan.Kingdom, share);
				return;
			}
			Debug.FailedAssert("cant find agreement", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\CampaignBehaviors\\TradeAgreementsCampaignBehavior.cs", "OnTradeGoldDistributedInKingdom", 284);
		}

		// Token: 0x0400148B RID: 5259
		private const int BreakingAgreementRelationPenalty = -50;

		// Token: 0x0400148C RID: 5260
		private List<TradeAgreementsCampaignBehavior.TradeAgreement> _tradeAgreements = new List<TradeAgreementsCampaignBehavior.TradeAgreement>();

		// Token: 0x020008A5 RID: 2213
		public class TradeAgreementsCampaignBehaviorTypeDefiner : SaveableTypeDefiner
		{
			// Token: 0x06006BDE RID: 27614 RVA: 0x001DB1DA File Offset: 0x001D93DA
			public TradeAgreementsCampaignBehaviorTypeDefiner() : base(312260)
			{
			}

			// Token: 0x06006BDF RID: 27615 RVA: 0x001DB1E7 File Offset: 0x001D93E7
			protected override void DefineStructTypes()
			{
				base.AddStructDefinition(typeof(TradeAgreementsCampaignBehavior.TradeAgreement), 1, null);
			}

			// Token: 0x06006BE0 RID: 27616 RVA: 0x001DB1FB File Offset: 0x001D93FB
			protected override void DefineContainerDefinitions()
			{
				base.ConstructContainerDefinition(typeof(List<TradeAgreementsCampaignBehavior.TradeAgreement>));
			}
		}

		// Token: 0x020008A6 RID: 2214
		public struct TradeAgreement
		{
			// Token: 0x06006BE1 RID: 27617 RVA: 0x001DB20D File Offset: 0x001D940D
			public TradeAgreement(Kingdom kingdom1, Kingdom kingdom2, CampaignTime endTime)
			{
				this = default(TradeAgreementsCampaignBehavior.TradeAgreement);
				this.Kingdom1 = kingdom1;
				this.Kingdom2 = kingdom2;
				this.EndTime = endTime;
				this.Kingdom1GoldGained = 0;
				this.Kingdom2GoldGained = 0;
				this.Kingdom1GoldGainedTotal = 0;
				this.Kingdom2GoldGainedTotal = 0;
			}

			// Token: 0x06006BE2 RID: 27618 RVA: 0x001DB248 File Offset: 0x001D9448
			public TradeAgreementsCampaignBehavior.TradeAgreement AddGainedGoldToKingdom(Kingdom kingdom, int gold)
			{
				if (kingdom == this.Kingdom1)
				{
					this.Kingdom1GoldGained += gold;
					this.Kingdom1GoldGainedTotal += gold;
				}
				else
				{
					this.Kingdom2GoldGained += gold;
					this.Kingdom2GoldGainedTotal += gold;
				}
				return this;
			}

			// Token: 0x06006BE3 RID: 27619 RVA: 0x001DB29E File Offset: 0x001D949E
			public TradeAgreementsCampaignBehavior.TradeAgreement OnGoldSharedInKingdom(Kingdom kingdom, int gold)
			{
				if (kingdom == this.Kingdom1)
				{
					this.Kingdom1GoldGained -= gold;
				}
				else
				{
					this.Kingdom2GoldGained -= gold;
				}
				return this;
			}

			// Token: 0x06006BE4 RID: 27620 RVA: 0x001DB2D0 File Offset: 0x001D94D0
			public static void AutoGeneratedStaticCollectObjectsTradeAgreement(object o, List<object> collectedObjects)
			{
				((TradeAgreementsCampaignBehavior.TradeAgreement)o).AutoGeneratedInstanceCollectObjects(collectedObjects);
			}

			// Token: 0x06006BE5 RID: 27621 RVA: 0x001DB2EC File Offset: 0x001D94EC
			private void AutoGeneratedInstanceCollectObjects(List<object> collectedObjects)
			{
				collectedObjects.Add(this.Kingdom1);
				collectedObjects.Add(this.Kingdom2);
				CampaignTime.AutoGeneratedStaticCollectObjectsCampaignTime(this.EndTime, collectedObjects);
			}

			// Token: 0x06006BE6 RID: 27622 RVA: 0x001DB317 File Offset: 0x001D9517
			internal static object AutoGeneratedGetMemberValueKingdom1(object o)
			{
				return ((TradeAgreementsCampaignBehavior.TradeAgreement)o).Kingdom1;
			}

			// Token: 0x06006BE7 RID: 27623 RVA: 0x001DB324 File Offset: 0x001D9524
			internal static object AutoGeneratedGetMemberValueKingdom2(object o)
			{
				return ((TradeAgreementsCampaignBehavior.TradeAgreement)o).Kingdom2;
			}

			// Token: 0x06006BE8 RID: 27624 RVA: 0x001DB331 File Offset: 0x001D9531
			internal static object AutoGeneratedGetMemberValueEndTime(object o)
			{
				return ((TradeAgreementsCampaignBehavior.TradeAgreement)o).EndTime;
			}

			// Token: 0x06006BE9 RID: 27625 RVA: 0x001DB343 File Offset: 0x001D9543
			internal static object AutoGeneratedGetMemberValueKingdom1GoldGained(object o)
			{
				return ((TradeAgreementsCampaignBehavior.TradeAgreement)o).Kingdom1GoldGained;
			}

			// Token: 0x06006BEA RID: 27626 RVA: 0x001DB355 File Offset: 0x001D9555
			internal static object AutoGeneratedGetMemberValueKingdom2GoldGained(object o)
			{
				return ((TradeAgreementsCampaignBehavior.TradeAgreement)o).Kingdom2GoldGained;
			}

			// Token: 0x06006BEB RID: 27627 RVA: 0x001DB367 File Offset: 0x001D9567
			internal static object AutoGeneratedGetMemberValueKingdom1GoldGainedTotal(object o)
			{
				return ((TradeAgreementsCampaignBehavior.TradeAgreement)o).Kingdom1GoldGainedTotal;
			}

			// Token: 0x06006BEC RID: 27628 RVA: 0x001DB379 File Offset: 0x001D9579
			internal static object AutoGeneratedGetMemberValueKingdom2GoldGainedTotal(object o)
			{
				return ((TradeAgreementsCampaignBehavior.TradeAgreement)o).Kingdom2GoldGainedTotal;
			}

			// Token: 0x040025A3 RID: 9635
			[SaveableField(1)]
			public readonly Kingdom Kingdom1;

			// Token: 0x040025A4 RID: 9636
			[SaveableField(2)]
			public readonly Kingdom Kingdom2;

			// Token: 0x040025A5 RID: 9637
			[SaveableField(3)]
			public readonly CampaignTime EndTime;

			// Token: 0x040025A6 RID: 9638
			[SaveableField(4)]
			public int Kingdom1GoldGained;

			// Token: 0x040025A7 RID: 9639
			[SaveableField(5)]
			public int Kingdom2GoldGained;

			// Token: 0x040025A8 RID: 9640
			[SaveableField(6)]
			public int Kingdom1GoldGainedTotal;

			// Token: 0x040025A9 RID: 9641
			[SaveableField(7)]
			public int Kingdom2GoldGainedTotal;
		}
	}
}
