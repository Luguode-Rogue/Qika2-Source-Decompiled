using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200011F RID: 287
	public class NavalDLCInventoryCapacityModel : InventoryCapacityModel
	{
		// Token: 0x06001489 RID: 5257 RVA: 0x0009297C File Offset: 0x00090B7C
		public override ExplainedNumber CalculateInventoryCapacity(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false, int additionalManOnFoot = 0, int additionalSpareMounts = 0, int additionalPackAnimals = 0, bool includeFollowers = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateInventoryCapacity(mobileParty, isCurrentlyAtSea, includeDescriptions, additionalManOnFoot, additionalSpareMounts, additionalPackAnimals, includeFollowers);
			if (isCurrentlyAtSea)
			{
				float num = 0f;
				foreach (Ship ship in mobileParty.Ships)
				{
					num += ship.InventoryCapacity;
				}
				foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
				{
					foreach (Ship ship2 in mobileParty2.Ships)
					{
						num += ship2.InventoryCapacity;
					}
				}
				result.Add(num, NavalDLCInventoryCapacityModel._textBaseNavalCapacity, null);
			}
			return result;
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x00092A84 File Offset: 0x00090C84
		public override int GetItemAverageWeight()
		{
			return base.BaseModel.GetItemAverageWeight();
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x00092A94 File Offset: 0x00090C94
		public override ExplainedNumber CalculateTotalWeightCarried(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateTotalWeightCarried(mobileParty, isCurrentlyAtSea, includeDescriptions);
			if (isCurrentlyAtSea)
			{
				foreach (TroopRosterElement troopRosterElement in mobileParty.MemberRoster.GetTroopRoster())
				{
					float num = 0f;
					if (!troopRosterElement.Character.IsHero && !troopRosterElement.Character.Equipment.Horse.IsEmpty)
					{
						num += 50f * (float)troopRosterElement.Number;
					}
					result.Add(num, NavalDLCInventoryCapacityModel._textTroopMounts, null);
				}
			}
			return result;
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x00092B48 File Offset: 0x00090D48
		public override float GetItemEffectiveWeight(EquipmentElement equipmentElement, MobileParty mobileParty, bool isCurrentlyAtSea, out TextObject description)
		{
			if (isCurrentlyAtSea)
			{
				ItemObject item = equipmentElement.Item;
				ExplainedNumber explainedNumber;
				if (item.HasHorseComponent)
				{
					if (item.HorseComponent.IsMount)
					{
						explainedNumber = new ExplainedNumber(50f, false, null);
						description = NavalDLCInventoryCapacityModel._textMountsAndPackAnimals;
						PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.NavalHorde, mobileParty, false, ref explainedNumber);
					}
					else if (item.HorseComponent.IsPackAnimal)
					{
						explainedNumber = new ExplainedNumber(30f, false, null);
						description = NavalDLCInventoryCapacityModel._textMountsAndPackAnimals;
						PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.Optimization, mobileParty, false, ref explainedNumber);
					}
					else if (item.HorseComponent.IsLiveStock)
					{
						explainedNumber = new ExplainedNumber(20f, false, null);
						description = NavalDLCInventoryCapacityModel._textLiveStocksAnimals;
						PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.Optimization, mobileParty, false, ref explainedNumber);
					}
					else
					{
						explainedNumber = new ExplainedNumber(equipmentElement.GetEquipmentElementWeight(), false, null);
						description = NavalDLCInventoryCapacityModel._textItems;
					}
				}
				else
				{
					explainedNumber = new ExplainedNumber(equipmentElement.GetEquipmentElementWeight(), false, null);
					description = NavalDLCInventoryCapacityModel._textItems;
				}
				if (item.IsTradeGood)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.GildedPurse, mobileParty, false, ref explainedNumber);
				}
				return explainedNumber.ResultNumber;
			}
			return base.BaseModel.GetItemEffectiveWeight(equipmentElement, mobileParty, isCurrentlyAtSea, out description);
		}

		// Token: 0x04000B21 RID: 2849
		private static readonly TextObject _textTroopMounts = new TextObject("{=GIlU4NXm}Troops' Mounts", null);

		// Token: 0x04000B22 RID: 2850
		private static readonly TextObject _textMountsAndPackAnimals = new TextObject("{=Sb1MKbvP}Mounts and Pack Animals", null);

		// Token: 0x04000B23 RID: 2851
		private static readonly TextObject _textLiveStocksAnimals = new TextObject("{=KxUgSAKi}Live Stock Animals", null);

		// Token: 0x04000B24 RID: 2852
		private static readonly TextObject _textItems = new TextObject("{=U7er3V9s}Items", null);

		// Token: 0x04000B25 RID: 2853
		private static readonly TextObject _textBaseNavalCapacity = new TextObject("{=7Q8ufo5X}Ships", null);

		// Token: 0x04000B26 RID: 2854
		private const float CustomMountWeight = 50f;

		// Token: 0x04000B27 RID: 2855
		private const float CustomPackAnimalWeight = 30f;

		// Token: 0x04000B28 RID: 2856
		private const float CustomLiveStockWeight = 20f;
	}
}
