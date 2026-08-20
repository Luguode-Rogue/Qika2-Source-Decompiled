using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.BarterSystem;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.BarterBehaviors
{
	// Token: 0x0200048A RID: 1162
	public class ItemBarterBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004B04 RID: 19204 RVA: 0x0017A4E1 File Offset: 0x001786E1
		public override void RegisterEvents()
		{
			CampaignEvents.BarterablesRequested.AddNonSerializedListener(this, new Action<BarterData>(this.CheckForBarters));
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x0017A4FA File Offset: 0x001786FA
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004B06 RID: 19206 RVA: 0x0017A4FC File Offset: 0x001786FC
		public void CheckForBarters(BarterData args)
		{
			CampaignVec2 campaignVec;
			if (args.OffererHero != null)
			{
				campaignVec = args.OffererHero.GetCampaignPosition();
			}
			else if (args.OffererParty != null)
			{
				campaignVec = args.OffererParty.MobileParty.Position;
			}
			else
			{
				campaignVec = args.OtherHero.GetCampaignPosition();
			}
			if (campaignVec.IsValid())
			{
				List<Settlement> closestSettlements = this._distanceCache.GetClosestSettlements(campaignVec.ToVec2());
				if (args.OffererParty != null && args.OtherParty != null)
				{
					for (int i = 0; i < args.OffererParty.ItemRoster.Count; i++)
					{
						ItemRosterElement elementCopyAtIndex = args.OffererParty.ItemRoster.GetElementCopyAtIndex(i);
						if (elementCopyAtIndex.Amount > 0 && elementCopyAtIndex.EquipmentElement.GetBaseValue() > 100)
						{
							int averageValueOfItemInNearbySettlements = this.CalculateAverageItemValueInNearbySettlements(elementCopyAtIndex.EquipmentElement, args.OffererParty, closestSettlements);
							Barterable barterable = new ItemBarterable(args.OffererHero, args.OtherHero, args.OffererParty, args.OtherParty, elementCopyAtIndex, averageValueOfItemInNearbySettlements);
							args.AddBarterable<ItemBarterGroup>(barterable, false);
						}
					}
					for (int j = 0; j < args.OtherParty.ItemRoster.Count; j++)
					{
						ItemRosterElement elementCopyAtIndex2 = args.OtherParty.ItemRoster.GetElementCopyAtIndex(j);
						if (elementCopyAtIndex2.Amount > 0 && elementCopyAtIndex2.EquipmentElement.GetBaseValue() > 100)
						{
							int averageValueOfItemInNearbySettlements2 = this.CalculateAverageItemValueInNearbySettlements(elementCopyAtIndex2.EquipmentElement, args.OtherParty, closestSettlements);
							Barterable barterable2 = new ItemBarterable(args.OtherHero, args.OffererHero, args.OtherParty, args.OffererParty, elementCopyAtIndex2, averageValueOfItemInNearbySettlements2);
							args.AddBarterable<ItemBarterGroup>(barterable2, false);
						}
					}
				}
			}
		}

		// Token: 0x06004B07 RID: 19207 RVA: 0x0017A6A0 File Offset: 0x001788A0
		private int CalculateAverageItemValueInNearbySettlements(EquipmentElement itemRosterElement, PartyBase involvedParty, List<Settlement> nearbySettlements)
		{
			int num = 0;
			if (!nearbySettlements.IsEmpty<Settlement>())
			{
				foreach (Settlement settlement in nearbySettlements)
				{
					num += settlement.Town.GetItemPrice(itemRosterElement, involvedParty.MobileParty, true);
				}
				num /= nearbySettlements.Count;
			}
			return num;
		}

		// Token: 0x040014D9 RID: 5337
		private const int ItemValueThreshold = 100;

		// Token: 0x040014DA RID: 5338
		private ItemBarterBehavior.SettlementDistanceCache _distanceCache = new ItemBarterBehavior.SettlementDistanceCache();

		// Token: 0x020008C5 RID: 2245
		private class SettlementDistanceCache
		{
			// Token: 0x06006C5A RID: 27738 RVA: 0x001DBB25 File Offset: 0x001D9D25
			public SettlementDistanceCache()
			{
				this._latestHeroPosition = new Vec2(-1f, -1f);
				this._sortedSettlements = new List<ItemBarterBehavior.SettlementDistanceCache.SettlementDistancePair>(64);
				this._closestSettlements = new List<Settlement>(3);
			}

			// Token: 0x06006C5B RID: 27739 RVA: 0x001DBB5C File Offset: 0x001D9D5C
			public List<Settlement> GetClosestSettlements(Vec2 position)
			{
				if (!position.NearlyEquals(this._latestHeroPosition, 1E-05f))
				{
					this._latestHeroPosition = position;
					MBReadOnlyList<Town> allTowns = Campaign.Current.AllTowns;
					int count = allTowns.Count;
					for (int i = 0; i < count; i++)
					{
						Settlement settlement = allTowns[i].Settlement;
						this._sortedSettlements.Add(new ItemBarterBehavior.SettlementDistanceCache.SettlementDistancePair(position.DistanceSquared(settlement.Position.ToVec2()), settlement));
					}
					this._sortedSettlements.Sort();
					this._closestSettlements.Clear();
					this._closestSettlements.Add(this._sortedSettlements[0].Settlement);
					this._closestSettlements.Add(this._sortedSettlements[1].Settlement);
					this._closestSettlements.Add(this._sortedSettlements[2].Settlement);
					this._sortedSettlements.Clear();
				}
				return this._closestSettlements;
			}

			// Token: 0x04002610 RID: 9744
			private Vec2 _latestHeroPosition;

			// Token: 0x04002611 RID: 9745
			private List<ItemBarterBehavior.SettlementDistanceCache.SettlementDistancePair> _sortedSettlements;

			// Token: 0x04002612 RID: 9746
			private List<Settlement> _closestSettlements;

			// Token: 0x0200094F RID: 2383
			private struct SettlementDistancePair : IComparable<ItemBarterBehavior.SettlementDistanceCache.SettlementDistancePair>
			{
				// Token: 0x06006DE9 RID: 28137 RVA: 0x001DDB3B File Offset: 0x001DBD3B
				public SettlementDistancePair(float distance, Settlement settlement)
				{
					this._distance = distance;
					this.Settlement = settlement;
				}

				// Token: 0x06006DEA RID: 28138 RVA: 0x001DDB4B File Offset: 0x001DBD4B
				public int CompareTo(ItemBarterBehavior.SettlementDistanceCache.SettlementDistancePair other)
				{
					if (this._distance == other._distance)
					{
						return 0;
					}
					if (this._distance > other._distance)
					{
						return 1;
					}
					return -1;
				}

				// Token: 0x040027A1 RID: 10145
				private float _distance;

				// Token: 0x040027A2 RID: 10146
				public Settlement Settlement;
			}
		}
	}
}
