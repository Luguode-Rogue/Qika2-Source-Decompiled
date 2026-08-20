using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.AiBehaviors
{
	// Token: 0x02000494 RID: 1172
	public class AiPatrollingBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004B46 RID: 19270 RVA: 0x0017DAF0 File Offset: 0x0017BCF0
		public override void RegisterEvents()
		{
			CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, new Action<MobileParty, PartyThinkParams>(this.AiHourlyTick));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
			CampaignEvents.OnBlockadeActivatedEvent.AddNonSerializedListener(this, new Action<SiegeEvent>(this.OnBlockadeActivated));
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
		}

		// Token: 0x06004B47 RID: 19271 RVA: 0x0017DB70 File Offset: 0x0017BD70
		private void OnBlockadeActivated(SiegeEvent siegeEvent)
		{
			foreach (MobileParty mobileParty in MobileParty.All)
			{
				if (mobileParty.DefaultBehavior == AiBehavior.GoToSettlement && mobileParty.TargetSettlement == siegeEvent.BesiegedSettlement && mobileParty.CurrentSettlement != siegeEvent.BesiegedSettlement)
				{
					mobileParty.SetMoveModeHold();
				}
			}
		}

		// Token: 0x06004B48 RID: 19272 RVA: 0x0017DBE8 File Offset: 0x0017BDE8
		private void OnShipOwnerChanged(Ship ship, PartyBase oldOwner, ChangeShipOwnerAction.ShipOwnerChangeDetail changeDetail)
		{
			this.CheckPartyIfNeeded(oldOwner);
		}

		// Token: 0x06004B49 RID: 19273 RVA: 0x0017DBF1 File Offset: 0x0017BDF1
		private void OnShipDestroyed(PartyBase owner, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			this.CheckPartyIfNeeded(owner);
		}

		// Token: 0x06004B4A RID: 19274 RVA: 0x0017DBFC File Offset: 0x0017BDFC
		private void CheckPartyIfNeeded(PartyBase party)
		{
			if (party != null && party.IsMobile && party.MobileParty.IsLordParty && party.MobileParty.DefaultBehavior == AiBehavior.PatrolAroundPoint && !party.MobileParty.TargetPosition.IsOnLand && !party.MobileParty.HasNavalNavigationCapability)
			{
				party.MobileParty.SetMoveModeHold();
			}
		}

		// Token: 0x06004B4B RID: 19275 RVA: 0x0017DC5A File Offset: 0x0017BE5A
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this._disbandPartyCampaignBehavior = Campaign.Current.GetCampaignBehavior<IDisbandPartyCampaignBehavior>();
		}

		// Token: 0x06004B4C RID: 19276 RVA: 0x0017DC6C File Offset: 0x0017BE6C
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004B4D RID: 19277 RVA: 0x0017DC70 File Offset: 0x0017BE70
		private void AiHourlyTick(MobileParty mobileParty, PartyThinkParams p)
		{
			if (mobileParty.IsMilitia || mobileParty.IsCaravan || mobileParty.IsVillager || mobileParty.IsBandit || mobileParty.IsPatrolParty || mobileParty.IsDisbanding || (!mobileParty.MapFaction.IsMinorFaction && !mobileParty.MapFaction.IsKingdomFaction && !mobileParty.MapFaction.Leader.IsLord))
			{
				return;
			}
			if (mobileParty.CurrentSettlement != null && mobileParty.CurrentSettlement.IsUnderSiege)
			{
				return;
			}
			if (mobileParty.Army != null)
			{
				return;
			}
			if (mobileParty.GetNumDaysForFoodToLast() <= 6)
			{
				return;
			}
			Settlement currentSettlement = mobileParty.CurrentSettlement;
			if (((currentSettlement != null) ? currentSettlement.SiegeEvent : null) != null)
			{
				return;
			}
			float b;
			if (mobileParty.Army != null)
			{
				float num = 0f;
				foreach (MobileParty mobileParty2 in mobileParty.Army.Parties)
				{
					float num2 = PartyBaseHelper.FindPartySizeNormalLimit(mobileParty2);
					float num3 = mobileParty2.PartySizeRatio / num2;
					num += num3;
				}
				b = num / (float)mobileParty.Army.Parties.Count;
			}
			else
			{
				float num4 = PartyBaseHelper.FindPartySizeNormalLimit(mobileParty);
				b = mobileParty.PartySizeRatio / num4;
			}
			float num5 = MathF.Sqrt(MathF.Min(1f, b));
			if (!mobileParty.IsDisbanding)
			{
				IDisbandPartyCampaignBehavior disbandPartyCampaignBehavior = this._disbandPartyCampaignBehavior;
				if (disbandPartyCampaignBehavior == null || !disbandPartyCampaignBehavior.IsPartyWaitingForDisband(mobileParty))
				{
					goto IL_157;
				}
			}
			num5 *= 0.25f;
			IL_157:
			this.CalculateDefensivePatrollingScores(mobileParty, p, num5);
			this.CalculateOffensiveNavalPatrollingScores(mobileParty, p, num5);
		}

		// Token: 0x06004B4E RID: 19278 RVA: 0x0017DDF8 File Offset: 0x0017BFF8
		private void CalculateOffensiveNavalPatrollingScores(MobileParty mobileParty, PartyThinkParams p, float scoreAdjustment)
		{
			if (mobileParty.HasNavalNavigationCapability && mobileParty.MapFaction.IsKingdomFaction && mobileParty.MapFaction.Leader != mobileParty.LeaderHero)
			{
				foreach (IFaction faction in mobileParty.MapFaction.FactionsAtWarWith)
				{
					if (faction.IsMapFaction)
					{
						foreach (Settlement settlement in faction.Settlements)
						{
							if (settlement.HasPort)
							{
								float num;
								this.GetDistanceScoreForOffensiveNavalPatrolling(settlement, mobileParty, out num);
								if (num > 0.5f)
								{
									this.CalculateOffensiveNavalPatrollingScoreForSettlement(settlement, p, num);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06004B4F RID: 19279 RVA: 0x0017DEE4 File Offset: 0x0017C0E4
		private void CalculateDefensivePatrollingScores(MobileParty mobileParty, PartyThinkParams p, float scoreAdjustment)
		{
			if (mobileParty.Party.MapFaction.Settlements.Count > 0)
			{
				float distanceToFurthestAllySettlementToFactionMidSettlement;
				SettlementHelper.FindFurthestFortificationToSettlement(mobileParty.MapFaction.Fiefs, MobileParty.NavigationType.Default, mobileParty.MapFaction.FactionMidSettlement, out distanceToFurthestAllySettlementToFactionMidSettlement);
				using (List<Settlement>.Enumerator enumerator = mobileParty.Party.MapFaction.Settlements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Settlement settlement = enumerator.Current;
						if (settlement.IsTown || settlement.IsVillage)
						{
							float maxValue = float.MaxValue;
							if (settlement.HasPort && mobileParty.HasNavalNavigationCapability && (!mobileParty.MapFaction.IsKingdomFaction || mobileParty.MapFaction.Leader != mobileParty.LeaderHero))
							{
								this.GetDistanceScoreForDefensiveNavalPatrolling(settlement, mobileParty, out maxValue);
								if (maxValue > 0.2f)
								{
									this.CalculateDefensivePatrollingScoreForSettlement(settlement, p, maxValue, true);
								}
							}
							this.GetDistanceScoreForLandPatrolling(settlement, mobileParty, distanceToFurthestAllySettlementToFactionMidSettlement, out maxValue);
							if (maxValue > 0.2f)
							{
								this.CalculateDefensivePatrollingScoreForSettlement(settlement, p, maxValue, false);
							}
						}
					}
					return;
				}
			}
			float maxDistance = Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(mobileParty.NavigationCapability) * 4f / (Campaign.Current.EstimatedAverageLordPartySpeed * (float)CampaignTime.HoursInDay) * Campaign.Current.EstimatedAverageLordPartySpeed * (float)CampaignTime.HoursInDay;
			int num = -1;
			do
			{
				num = SettlementHelper.FindNextSettlementAroundMobileParty(mobileParty, mobileParty.NavigationCapability, maxDistance, num, (Settlement x) => x.IsTown);
				if (num >= 0)
				{
					Settlement settlement2 = Settlement.All[num];
					float averageDistanceBetweenClosestTwoTownsWithNavigationType = Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(MobileParty.NavigationType.Default);
					float num2 = Campaign.Current.Models.MapDistanceModel.GetDistance(mobileParty.HomeSettlement, settlement2, false, false, MobileParty.NavigationType.Default);
					if (num2 < averageDistanceBetweenClosestTwoTownsWithNavigationType)
					{
						num2 = averageDistanceBetweenClosestTwoTownsWithNavigationType;
					}
					float num3 = averageDistanceBetweenClosestTwoTownsWithNavigationType * 5f / num2;
					this.CalculateDefensivePatrollingScoreForSettlement(settlement2, p, scoreAdjustment * num3, false);
				}
			}
			while (num >= 0);
		}

		// Token: 0x06004B50 RID: 19280 RVA: 0x0017E0DC File Offset: 0x0017C2DC
		private void GetDistanceScoreForDefensiveNavalPatrolling(Settlement targetSettlement, MobileParty mobileParty, out float bestDistanceScore)
		{
			bestDistanceScore = 0f;
			MobileParty.NavigationType navigationType;
			float num;
			bool flag;
			AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(mobileParty, targetSettlement, true, out navigationType, out num, out flag);
			if (navigationType != MobileParty.NavigationType.None)
			{
				float averageDistanceBetweenClosestTwoTownsWithNavigationType = Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(MobileParty.NavigationType.Naval);
				if (num > averageDistanceBetweenClosestTwoTownsWithNavigationType)
				{
					bestDistanceScore = -1f;
					return;
				}
				bestDistanceScore = MBMath.Map(1f - num / averageDistanceBetweenClosestTwoTownsWithNavigationType, 0f, 1f, 0.2f, 1f);
			}
		}

		// Token: 0x06004B51 RID: 19281 RVA: 0x0017E140 File Offset: 0x0017C340
		private void GetDistanceScoreForOffensiveNavalPatrolling(Settlement targetSettlement, MobileParty mobileParty, out float bestDistanceScore)
		{
			bestDistanceScore = 0f;
			MobileParty.NavigationType navigationType;
			float num;
			bool flag;
			AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(mobileParty, targetSettlement, true, out navigationType, out num, out flag);
			if (navigationType != MobileParty.NavigationType.None)
			{
				float num2 = Campaign.Current.GetAverageDistanceBetweenClosestTwoTownsWithNavigationType(MobileParty.NavigationType.Naval) * 3f;
				if (num > num2)
				{
					bestDistanceScore = -1f;
					return;
				}
				bestDistanceScore = MBMath.Map(1f - num / num2, 0f, 1f, 0.5f, 1.5f);
			}
		}

		// Token: 0x06004B52 RID: 19282 RVA: 0x0017E1A8 File Offset: 0x0017C3A8
		private void GetDistanceScoreForLandPatrolling(Settlement targetSettlement, MobileParty mobileParty, float distanceToFurthestAllySettlementToFactionMidSettlement, out float bestDistanceScore)
		{
			float distance = Campaign.Current.Models.MapDistanceModel.GetDistance(mobileParty.MapFaction.FactionMidSettlement, targetSettlement, false, false, mobileParty.NavigationCapability);
			float input;
			if (distanceToFurthestAllySettlementToFactionMidSettlement == 0f)
			{
				input = 0.5f;
			}
			else
			{
				input = distance / distanceToFurthestAllySettlementToFactionMidSettlement;
			}
			float num = MBMath.Map(input, 0f, 1f, 0.2f, 0.8f);
			if (mobileParty.PartySizeRatio >= num)
			{
				bestDistanceScore = MBMath.Map(0.8f - (mobileParty.PartySizeRatio - num), 0f, 0.8f, 0.2f, 1f);
				return;
			}
			bestDistanceScore = 0f;
		}

		// Token: 0x06004B53 RID: 19283 RVA: 0x0017E250 File Offset: 0x0017C450
		private void CalculateDefensivePatrollingScoreForSettlement(Settlement settlement, PartyThinkParams p, float scoreAdjustment, bool isNavalPatrolling)
		{
			MobileParty mobilePartyOf = p.MobilePartyOf;
			MobileParty.NavigationType navigationType;
			float num;
			bool isFromPort;
			AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(mobilePartyOf, settlement, isNavalPatrolling, out navigationType, out num, out isFromPort);
			if (navigationType != MobileParty.NavigationType.None)
			{
				AIBehaviorData item = new AIBehaviorData(settlement, AiBehavior.PatrolAroundPoint, navigationType, false, isFromPort, isNavalPatrolling);
				float num2 = Campaign.Current.Models.TargetScoreCalculatingModel.CalculateDefensivePatrollingScoreForSettlement(settlement, isNavalPatrolling, mobilePartyOf);
				num2 *= scoreAdjustment;
				if (num2 > 0f)
				{
					if (!mobilePartyOf.IsCurrentlyAtSea)
					{
					}
					ValueTuple<AIBehaviorData, float> valueTuple = new ValueTuple<AIBehaviorData, float>(item, 1.44f + num2);
					p.AddBehaviorScore(valueTuple);
				}
			}
		}

		// Token: 0x06004B54 RID: 19284 RVA: 0x0017E2D4 File Offset: 0x0017C4D4
		private void CalculateOffensiveNavalPatrollingScoreForSettlement(Settlement settlement, PartyThinkParams p, float scoreAdjustment)
		{
			MobileParty mobilePartyOf = p.MobilePartyOf;
			MobileParty.NavigationType navigationType;
			float num;
			bool isFromPort;
			AiHelper.GetBestNavigationTypeAndAdjustedDistanceOfSettlementForMobileParty(mobilePartyOf, settlement, true, out navigationType, out num, out isFromPort);
			if (navigationType != MobileParty.NavigationType.None)
			{
				AIBehaviorData item = new AIBehaviorData(settlement, AiBehavior.PatrolAroundPoint, navigationType, false, isFromPort, true);
				float num2 = Campaign.Current.Models.TargetScoreCalculatingModel.CalculateOffensivePatrollingScoreForSettlement(settlement, true, mobilePartyOf);
				num2 *= scoreAdjustment;
				if (num2 > 0f)
				{
					ValueTuple<AIBehaviorData, float> valueTuple = new ValueTuple<AIBehaviorData, float>(item, 1.44f + num2);
					p.AddBehaviorScore(valueTuple);
				}
			}
		}

		// Token: 0x040014E4 RID: 5348
		private const float BasePatrolScore = 1.44f;

		// Token: 0x040014E5 RID: 5349
		private const float MinimumDefensivePatrolDistanceScore = 0.2f;

		// Token: 0x040014E6 RID: 5350
		private const float MaximumDefensivePatrolDistanceScore = 1f;

		// Token: 0x040014E7 RID: 5351
		private const float MinimumOffensivePatrolDistanceScore = 0.5f;

		// Token: 0x040014E8 RID: 5352
		private const float MaximumOffensivePatrolDistanceScore = 1.5f;

		// Token: 0x040014E9 RID: 5353
		private IDisbandPartyCampaignBehavior _disbandPartyCampaignBehavior;
	}
}
