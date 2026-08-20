using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapNotificationTypes;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000404 RID: 1028
	public class DisbandPartyCampaignBehavior : CampaignBehaviorBase, IDisbandPartyCampaignBehavior, ICampaignBehavior
	{
		// Token: 0x06004091 RID: 16529 RVA: 0x0011B3A8 File Offset: 0x001195A8
		public override void RegisterEvents()
		{
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
			CampaignEvents.OnPartyDisbandStartedEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartyDisbandStarted));
			CampaignEvents.OnPartyDisbandCanceledEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnPartyDisbandCanceled));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
			CampaignEvents.OnHeroTeleportationRequestedEvent.AddNonSerializedListener(this, new Action<Hero, Settlement, MobileParty, TeleportHeroAction.TeleportationDetail>(this.OnHeroTeleportationRequested));
			CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, new Action<PartyBase, Hero>(this.OnHeroPrisonerTaken));
			CampaignEvents.OnPartyDisbandedEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnPartyDisbanded));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickParty));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.HourlyTickParty));
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x0011B4C9 File Offset: 0x001196C9
		public bool IsPartyWaitingForDisband(MobileParty party)
		{
			return this._partiesThatWaitingToDisband.ContainsKey(party);
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x0011B4D7 File Offset: 0x001196D7
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<MobileParty, CampaignTime>>("_partiesThatWaitingToDisband", ref this._partiesThatWaitingToDisband);
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x0011B4EC File Offset: 0x001196EC
		private void OnGameLoadFinished()
		{
			foreach (Kingdom kingdom in Kingdom.All)
			{
				for (int i = kingdom.Armies.Count - 1; i >= 0; i--)
				{
					Army army = kingdom.Armies[i];
					for (int j = army.Parties.Count - 1; j >= 0; j--)
					{
						MobileParty mobileParty = army.Parties[j];
						if (army.LeaderParty != mobileParty && mobileParty.LeaderHero == null)
						{
							DisbandPartyAction.StartDisband(mobileParty);
							mobileParty.Army = null;
						}
					}
					if (army.LeaderParty.LeaderHero == null)
					{
						DisbandPartyAction.StartDisband(army.LeaderParty);
					}
				}
			}
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x0011B5C8 File Offset: 0x001197C8
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogs(campaignGameStarter);
		}

		// Token: 0x06004096 RID: 16534 RVA: 0x0011B5D4 File Offset: 0x001197D4
		private void OnPartyDisbandStarted(MobileParty party)
		{
			if (party.ActualClan == Clan.PlayerClan || party.MemberRoster.Count < 10)
			{
				if (party.IsCaravan && party.ActualClan == Clan.PlayerClan)
				{
					party.Ai.SetDoNotMakeNewDecisions(true);
					Settlement settlement;
					MobileParty.NavigationType navigationType;
					bool isTargetingThePort;
					this.GetTargetSettlementForDisbandingParty(party, out settlement, out navigationType, out isTargetingThePort);
					if (settlement != null)
					{
						party.SetMoveGoToSettlement(settlement, navigationType, isTargetingThePort);
					}
				}
				if (party.ActualClan == Clan.PlayerClan && party.LeaderHero != null)
				{
					Hero leaderHero = party.LeaderHero;
					party.RemovePartyLeader();
					Debug.FailedAssert("Player Clan's party should not have a leader hero after party disband started!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\CampaignBehaviors\\DisbandPartyCampaignBehavior.cs", "OnPartyDisbandStarted", 137);
				}
				CampaignTime value = party.IsCurrentlyAtSea ? CampaignTime.Never : CampaignTime.DaysFromNow(1f);
				this._partiesThatWaitingToDisband.Add(party, value);
				return;
			}
			Hero hero = null;
			foreach (Hero hero2 in party.ActualClan.Heroes)
			{
				if (hero2.PartyBelongedTo == null && hero2.IsActive && hero2.DeathMark == KillCharacterAction.KillCharacterActionDetail.None && hero2.CurrentSettlement != null && hero2.GovernorOf == null && (!hero2.CurrentSettlement.IsUnderSiege || !hero2.CurrentSettlement.IsUnderRaid))
				{
					hero = hero2;
					break;
				}
			}
			if (hero != null)
			{
				TeleportHeroAction.ApplyDelayedTeleportToPartyAsPartyLeader(hero, party);
				return;
			}
			this._partiesThatWaitingToDisband.Add(party, CampaignTime.DaysFromNow(1f));
		}

		// Token: 0x06004097 RID: 16535 RVA: 0x0011B754 File Offset: 0x00119954
		private void OnPartyDisbandCanceled(MobileParty party)
		{
			if (this._partiesThatWaitingToDisband.ContainsKey(party))
			{
				this._partiesThatWaitingToDisband.Remove(party);
			}
		}

		// Token: 0x06004098 RID: 16536 RVA: 0x0011B774 File Offset: 0x00119974
		private void HourlyTick()
		{
			List<MobileParty> list = new List<MobileParty>();
			foreach (KeyValuePair<MobileParty, CampaignTime> keyValuePair in this._partiesThatWaitingToDisband)
			{
				if (keyValuePair.Value.IsPast || (keyValuePair.Value == CampaignTime.Never && (!keyValuePair.Key.IsCurrentlyAtSea || keyValuePair.Key.CurrentSettlement != null)))
				{
					keyValuePair.Key.IsDisbanding = true;
					list.Add(keyValuePair.Key);
				}
			}
			foreach (MobileParty key in list)
			{
				this._partiesThatWaitingToDisband.Remove(key);
			}
		}

		// Token: 0x06004099 RID: 16537 RVA: 0x0011B874 File Offset: 0x00119A74
		private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase destroyerParty)
		{
			if (this._partiesThatWaitingToDisband.ContainsKey(mobileParty))
			{
				this._partiesThatWaitingToDisband.Remove(mobileParty);
			}
		}

		// Token: 0x0600409A RID: 16538 RVA: 0x0011B891 File Offset: 0x00119A91
		private void OnHeroTeleportationRequested(Hero hero, Settlement targetSettlement, MobileParty targetParty, TeleportHeroAction.TeleportationDetail detail)
		{
			if (targetParty != null && detail == TeleportHeroAction.TeleportationDetail.DelayedTeleportToPartyAsPartyLeader && this._partiesThatWaitingToDisband.ContainsKey(targetParty))
			{
				this._partiesThatWaitingToDisband.Remove(targetParty);
			}
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x0011B8B8 File Offset: 0x00119AB8
		private void OnHeroPrisonerTaken(PartyBase capturer, Hero prisoner)
		{
			if (prisoner == Hero.MainHero)
			{
				foreach (WarPartyComponent warPartyComponent in Clan.PlayerClan.WarPartyComponents)
				{
					if (warPartyComponent.MobileParty != null && warPartyComponent.MobileParty.LeaderHero == null)
					{
						CampaignEventDispatcher.Instance.OnPartyLeaderChangeOfferCanceled(warPartyComponent.MobileParty);
					}
				}
			}
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x0011B938 File Offset: 0x00119B38
		private void DailyTickParty(MobileParty mobileParty)
		{
			if (mobileParty.IsDisbanding && mobileParty.MapEvent == null && mobileParty.IsActive)
			{
				this.CheckDisbandedPartyDaily(mobileParty, mobileParty.TargetSettlement);
			}
		}

		// Token: 0x0600409D RID: 16541 RVA: 0x0011B960 File Offset: 0x00119B60
		private void OnSettlementLeft(MobileParty mobileParty, Settlement settlement)
		{
			if (mobileParty.IsCaravan && mobileParty.ActualClan == Clan.PlayerClan && !mobileParty.IsDisbanding && this._partiesThatWaitingToDisband.ContainsKey(mobileParty) && mobileParty.CurrentSettlement == null && mobileParty.TargetSettlement != null)
			{
				Settlement settlement2;
				MobileParty.NavigationType navigationType;
				bool isTargetingThePort;
				this.GetTargetSettlementForDisbandingParty(mobileParty, out settlement2, out navigationType, out isTargetingThePort);
				if (settlement2 != null)
				{
					mobileParty.SetMoveGoToSettlement(settlement2, navigationType, isTargetingThePort);
				}
			}
		}

		// Token: 0x0600409E RID: 16542 RVA: 0x0011B9C4 File Offset: 0x00119BC4
		private void HourlyTickParty(MobileParty party)
		{
			if (this._partiesThatWaitingToDisband.ContainsKey(party) && !party.IsCurrentlyAtSea && this._partiesThatWaitingToDisband[party] == CampaignTime.Never)
			{
				this._partiesThatWaitingToDisband[party] = CampaignTime.DaysFromNow(1f);
				Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(new PartyLeaderChangeNotification(party, new TextObject("{=QSaufZ9i}One of your parties has lost its leader. It will disband after a day has passed. You can assign a new clan member to lead it, if you wish to keep the party.", null)));
			}
			if (party.DefaultBehavior == AiBehavior.Hold && party.Ai.DoNotMakeNewDecisions && (party.IsDisbanding || this._partiesThatWaitingToDisband.ContainsKey(party)))
			{
				Settlement settlement;
				MobileParty.NavigationType navigationType;
				bool isTargetingThePort;
				this.GetTargetSettlementForDisbandingParty(party, out settlement, out navigationType, out isTargetingThePort);
				if (settlement != null)
				{
					party.SetMoveGoToSettlement(settlement, navigationType, isTargetingThePort);
				}
			}
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x0011BA7C File Offset: 0x00119C7C
		private void GetTargetSettlementForDisbandingParty(MobileParty mobileParty, out Settlement targetSettlement, out MobileParty.NavigationType bestNavigationType, out bool isTargetingPort)
		{
			float num = 0f;
			targetSettlement = null;
			bestNavigationType = MobileParty.NavigationType.None;
			isTargetingPort = false;
			foreach (Settlement settlement in mobileParty.MapFaction.Settlements)
			{
				if (settlement.IsFortification)
				{
					if (settlement == mobileParty.CurrentSettlement)
					{
						bestNavigationType = mobileParty.NavigationCapability;
						isTargetingPort = !mobileParty.HasLandNavigationCapability;
						targetSettlement = settlement;
						break;
					}
					MobileParty.NavigationType navigationType;
					float num2;
					bool flag;
					this.CalculateTargetSettlementScore(mobileParty, settlement, out navigationType, out num2, out flag);
					if (num2 > num)
					{
						targetSettlement = settlement;
						num = num2;
						bestNavigationType = navigationType;
						isTargetingPort = flag;
					}
				}
			}
			if (targetSettlement == null)
			{
				float num3 = Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(mobileParty.IsCurrentlyAtSea ? MobileParty.NavigationType.Naval : MobileParty.NavigationType.Default) * 2f;
				int num4 = -1;
				Func<Settlement, bool> <>9__1;
				do
				{
					MobileParty mobileParty2 = mobileParty;
					MobileParty.NavigationType navigationCapability = mobileParty.NavigationCapability;
					float maxDistance = num3;
					int lastIndex = num4;
					Func<Settlement, bool> condition;
					if ((condition = <>9__1) == null)
					{
						condition = (<>9__1 = ((Settlement s) => s.OwnerClan != null && !s.OwnerClan.IsAtWarWith(mobileParty.MapFaction) && s.IsFortification));
					}
					num4 = SettlementHelper.FindNextSettlementAroundMobileParty(mobileParty2, navigationCapability, maxDistance, lastIndex, condition);
					if (num4 >= 0)
					{
						Settlement settlement2 = Settlement.All[num4];
						MobileParty.NavigationType navigationType2;
						float num5;
						bool flag2;
						this.CalculateTargetSettlementScore(mobileParty, settlement2, out navigationType2, out num5, out flag2);
						if (num5 > num)
						{
							targetSettlement = settlement2;
							num = num5;
							bestNavigationType = navigationType2;
							isTargetingPort = flag2;
						}
					}
				}
				while (num4 >= 0);
			}
			if (targetSettlement == null)
			{
				targetSettlement = SettlementHelper.FindNearestFortificationToMobileParty(mobileParty, mobileParty.NavigationCapability, (Settlement x) => x.OwnerClan != null && !x.OwnerClan.IsAtWarWith(mobileParty.MapFaction));
			}
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x0011BC24 File Offset: 0x00119E24
		private void CalculateTargetSettlementScore(MobileParty disbandParty, Settlement settlement, out MobileParty.NavigationType bestNavigationType, out float bestScore, out bool isTargetingPort)
		{
			isTargetingPort = false;
			float num;
			bool flag;
			AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(disbandParty, settlement, false, out bestNavigationType, out num, out flag);
			if (settlement.HasPort && disbandParty.HasNavalNavigationCapability)
			{
				MobileParty.NavigationType navigationType;
				float num2;
				AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(disbandParty, settlement, true, out navigationType, out num2, out flag);
				if (num2 < num)
				{
					num = num2;
					bestNavigationType = navigationType;
					isTargetingPort = true;
				}
			}
			float num3 = MathF.Pow(1f - 0.95f * (MathF.Min(Campaign.MapDiagonal, num) / Campaign.MapDiagonal), 3f);
			Hero owner = disbandParty.Party.Owner;
			float num4;
			if (((owner != null) ? owner.Clan : null) != settlement.OwnerClan)
			{
				Hero owner2 = disbandParty.Party.Owner;
				num4 = ((((owner2 != null) ? owner2.MapFaction : null) == settlement.MapFaction) ? 0.1f : 0.01f);
			}
			else
			{
				num4 = 1f;
			}
			float num5 = num4;
			float num6 = (disbandParty.DefaultBehavior == AiBehavior.GoToSettlement && disbandParty.TargetSettlement == settlement) ? 1f : 0.3f;
			bestScore = num3 * num5 * num6;
		}

		// Token: 0x060040A1 RID: 16545 RVA: 0x0011BD14 File Offset: 0x00119F14
		private void OnPartyDisbanded(MobileParty disbandParty, Settlement relatedSettlement)
		{
			if (relatedSettlement != null && !disbandParty.IsCustomParty)
			{
				if (relatedSettlement.IsFortification)
				{
					if (!relatedSettlement.IsUnderSiege)
					{
						this.MergeDisbandPartyToFortification(disbandParty, relatedSettlement);
						return;
					}
				}
				else if (relatedSettlement.IsVillage && relatedSettlement.Village.VillageState == Village.VillageStates.Normal)
				{
					this.MergeDisbandPartyToVillage(disbandParty, relatedSettlement);
				}
			}
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x0011BD64 File Offset: 0x00119F64
		private void MergeDisbandPartyToFortification(MobileParty disbandParty, Settlement relatedSettlement)
		{
			if (disbandParty.PrisonRoster.TotalHeroes > 0)
			{
				TroopRoster troopRoster = null;
				foreach (TroopRosterElement troopRosterElement in disbandParty.PrisonRoster.GetTroopRoster())
				{
					if (troopRosterElement.Character.HeroObject != null)
					{
						if (troopRosterElement.Character.HeroObject.MapFaction.IsAtWarWith(relatedSettlement.MapFaction))
						{
							if (troopRoster == null)
							{
								troopRoster = TroopRoster.CreateDummyTroopRoster();
							}
							TransferPrisonerAction.Apply(troopRosterElement.Character, disbandParty.Party, relatedSettlement.Party);
							troopRoster.Add(troopRosterElement);
						}
						else
						{
							EndCaptivityAction.ApplyByEscape(troopRosterElement.Character.HeroObject, null, true);
						}
					}
				}
				if (troopRoster != null)
				{
					CampaignEventDispatcher.Instance.OnPrisonerDonatedToSettlement(disbandParty, troopRoster.ToFlattenedRoster(), relatedSettlement);
				}
			}
			if (disbandParty.PrisonRoster.TotalManCount > 0)
			{
				SellPrisonersAction.ApplyForAllPrisoners(disbandParty.Party, relatedSettlement.Party);
			}
			if (disbandParty.MemberRoster.TotalManCount > 0)
			{
				if (disbandParty.MapFaction == relatedSettlement.MapFaction)
				{
					if (relatedSettlement.Town.GarrisonParty == null)
					{
						relatedSettlement.AddGarrisonParty();
					}
					float num = 0f;
					foreach (TroopRosterElement troopRosterElement2 in disbandParty.MemberRoster.GetTroopRoster())
					{
						num += (float)troopRosterElement2.Number * Campaign.Current.Models.PrisonerDonationModel.CalculateInfluenceGainAfterTroopDonation(disbandParty.Party, troopRosterElement2.Character, relatedSettlement);
					}
					relatedSettlement.Town.GarrisonParty.Party.MemberRoster.Add(disbandParty.MemberRoster);
					GainKingdomInfluenceAction.ApplyForDonatePrisoners(disbandParty, num);
				}
				disbandParty.MemberRoster.Clear();
			}
		}

		// Token: 0x060040A3 RID: 16547 RVA: 0x0011BF40 File Offset: 0x0011A140
		private void MergeDisbandPartyToVillage(MobileParty disbandParty, Settlement settlement)
		{
			if (disbandParty.PrisonRoster.TotalHeroes > 0)
			{
				foreach (TroopRosterElement troopRosterElement in disbandParty.PrisonRoster.GetTroopRoster())
				{
					if (troopRosterElement.Character.HeroObject != null)
					{
						EndCaptivityAction.ApplyByEscape(troopRosterElement.Character.HeroObject, null, true);
					}
				}
			}
			if (disbandParty.PrisonRoster.TotalManCount > 0)
			{
				disbandParty.PrisonRoster.Clear();
			}
			if (disbandParty.MemberRoster.TotalManCount > 0)
			{
				float num = (float)disbandParty.MemberRoster.TotalManCount * 0.5f;
				settlement.Militia += num;
			}
		}

		// Token: 0x060040A4 RID: 16548 RVA: 0x0011C008 File Offset: 0x0011A208
		private void CheckDisbandedPartyDaily(MobileParty disbandParty, Settlement settlement)
		{
			if (disbandParty.MemberRoster.Count == 0)
			{
				DestroyPartyAction.Apply(null, disbandParty);
				return;
			}
			if (settlement != null || disbandParty.StationaryStartTime.ElapsedDaysUntilNow < 0.125f)
			{
				if (settlement != null && settlement == disbandParty.CurrentSettlement)
				{
					DestroyPartyAction.ApplyForDisbanding(disbandParty, settlement);
				}
				return;
			}
			Settlement currentSettlementOfMobilePartyForAICalculation = MobilePartyHelper.GetCurrentSettlementOfMobilePartyForAICalculation(disbandParty);
			if (currentSettlementOfMobilePartyForAICalculation != null)
			{
				DestroyPartyAction.ApplyForDisbanding(disbandParty, currentSettlementOfMobilePartyForAICalculation);
				return;
			}
			if (disbandParty.MemberRoster.TotalHeroes > 0)
			{
				foreach (TroopRosterElement troopRosterElement in disbandParty.MemberRoster.GetTroopRoster())
				{
					if (troopRosterElement.Character.IsHero && !troopRosterElement.Character.IsPlayerCharacter && !troopRosterElement.Character.HeroObject.IsDead)
					{
						MakeHeroFugitiveAction.Apply(troopRosterElement.Character.HeroObject, false);
					}
				}
			}
			DestroyPartyAction.Apply(null, disbandParty);
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x0011C104 File Offset: 0x0011A304
		private void AddDialogs(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddDialogLine("disbanding_leaderless_party_start", "start", "disbanding_leaderless_party_start_response", "{=!}{EXPLANATION}", new ConversationSentence.OnConditionDelegate(this.disbanding_leaderless_party_start_on_condition), null, 500, null);
			campaignGameStarter.AddPlayerLine("disbanding_leaderless_party_answer_take_party", "disbanding_leaderless_party_start_response", "close_window", "{=eyZo8ZTk}Let me inspect the party troops.", new ConversationSentence.OnConditionDelegate(this.disbanding_leaderless_party_join_main_party_answer_condition), new ConversationSentence.OnConsequenceDelegate(this.disbanding_leaderless_party_join_main_party_answer_on_consequence), 100, null, null);
			campaignGameStarter.AddPlayerLine("disbanding_leaderless_party_answer_attack_neutral", "disbanding_leaderless_party_start_response", "attack_disbanding_party_neutral_response", "{=SXgm2b1M}You're not going anywhere. Not with your valuables, anyway.", new ConversationSentence.OnConditionDelegate(this.attack_neutral_disbanding_party_condition), null, 100, null, null);
			campaignGameStarter.AddDialogLine("disbanding_leaderless_party_answer_attack_neutral_di", "attack_disbanding_party_neutral_response", "attack_disbanding_party_neutral_player_response", "{=CgS44dOE}Are you mad? We're not your enemy.", null, null, 100, null);
			campaignGameStarter.AddPlayerLine("disbanding_leaderless_party_answer_attack_neutral_2", "attack_disbanding_party_neutral_player_response", "close_window", "{=Mt5F4wE2}No, you're my prey. Prepare to fight!", null, new ConversationSentence.OnConsequenceDelegate(this.attack_disbanding_party_consequence), 100, null, null);
			campaignGameStarter.AddPlayerLine("disbanding_leaderless_party_answer_attack_neutral_3", "attack_disbanding_party_neutral_player_response", "close_window", "{=XrQBTVis}I don't know what I was thinking. Go on, then...", null, new ConversationSentence.OnConsequenceDelegate(this.disbanding_leaderless_party_answer_on_consequence), 100, null, null);
			campaignGameStarter.AddPlayerLine("disbanding_leaderless_party_answer_attack_enemy", "disbanding_leaderless_party_start_response", "attack_disbanding_enemy_response", "{=WwLy9Src}You know we're at war. I can't just let you go.", new ConversationSentence.OnConditionDelegate(this.attack_enemy_disbanding_party_condition), null, 100, null, null);
			campaignGameStarter.AddDialogLine("disbanding_leaderless_party_answer", "attack_disbanding_enemy_response", "close_window", "{=jBN2LlgF}We'll fight to our last drop of blood!", null, new ConversationSentence.OnConsequenceDelegate(this.attack_disbanding_party_consequence), 100, null);
			campaignGameStarter.AddPlayerLine("disbanding_leaderless_party_answer_2", "disbanding_leaderless_party_start_response", "close_window", "{=disband_party_campaign_behaviorbdisbanding_leaderless_party_answer}Well... Go on, then.", null, new ConversationSentence.OnConsequenceDelegate(this.disbanding_leaderless_party_answer_on_consequence), 100, null, null);
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x0011C2A0 File Offset: 0x0011A4A0
		private bool disbanding_leaderless_party_start_on_condition()
		{
			bool flag = MobileParty.ConversationParty != null && MobileParty.ConversationParty.IsLordParty && (MobileParty.ConversationParty.LeaderHero == null || MobileParty.ConversationParty.IsDisbanding || this.IsPartyWaitingForDisband(MobileParty.ConversationParty));
			if (flag)
			{
				if (MobileParty.ConversationParty.LeaderHero == null)
				{
					if (MobileParty.ConversationParty.TargetSettlement != null)
					{
						TextObject textObject = new TextObject("{=9IwzVbJf}We recently lost our leader, now we are traveling to {TARGET_SETTLEMENT}. We will rejoin the garrison unless we are assigned a new leader.", null);
						textObject.SetTextVariable("TARGET_SETTLEMENT", MobileParty.ConversationParty.TargetSettlement.EncyclopediaLinkWithName);
						MBTextManager.SetTextVariable("EXPLANATION", textObject, false);
						return flag;
					}
					MBTextManager.SetTextVariable("EXPLANATION", new TextObject("{=COEifaao}We recently lost our leader. We are now waiting for new orders.", null), false);
					return flag;
				}
				else
				{
					if (MobileParty.ConversationParty.TargetSettlement != null)
					{
						TextObject textObject2 = new TextObject("{=uZIlfFa2}We're disbanding. We're all going to {TARGET_SETTLEMENT_LINK}, then we're going our separate ways.", null);
						textObject2.SetTextVariable("TARGET_SETTLEMENT_LINK", MobileParty.ConversationParty.TargetSettlement.EncyclopediaLinkWithName);
						MBTextManager.SetTextVariable("EXPLANATION", textObject2, false);
						return flag;
					}
					MBTextManager.SetTextVariable("EXPLANATION", new TextObject("{=G1PN6ku4}We're disbanding.", null), false);
				}
			}
			return flag;
		}

		// Token: 0x060040A7 RID: 16551 RVA: 0x0011C3A8 File Offset: 0x0011A5A8
		private bool disbanding_leaderless_party_join_main_party_answer_condition()
		{
			MobileParty conversationParty = MobileParty.ConversationParty;
			return conversationParty != null && ((conversationParty.Party.Owner != null && conversationParty.Party.Owner.Clan != null && conversationParty.Party.Owner.Clan == Clan.PlayerClan) || (conversationParty.ActualClan != null && conversationParty.ActualClan == Clan.PlayerClan));
		}

		// Token: 0x060040A8 RID: 16552 RVA: 0x0011C40F File Offset: 0x0011A60F
		private void disbanding_leaderless_party_join_main_party_answer_on_consequence()
		{
			if (PlayerEncounter.Current != null)
			{
				PlayerEncounter.LeaveEncounter = true;
			}
			PartyScreenHelper.OpenScreenAsManageTroopsAndPrisoners(MobileParty.ConversationParty, new PartyScreenClosedDelegate(PartyScreenHelper.OpenScreenAsManagePlayerClanPartyClosed));
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x0011C434 File Offset: 0x0011A634
		private void disbanding_leaderless_party_answer_on_consequence()
		{
			if (PlayerEncounter.Current != null)
			{
				PlayerEncounter.LeaveEncounter = true;
			}
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x0011C444 File Offset: 0x0011A644
		private bool attack_neutral_disbanding_party_condition()
		{
			return MobileParty.ConversationParty != null && MobileParty.ConversationParty.MapFaction != Clan.PlayerClan.MapFaction && !FactionManager.IsAtWarAgainstFaction(Hero.MainHero.MapFaction, MobileParty.ConversationParty.MapFaction) && !MobileParty.MainParty.IsInNavalAutoTravel;
		}

		// Token: 0x060040AB RID: 16555 RVA: 0x0011C498 File Offset: 0x0011A698
		private bool attack_enemy_disbanding_party_condition()
		{
			return MobileParty.ConversationParty != null && MobileParty.ConversationParty.MapFaction != Clan.PlayerClan.MapFaction && FactionManager.IsAtWarAgainstFaction(Hero.MainHero.MapFaction, MobileParty.ConversationParty.MapFaction) && !MobileParty.MainParty.IsInNavalAutoTravel;
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x0011C4EC File Offset: 0x0011A6EC
		private void attack_disbanding_party_consequence()
		{
			BeHostileAction.ApplyEncounterHostileAction(PartyBase.MainParty, MobileParty.ConversationParty.Party);
		}

		// Token: 0x04001394 RID: 5012
		private const int DisbandDelayTimeAsDays = 1;

		// Token: 0x04001395 RID: 5013
		private const float RemoveDisbandingPartyAfterHoldForDays = 0.125f;

		// Token: 0x04001396 RID: 5014
		private const int DisbandPartySizeLimitForAIParties = 10;

		// Token: 0x04001397 RID: 5015
		private Dictionary<MobileParty, CampaignTime> _partiesThatWaitingToDisband = new Dictionary<MobileParty, CampaignTime>();
	}
}
