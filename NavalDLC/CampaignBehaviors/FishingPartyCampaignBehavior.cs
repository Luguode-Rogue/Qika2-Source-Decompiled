using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000165 RID: 357
	public class FishingPartyCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600175C RID: 5980 RVA: 0x0009F20C File Offset: 0x0009D40C
		private bool CanHaveFishingParties(Village village)
		{
			return village.VillageType == DefaultVillageTypes.Fisherman && village.Settlement.Culture.FishingPartyTemplate != null && village.Settlement.HasPort;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0009F23C File Offset: 0x0009D43C
		private bool CanCreateFishingParties(Village village)
		{
			bool result = false;
			if (village.VillageState == Village.VillageStates.Normal && village.Settlement.Party.MapEvent == null && village.Hearth > (float)Campaign.Current.Models.PartySizeLimitModel.MinimumNumberOfVillagersAtVillagerParty && this.CanHaveFishingParties(village) && this.GetIdealFishingPartyCount(village) > village.FishingParties().Count)
			{
				int num = 0;
				for (int i = 0; i < village.Owner.ItemRoster.Count; i++)
				{
					num += village.Owner.ItemRoster[i].Amount;
				}
				result = (num < village.GetWarehouseCapacity());
			}
			return result;
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x0009F2E8 File Offset: 0x0009D4E8
		private float EndingRoamingChance(FishingPartyComponent fishingParty)
		{
			if (fishingParty.MobileParty.TotalWeightCarried >= (float)fishingParty.MobileParty.InventoryCapacity)
			{
				return 1f;
			}
			float num = 9f;
			float elapsedHoursUntilNow = fishingParty.RoamingStartTime.ElapsedHoursUntilNow;
			if (elapsedHoursUntilNow < 1f * (float)CampaignTime.HoursInDay - num * 0.5f)
			{
				return 0f;
			}
			if (elapsedHoursUntilNow > 3f * (float)CampaignTime.HoursInDay)
			{
				return 1f;
			}
			int num2 = MathF.Round((3f * (float)CampaignTime.HoursInDay - elapsedHoursUntilNow) / num);
			return 1f / (float)(num2 + 1);
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x0009F37C File Offset: 0x0009D57C
		private float EndingFishingChance(FishingPartyComponent fishingParty)
		{
			if (fishingParty.MobileParty.TotalWeightCarried >= (float)fishingParty.MobileParty.InventoryCapacity)
			{
				return 1f;
			}
			float elapsedHoursUntilNow = fishingParty.FishingWaitStartTime.ElapsedHoursUntilNow;
			if (elapsedHoursUntilNow < 7.5f)
			{
				return 0f;
			}
			if (elapsedHoursUntilNow > 10f)
			{
				return 1f;
			}
			int num = MathF.Round(10f - elapsedHoursUntilNow);
			return 1f / (float)(num + 1);
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x0009F3EA File Offset: 0x0009D5EA
		private int GetIdealFishingPartySize(Village village)
		{
			return Campaign.Current.Models.PartySizeLimitModel.GetIdealVillagerPartySize(village);
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x0009F404 File Offset: 0x0009D604
		private int GetIdealFishingPartyCount(Village village)
		{
			int num = Math.Min(2, village.GetHearthLevel() + 1);
			Hero governor = village.Bound.Town.Governor;
			if (governor != null && governor.GetPerkValue(NavalPerks.Shipmaster.TheCorsairsEdge))
			{
				num += MathF.Round(NavalPerks.Shipmaster.TheCorsairsEdge.SecondaryBonus);
			}
			return num;
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x0009F458 File Offset: 0x0009D658
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreatedPartialFollowUpEnd));
			CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnHourlyTickParty));
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.OnDailySettlementTick));
			CampaignEvents.OnGameEarlyLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameEarlyLoaded));
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x0009F4C4 File Offset: 0x0009D6C4
		private void InitializeCachedData()
		{
			this.Fish = MBObjectManager.Instance.GetObject<ItemObject>("fish");
			MBList<int> mblist = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType.Naval).ToMBList<int>();
			mblist.Add(11);
			mblist.Add(22);
			mblist.Add(25);
			this._invalidFishingTerrainTypes = mblist.ToArray();
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x0009F528 File Offset: 0x0009D728
		private void OnGameEarlyLoaded(CampaignGameStarter starter)
		{
			this.InitializeCachedData();
			if (MBSaveLoad.IsUpdatingGameVersion && MBSaveLoad.LastLoadedGameVersion.IsOlderThan(ApplicationVersion.FromString("v1.3.9.103870", 0)))
			{
				foreach (MobileParty mobileParty in MobileParty.AllVillagerParties)
				{
					if (mobileParty.IsFishingParty())
					{
						int itemNumber = mobileParty.ItemRoster.GetItemNumber(this.Fish);
						int num = (int)((float)mobileParty.InventoryCapacity / (this.Fish.Weight + 5f));
						if (itemNumber > num)
						{
							mobileParty.ItemRoster.AddToCounts(this.Fish, num - itemNumber);
						}
					}
				}
			}
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x0009F5F0 File Offset: 0x0009D7F0
		private void OnDailySettlementTick(Settlement settlement)
		{
			Village village = settlement.Village;
			if (village != null && MBRandom.RandomFloat > 0.5f && this.CanCreateFishingParties(village))
			{
				MobileParty mobileParty = FishingPartyComponent.CreateFishingParty(settlement.OwnerClan.StringId + "_1", village);
				village.Hearth = MathF.Max(0f, village.Hearth - (float)((mobileParty.MemberRoster.TotalManCount + 1) / 2));
				this.StartRoaming(mobileParty.PartyComponent as FishingPartyComponent);
			}
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x0009F670 File Offset: 0x0009D870
		private void OnNewGameCreatedPartialFollowUpEnd(CampaignGameStarter starter)
		{
			this.InitializeCachedData();
			foreach (Village village in Village.All)
			{
				if (this.CanHaveFishingParties(village))
				{
					this.OnDailySettlementTick(village.Settlement);
				}
			}
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x0009F6D8 File Offset: 0x0009D8D8
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0009F6DC File Offset: 0x0009D8DC
		private void TryReinforceParty(FishingPartyComponent fishingParty)
		{
			if (fishingParty.HomeSettlement.Party.MapEvent == null && fishingParty.Village.VillageState == Village.VillageStates.Normal)
			{
				int num = this.GetIdealFishingPartySize(fishingParty.Village) - fishingParty.MobileParty.MemberRoster.TotalManCount;
				if (num > (int)fishingParty.Village.Hearth)
				{
					num = (int)fishingParty.Village.Hearth;
				}
				if (num > 0)
				{
					if (num > (int)fishingParty.HomeSettlement.Village.Hearth)
					{
						num = (int)fishingParty.HomeSettlement.Village.Hearth;
					}
					fishingParty.HomeSettlement.Village.Hearth -= (float)((num + 1) / 2);
					CharacterObject character = fishingParty.HomeSettlement.Culture.FishingPartyTemplate.Stacks.GetRandomElement<PartyTemplateStack>().Character;
					fishingParty.MobileParty.MemberRoster.AddToCounts(character, num, false, 0, 0, true, -1);
				}
				foreach (Ship ship in fishingParty.MobileParty.Ships)
				{
					if (ship.HitPoints < ship.MaxHitPoints)
					{
						RepairShipAction.ApplyForFree(ship);
					}
				}
			}
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x0009F820 File Offset: 0x0009DA20
		private void CatchFish(FishingPartyComponent fishingParty)
		{
			MobileParty mobileParty = fishingParty.MobileParty;
			float num = 1f * MBRandom.RandomFloat;
			Hero governor = fishingParty.Village.Bound.Town.Governor;
			if (governor != null && governor.GetPerkValue(NavalPerks.Shipmaster.MasterAngler))
			{
				num += num * NavalPerks.Shipmaster.MasterAngler.SecondaryBonus;
			}
			int num2 = MBRandom.RoundRandomized(num);
			int num3 = (int)(((float)mobileParty.InventoryCapacity - mobileParty.TotalWeightCarried) / (this.Fish.Weight + 0.1f));
			if (num3 < num2)
			{
				num2 = num3;
			}
			if (num2 > 0)
			{
				mobileParty.ItemRoster.AddToCounts(this.Fish, num2);
			}
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x0009F8C0 File Offset: 0x0009DAC0
		private void OnHourlyTickParty(MobileParty party)
		{
			FishingPartyComponent fishingPartyComponent;
			if (party.MapEvent == null && (fishingPartyComponent = (party.PartyComponent as FishingPartyComponent)) != null)
			{
				if (party.ShortTermBehavior != party.DefaultBehavior)
				{
					fishingPartyComponent.IsFishing = false;
					if (party.IsFleeing() && party.ShortTermTargetParty != null && party.ShortTermTargetParty.Position.DistanceSquared(party.TargetPosition) < 16f)
					{
						this.StartRoaming(fishingPartyComponent);
						return;
					}
				}
				else if (party.DefaultBehavior == AiBehavior.Hold)
				{
					if (!fishingPartyComponent.IsRoaming)
					{
						this.StartDropOff(fishingPartyComponent);
						return;
					}
					if (fishingPartyComponent.IsFishing)
					{
						this.CatchFish(fishingPartyComponent);
						if (MBRandom.RandomFloat < this.EndingFishingChance(fishingPartyComponent))
						{
							if (MBRandom.RandomFloat < this.EndingRoamingChance(fishingPartyComponent))
							{
								this.StartDropOff(fishingPartyComponent);
								return;
							}
							this.GoToNewFishingPoint(fishingPartyComponent);
							return;
						}
					}
					else
					{
						if (MBRandom.RandomFloat < this.EndingRoamingChance(fishingPartyComponent) && fishingPartyComponent.MobileParty.ItemRoster.Count > 5)
						{
							this.StartDropOff(fishingPartyComponent);
							return;
						}
						this.GoToNewFishingPoint(fishingPartyComponent);
						return;
					}
				}
				else if (party.DefaultBehavior == AiBehavior.GoToPoint && (party.Position - party.TargetPosition).LengthSquared < 0.01f)
				{
					party.SetMoveModeHold();
					if ((party.Position - fishingPartyComponent.Village.Settlement.PortPosition).LengthSquared < 0.01f)
					{
						this.OnDropOff(fishingPartyComponent);
						if (fishingPartyComponent.Village.FishingParties().Count > this.GetIdealFishingPartyCount(fishingPartyComponent.Village) && !party.IsVisible)
						{
							DestroyPartyAction.Apply(null, party);
							return;
						}
						this.StartRoaming(fishingPartyComponent);
						return;
					}
					else
					{
						if (!fishingPartyComponent.IsRoaming)
						{
							Debug.FailedAssert("fishing ship not roaming nor dropping off", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\FishingPartyCampaignBehavior.cs", "OnHourlyTickParty", 452);
							this.StartDropOff(fishingPartyComponent);
							return;
						}
						fishingPartyComponent.IsFishing = true;
					}
				}
			}
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x0009FA94 File Offset: 0x0009DC94
		private void OnDropOff(FishingPartyComponent fishingParty)
		{
			this.TryReinforceParty(fishingParty);
			fishingParty.Village.Settlement.ItemRoster.Add(fishingParty.MobileParty.ItemRoster);
			fishingParty.MobileParty.ItemRoster.Clear();
			Town town = fishingParty.Village.Bound.Town;
			Hero governor = town.Governor;
			if (governor != null && governor.GetPerkValue(NavalPerks.Shipmaster.TheHelmsmansShield))
			{
				town.Prosperity += NavalPerks.Shipmaster.TheHelmsmansShield.SecondaryBonus;
			}
			Hero governor2 = town.Governor;
			if (governor2 != null && governor2.GetPerkValue(NavalPerks.Shipmaster.RavenEye))
			{
				town.Loyalty += NavalPerks.Shipmaster.RavenEye.SecondaryBonus;
			}
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x0009FB49 File Offset: 0x0009DD49
		private void StartRoaming(FishingPartyComponent fishingParty)
		{
			fishingParty.IsRoaming = true;
			fishingParty.IsFishing = false;
			this.GoToNewFishingPoint(fishingParty);
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x0009FB60 File Offset: 0x0009DD60
		private void StartDropOff(FishingPartyComponent fishingParty)
		{
			fishingParty.IsFishing = false;
			fishingParty.IsRoaming = false;
			CampaignVec2 portPosition = fishingParty.Village.Settlement.PortPosition;
			fishingParty.MobileParty.SetMoveGoToPoint(portPosition, MobileParty.NavigationType.Naval);
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0009FB9C File Offset: 0x0009DD9C
		private void GoToNewFishingPoint(FishingPartyComponent fishingParty)
		{
			fishingParty.IsFishing = false;
			CampaignVec2 point = fishingParty.Village.Settlement.PortPosition;
			int num = 20;
			do
			{
				point = NavigationHelper.FindReachablePointAroundPosition(fishingParty.Village.Settlement.PortPosition, this._invalidFishingTerrainTypes, 36f, 12f, true);
				num--;
			}
			while (num > 0 && point.Distance(fishingParty.MobileParty.Position) < 12f);
			fishingParty.MobileParty.SetMoveGoToPoint(point, MobileParty.NavigationType.Naval);
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x0009FC19 File Offset: 0x0009DE19
		[CommandLineFunctionality.CommandLineArgumentFunction("show_drop_off", "campaign")]
		public static string show_drop_off(List<string> strings)
		{
			return Village.All.MinBy((Village v) => v.Settlement.Position.DistanceSquared(MobileParty.MainParty.Position)).Name.ToString();
		}

		// Token: 0x04000C1A RID: 3098
		private ItemObject Fish;

		// Token: 0x04000C1B RID: 3099
		private int[] _invalidFishingTerrainTypes;

		// Token: 0x04000C1C RID: 3100
		private const float FishingZoneThreatClosenessDistanceSquared = 16f;

		// Token: 0x04000C1D RID: 3101
		private const float MinDistanceForInteractionSquared = 0.01f;

		// Token: 0x04000C1E RID: 3102
		private const int MinFishCountToDropOff = 5;

		// Token: 0x04000C1F RID: 3103
		private const float MinFishingTimeInHours = 8f;

		// Token: 0x04000C20 RID: 3104
		private const float MaxFishingTimeInHours = 10f;

		// Token: 0x04000C21 RID: 3105
		private const float MinRoamingTimeInDays = 1f;

		// Token: 0x04000C22 RID: 3106
		private const float MaxRoamingTimeInDays = 3f;

		// Token: 0x04000C23 RID: 3107
		private const float MaxFishToCatchPerHour = 1f;

		// Token: 0x04000C24 RID: 3108
		private const float MaxDistanceBetweenPointsInFishingSpots = 36f;

		// Token: 0x04000C25 RID: 3109
		private const float MinDistanceBetweenPointsInFishingSpots = 12f;
	}
}
