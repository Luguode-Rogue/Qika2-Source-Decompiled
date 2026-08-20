using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.GameComponents;
using StoryMode;
using StoryMode.StoryModePhases;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.SaveSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000178 RID: 376
	public class PiratesCampaignBehavior : CampaignBehaviorBase, IPiratePatrolBehavior
	{
		// Token: 0x060018BF RID: 6335 RVA: 0x000AC614 File Offset: 0x000AA814
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.OnNewGameCreatedPartialFollowUpEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter, int>(this.OnNewGameCreatedPartialFollowUp));
			CampaignEvents.DailyTickClanEvent.AddNonSerializedListener(this, new Action<Clan>(this.DailyTickClan));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickParty));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
			CampaignEvents.AiHourlyTickEvent.AddNonSerializedListener(this, new Action<MobileParty, PartyThinkParams>(this.AiHourlyTick));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.MapEventEnded));
			TutorialPhase instance = TutorialPhase.Instance;
			if (instance != null && !instance.IsCompleted)
			{
				StoryModeEvents.OnStoryModeTutorialEndedEvent.AddNonSerializedListener(this, new Action(this.OnTutorialEnded));
			}
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x000AC708 File Offset: 0x000AA908
		private void MapEventEnded(MapEvent mapEvent)
		{
			foreach (PartyBase partyBase in mapEvent.InvolvedParties)
			{
				if (partyBase.IsMobile && mapEvent.WinningSide == partyBase.Side && this.IsPirateParty(partyBase.MobileParty) && partyBase.MobileParty.Ships.Count > Campaign.Current.Models.PartyShipLimitModel.GetIdealShipNumber(partyBase.MobileParty))
				{
					this.DiscardShips(partyBase.MobileParty);
				}
			}
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x000AC7AC File Offset: 0x000AA9AC
		private void DiscardShips(MobileParty pirateParty)
		{
			MBList<Ship> mblist = (from x in pirateParty.Ships
			orderby Campaign.Current.Models.PartyShipLimitModel.GetShipPriority(pirateParty, x, false) descending
			select x).ToMBList<Ship>();
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < mblist.Count; i++)
			{
				Ship ship = mblist[i];
				ShipHull.ShipType type = ship.ShipHull.Type;
				if (num2 < 2 && (type != ShipHull.ShipType.Medium || num2 == 0 || num < 2) && num < Campaign.Current.Models.PartyShipLimitModel.GetIdealShipNumber(pirateParty))
				{
					num++;
					if (type == ShipHull.ShipType.Medium)
					{
						num2++;
					}
				}
				else
				{
					DestroyShipAction.ApplyByDiscard(ship);
				}
			}
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x000AC864 File Offset: 0x000AAA64
		private void OnTutorialEnded()
		{
			if (TutorialPhase.Instance.IsSkipped)
			{
				for (int i = 0; i < 3; i++)
				{
					foreach (Clan clan in Clan.BanditFactions)
					{
						this.DailyTickClan(clan);
					}
				}
			}
			StoryModeEvents.OnStoryModeTutorialEndedEvent.ClearListeners(this);
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x000AC8D4 File Offset: 0x000AAAD4
		private void OnMobilePartyDestroyed(MobileParty party, PartyBase destroyerParty)
		{
			PiratesCampaignBehavior.PatrolZone assignedZone;
			if (this._assignedZones.TryGetValue(party, out assignedZone))
			{
				this.UnassignPartyFromZone(assignedZone, party);
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x000AC8FC File Offset: 0x000AAAFC
		private void AiHourlyTick(MobileParty mobileParty, PartyThinkParams p)
		{
			if (this.IsPirateParty(mobileParty))
			{
				PiratesCampaignBehavior.PatrolZone assignedZone = this.GetAssignedZone(mobileParty);
				if (assignedZone != null)
				{
					MobileParty.NavigationType navigationType = MobileParty.NavigationType.Naval;
					AIBehaviorData item = new AIBehaviorData(assignedZone.Position, AiBehavior.PatrolAroundPoint, navigationType, false, false, false);
					ValueTuple<AIBehaviorData, float> valueTuple = new ValueTuple<AIBehaviorData, float>(item, 5f);
					p.AddBehaviorScore(valueTuple);
					return;
				}
				Debug.FailedAssert("This should only be possible for cheats & mods.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\PiratesCampaignBehavior.cs", "AiHourlyTick", 248);
			}
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x000AC960 File Offset: 0x000AAB60
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			this.AssignPatrolZones();
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x000AC968 File Offset: 0x000AAB68
		private void AssignPatrolZones()
		{
			foreach (Clan clan in Clan.BanditFactions)
			{
				if (this.IsPirateClan(clan))
				{
					this.AssignPatrolZones(clan);
				}
			}
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x000AC9C0 File Offset: 0x000AABC0
		private void OnGameLoaded(CampaignGameStarter starter)
		{
			this.AssignPatrolZones();
			this.AdjustAssignedPatrolZones();
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x000AC9D0 File Offset: 0x000AABD0
		private void OnNewGameCreatedPartialFollowUp(CampaignGameStarter starter, int index)
		{
			if (index % 33 == 0)
			{
				foreach (Clan clan in Clan.BanditFactions)
				{
					this.DailyTickClan(clan);
				}
			}
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x000ACA24 File Offset: 0x000AAC24
		private void DailyTickClan(Clan clan)
		{
			if (this.IsPirateClan(clan))
			{
				this.TrySpawnPirateParties(clan);
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x000ACA36 File Offset: 0x000AAC36
		private void DailyTickParty(MobileParty mobileParty)
		{
			if (this.IsPirateParty(mobileParty))
			{
				this.TryRemoveWeakPirate(mobileParty);
			}
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x000ACA48 File Offset: 0x000AAC48
		private void TryRemoveWeakPirate(MobileParty pirateParty)
		{
			if (pirateParty.HasNavalNavigationCapability && pirateParty.MapEvent == null)
			{
				bool flag;
				if ((float)pirateParty.MemberRoster.TotalHealthyCount >= (float)pirateParty.ActualClan.DefaultPartyTemplate.GetLowerTroopLimit() * 0.7f)
				{
					flag = ((float)pirateParty.Ships.Count < (float)pirateParty.ActualClan.DefaultPartyTemplate.ShipHulls.SumQ((ShipTemplateStack t) => t.MinValue) * 0.7f);
				}
				else
				{
					flag = true;
				}
				float num = MobileParty.MainParty.SeeingRange * 2f;
				if (flag && pirateParty.Position.DistanceSquared(MobileParty.MainParty.Position) >= num * num)
				{
					DestroyPartyAction.ApplyForDisbanding(pirateParty, Settlement.FindFirst((Settlement t) => t.IsHideout));
				}
			}
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x000ACB36 File Offset: 0x000AAD36
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<MobileParty, PiratesCampaignBehavior.PatrolZone>>("_assignedZones", ref this._assignedZones);
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x000ACB4C File Offset: 0x000AAD4C
		private void AssignPatrolZones(Clan clan)
		{
			this._patrolZones[clan] = new List<PiratesCampaignBehavior.PatrolZone>();
			foreach (ValueTuple<CampaignVec2, float> valueTuple in NavalDLCManager.Instance.NavalMapSceneWrapper.GetSpawnPoints(clan.StringId))
			{
				PiratesCampaignBehavior.PatrolZone item;
				if (!this.FindIdenticalZone(valueTuple.Item1, valueTuple.Item2, out item))
				{
					item = new PiratesCampaignBehavior.PatrolZone(valueTuple.Item1, valueTuple.Item2);
				}
				this._patrolZones[clan].Add(item);
			}
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x000ACBF4 File Offset: 0x000AADF4
		private bool FindIdenticalZone(CampaignVec2 position, float radius, out PiratesCampaignBehavior.PatrolZone zone)
		{
			zone = null;
			foreach (KeyValuePair<MobileParty, PiratesCampaignBehavior.PatrolZone> keyValuePair in this._assignedZones)
			{
				if (keyValuePair.Value.Position.Distance(position).ApproximatelyEqualsTo(0f, 1E-05f) && keyValuePair.Value.Radius.ApproximatelyEqualsTo(radius, 1E-05f))
				{
					zone = keyValuePair.Value;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x000ACC94 File Offset: 0x000AAE94
		private PiratesCampaignBehavior.PatrolZone GetClosestPatrolZone(MobileParty mobileParty)
		{
			List<PiratesCampaignBehavior.PatrolZone> list = this._patrolZones[mobileParty.ActualClan];
			PiratesCampaignBehavior.PatrolZone result = null;
			float num = float.MaxValue;
			foreach (PiratesCampaignBehavior.PatrolZone patrolZone in list)
			{
				float num2 = mobileParty.TargetPosition.Distance(patrolZone.Position);
				if (num2 < num && this.CanSpawnPiratePartyInZone(mobileParty.ActualClan, patrolZone))
				{
					num = num2;
					result = patrolZone;
				}
			}
			return result;
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x000ACD24 File Offset: 0x000AAF24
		private void AdjustAssignedPatrolZones()
		{
			foreach (MobileParty mobileParty in MobileParty.AllBanditParties)
			{
				if (this.IsPirateParty(mobileParty) && this.GetAssignedZone(mobileParty) == null)
				{
					PiratesCampaignBehavior.PatrolZone patrolZone = this.GetClosestPatrolZone(mobileParty);
					if (patrolZone == null)
					{
						Debug.FailedAssert("zone != null", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\PiratesCampaignBehavior.cs", "AdjustAssignedPatrolZones", 391);
						List<PiratesCampaignBehavior.PatrolZone> patrolZones = this.GetPatrolZones(mobileParty.ActualClan);
						if (patrolZones.Count == 0)
						{
							patrolZone = new PiratesCampaignBehavior.PatrolZone(mobileParty.TargetPosition, 20f);
						}
						else
						{
							patrolZone = patrolZones.GetRandomElement<PiratesCampaignBehavior.PatrolZone>();
						}
					}
					this.AssignPartyToZone(patrolZone, mobileParty);
					if (mobileParty.MapEvent == null)
					{
						mobileParty.SetMovePatrolAroundPoint(patrolZone.Position, MobileParty.NavigationType.Naval);
					}
				}
			}
			foreach (KeyValuePair<MobileParty, PiratesCampaignBehavior.PatrolZone> keyValuePair in this._assignedZones)
			{
				PiratesCampaignBehavior.PatrolZone value = keyValuePair.Value;
				int density = value.Density;
				value.Density = density + 1;
			}
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x000ACE4C File Offset: 0x000AB04C
		private bool IsPirateParty(MobileParty mobileParty)
		{
			return mobileParty.ActualClan != null && this.IsPirateClan(mobileParty.ActualClan) && !mobileParty.IsCurrentlyUsedByAQuest && mobileParty.HasNavalNavigationCapability && mobileParty.IsCurrentlyAtSea;
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x000ACE7C File Offset: 0x000AB07C
		private List<PiratesCampaignBehavior.PatrolZone> GetPatrolZones(Clan clan)
		{
			return this._patrolZones[clan];
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x000ACE8C File Offset: 0x000AB08C
		private List<PiratesCampaignBehavior.PatrolZone> GetAllPatrolZones()
		{
			List<PiratesCampaignBehavior.PatrolZone> list = new List<PiratesCampaignBehavior.PatrolZone>();
			foreach (KeyValuePair<Clan, List<PiratesCampaignBehavior.PatrolZone>> keyValuePair in this._patrolZones)
			{
				list.AddRange(keyValuePair.Value);
			}
			return list;
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x000ACEEC File Offset: 0x000AB0EC
		private PiratesCampaignBehavior.PatrolZone GetAssignedZone(MobileParty party)
		{
			PiratesCampaignBehavior.PatrolZone result;
			if (this._assignedZones.TryGetValue(party, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x000ACF0C File Offset: 0x000AB10C
		private void AssignPartyToZone(PiratesCampaignBehavior.PatrolZone zone, MobileParty mobileParty)
		{
			PiratesCampaignBehavior.PatrolZone assignedZone;
			if (this._assignedZones.TryGetValue(mobileParty, out assignedZone))
			{
				this.UnassignPartyFromZone(assignedZone, mobileParty);
			}
			int density = zone.Density;
			zone.Density = density + 1;
			this._assignedZones[mobileParty] = zone;
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x000ACF50 File Offset: 0x000AB150
		private void UnassignPartyFromZone(PiratesCampaignBehavior.PatrolZone assignedZone, MobileParty mobileParty)
		{
			int density = assignedZone.Density;
			assignedZone.Density = density - 1;
			this._assignedZones.Remove(mobileParty);
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x000ACF7C File Offset: 0x000AB17C
		private void TrySpawnPirateParties(Clan clan)
		{
			int num;
			int num2;
			this.GetPirateData(clan, out num, out num2);
			int num3 = MathF.Floor(MathF.Pow((float)(num2 - num), 0.66f));
			if (num3 > 0)
			{
				int num4 = 0;
				List<PiratesCampaignBehavior.PatrolZone> patrolZones = this.GetPatrolZones(clan);
				patrolZones.Shuffle<PiratesCampaignBehavior.PatrolZone>();
				int num5 = 0;
				int num6 = 0;
				for (int i = 0; i < num3; i++)
				{
					PiratesCampaignBehavior.PatrolZone randomSuitableZone = this.GetRandomSuitableZone(clan, patrolZones, ref num5, ref num6);
					if (randomSuitableZone == null)
					{
						break;
					}
					this.SpawnPirateParty(clan, randomSuitableZone);
					num4++;
				}
			}
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x000ACFF4 File Offset: 0x000AB1F4
		private void GetPirateData(Clan clan, out int pirateMemberCount, out int maximumPirateCount)
		{
			pirateMemberCount = clan.WarPartyComponents.Count;
			maximumPirateCount = Campaign.Current.Models.BanditDensityModel.GetMaxSupportedNumberOfLootersForClan(clan);
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x000AD01C File Offset: 0x000AB21C
		private void SpawnPirateParty(Clan clan, PiratesCampaignBehavior.PatrolZone patrolZone)
		{
			Settlement relatedSettlement = SettlementHelper.FindNearestSettlementToPoint(patrolZone.Position, (Settlement x) => x.IsTown && x.HasPort);
			CampaignVec2 spawnPosition = this.GetSpawnPosition(patrolZone);
			MobileParty mobileParty = BanditPartyComponent.CreateLooterParty(clan.StringId + "_1", clan, relatedSettlement, false, clan.DefaultPartyTemplate, spawnPosition);
			this.InitializePirateParty(mobileParty, clan);
			this.AssignPartyToZone(patrolZone, mobileParty);
			mobileParty.SetMovePatrolAroundPoint(patrolZone.Position, MobileParty.NavigationType.Naval);
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x000AD09C File Offset: 0x000AB29C
		private CampaignVec2 GetSpawnPosition(PiratesCampaignBehavior.PatrolZone zone)
		{
			if (Campaign.Current.GameStarted && this.IsPointVisibleToPlayer(zone))
			{
				float num = float.MaxValue;
				PiratesCampaignBehavior.PatrolZone patrolZone = null;
				foreach (PiratesCampaignBehavior.PatrolZone patrolZone2 in this.GetAllPatrolZones())
				{
					float zoneDistance = this.GetZoneDistance(zone, patrolZone2);
					if (!this.IsPointVisibleToPlayer(patrolZone2) && (zoneDistance < num || patrolZone == null))
					{
						patrolZone = patrolZone2;
						num = zoneDistance;
					}
				}
				if (patrolZone != null)
				{
					zone = patrolZone;
				}
			}
			int num2 = 0;
			CampaignVec2 campaignVec = NavigationHelper.FindPointAroundPosition(zone.Position, MobileParty.NavigationType.Naval, zone.Radius, 0f, true, false);
			do
			{
				campaignVec = NavigationHelper.FindPointAroundPosition(zone.Position, MobileParty.NavigationType.Naval, zone.Radius, 0f, true, false);
				num2++;
			}
			while (num2 < 100 && Campaign.Current.Models.BanditDensityModel.IsPositionInsideNavalSafeZone(campaignVec));
			return campaignVec;
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x000AD188 File Offset: 0x000AB388
		private float GetZoneDistance(PiratesCampaignBehavior.PatrolZone p1, PiratesCampaignBehavior.PatrolZone p2)
		{
			int[] invalidTerrainTypesForNavigationType = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType.Naval);
			float result;
			Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(p1.Position.Face, p2.Position.Face, p1.Position.ToVec2(), p2.Position.ToVec2(), 0.5f, (float)Campaign.PathFindingMaxCostLimit, out result, invalidTerrainTypesForNavigationType, Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromLandToSea, Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromSeaToLand);
			return result;
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x000AD22C File Offset: 0x000AB42C
		private PiratesCampaignBehavior.PatrolZone GetRandomSuitableZone(Clan clan, List<PiratesCampaignBehavior.PatrolZone> zones, ref int iter, ref int bestScore)
		{
			int num = iter + zones.Count;
			int num2 = -1;
			PiratesCampaignBehavior.PatrolZone result = null;
			while (iter < num)
			{
				PiratesCampaignBehavior.PatrolZone patrolZone = zones[iter % zones.Count];
				iter++;
				if (this.CanSpawnPiratePartyInZone(clan, patrolZone))
				{
					if (bestScore == patrolZone.Density)
					{
						return patrolZone;
					}
					if (num2 < patrolZone.Density)
					{
						num2 = patrolZone.Density;
						result = patrolZone;
					}
				}
			}
			iter = 0;
			bestScore = num2;
			return result;
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x000AD298 File Offset: 0x000AB498
		private bool CanSpawnPiratePartyInZone(Clan clan, PiratesCampaignBehavior.PatrolZone zone)
		{
			List<PiratesCampaignBehavior.PatrolZone> list;
			return this._patrolZones.TryGetValue(clan, out list) && list.Contains(zone);
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x000AD2BE File Offset: 0x000AB4BE
		private bool IsPirateClan(Clan clan)
		{
			return !clan.Culture.CanHaveSettlement && clan.HasNavalNavigationCapability && clan.IsBanditFaction;
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x000AD2DD File Offset: 0x000AB4DD
		private void InitializePirateParty(MobileParty pirateParty, Clan faction)
		{
			pirateParty.Party.SetVisualAsDirty();
			pirateParty.ActualClan = faction;
			pirateParty.Aggressiveness = 1f - 0.2f * MBRandom.RandomFloat;
			PiratesCampaignBehavior.CreatePartyTrade(pirateParty);
			this.GiveFoodToBanditParty(pirateParty);
			pirateParty.SetLandNavigationAccess(false);
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x000AD31C File Offset: 0x000AB51C
		private bool IsPointVisibleToPlayer(PiratesCampaignBehavior.PatrolZone zone)
		{
			float seeingRange = MobileParty.MainParty.SeeingRange;
			return MobileParty.MainParty.Position.DistanceSquared(zone.Position) < (seeingRange + zone.Radius) * (seeingRange + zone.Radius);
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x000AD360 File Offset: 0x000AB560
		private static void CreatePartyTrade(MobileParty banditParty)
		{
			int initialGold = (int)(10f * (float)banditParty.Party.MemberRoster.TotalManCount * (0.5f + 1f * MBRandom.RandomFloat));
			banditParty.InitializePartyTrade(initialGold);
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x000AD3A0 File Offset: 0x000AB5A0
		private void GiveFoodToBanditParty(MobileParty banditParty)
		{
			foreach (ItemObject itemObject in Items.All)
			{
				if (itemObject.IsFood)
				{
					int num = MBRandom.RoundRandomized((float)banditParty.MemberRoster.TotalManCount * (1f / (float)itemObject.Value) * 8f * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat * MBRandom.RandomFloat);
					if (num > 0)
					{
						banditParty.ItemRoster.AddToCounts(itemObject, num);
					}
				}
			}
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x000AD444 File Offset: 0x000AB644
		public float GetPatrolRadius(MobileParty mobileParty)
		{
			PiratesCampaignBehavior.PatrolZone patrolZone;
			if (this._assignedZones.TryGetValue(mobileParty, out patrolZone))
			{
				return patrolZone.Radius;
			}
			return 25f;
		}

		// Token: 0x04000C6F RID: 3183
		private const float PirateStartGoldPerBandit = 10f;

		// Token: 0x04000C70 RID: 3184
		private const float PatrollingScore = 5f;

		// Token: 0x04000C71 RID: 3185
		private const float DefaultPatrolRadius = 20f;

		// Token: 0x04000C72 RID: 3186
		private const float WeakPirateRemovalStrengthThreshold = 0.7f;

		// Token: 0x04000C73 RID: 3187
		private Dictionary<Clan, List<PiratesCampaignBehavior.PatrolZone>> _patrolZones = new Dictionary<Clan, List<PiratesCampaignBehavior.PatrolZone>>();

		// Token: 0x04000C74 RID: 3188
		private Dictionary<MobileParty, PiratesCampaignBehavior.PatrolZone> _assignedZones = new Dictionary<MobileParty, PiratesCampaignBehavior.PatrolZone>();

		// Token: 0x020002B7 RID: 695
		private class PatrolZone
		{
			// Token: 0x1700046A RID: 1130
			// (get) Token: 0x06001E63 RID: 7779 RVA: 0x000C41F0 File Offset: 0x000C23F0
			// (set) Token: 0x06001E64 RID: 7780 RVA: 0x000C41F8 File Offset: 0x000C23F8
			public int Density { get; set; }

			// Token: 0x06001E65 RID: 7781 RVA: 0x000C4201 File Offset: 0x000C2401
			public PatrolZone(CampaignVec2 position, float radius)
			{
				this.Position = position;
				this.Radius = radius;
				this.Density = 0;
			}

			// Token: 0x04001287 RID: 4743
			[SaveableField(0)]
			public readonly CampaignVec2 Position;

			// Token: 0x04001288 RID: 4744
			[SaveableField(1)]
			public readonly float Radius;
		}

		// Token: 0x020002B8 RID: 696
		private class PiratesCampaignBehaviorSaveDefiner : SaveableTypeDefiner
		{
			// Token: 0x06001E66 RID: 7782 RVA: 0x000C421E File Offset: 0x000C241E
			public PiratesCampaignBehaviorSaveDefiner() : base(2277221)
			{
			}

			// Token: 0x06001E67 RID: 7783 RVA: 0x000C422B File Offset: 0x000C242B
			protected override void DefineClassTypes()
			{
				base.AddClassDefinition(typeof(PiratesCampaignBehavior.PatrolZone), 1, null);
			}

			// Token: 0x06001E68 RID: 7784 RVA: 0x000C423F File Offset: 0x000C243F
			protected override void DefineContainerDefinitions()
			{
				base.ConstructContainerDefinition(typeof(Dictionary<MobileParty, PiratesCampaignBehavior.PatrolZone>));
			}
		}
	}
}
