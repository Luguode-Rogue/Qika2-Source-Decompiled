using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000155 RID: 341
	public class DefaultSettlementMilitiaModel : SettlementMilitiaModel
	{
		// Token: 0x06001AA4 RID: 6820 RVA: 0x00086BE4 File Offset: 0x00084DE4
		public override int MilitiaToSpawnAfterSiege(Town town)
		{
			return 2 * (45 + MBRandom.RandomInt(10));
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x00086BF2 File Offset: 0x00084DF2
		public override ExplainedNumber CalculateMilitiaChange(Settlement settlement, bool includeDescriptions = false)
		{
			return DefaultSettlementMilitiaModel.CalculateMilitiaChangeInternal(settlement, includeDescriptions);
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x00086BFC File Offset: 0x00084DFC
		public override ExplainedNumber CalculateVeteranMilitiaSpawnChance(Settlement settlement)
		{
			ExplainedNumber result = default(ExplainedNumber);
			Town town = null;
			if (settlement.IsFortification)
			{
				town = settlement.Town;
			}
			else if (settlement.IsVillage)
			{
				Settlement tradeBound = settlement.Village.TradeBound;
				if (((tradeBound != null) ? tradeBound.Town : null) != null)
				{
					town = settlement.Village.TradeBound.Town;
				}
			}
			if (town != null)
			{
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Leadership.CitizenMilitia, town, true, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Polearm.Drills, town, true, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.SevenVeterans, town, false, ref result);
			}
			FeatHelper.ApplyCultureFeat(settlement.OwnerClan.Culture, DefaultCulturalFeats.BattanianMilitiaFeat, ref result);
			if (settlement.IsFortification)
			{
				settlement.Town.AddEffectOfBuildings(BuildingEffectEnum.MilitiaVeterancyChance, ref result);
			}
			if (settlement.OwnerClan.Kingdom != null && settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.LandGrantsForVeteran))
			{
				result.AddFactor(0.1f, null);
			}
			return result;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x00086CEB File Offset: 0x00084EEB
		public override void CalculateMilitiaSpawnRate(Settlement settlement, out float meleeTroopRate, out float rangedTroopRate)
		{
			meleeTroopRate = 0.5f;
			rangedTroopRate = 1f - meleeTroopRate;
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00086D00 File Offset: 0x00084F00
		private static ExplainedNumber CalculateMilitiaChangeInternal(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(0f, includeDescriptions, null);
			if (settlement.IsVillage && settlement.Village.VillageState != Village.VillageStates.Normal)
			{
				return result;
			}
			float militia = settlement.Militia;
			if (settlement.IsFortification)
			{
				result.Add(2f, DefaultSettlementMilitiaModel.BaseText, null);
			}
			else if (settlement.IsVillage)
			{
				result.Add(0.5f, DefaultSettlementMilitiaModel.BaseText, null);
			}
			float value = -militia * 0.025f;
			result.Add(value, DefaultSettlementMilitiaModel.RetiredText, null);
			if (settlement.IsVillage)
			{
				float value2 = settlement.Village.Hearth / 400f;
				result.Add(value2, DefaultSettlementMilitiaModel.FromHearthsText, null);
			}
			else if (settlement.IsFortification)
			{
				float num = settlement.Town.Prosperity / 1000f;
				result.Add(num, DefaultSettlementMilitiaModel.FromProsperityText, null);
				if (settlement.Town.InRebelliousState)
				{
					float num2 = MBMath.Map(settlement.Town.Loyalty, 0f, (float)Campaign.Current.Models.SettlementLoyaltyModel.RebelliousStateStartLoyaltyThreshold, (float)Campaign.Current.Models.SettlementLoyaltyModel.MilitiaBoostPercentage, 0f);
					float value3 = MathF.Abs(num * (num2 * 0.01f));
					result.Add(value3, DefaultSettlementMilitiaModel.LowLoyaltyText, null);
				}
			}
			if (settlement.IsTown)
			{
				int num3 = settlement.Town.SoldItems.Sum(delegate(Town.SellLog x)
				{
					if (x.Category.Properties != ItemCategory.Property.BonusToMilitia)
					{
						return 0;
					}
					return x.Number;
				});
				if (num3 > 0)
				{
					result.Add(0.2f * (float)num3, DefaultSettlementMilitiaModel.MilitiaFromMarketText, null);
				}
				if (settlement.OwnerClan.Kingdom != null)
				{
					if (settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Serfdom) && settlement.IsTown)
					{
						result.Add(-1f, DefaultPolicies.Serfdom.Name, null);
					}
					if (settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.Cantons))
					{
						result.Add(1f, DefaultPolicies.Cantons.Name, null);
					}
				}
				FeatHelper.ApplyCultureFeat(settlement.OwnerClan.Culture, DefaultCulturalFeats.BattanianMilitiaFeat, ref result);
			}
			if (settlement.IsCastle || settlement.IsTown)
			{
				settlement.Town.AddEffectOfBuildings(BuildingEffectEnum.Militia, ref result);
				if (settlement.IsCastle && settlement.Town.InRebelliousState)
				{
					settlement.Town.AddEffectOfBuildings(BuildingEffectEnum.MilitiaReduction, ref result);
				}
				DefaultSettlementMilitiaModel.GetSettlementMilitiaChangeDueToPolicies(settlement, ref result);
				DefaultSettlementMilitiaModel.GetSettlementMilitiaChangeDueToPerks(settlement, ref result);
				DefaultSettlementMilitiaModel.GetSettlementMilitiaChangeDueToIssues(settlement, ref result);
			}
			return result;
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00086F94 File Offset: 0x00085194
		private static void GetSettlementMilitiaChangeDueToPerks(Settlement settlement, ref ExplainedNumber result)
		{
			if (settlement.Town != null && settlement.Town.Governor != null)
			{
				PerkHelper.AddPerkBonusForTown(DefaultPerks.OneHanded.SwiftStrike, settlement.Town, false, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Polearm.KeepAtBay, settlement.Town, false, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Bow.MerryMen, settlement.Town, false, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Crossbow.LongShots, settlement.Town, false, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Throwing.SlingingCompetitions, settlement.Town, false, ref result);
				if (settlement.IsUnderSiege)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Roguery.ArmsDealer, settlement.Town, false, ref result);
				}
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.SevenVeterans, settlement.Town, false, ref result);
			}
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0008704C File Offset: 0x0008524C
		private static void GetSettlementMilitiaChangeDueToPolicies(Settlement settlement, ref ExplainedNumber result)
		{
			Kingdom kingdom = settlement.OwnerClan.Kingdom;
			if (kingdom != null && kingdom.ActivePolicies.Contains(DefaultPolicies.Citizenship))
			{
				result.Add(1f, DefaultPolicies.Citizenship.Name, null);
			}
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x00087090 File Offset: 0x00085290
		private static void GetSettlementMilitiaChangeDueToIssues(Settlement settlement, ref ExplainedNumber result)
		{
			Campaign.Current.Models.IssueModel.GetIssueEffectsOfSettlement(DefaultIssueEffects.SettlementMilitia, settlement, ref result);
		}

		// Token: 0x040008CC RID: 2252
		private static readonly TextObject BaseText = new TextObject("{=militarybase}Base", null);

		// Token: 0x040008CD RID: 2253
		private static readonly TextObject FromHearthsText = new TextObject("{=ecdZglky}From Hearths", null);

		// Token: 0x040008CE RID: 2254
		private static readonly TextObject FromProsperityText = new TextObject("{=cTmiNAlI}From Prosperity", null);

		// Token: 0x040008CF RID: 2255
		private static readonly TextObject RetiredText = new TextObject("{=gHnfFi1s}Retired", null);

		// Token: 0x040008D0 RID: 2256
		private static readonly TextObject MilitiaFromMarketText = new TextObject("{=7ve3bQxg}Weapons From Market", null);

		// Token: 0x040008D1 RID: 2257
		private static readonly TextObject LowLoyaltyText = new TextObject("{=SJ2qsRdF}Low Loyalty", null);

		// Token: 0x040008D2 RID: 2258
		private static readonly TextObject CultureText = GameTexts.FindText("str_culture", null);

		// Token: 0x040008D3 RID: 2259
		private const int AutoSpawnMilitiaDayMultiplierAfterSiege = 25;

		// Token: 0x040008D4 RID: 2260
		private const int BaseFortificationMilitiaChange = 2;

		// Token: 0x040008D5 RID: 2261
		private const float BaseVillageMilitiaChange = 0.5f;
	}
}
