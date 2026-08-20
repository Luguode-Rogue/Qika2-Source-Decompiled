using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.AiBehaviors
{
	// Token: 0x02000495 RID: 1173
	public class AiVisitSettlementBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004B56 RID: 19286 RVA: 0x0017E350 File Offset: 0x0017C550
		private static float GetMaximumDistanceAsDays(MobileParty.NavigationType navigationType)
		{
			return Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(navigationType) * 4f / (Campaign.Current.EstimatedAverageLordPartySpeed * (float)CampaignTime.HoursInDay);
		}

		// Token: 0x06004B57 RID: 19287 RVA: 0x0017E375 File Offset: 0x0017C575
		private float MaximumMeaningfulDistanceAsDays(MobileParty.NavigationType navigationType)
		{
			return AiVisitSettlementBehavior.GetMaximumDistanceAsDays(navigationType) * 0.7f;
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06004B58 RID: 19288 RVA: 0x0017E383 File Offset: 0x0017C583
		private static float SearchForNeutralSettlementRadiusAsDays
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06004B59 RID: 19289 RVA: 0x0017E38A File Offset: 0x0017C58A
		private float NumberOfHoursAtDay
		{
			get
			{
				return (float)Campaign.Current.Models.CampaignTimeModel.HoursInDay;
			}
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06004B5A RID: 19290 RVA: 0x0017E3A1 File Offset: 0x0017C5A1
		private float IdealTimePeriodForVisitingOwnedSettlement
		{
			get
			{
				return (float)Campaign.Current.Models.CampaignTimeModel.HoursInDay * 15f;
			}
		}

		// Token: 0x06004B5B RID: 19291 RVA: 0x0017E3C0 File Offset: 0x0017C5C0
		public override void RegisterEvents()
		{
			CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, new Action<MobileParty, PartyThinkParams>(this.AiHourlyTick));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.OnHourlyTick));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
		}

		// Token: 0x06004B5C RID: 19292 RVA: 0x0017E440 File Offset: 0x0017C640
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this._disbandPartyCampaignBehavior = Campaign.Current.GetCampaignBehavior<IDisbandPartyCampaignBehavior>();
		}

		// Token: 0x06004B5D RID: 19293 RVA: 0x0017E452 File Offset: 0x0017C652
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			this.RefreshTheTargetingSettlementDictionary();
		}

		// Token: 0x06004B5E RID: 19294 RVA: 0x0017E45A File Offset: 0x0017C65A
		private void OnGameLoaded(CampaignGameStarter campaignGameStarter)
		{
			this.RefreshTheTargetingSettlementDictionary();
		}

		// Token: 0x06004B5F RID: 19295 RVA: 0x0017E462 File Offset: 0x0017C662
		private void OnHourlyTick()
		{
			this.RefreshTheTargetingSettlementDictionary();
		}

		// Token: 0x06004B60 RID: 19296 RVA: 0x0017E46C File Offset: 0x0017C66C
		private void RefreshTheTargetingSettlementDictionary()
		{
			foreach (Settlement settlement in Settlement.All)
			{
				if (settlement.IsFortification || settlement.IsVillage)
				{
					this._numberOfAlliedMobilePartiesTargetingSettlement[settlement] = 0;
				}
			}
			foreach (MobileParty mobileParty in MobileParty.AllLordParties)
			{
				if ((mobileParty.Army == null || mobileParty.AttachedTo == null || mobileParty.Army.LeaderParty == mobileParty) && mobileParty.TargetSettlement != null && mobileParty.CurrentSettlement != mobileParty.TargetSettlement && mobileParty.TargetSettlement.MapFaction == mobileParty.MapFaction)
				{
					Army army = mobileParty.Army;
					int num = (army != null) ? army.LeaderPartyAndAttachedPartiesCount : 1;
					Dictionary<Settlement, int> numberOfAlliedMobilePartiesTargetingSettlement = this._numberOfAlliedMobilePartiesTargetingSettlement;
					Settlement targetSettlement = mobileParty.TargetSettlement;
					numberOfAlliedMobilePartiesTargetingSettlement[targetSettlement] += num;
				}
			}
		}

		// Token: 0x06004B61 RID: 19297 RVA: 0x0017E594 File Offset: 0x0017C794
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004B62 RID: 19298 RVA: 0x0017E598 File Offset: 0x0017C798
		private void AiHourlyTick(MobileParty mobileParty, PartyThinkParams p)
		{
			Settlement currentSettlement = mobileParty.CurrentSettlement;
			if (((currentSettlement != null) ? currentSettlement.SiegeEvent : null) != null)
			{
				return;
			}
			Settlement currentSettlementOfMobilePartyForAICalculation = MobilePartyHelper.GetCurrentSettlementOfMobilePartyForAICalculation(mobileParty);
			if (mobileParty.IsBandit)
			{
				this.CalculateVisitHideoutScoresForBanditParty(mobileParty, currentSettlementOfMobilePartyForAICalculation, p);
				return;
			}
			IFaction mapFaction = mobileParty.MapFaction;
			if (mobileParty.IsMilitia || mobileParty.IsCaravan || mobileParty.IsPatrolParty || mobileParty.IsVillager || (!mapFaction.IsMinorFaction && !mapFaction.IsKingdomFaction && (mobileParty.LeaderHero == null || !mobileParty.LeaderHero.IsLord)))
			{
				return;
			}
			if (mobileParty.Army == null || mobileParty.AttachedTo == null || mobileParty.Army.LeaderParty == mobileParty)
			{
				Hero leaderHero = mobileParty.LeaderHero;
				ValueTuple<float, float, int, int> valueTuple = this.CalculatePartyParameters(mobileParty);
				float item = valueTuple.Item1;
				float item2 = valueTuple.Item2;
				int item3 = valueTuple.Item3;
				int item4 = valueTuple.Item4;
				float num = item2 / Math.Min(1f, Math.Max(0.1f, item));
				float num2 = (num >= 1f) ? 0.33f : ((MathF.Max(1f, MathF.Min(2f, num)) - 0.5f) / 1.5f);
				float num3 = mobileParty.Food;
				float num4 = -mobileParty.FoodChange;
				int num5 = mobileParty.PartyTradeGold;
				if (mobileParty.Army != null && mobileParty == mobileParty.Army.LeaderParty)
				{
					foreach (MobileParty mobileParty2 in mobileParty.Army.LeaderParty.AttachedParties)
					{
						num3 += mobileParty2.Food;
						num4 += -mobileParty2.FoodChange;
						num5 += mobileParty2.PartyTradeGold;
					}
				}
				float num6 = 1f;
				if (leaderHero != null && mobileParty.IsLordParty)
				{
					num6 = this.CalculateSellItemScore(mobileParty);
				}
				int num7 = mobileParty.Party.PrisonerSizeLimit;
				if (mobileParty.Army != null)
				{
					foreach (MobileParty mobileParty3 in mobileParty.Army.LeaderParty.AttachedParties)
					{
						num7 += mobileParty3.Party.PrisonerSizeLimit;
					}
				}
				this._settlementsNavigationData.Clear();
				AiVisitSettlementBehavior.FillSettlementsToVisitWithDistancesAsDays(mobileParty, this._settlementsNavigationData);
				float num8 = PartyBaseHelper.FindPartySizeNormalLimit(mobileParty);
				float num9 = 2000f;
				float num10 = 2000f;
				if (leaderHero != null)
				{
					num9 = HeroHelper.StartRecruitingMoneyLimitForClanLeader(leaderHero);
					num10 = HeroHelper.StartRecruitingMoneyLimit(leaderHero);
				}
				float num11 = 0.2f;
				float num12 = 1f;
				this._settlementsNavigationData.Sort();
				foreach (AiVisitSettlementBehavior.SettlementNavigationData settlementNavigationData in this._settlementsNavigationData)
				{
					Settlement settlement = settlementNavigationData.Settlement;
					MobileParty.NavigationType bestNavigationType = settlementNavigationData.BestNavigationType;
					float distance = settlementNavigationData.Distance;
					bool isFromPort = settlementNavigationData.IsFromPort;
					bool isTargetingPortBetter = settlementNavigationData.IsTargetingPortBetter;
					float num13 = 1.6f;
					if (mobileParty.IsDisbanding)
					{
						goto IL_2DE;
					}
					IDisbandPartyCampaignBehavior disbandPartyCampaignBehavior = this._disbandPartyCampaignBehavior;
					if (disbandPartyCampaignBehavior != null && disbandPartyCampaignBehavior.IsPartyWaitingForDisband(mobileParty))
					{
						goto IL_2DE;
					}
					if (leaderHero == null)
					{
						bool flag;
						float visitingNearbySettlementScore = this.CalculateMergeScoreForLeaderlessParty(mobileParty, settlement, distance, out flag);
						if (flag)
						{
							this.AddBehaviorTupleWithScore(p, settlement, visitingNearbySettlementScore, bestNavigationType, isFromPort, isTargetingPortBetter);
						}
					}
					else
					{
						if (distance >= this.MaximumMeaningfulDistanceAsDays(bestNavigationType))
						{
							this.AddBehaviorTupleWithScore(p, settlement, 0.025f, bestNavigationType, isFromPort, isTargetingPortBetter);
							continue;
						}
						float num14 = MathF.Max(num11, distance);
						float num15 = 1f;
						if (distance > num11)
						{
							num15 = num12 / (num12 - num11 + distance);
						}
						float num16 = num15;
						if (item < 0.6f)
						{
							num16 = MathF.Pow(num15, MathF.Pow(0.6f / MathF.Max(0.15f, item), 0.3f));
						}
						float num17 = 1f;
						float num18 = (float)item3 / (float)item4;
						bool flag2 = mobileParty.Army != null && mobileParty.AttachedTo == null && mobileParty.Army.LeaderParty != mobileParty;
						if (settlement.IsFortification && num18 > 0.2f)
						{
							num17 = MBMath.Map(num18 - 0.2f, 0f, 0.8f, 1f, 5f);
							if (flag2 || mobileParty.MapEvent != null || mobileParty.SiegeEvent != null)
							{
								num17 *= 0.6f;
							}
						}
						float num19 = 1f;
						if (mobileParty.DefaultBehavior == AiBehavior.GoToSettlement && ((settlement == currentSettlementOfMobilePartyForAICalculation && currentSettlementOfMobilePartyForAICalculation.IsFortification) || (currentSettlementOfMobilePartyForAICalculation == null && settlement == mobileParty.TargetSettlement)))
						{
							num19 = 1.2f;
						}
						else if (currentSettlementOfMobilePartyForAICalculation == null && settlement == mobileParty.LastVisitedSettlement)
						{
							num19 = 0.8f;
						}
						float num20 = (num18 > 0.2f) ? 1f : 0.16f;
						float num21 = Math.Max(0f, num3) / num4;
						if (num4 > 0f && (mobileParty.BesiegedSettlement == null || num21 <= 1f) && num5 > 100 && (settlement.IsTown || (settlement.IsVillage && mobileParty.Army == null)))
						{
							float neededFoodsInDaysThresholdForSiege = Campaign.Current.Models.MobilePartyAIModel.NeededFoodsInDaysThresholdForSiege;
							if (num21 < neededFoodsInDaysThresholdForSiege)
							{
								float num22 = (float)((int)(num4 * ((num21 < 1f && settlement.IsVillage) ? Campaign.Current.Models.PartyFoodBuyingModel.MinimumDaysFoodToLastWhileBuyingFoodFromVillage : Campaign.Current.Models.PartyFoodBuyingModel.MinimumDaysFoodToLastWhileBuyingFoodFromTown)) + 1);
								float num23 = neededFoodsInDaysThresholdForSiege * 0.5f;
								float num24 = num23 - Math.Min(num23, Math.Max(0f, num21 - 1f));
								float num25 = num22 + 20f * (float)(settlement.IsTown ? 2 : 1) * ((num14 > num12) ? 1f : (num14 / num12));
								int val = (int)((float)(num5 - 100) / Campaign.Current.Models.PartyFoodBuyingModel.LowCostFoodPriceAverage);
								num20 += num24 * num24 * 0.093f * ((num21 < num23) ? (15f + 0.5f * (num23 - num21)) : 1f) * Math.Min(num25, (float)Math.Min(val, settlement.ItemRoster.TotalFood)) / num25;
							}
						}
						float num26 = 0f;
						int num27 = 0;
						float num28 = 1f;
						if (!settlement.IsCastle && item < 1f && mobileParty.GetAvailableWageBudget() > 0)
						{
							int num29 = this._numberOfAlliedMobilePartiesTargetingSettlement[settlement];
							if (currentSettlementOfMobilePartyForAICalculation == settlement)
							{
								int num30 = num27;
								Army army = mobileParty.Army;
								num27 = num30 - ((army != null) ? army.LeaderPartyAndAttachedPartiesCount : 1);
								if (num27 < 0)
								{
									num27 = 0;
								}
							}
							if (mobileParty.TargetSettlement == settlement || (mobileParty.Army != null && mobileParty.Army.LeaderParty.TargetSettlement == settlement))
							{
								int num31 = num29;
								Army army2 = mobileParty.Army;
								num29 = num31 - ((army2 != null) ? army2.LeaderPartyAndAttachedPartiesCount : 1);
								if (num29 < 0)
								{
									num29 = 0;
								}
							}
							if (mobileParty.Army != null)
							{
								num29 += mobileParty.Army.LeaderPartyAndAttachedPartiesCount;
							}
							if (!mobileParty.Party.IsStarving && (float)mobileParty.PartyTradeGold > num10 && (leaderHero.Clan.Leader == leaderHero || (float)leaderHero.Clan.Gold > num9) && num8 > mobileParty.PartySizeRatio)
							{
								ValueTuple<int, float> approximateVolunteersCanBeRecruitedDataFromSettlement = this.GetApproximateVolunteersCanBeRecruitedDataFromSettlement(leaderHero, settlement);
								num26 = (float)approximateVolunteersCanBeRecruitedDataFromSettlement.Item1;
								if (num26 > 0f)
								{
									float item5 = approximateVolunteersCanBeRecruitedDataFromSettlement.Item2;
									num26 = Math.Min(num26, (float)MathF.Floor((float)mobileParty.GetAvailableWageBudget() / item5));
								}
							}
							float num32 = num26 * num15 / MathF.Sqrt((float)(1 + num27 + num29));
							float num33 = (num32 < 1f) ? num32 : ((float)Math.Pow((double)num32, (double)num2));
							num28 = Math.Max(Math.Min(1f, num20), Math.Max((mapFaction == settlement.MapFaction) ? 0.25f : 0.16f, num * Math.Max(1f, Math.Min(2f, num)) * num33 * (1f - 0.9f * num18) * (1f - 0.9f * num18)));
						}
						num13 *= num28 * num17 * num20 * num16;
						if (num13 >= 8f)
						{
							this.AddBehaviorTupleWithScore(p, settlement, num13, bestNavigationType, isFromPort, isTargetingPortBetter);
							break;
						}
						float num34 = 1f;
						if (num26 > 0f && !flag2)
						{
							num34 = 1f + ((mobileParty.DefaultBehavior == AiBehavior.GoToSettlement && settlement != currentSettlementOfMobilePartyForAICalculation && num14 < num11) ? (0.1f * MathF.Min(5f, num26) - 0.1f * MathF.Min(5f, num26) * (num14 / num11) * (num14 / num11)) : 0f);
						}
						float num35 = (settlement.IsCastle && !flag2 && num20 < 1f) ? 1.4f : 1f;
						num13 *= (settlement.IsTown ? num6 : 1f) * num34 * num35;
						if (num13 >= 8f)
						{
							this.AddBehaviorTupleWithScore(p, settlement, num13, bestNavigationType, isFromPort, isTargetingPortBetter);
							break;
						}
						int num36 = mobileParty.PrisonRoster.TotalRegulars;
						if (mobileParty.PrisonRoster.TotalHeroes > 0)
						{
							foreach (TroopRosterElement troopRosterElement in mobileParty.PrisonRoster.GetTroopRoster())
							{
								if (troopRosterElement.Character.IsHero && troopRosterElement.Character.HeroObject.Clan.IsAtWarWith(settlement.MapFaction))
								{
									num36 += 6;
								}
							}
						}
						float num37 = 1f;
						float num38 = 1f;
						if (mobileParty.Army != null && mobileParty.Army.LeaderParty.AttachedParties.Contains(mobileParty))
						{
							if (mobileParty.Army.LeaderParty != mobileParty)
							{
								num37 = ((float)mobileParty.Army.CohesionThresholdForDispersion - mobileParty.Army.Cohesion) / (float)mobileParty.Army.CohesionThresholdForDispersion;
							}
							num38 = ((MobileParty.MainParty != null && mobileParty.Army == MobileParty.MainParty.Army) ? 0.6f : 0.8f);
							foreach (MobileParty mobileParty4 in mobileParty.Army.LeaderParty.AttachedParties)
							{
								num36 += mobileParty4.PrisonRoster.TotalRegulars;
								if (mobileParty4.PrisonRoster.TotalHeroes > 0)
								{
									foreach (TroopRosterElement troopRosterElement2 in mobileParty4.PrisonRoster.GetTroopRoster())
									{
										if (troopRosterElement2.Character.IsHero && troopRosterElement2.Character.HeroObject.Clan.IsAtWarWith(settlement.MapFaction))
										{
											num36 += 6;
										}
									}
								}
							}
						}
						float num39 = settlement.IsFortification ? (1f + 2f * (float)(num36 / num7)) : 1f;
						float num40 = (mobileParty.DesiredAiNavigationType == bestNavigationType) ? 1.5f : 1f;
						float num41 = 1f;
						float num42 = 1f;
						float num43 = 1f;
						float num44 = 1f;
						float num45 = 1f;
						if (num20 <= 0.5f)
						{
							ValueTuple<float, float, float, float> valueTuple2 = this.CalculateBeingSettlementOwnerScores(mobileParty, settlement, currentSettlementOfMobilePartyForAICalculation, -1f, num15, item);
							num41 = valueTuple2.Item1;
							num42 = valueTuple2.Item2;
							num43 = valueTuple2.Item3;
							num44 = valueTuple2.Item4;
						}
						float num46 = 1f;
						if (settlement.HasPort && mobileParty.Ships.Any<Ship>())
						{
							float num47 = mobileParty.Ships.AverageQ((Ship x) => x.HitPoints / x.MaxHitPoints);
							if (num47 < 0.8f)
							{
								if (num47 > 0.6f)
								{
									num46 = 1.5f;
								}
								else if (num47 > 0.4f)
								{
									num46 = 1.75f;
								}
								else
								{
									num46 = 3f;
								}
							}
						}
						num13 *= num45 * num19 * num37 * num39 * num38 * num41 * num43 * num42 * num44 * num40 * num46;
					}
					IL_BFB:
					if (num13 > 0.025f)
					{
						this.AddBehaviorTupleWithScore(p, settlement, num13, bestNavigationType, isFromPort, isTargetingPortBetter);
						continue;
					}
					continue;
					IL_2DE:
					float visitingNearbySettlementScore2 = this.CalculateMergeScoreForDisbandingParty(mobileParty, settlement, distance);
					this.AddBehaviorTupleWithScore(p, settlement, visitingNearbySettlementScore2, bestNavigationType, isFromPort, isTargetingPortBetter);
					goto IL_BFB;
				}
			}
		}

		// Token: 0x06004B63 RID: 19299 RVA: 0x0017F26C File Offset: 0x0017D46C
		private ValueTuple<int, float> GetApproximateVolunteersCanBeRecruitedDataFromSettlement(Hero hero, Settlement settlement)
		{
			int num = 4;
			if (hero.MapFaction != settlement.MapFaction)
			{
				num = 2;
			}
			int num2 = 0;
			int num3 = 0;
			foreach (Hero hero2 in settlement.Notables)
			{
				if (hero2.IsAlive)
				{
					for (int i = 0; i < num; i++)
					{
						if (hero2.VolunteerTypes[i] != null)
						{
							num2++;
							num3 += Campaign.Current.Models.PartyWageModel.GetCharacterWage(hero2.VolunteerTypes[i]);
						}
					}
				}
			}
			if (num2 > 0)
			{
				num3 /= num2;
			}
			return new ValueTuple<int, float>(num2, (float)num3);
		}

		// Token: 0x06004B64 RID: 19300 RVA: 0x0017F32C File Offset: 0x0017D52C
		private float CalculateSellItemScore(MobileParty mobileParty)
		{
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < mobileParty.ItemRoster.Count; i++)
			{
				ItemRosterElement itemRosterElement = mobileParty.ItemRoster[i];
				if (itemRosterElement.EquipmentElement.Item.IsMountable)
				{
					num2 += (float)(itemRosterElement.Amount * itemRosterElement.EquipmentElement.Item.Value);
				}
				else if (!itemRosterElement.EquipmentElement.Item.IsFood)
				{
					num += (float)(itemRosterElement.Amount * itemRosterElement.EquipmentElement.Item.Value);
				}
			}
			float num3 = (num2 > (float)mobileParty.PartyTradeGold * 0.1f) ? MathF.Min(3f, MathF.Pow((num2 + 1000f) / ((float)mobileParty.PartyTradeGold * 0.1f + 1000f), 0.33f)) : 1f;
			float num4 = 1f + MathF.Min(3f, MathF.Pow(num / (((float)mobileParty.MemberRoster.TotalManCount + 5f) * 100f), 0.33f));
			float num5 = num3 * num4;
			if (mobileParty.Army != null)
			{
				num5 = MathF.Sqrt(num5);
			}
			return num5;
		}

		// Token: 0x06004B65 RID: 19301 RVA: 0x0017F474 File Offset: 0x0017D674
		private ValueTuple<float, float, int, int> CalculatePartyParameters(MobileParty mobileParty)
		{
			float num = 0f;
			int num2 = 0;
			int num3 = 0;
			float item;
			if (mobileParty.Army != null && (mobileParty.AttachedTo != null || mobileParty.Army.LeaderParty == mobileParty))
			{
				float num4 = 0f;
				foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
				{
					float partySizeRatio = mobileParty2.PartySizeRatio;
					num4 += partySizeRatio;
					num2 += mobileParty2.MemberRoster.TotalWounded;
					num3 += mobileParty2.MemberRoster.TotalManCount;
					float num5 = PartyBaseHelper.FindPartySizeNormalLimit(mobileParty2);
					num += num5;
				}
				item = num4 / (float)mobileParty.Army.Parties.Count;
				num /= (float)mobileParty.Army.Parties.Count;
			}
			else
			{
				item = mobileParty.PartySizeRatio;
				num2 += mobileParty.MemberRoster.TotalWounded;
				num3 += mobileParty.MemberRoster.TotalManCount;
				num += PartyBaseHelper.FindPartySizeNormalLimit(mobileParty);
			}
			return new ValueTuple<float, float, int, int>(item, num, num2, num3);
		}

		// Token: 0x06004B66 RID: 19302 RVA: 0x0017F594 File Offset: 0x0017D794
		private void CalculateVisitHideoutScoresForBanditParty(MobileParty mobileParty, Settlement currentSettlement, PartyThinkParams p)
		{
			if (!mobileParty.MapFaction.Culture.CanHaveSettlement)
			{
				return;
			}
			if (currentSettlement != null && currentSettlement.IsHideout)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < mobileParty.ItemRoster.Count; i++)
			{
				ItemRosterElement itemRosterElement = mobileParty.ItemRoster[i];
				num += itemRosterElement.Amount * itemRosterElement.EquipmentElement.Item.Value;
			}
			float num2 = 1f + 4f * Math.Min((float)num, 1000f) / 1000f;
			int num3 = 0;
			MBReadOnlyList<Hideout> allHideouts = Campaign.Current.AllHideouts;
			foreach (Hideout hideout in allHideouts)
			{
				if (hideout.Settlement.Culture == mobileParty.Party.Culture && hideout.IsInfested)
				{
					num3++;
				}
			}
			float num4 = 1f + 4f * (float)Math.Sqrt((double)(mobileParty.PrisonRoster.TotalManCount / mobileParty.Party.PrisonerSizeLimit));
			int numberOfMinimumBanditPartiesInAHideoutToInfestIt = Campaign.Current.Models.BanditDensityModel.NumberOfMinimumBanditPartiesInAHideoutToInfestIt;
			int numberOfMaximumBanditPartiesInEachHideout = Campaign.Current.Models.BanditDensityModel.NumberOfMaximumBanditPartiesInEachHideout;
			int numberOfMaximumHideoutsAtEachBanditFaction = Campaign.Current.Models.BanditDensityModel.NumberOfMaximumHideoutsAtEachBanditFaction;
			foreach (Hideout hideout2 in allHideouts)
			{
				Settlement settlement = hideout2.Settlement;
				if (settlement.Party.MapEvent == null && settlement.Culture == mobileParty.Party.Culture)
				{
					bool isTargetingPort = false;
					MobileParty.NavigationType navigationType;
					float num5;
					bool flag;
					AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(mobileParty, settlement, isTargetingPort, out navigationType, out num5, out flag);
					if (navigationType != MobileParty.NavigationType.None)
					{
						float averageDistanceBetweenClosestTwoTownsWithNavigationType = Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(navigationType);
						float num6 = averageDistanceBetweenClosestTwoTownsWithNavigationType * 6f / (Campaign.Current.EstimatedAverageBanditPartySpeed * (float)CampaignTime.HoursInDay);
						num5 = Math.Max(averageDistanceBetweenClosestTwoTownsWithNavigationType * 0.15f, num5);
						float num7 = num5 / (Campaign.Current.EstimatedAverageBanditPartySpeed * (float)CampaignTime.HoursInDay);
						float num8 = num6 / (num6 + num7);
						int num9 = 0;
						foreach (MobileParty mobileParty2 in settlement.Parties)
						{
							if (mobileParty2.IsBandit && !mobileParty2.IsBanditBossParty)
							{
								num9++;
							}
						}
						float num11;
						if (num9 < numberOfMinimumBanditPartiesInAHideoutToInfestIt)
						{
							float num10 = (float)(numberOfMaximumHideoutsAtEachBanditFaction - num3) / (float)numberOfMaximumHideoutsAtEachBanditFaction;
							num11 = ((num3 < numberOfMaximumHideoutsAtEachBanditFaction) ? (0.25f + 0.75f * num10) : 0f);
						}
						else
						{
							num11 = Math.Max(0f, 1f * (1f - (float)(Math.Min(numberOfMaximumBanditPartiesInEachHideout, num9) - numberOfMinimumBanditPartiesInAHideoutToInfestIt) / (float)(numberOfMaximumBanditPartiesInEachHideout - numberOfMinimumBanditPartiesInAHideoutToInfestIt)));
						}
						float num12 = (mobileParty.DefaultBehavior == AiBehavior.GoToSettlement && mobileParty.TargetSettlement == settlement) ? 1f : (MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat);
						float num13 = num8 * num11 * num2 * num12 * num4;
						if (num13 > 0f)
						{
							this.AddBehaviorTupleWithScore(p, hideout2.Settlement, num13, navigationType, false, false);
						}
					}
				}
			}
		}

		// Token: 0x06004B67 RID: 19303 RVA: 0x0017F938 File Offset: 0x0017DB38
		private ValueTuple<float, float, float, float> CalculateBeingSettlementOwnerScores(MobileParty mobileParty, Settlement settlement, Settlement currentSettlement, float idealGarrisonStrengthPerWalledCenter, float distanceScorePure, float averagePartySizeRatioToMaximumSize)
		{
			float num = 1f;
			float num2 = 1f;
			float num3 = 1f;
			float item = 1f;
			Hero leaderHero = mobileParty.LeaderHero;
			IFaction mapFaction = mobileParty.MapFaction;
			if (currentSettlement != settlement && (mobileParty.Army == null || mobileParty.Army.LeaderParty != mobileParty))
			{
				if (settlement.OwnerClan.Leader == leaderHero)
				{
					float currentTime = Campaign.CurrentTime;
					float lastVisitTimeOfOwner = settlement.LastVisitTimeOfOwner;
					float num4 = ((currentTime - lastVisitTimeOfOwner > this.NumberOfHoursAtDay) ? (currentTime - lastVisitTimeOfOwner) : ((this.NumberOfHoursAtDay - (currentTime - lastVisitTimeOfOwner)) * (this.IdealTimePeriodForVisitingOwnedSettlement / this.NumberOfHoursAtDay))) / this.IdealTimePeriodForVisitingOwnedSettlement;
					num += num4;
				}
				if (MBRandom.RandomFloatWithSeed((uint)mobileParty.RandomValue, (uint)CampaignTime.Now.ToDays) < 0.5f && settlement.IsFortification && leaderHero.Clan != Clan.PlayerClan && (settlement.OwnerClan.Leader == leaderHero || settlement.OwnerClan == leaderHero.Clan))
				{
					if (idealGarrisonStrengthPerWalledCenter.ApproximatelyEqualsTo(-1f, 1E-05f))
					{
						idealGarrisonStrengthPerWalledCenter = FactionHelper.FindIdealGarrisonStrengthPerWalledCenter(mapFaction as Kingdom, null);
					}
					int num5 = Campaign.Current.Models.SettlementGarrisonModel.FindNumberOfTroopsToTakeFromGarrison(mobileParty, settlement, idealGarrisonStrengthPerWalledCenter);
					if (num5 > 0)
					{
						num2 = 1f + MathF.Pow((float)num5, 0.67f);
						if (mobileParty.Army != null && mobileParty.Army.LeaderParty == mobileParty)
						{
							num2 = 1f + (num2 - 1f) / MathF.Sqrt((float)mobileParty.Army.Parties.Count);
						}
					}
				}
			}
			if (settlement == leaderHero.HomeSettlement && mobileParty.Army == null && !settlement.IsVillage)
			{
				float num6 = leaderHero.HomeSettlement.IsCastle ? 1.5f : 1f;
				if (currentSettlement == settlement)
				{
					num3 += 3000f * num6 / (250f + leaderHero.PassedTimeAtHomeSettlement * leaderHero.PassedTimeAtHomeSettlement);
				}
				else
				{
					num3 += 1000f * num6 / (250f + leaderHero.PassedTimeAtHomeSettlement * leaderHero.PassedTimeAtHomeSettlement);
				}
			}
			if (settlement != currentSettlement)
			{
				float num7 = 1f;
				if (mobileParty.LastVisitedSettlement == settlement)
				{
					num7 = 0.25f;
				}
				if (settlement.IsFortification && settlement.MapFaction == mapFaction && settlement.OwnerClan != Clan.PlayerClan)
				{
					float num8 = (settlement.Town.GarrisonParty != null) ? settlement.Town.GarrisonParty.Party.EstimatedStrength : 0f;
					float num9 = FactionHelper.OwnerClanEconomyEffectOnGarrisonSizeConstant(settlement.OwnerClan);
					float num10 = FactionHelper.SettlementProsperityEffectOnGarrisonSizeConstant(settlement.Town);
					float num11 = FactionHelper.SettlementFoodPotentialEffectOnGarrisonSizeConstant(settlement);
					if (idealGarrisonStrengthPerWalledCenter == -1f)
					{
						idealGarrisonStrengthPerWalledCenter = FactionHelper.FindIdealGarrisonStrengthPerWalledCenter(mapFaction as Kingdom, null);
					}
					float num12 = idealGarrisonStrengthPerWalledCenter;
					if (settlement.Town.GarrisonParty != null && settlement.Town.GarrisonParty.HasLimitedWage())
					{
						num12 = (float)settlement.Town.GarrisonParty.PaymentLimit / Campaign.Current.AverageWage;
					}
					else
					{
						if (mobileParty.Army != null)
						{
							num12 *= 0.75f;
						}
						num12 *= num9 * num10 * num11;
					}
					float num13 = num12;
					if (num8 < num13)
					{
						float num14 = (settlement.OwnerClan == leaderHero.Clan) ? 149f : 99f;
						if (settlement.OwnerClan == Clan.PlayerClan)
						{
							num14 *= 0.5f;
						}
						float num15 = 1f - num8 / num13;
						item = 1f + num14 * distanceScorePure * distanceScorePure * (averagePartySizeRatioToMaximumSize - 0.5f) * num15 * num15 * num15 * num7;
					}
				}
			}
			return new ValueTuple<float, float, float, float>(num, num2, num3, item);
		}

		// Token: 0x06004B68 RID: 19304 RVA: 0x0017FCDC File Offset: 0x0017DEDC
		private float CalculateMergeScoreForDisbandingParty(MobileParty disbandParty, Settlement settlement, float distanceAsDays)
		{
			float num = Campaign.MapDiagonal / (disbandParty._lastCalculatedSpeed * (float)CampaignTime.HoursInDay);
			float num2 = MathF.Pow(3.5f - 0.95f * (Math.Min(num, distanceAsDays) / num), 3f);
			Hero owner = disbandParty.Party.Owner;
			float num3;
			if (((owner != null) ? owner.Clan : null) != settlement.OwnerClan)
			{
				Hero owner2 = disbandParty.Party.Owner;
				num3 = ((((owner2 != null) ? owner2.MapFaction : null) == settlement.MapFaction) ? 0.35f : 0.025f);
			}
			else
			{
				num3 = 1f;
			}
			float num4 = num3;
			float num5 = (disbandParty.DefaultBehavior == AiBehavior.GoToSettlement && disbandParty.TargetSettlement == settlement) ? 1f : 0.3f;
			float num6 = settlement.IsFortification ? 3f : 1f;
			float num7 = num2 * num4 * num5 * num6;
			if (num7 < 0.025f)
			{
				num7 = 0.035f;
			}
			return num7;
		}

		// Token: 0x06004B69 RID: 19305 RVA: 0x0017FDBC File Offset: 0x0017DFBC
		private float CalculateMergeScoreForLeaderlessParty(MobileParty leaderlessParty, Settlement settlement, float distanceAsDays, out bool canMerge)
		{
			if (settlement.IsVillage)
			{
				canMerge = false;
				return -1f;
			}
			float num = Campaign.MapDiagonal / (leaderlessParty._lastCalculatedSpeed * (float)CampaignTime.HoursInDay);
			float num2 = MathF.Pow(3.5f - 0.95f * (Math.Min(num, distanceAsDays) / num), 3f);
			float num3;
			if (leaderlessParty.ActualClan != settlement.OwnerClan)
			{
				Clan actualClan = leaderlessParty.ActualClan;
				num3 = ((((actualClan != null) ? actualClan.MapFaction : null) == settlement.MapFaction) ? 0.35f : 0f);
			}
			else
			{
				num3 = 2f;
			}
			float num4 = num3;
			float num5 = (leaderlessParty.DefaultBehavior == AiBehavior.GoToSettlement && leaderlessParty.TargetSettlement == settlement) ? 1f : 0.3f;
			float num6 = settlement.IsFortification ? 3f : 0.5f;
			canMerge = true;
			return num2 * num4 * num5 * num6;
		}

		// Token: 0x06004B6A RID: 19306 RVA: 0x0017FE88 File Offset: 0x0017E088
		private static void FillSettlementsToVisitWithDistancesAsDays(MobileParty mobileParty, List<AiVisitSettlementBehavior.SettlementNavigationData> listToFill)
		{
			float num = AiVisitSettlementBehavior.SearchForNeutralSettlementRadiusAsDays * Campaign.Current.EstimatedAverageLordPartySpeed * (float)CampaignTime.HoursInDay;
			if (mobileParty.LeaderHero != null && mobileParty.LeaderHero.MapFaction.IsKingdomFaction)
			{
				List<Settlement> settlements = mobileParty.MapFaction.Settlements;
				float num2 = 0f;
				foreach (Settlement settlement in settlements)
				{
					if (AiVisitSettlementBehavior.IsSettlementSuitableForVisitingCondition(mobileParty, settlement))
					{
						MobileParty.NavigationType navigationType;
						float num3;
						bool isFromPort;
						bool isTargetingPortBetter;
						AiVisitSettlementBehavior.GetBestNavigationDataForVisitingSettlement(mobileParty, settlement, out navigationType, out num3, out isFromPort, out isTargetingPortBetter);
						if (navigationType != MobileParty.NavigationType.None && num3 < AiVisitSettlementBehavior.GetMaximumDistanceAsDays(navigationType))
						{
							num2 += num3;
							listToFill.Add(new AiVisitSettlementBehavior.SettlementNavigationData(num3, settlement.GetHashCode(), settlement, navigationType, isFromPort, isTargetingPortBetter));
						}
					}
				}
				num2 /= (float)listToFill.Count;
				if (num2 > AiVisitSettlementBehavior.GetMaximumDistanceAsDays(mobileParty.NavigationCapability) * 0.7f && (mobileParty.Army == null || mobileParty.Army.LeaderParty == mobileParty))
				{
					LocatableSearchData<Settlement> locatableSearchData = Settlement.StartFindingLocatablesAroundPosition(mobileParty.Position.ToVec2(), num);
					for (Settlement settlement2 = Settlement.FindNextLocatable(ref locatableSearchData); settlement2 != null; settlement2 = Settlement.FindNextLocatable(ref locatableSearchData))
					{
						if (!settlement2.IsCastle && settlement2.MapFaction != mobileParty.MapFaction && AiVisitSettlementBehavior.IsSettlementSuitableForVisitingCondition(mobileParty, settlement2))
						{
							MobileParty.NavigationType navigationType2;
							float num4;
							bool isFromPort2;
							bool isTargetingPortBetter2;
							AiVisitSettlementBehavior.GetBestNavigationDataForVisitingSettlement(mobileParty, settlement2, out navigationType2, out num4, out isFromPort2, out isTargetingPortBetter2);
							if (navigationType2 != MobileParty.NavigationType.None && num4 < AiVisitSettlementBehavior.GetMaximumDistanceAsDays(navigationType2))
							{
								listToFill.Add(new AiVisitSettlementBehavior.SettlementNavigationData(num4, settlement2.GetHashCode(), settlement2, navigationType2, isFromPort2, isTargetingPortBetter2));
							}
						}
					}
				}
			}
			else
			{
				LocatableSearchData<Settlement> locatableSearchData2 = Settlement.StartFindingLocatablesAroundPosition(mobileParty.Position.ToVec2(), num * 1.6f);
				for (Settlement settlement3 = Settlement.FindNextLocatable(ref locatableSearchData2); settlement3 != null; settlement3 = Settlement.FindNextLocatable(ref locatableSearchData2))
				{
					if (AiVisitSettlementBehavior.IsSettlementSuitableForVisitingCondition(mobileParty, settlement3))
					{
						MobileParty.NavigationType navigationType3;
						float num5;
						bool isFromPort3;
						bool isTargetingPortBetter3;
						AiVisitSettlementBehavior.GetBestNavigationDataForVisitingSettlement(mobileParty, settlement3, out navigationType3, out num5, out isFromPort3, out isTargetingPortBetter3);
						if (navigationType3 != MobileParty.NavigationType.None && num5 < AiVisitSettlementBehavior.GetMaximumDistanceAsDays(navigationType3))
						{
							listToFill.Add(new AiVisitSettlementBehavior.SettlementNavigationData(num5, settlement3.GetHashCode(), settlement3, navigationType3, isFromPort3, isTargetingPortBetter3));
						}
					}
				}
			}
			if (!listToFill.AnyQ<AiVisitSettlementBehavior.SettlementNavigationData>())
			{
				Settlement factionMidSettlement = mobileParty.MapFaction.FactionMidSettlement;
				if (factionMidSettlement != null)
				{
					if (factionMidSettlement.IsFortification)
					{
						using (List<Village>.Enumerator enumerator2 = factionMidSettlement.BoundVillages.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								Village village = enumerator2.Current;
								if (AiVisitSettlementBehavior.IsSettlementSuitableForVisitingCondition(mobileParty, village.Settlement))
								{
									MobileParty.NavigationType navigationType4;
									float distance;
									bool isFromPort4;
									bool isTargetingPortBetter4;
									AiVisitSettlementBehavior.GetBestNavigationDataForVisitingSettlement(mobileParty, village.Settlement, out navigationType4, out distance, out isFromPort4, out isTargetingPortBetter4);
									if (navigationType4 != MobileParty.NavigationType.None)
									{
										listToFill.Add(new AiVisitSettlementBehavior.SettlementNavigationData(distance, village.GetHashCode(), village.Settlement, navigationType4, isFromPort4, isTargetingPortBetter4));
									}
								}
							}
							return;
						}
					}
					if (AiVisitSettlementBehavior.IsSettlementSuitableForVisitingCondition(mobileParty, factionMidSettlement))
					{
						MobileParty.NavigationType navigationType5;
						float distance2;
						bool isFromPort5;
						bool isTargetingPortBetter5;
						AiVisitSettlementBehavior.GetBestNavigationDataForVisitingSettlement(mobileParty, factionMidSettlement, out navigationType5, out distance2, out isFromPort5, out isTargetingPortBetter5);
						if (navigationType5 != MobileParty.NavigationType.None)
						{
							listToFill.Add(new AiVisitSettlementBehavior.SettlementNavigationData(distance2, factionMidSettlement.GetHashCode(), factionMidSettlement, navigationType5, isFromPort5, isTargetingPortBetter5));
						}
					}
				}
			}
		}

		// Token: 0x06004B6B RID: 19307 RVA: 0x00180188 File Offset: 0x0017E388
		private static void GetBestNavigationDataForVisitingSettlement(MobileParty mobileParty, Settlement settlement, out MobileParty.NavigationType bestNavigationType, out float distanceAsDays, out bool isFromPort, out bool isTargetingPortBetter)
		{
			bestNavigationType = MobileParty.NavigationType.None;
			float num = float.MaxValue;
			bool flag = false;
			isTargetingPortBetter = false;
			isFromPort = false;
			if (!settlement.HasPort || settlement.SiegeEvent == null || settlement.SiegeEvent.IsBlockadeActive || !mobileParty.HasNavalNavigationCapability)
			{
				AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(mobileParty, settlement, false, out bestNavigationType, out num, out flag);
			}
			if (mobileParty.HasNavalNavigationCapability && settlement.HasPort && settlement.IsFortification)
			{
				MobileParty.NavigationType navigationType;
				float num2;
				bool flag2;
				AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(mobileParty, settlement, true, out navigationType, out num2, out flag2);
				if (num2 < num)
				{
					bestNavigationType = navigationType;
					num = num2;
					isFromPort = flag2;
					isTargetingPortBetter = true;
				}
				else
				{
					isFromPort = flag;
					isTargetingPortBetter = false;
				}
			}
			distanceAsDays = num / (Campaign.Current.EstimatedAverageLordPartySpeed * (float)CampaignTime.HoursInDay);
		}

		// Token: 0x06004B6C RID: 19308 RVA: 0x00180234 File Offset: 0x0017E434
		private void AddBehaviorTupleWithScore(PartyThinkParams p, Settlement settlement, float visitingNearbySettlementScore, MobileParty.NavigationType navigationType, bool isFromPort, bool isTargetingPortBetter)
		{
			AIBehaviorData item = new AIBehaviorData(settlement, AiBehavior.GoToSettlement, navigationType, false, isFromPort, isTargetingPortBetter);
			float num;
			if (p.TryGetBehaviorScore(item, out num))
			{
				p.SetBehaviorScore(item, num + visitingNearbySettlementScore);
				return;
			}
			ValueTuple<AIBehaviorData, float> valueTuple = new ValueTuple<AIBehaviorData, float>(item, visitingNearbySettlementScore);
			p.AddBehaviorScore(valueTuple);
		}

		// Token: 0x06004B6D RID: 19309 RVA: 0x0018027C File Offset: 0x0017E47C
		private static bool IsSettlementSuitableForVisitingCondition(MobileParty mobileParty, Settlement settlement)
		{
			return settlement.Party.MapEvent == null && (settlement.Party.SiegeEvent == null || (!settlement.Party.SiegeEvent.IsBlockadeActive && mobileParty.HasNavalNavigationCapability)) && (!mobileParty.Party.Owner.MapFaction.IsAtWarWith(settlement.MapFaction) || ((mobileParty.Party.Owner.MapFaction.IsMinorFaction || mobileParty.MapFaction.Settlements.Count == 0) && settlement.IsVillage)) && (settlement.IsVillage || settlement.IsFortification) && (!settlement.IsVillage || settlement.Village.VillageState == Village.VillageStates.Normal);
		}

		// Token: 0x040014EA RID: 5354
		public const float GoodEnoughScore = 8f;

		// Token: 0x040014EB RID: 5355
		public const float MeaningfulScoreThreshold = 0.025f;

		// Token: 0x040014EC RID: 5356
		public const float BaseVisitScore = 1.6f;

		// Token: 0x040014ED RID: 5357
		private const float DefaultMoneyLimitForRecruiting = 2000f;

		// Token: 0x040014EE RID: 5358
		private readonly List<AiVisitSettlementBehavior.SettlementNavigationData> _settlementsNavigationData = new List<AiVisitSettlementBehavior.SettlementNavigationData>();

		// Token: 0x040014EF RID: 5359
		private readonly Dictionary<Settlement, int> _numberOfAlliedMobilePartiesTargetingSettlement = new Dictionary<Settlement, int>();

		// Token: 0x040014F0 RID: 5360
		private IDisbandPartyCampaignBehavior _disbandPartyCampaignBehavior;

		// Token: 0x020008C9 RID: 2249
		private readonly struct SettlementNavigationData : IComparable<AiVisitSettlementBehavior.SettlementNavigationData>
		{
			// Token: 0x06006C67 RID: 27751 RVA: 0x001DBCD2 File Offset: 0x001D9ED2
			public SettlementNavigationData(float distance, int settlementIdentifier, Settlement settlement, MobileParty.NavigationType bestNavigationType, bool isFromPort, bool isTargetingPortBetter)
			{
				this.Distance = distance;
				this.SettlementIdentifier = settlementIdentifier;
				this.Settlement = settlement;
				this.BestNavigationType = bestNavigationType;
				this.IsFromPort = isFromPort;
				this.IsTargetingPortBetter = isTargetingPortBetter;
			}

			// Token: 0x06006C68 RID: 27752 RVA: 0x001DBD04 File Offset: 0x001D9F04
			public int CompareTo(AiVisitSettlementBehavior.SettlementNavigationData otherSettlementNavigationData)
			{
				int num = this.Distance.CompareTo(otherSettlementNavigationData.Distance);
				if (num == 0)
				{
					num = this.SettlementIdentifier.CompareTo(otherSettlementNavigationData.SettlementIdentifier);
				}
				return num;
			}

			// Token: 0x0400261B RID: 9755
			public readonly float Distance;

			// Token: 0x0400261C RID: 9756
			public readonly int SettlementIdentifier;

			// Token: 0x0400261D RID: 9757
			public readonly Settlement Settlement;

			// Token: 0x0400261E RID: 9758
			public readonly MobileParty.NavigationType BestNavigationType;

			// Token: 0x0400261F RID: 9759
			public readonly bool IsFromPort;

			// Token: 0x04002620 RID: 9760
			public readonly bool IsTargetingPortBetter;
		}
	}
}
