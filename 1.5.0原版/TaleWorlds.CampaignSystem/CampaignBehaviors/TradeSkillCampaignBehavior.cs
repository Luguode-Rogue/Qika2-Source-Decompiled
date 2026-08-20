using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200046B RID: 1131
	public class TradeSkillCampaignBehavior : CampaignBehaviorBase, IPlayerTradeBehavior
	{
		// Token: 0x06004934 RID: 18740 RVA: 0x0016E96E File Offset: 0x0016CB6E
		public override void RegisterEvents()
		{
			CampaignEvents.PlayerInventoryExchangeEvent.AddNonSerializedListener(this, new Action<List<ValueTuple<ItemRosterElement, int>>, List<ValueTuple<ItemRosterElement, int>>, bool>(this.PlayerInventoryUpdated));
		}

		// Token: 0x06004935 RID: 18741 RVA: 0x0016E988 File Offset: 0x0016CB88
		private void RecordPurchases(ItemRosterElement itemRosterElement, int totalPrice)
		{
			TradeSkillCampaignBehavior.ItemTradeData itemTradeData;
			if (!this.ItemsTradeData.TryGetValue(itemRosterElement.EquipmentElement.Item, out itemTradeData))
			{
				itemTradeData = default(TradeSkillCampaignBehavior.ItemTradeData);
			}
			int num = itemTradeData.NumItemsPurchased + itemRosterElement.Amount;
			float averagePrice = (itemTradeData.AveragePrice * (float)itemTradeData.NumItemsPurchased + (float)totalPrice) / MathF.Max(0.0001f, (float)num);
			this.ItemsTradeData[itemRosterElement.EquipmentElement.Item] = new TradeSkillCampaignBehavior.ItemTradeData(averagePrice, num);
		}

		// Token: 0x06004936 RID: 18742 RVA: 0x0016EA0C File Offset: 0x0016CC0C
		private int RecordSales(ItemRosterElement itemRosterElement, int totalPrice, bool isTrading)
		{
			int result = 0;
			TradeSkillCampaignBehavior.ItemTradeData itemTradeData;
			if (this.ItemsTradeData.TryGetValue(itemRosterElement.EquipmentElement.Item, out itemTradeData))
			{
				if (isTrading)
				{
					int num = MathF.Min(itemTradeData.NumItemsPurchased, itemRosterElement.Amount);
					int num2 = itemTradeData.NumItemsPurchased - num;
					float f = (float)num * itemTradeData.AveragePrice;
					float num3 = (float)totalPrice / MathF.Max(0.001f, (float)itemRosterElement.Amount);
					int num4 = MathF.Round((float)num * num3);
					result = MathF.Max(0, num4 - MathF.Floor(f));
					if (num2 == 0)
					{
						this.ItemsTradeData.Remove(itemRosterElement.EquipmentElement.Item);
					}
					else
					{
						this.ItemsTradeData[itemRosterElement.EquipmentElement.Item] = new TradeSkillCampaignBehavior.ItemTradeData(itemTradeData.AveragePrice, num2);
					}
				}
				else
				{
					int num5 = MobileParty.MainParty.ItemRoster.FindIndexOfElement(itemRosterElement.EquipmentElement);
					if (num5 == -1)
					{
						this.ItemsTradeData.Remove(itemRosterElement.EquipmentElement.Item);
					}
					else
					{
						int amount = MobileParty.MainParty.ItemRoster.GetElementCopyAtIndex(num5).Amount;
						if (itemTradeData.NumItemsPurchased > amount)
						{
							this.ItemsTradeData[itemRosterElement.EquipmentElement.Item] = new TradeSkillCampaignBehavior.ItemTradeData(itemTradeData.AveragePrice, amount);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06004937 RID: 18743 RVA: 0x0016EB78 File Offset: 0x0016CD78
		private int GetAveragePriceForItem(ItemRosterElement itemRosterElement)
		{
			TradeSkillCampaignBehavior.ItemTradeData itemTradeData;
			if (!this.ItemsTradeData.TryGetValue(itemRosterElement.EquipmentElement.Item, out itemTradeData))
			{
				return 0;
			}
			return MathF.Round(itemTradeData.AveragePrice);
		}

		// Token: 0x06004938 RID: 18744 RVA: 0x0016EBB0 File Offset: 0x0016CDB0
		private void PlayerInventoryUpdated(List<ValueTuple<ItemRosterElement, int>> purchasedItems, List<ValueTuple<ItemRosterElement, int>> soldItems, bool isTrading)
		{
			int num = 0;
			if (isTrading)
			{
				foreach (ValueTuple<ItemRosterElement, int> valueTuple in purchasedItems)
				{
					this.ProcessPurchases(valueTuple.Item1, valueTuple.Item2);
				}
			}
			foreach (ValueTuple<ItemRosterElement, int> valueTuple2 in soldItems)
			{
				num += this.ProcessSales(valueTuple2.Item1, valueTuple2.Item2, isTrading);
			}
			if (isTrading)
			{
				SkillLevelingManager.OnTradeProfitMade(PartyBase.MainParty, num);
				CampaignEventDispatcher.Instance.OnPlayerTradeProfit(num);
			}
		}

		// Token: 0x06004939 RID: 18745 RVA: 0x0016EC74 File Offset: 0x0016CE74
		private int ProcessSales(ItemRosterElement itemRosterElement, int totalPrice, bool isTrading)
		{
			if (itemRosterElement.EquipmentElement.ItemModifier == null)
			{
				return this.RecordSales(itemRosterElement, totalPrice, isTrading);
			}
			return 0;
		}

		// Token: 0x0600493A RID: 18746 RVA: 0x0016ECA0 File Offset: 0x0016CEA0
		private void ProcessPurchases(ItemRosterElement itemRosterElement, int totalPrice)
		{
			if (itemRosterElement.EquipmentElement.ItemModifier == null)
			{
				this.RecordPurchases(itemRosterElement, totalPrice);
			}
		}

		// Token: 0x0600493B RID: 18747 RVA: 0x0016ECC6 File Offset: 0x0016CEC6
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<ItemObject, TradeSkillCampaignBehavior.ItemTradeData>>("ItemsTradeData", ref this.ItemsTradeData);
		}

		// Token: 0x0600493C RID: 18748 RVA: 0x0016ECDC File Offset: 0x0016CEDC
		public int GetProjectedProfit(ItemRosterElement itemRosterElement, int itemCost)
		{
			if (itemRosterElement.EquipmentElement.ItemModifier != null)
			{
				return 0;
			}
			int averagePriceForItem = this.GetAveragePriceForItem(itemRosterElement);
			return itemCost - averagePriceForItem;
		}

		// Token: 0x04001492 RID: 5266
		private Dictionary<ItemObject, TradeSkillCampaignBehavior.ItemTradeData> ItemsTradeData = new Dictionary<ItemObject, TradeSkillCampaignBehavior.ItemTradeData>();

		// Token: 0x020008AE RID: 2222
		public class TradeSkillCampaignBehaviorTypeDefiner : SaveableTypeDefiner
		{
			// Token: 0x06006C02 RID: 27650 RVA: 0x001DB5BB File Offset: 0x001D97BB
			public TradeSkillCampaignBehaviorTypeDefiner() : base(150794)
			{
			}

			// Token: 0x06006C03 RID: 27651 RVA: 0x001DB5C8 File Offset: 0x001D97C8
			protected override void DefineStructTypes()
			{
				base.AddStructDefinition(typeof(TradeSkillCampaignBehavior.ItemTradeData), 10, null);
			}

			// Token: 0x06006C04 RID: 27652 RVA: 0x001DB5DD File Offset: 0x001D97DD
			protected override void DefineContainerDefinitions()
			{
				base.ConstructContainerDefinition(typeof(Dictionary<ItemObject, TradeSkillCampaignBehavior.ItemTradeData>));
			}
		}

		// Token: 0x020008AF RID: 2223
		internal struct ItemTradeData
		{
			// Token: 0x06006C05 RID: 27653 RVA: 0x001DB5EF File Offset: 0x001D97EF
			public ItemTradeData(float averagePrice, int numItemsPurchased)
			{
				this.AveragePrice = averagePrice;
				this.NumItemsPurchased = numItemsPurchased;
			}

			// Token: 0x06006C06 RID: 27654 RVA: 0x001DB600 File Offset: 0x001D9800
			public static void AutoGeneratedStaticCollectObjectsItemTradeData(object o, List<object> collectedObjects)
			{
				((TradeSkillCampaignBehavior.ItemTradeData)o).AutoGeneratedInstanceCollectObjects(collectedObjects);
			}

			// Token: 0x06006C07 RID: 27655 RVA: 0x001DB61C File Offset: 0x001D981C
			private void AutoGeneratedInstanceCollectObjects(List<object> collectedObjects)
			{
			}

			// Token: 0x06006C08 RID: 27656 RVA: 0x001DB61E File Offset: 0x001D981E
			internal static object AutoGeneratedGetMemberValueAveragePrice(object o)
			{
				return ((TradeSkillCampaignBehavior.ItemTradeData)o).AveragePrice;
			}

			// Token: 0x06006C09 RID: 27657 RVA: 0x001DB630 File Offset: 0x001D9830
			internal static object AutoGeneratedGetMemberValueNumItemsPurchased(object o)
			{
				return ((TradeSkillCampaignBehavior.ItemTradeData)o).NumItemsPurchased;
			}

			// Token: 0x040025DA RID: 9690
			[SaveableField(10)]
			public readonly float AveragePrice;

			// Token: 0x040025DB RID: 9691
			[SaveableField(20)]
			public readonly int NumItemsPurchased;
		}
	}
}
