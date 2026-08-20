using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000128 RID: 296
	public class DefaultInventoryCapacityModel : InventoryCapacityModel
	{
		// Token: 0x060018D3 RID: 6355 RVA: 0x00078A71 File Offset: 0x00076C71
		public override int GetItemAverageWeight()
		{
			return 10;
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x00078A75 File Offset: 0x00076C75
		public override float GetItemEffectiveWeight(EquipmentElement equipmentElement, MobileParty mobileParty, bool isCurrentlyAtSea, out TextObject description)
		{
			if (equipmentElement.Item.HasHorseComponent)
			{
				description = DefaultInventoryCapacityModel._textMountsAndPackAnimals;
				return 0f;
			}
			description = DefaultInventoryCapacityModel._textItems;
			return equipmentElement.GetEquipmentElementWeight();
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x00078AA4 File Offset: 0x00076CA4
		public override ExplainedNumber CalculateInventoryCapacity(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false, int additionalTroops = 0, int additionalSpareMounts = 0, int additionalPackAnimals = 0, bool includeFollowers = false)
		{
			ExplainedNumber result = new ExplainedNumber(0f, includeDescriptions, null);
			PartyBase party = mobileParty.Party;
			int num = party.NumberOfMounts;
			int num2 = party.NumberOfHealthyMembers;
			int num3 = party.NumberOfPackAnimals;
			if (includeFollowers)
			{
				foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
				{
					num += mobileParty2.Party.NumberOfMounts;
					num2 += mobileParty2.Party.NumberOfHealthyMembers;
					num3 += mobileParty2.Party.NumberOfPackAnimals;
				}
			}
			Hero hero = null;
			if (mobileParty.HasPerk(DefaultPerks.Steward.ArenicosHorses, out hero, false))
			{
				int num4 = MathF.Round((float)num2 * DefaultPerks.Steward.ArenicosHorses.PrimaryBonus);
				num2 += num4;
			}
			Hero hero2 = null;
			if (mobileParty.HasPerk(DefaultPerks.Steward.ForcedLabor, out hero2, false))
			{
				int totalHealthyCount = party.PrisonRoster.TotalHealthyCount;
				num2 += totalHealthyCount;
			}
			result.Add(10f, DefaultInventoryCapacityModel._textBase, null);
			result.Add((float)num2 * 2f * 10f, DefaultInventoryCapacityModel._textTroops, null);
			if (!isCurrentlyAtSea)
			{
				result.Add((float)num * 2f * 10f, DefaultInventoryCapacityModel._textSpareMounts, null);
				ExplainedNumber explainedNumber = new ExplainedNumber((float)num3 * 10f * 10f, false, null);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.BeastWhisperer, mobileParty, false, ref explainedNumber);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Riding.DeeperSacks, mobileParty, true, ref explainedNumber);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Steward.ArenicosMules, mobileParty, true, ref explainedNumber);
				result.Add(explainedNumber.ResultNumber, DefaultInventoryCapacityModel._textPackAnimals, null);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Trade.CaravanMaster, mobileParty, true, ref result);
			}
			result.LimitMin(10f);
			return result;
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x00078C64 File Offset: 0x00076E64
		public override ExplainedNumber CalculateTotalWeightCarried(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(0f, includeDescriptions, DefaultInventoryCapacityModel._textItems);
			InventoryCapacityModel inventoryCapacityModel = Campaign.Current.Models.InventoryCapacityModel;
			foreach (ItemRosterElement itemRosterElement in mobileParty.ItemRoster)
			{
				TextObject description;
				float itemEffectiveWeight = inventoryCapacityModel.GetItemEffectiveWeight(itemRosterElement.EquipmentElement, mobileParty, isCurrentlyAtSea, out description);
				result.Add(itemEffectiveWeight * (float)itemRosterElement.Amount, description, null);
			}
			return result;
		}

		// Token: 0x04000819 RID: 2073
		private const int _itemAverageWeight = 10;

		// Token: 0x0400081A RID: 2074
		private const float TroopsFactor = 2f;

		// Token: 0x0400081B RID: 2075
		private const float SpareMountsFactor = 2f;

		// Token: 0x0400081C RID: 2076
		private const float PackAnimalsFactor = 10f;

		// Token: 0x0400081D RID: 2077
		private static readonly TextObject _textTroops = new TextObject("{=5k4dxUEJ}Troops", null);

		// Token: 0x0400081E RID: 2078
		private static readonly TextObject _textBase = new TextObject("{=basevalue}Base", null);

		// Token: 0x0400081F RID: 2079
		private static readonly TextObject _textSpareMounts = new TextObject("{=rCiKbsyW}Spare Mounts", null);

		// Token: 0x04000820 RID: 2080
		private static readonly TextObject _textPackAnimals = new TextObject("{=dI1AOyqh}Pack Animals", null);

		// Token: 0x04000821 RID: 2081
		private static readonly TextObject _textMountsAndPackAnimals = new TextObject("{=Sb1MKbvP}Mounts and Pack Animals", null);

		// Token: 0x04000822 RID: 2082
		private static readonly TextObject _textLiveStocksAnimals = new TextObject("{=KxUgSAKi}Live Stock Animals", null);

		// Token: 0x04000823 RID: 2083
		private static readonly TextObject _textItems = new TextObject("{=U7er3V9s}Items", null);
	}
}
