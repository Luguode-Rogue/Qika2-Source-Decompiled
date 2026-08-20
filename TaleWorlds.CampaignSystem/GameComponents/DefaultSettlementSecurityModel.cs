using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000158 RID: 344
	public class DefaultSettlementSecurityModel : SettlementSecurityModel
	{
		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x00087B39 File Offset: 0x00085D39
		public override int MaximumSecurityInSettlement
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x00087B3D File Offset: 0x00085D3D
		public override int SecurityDriftMedium
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001ABD RID: 6845 RVA: 0x00087B41 File Offset: 0x00085D41
		public override float MapEventSecurityEffectRadius
		{
			get
			{
				return 50f;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001ABE RID: 6846 RVA: 0x00087B48 File Offset: 0x00085D48
		public override float HideoutClearedSecurityEffectRadius
		{
			get
			{
				return 100f;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001ABF RID: 6847 RVA: 0x00087B4F File Offset: 0x00085D4F
		public override int HideoutClearedSecurityGain
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x00087B52 File Offset: 0x00085D52
		public override int ThresholdForTaxCorruption
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x00087B56 File Offset: 0x00085D56
		public override int ThresholdForHigherTaxCorruption
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x00087B59 File Offset: 0x00085D59
		public override int ThresholdForTaxBoost
		{
			get
			{
				return 75;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x00087B5D File Offset: 0x00085D5D
		public override int SettlementTaxBoostPercentage
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x00087B60 File Offset: 0x00085D60
		public override int SettlementTaxPenaltyPercentage
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x00087B64 File Offset: 0x00085D64
		public override int ThresholdForNotableRelationBonus
		{
			get
			{
				return 75;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x00087B68 File Offset: 0x00085D68
		public override int ThresholdForNotableRelationPenalty
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x00087B6C File Offset: 0x00085D6C
		public override int DailyNotableRelationBonus
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x00087B6F File Offset: 0x00085D6F
		public override int DailyNotableRelationPenalty
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x00087B72 File Offset: 0x00085D72
		public override int DailyNotablePowerBonus
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001ACA RID: 6858 RVA: 0x00087B75 File Offset: 0x00085D75
		public override int DailyNotablePowerPenalty
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x00087B78 File Offset: 0x00085D78
		public override ExplainedNumber CalculateSecurityChange(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(0f, includeDescriptions, null);
			this.CalculateInfestedHideoutEffectsOnSecurity(town, ref result);
			this.CalculateRaidedVillageEffectsOnSecurity(town, ref result);
			this.CalculateUnderSiegeEffectsOnSecurity(town, ref result);
			this.CalculateProsperityEffectOnSecurity(town, ref result);
			this.CalculateGarrisonEffectsOnSecurity(town, ref result);
			this.CalculatePolicyEffectsOnSecurity(town, ref result);
			this.CalculateGovernorEffectsOnSecurity(town, ref result);
			this.CalculateProjectEffectsOnSecurity(town, ref result);
			this.CalculateIssueEffectsOnSecurity(town, ref result);
			this.CalculatePerkEffectsOnSecurity(town, ref result);
			this.CalculateSecurityDrift(town, ref result);
			this.CalculateSettlementProjectSecurityBonuses(town, ref result);
			this.CalculateSettlementPatrolPartiesBonuses(town, ref result);
			return result;
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x00087C0C File Offset: 0x00085E0C
		private void CalculateSettlementPatrolPartiesBonuses(Town town, ref ExplainedNumber result)
		{
			if (town.Settlement.PatrolParty != null)
			{
				foreach (Building building in town.Buildings)
				{
					if (building.BuildingType == DefaultBuildingTypes.SettlementGuardHouse && building.CurrentLevel > 0)
					{
						result.Add((float)building.CurrentLevel * 0.5f + 0.5f, this.PatrolPartiesText, null);
						break;
					}
				}
			}
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x00087CA0 File Offset: 0x00085EA0
		private void CalculateSettlementProjectSecurityBonuses(Town town, ref ExplainedNumber result)
		{
			town.AddEffectOfBuildings(BuildingEffectEnum.SecurityPerDay, ref result);
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x00087CAB File Offset: 0x00085EAB
		private void CalculateProsperityEffectOnSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			explainedNumber.Add(MathF.Max(-5f, -0.0005f * town.Prosperity), this.ProsperityText, null);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x00087CD0 File Offset: 0x00085ED0
		private void CalculateUnderSiegeEffectsOnSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			if (town.Settlement.IsUnderSiege)
			{
				explainedNumber.Add(-3f, this.UnderSiegeText, null);
			}
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x00087CF4 File Offset: 0x00085EF4
		private void CalculateRaidedVillageEffectsOnSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			float num = 0f;
			using (List<Village>.Enumerator enumerator = town.Settlement.BoundVillages.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.VillageState == Village.VillageStates.Looted)
					{
						num += -2f;
						break;
					}
				}
			}
			explainedNumber.Add(num, this.LootedVillagesText, null);
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00087D6C File Offset: 0x00085F6C
		private void CalculateInfestedHideoutEffectsOnSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			float num = Campaign.Current.EstimatedAverageBanditPartySpeed * (float)CampaignTime.HoursInDay * 0.5f;
			foreach (Hideout hideout in Hideout.All)
			{
				if (hideout.IsInfested && Campaign.Current.Models.MapDistanceModel.GetDistance(town.Settlement, hideout.Settlement, false, false, MobileParty.NavigationType.Default) < num)
				{
					explainedNumber.Add(-2f, this.NearbyHideoutText, null);
					break;
				}
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00087E14 File Offset: 0x00086014
		private void CalculateSecurityDrift(Town town, ref ExplainedNumber explainedNumber)
		{
			explainedNumber.Add(-1f * (town.Security - (float)this.SecurityDriftMedium) / 15f, this.SecurityDriftText, null);
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00087E40 File Offset: 0x00086040
		private void CalculatePolicyEffectsOnSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			Kingdom kingdom = town.Settlement.OwnerClan.Kingdom;
			if (kingdom != null)
			{
				if (town.IsTown)
				{
					if (kingdom.ActivePolicies.Contains(DefaultPolicies.Bailiffs))
					{
						explainedNumber.Add(1f, DefaultPolicies.Bailiffs.Name, null);
					}
					if (kingdom.ActivePolicies.Contains(DefaultPolicies.Serfdom))
					{
						explainedNumber.Add(1f, DefaultPolicies.Serfdom.Name, null);
					}
					if (kingdom.ActivePolicies.Contains(DefaultPolicies.Magistrates))
					{
						explainedNumber.Add(1f, DefaultPolicies.Magistrates.Name, null);
					}
				}
				if (kingdom.ActivePolicies.Contains(DefaultPolicies.TrialByJury))
				{
					explainedNumber.Add(-0.2f, DefaultPolicies.TrialByJury.Name, null);
				}
			}
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x00087F0C File Offset: 0x0008610C
		private void CalculateGovernorEffectsOnSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00087F10 File Offset: 0x00086110
		private void CalculateGarrisonEffectsOnSecurity(Town town, ref ExplainedNumber result)
		{
			if (town.GarrisonParty != null && town.GarrisonParty.MemberRoster.Count != 0 && town.GarrisonParty.MemberRoster.TotalHealthyCount != 0)
			{
				ExplainedNumber explainedNumber = new ExplainedNumber(0.01f, false, null);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.OneHanded.StandUnited, town, false, ref explainedNumber);
				float num;
				float num2;
				float num3;
				this.CalculateStrengthOfGarrisonParty(town.GarrisonParty.Party, out num, out num2, out num3);
				float num4 = num * explainedNumber.ResultNumber;
				result.Add(num4, this.GarrisonText, null);
				if (PerkHelper.GetPerkValueForTown(DefaultPerks.Leadership.Authority, town))
				{
					float value = num4 * DefaultPerks.Leadership.Authority.PrimaryBonus;
					result.Add(value, DefaultPerks.Leadership.Authority.Name, null);
				}
				if (PerkHelper.GetPerkValueForTown(DefaultPerks.Riding.ReliefForce, town))
				{
					float num5 = num3 / num;
					float value2 = num4 * num5 * DefaultPerks.Riding.ReliefForce.SecondaryBonus;
					result.Add(value2, DefaultPerks.Riding.ReliefForce.Name, null);
				}
				float num6 = num2 / num;
				if (PerkHelper.GetPerkValueForTown(DefaultPerks.Bow.MountedArchery, town))
				{
					float value3 = num4 * num6 * DefaultPerks.Bow.MountedArchery.SecondaryBonus;
					result.Add(value3, DefaultPerks.Bow.MountedArchery.Name, null);
				}
				if (PerkHelper.GetPerkValueForTown(DefaultPerks.Bow.RangersSwiftness, town))
				{
					float value4 = num4 * num6 * DefaultPerks.Bow.RangersSwiftness.SecondaryBonus;
					result.Add(value4, DefaultPerks.Bow.RangersSwiftness.Name, null);
				}
				if (PerkHelper.GetPerkValueForTown(DefaultPerks.Crossbow.RenownMarksmen, town))
				{
					float value5 = num4 * num6 * DefaultPerks.Crossbow.RenownMarksmen.SecondaryBonus;
					result.Add(value5, DefaultPerks.Crossbow.RenownMarksmen.Name, null);
				}
			}
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x000880A4 File Offset: 0x000862A4
		private void CalculateStrengthOfGarrisonParty(PartyBase party, out float totalStrength, out float archerStrength, out float cavalryStrength)
		{
			totalStrength = 0f;
			archerStrength = 0f;
			cavalryStrength = 0f;
			float leaderModifier = 0f;
			MapEvent.PowerCalculationContext context = MapEvent.PowerCalculationContext.Siege;
			BattleSideEnum side = BattleSideEnum.Defender;
			if (party.MapEvent != null)
			{
				side = party.Side;
				Hero leaderHero = party.LeaderHero;
				leaderModifier = ((leaderHero != null) ? leaderHero.PowerModifier : 0f);
				context = party.MapEvent.SimulationContext;
			}
			for (int i = 0; i < party.MemberRoster.Count; i++)
			{
				TroopRosterElement elementCopyAtIndex = party.MemberRoster.GetElementCopyAtIndex(i);
				if (elementCopyAtIndex.Character != null)
				{
					float troopPower = Campaign.Current.Models.MilitaryPowerModel.GetTroopPower(elementCopyAtIndex.Character, side, context, leaderModifier);
					float num = (float)(elementCopyAtIndex.Number - elementCopyAtIndex.WoundedNumber) * troopPower;
					if (elementCopyAtIndex.Character.IsMounted)
					{
						cavalryStrength += num;
					}
					if (elementCopyAtIndex.Character.IsRanged)
					{
						archerStrength += num;
					}
					totalStrength += num;
				}
			}
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x000881A0 File Offset: 0x000863A0
		private void CalculatePerkEffectsOnSecurity(Town town, ref ExplainedNumber result)
		{
			float num = (float)town.Settlement.Parties.Where(delegate(MobileParty x)
			{
				Clan actualClan = x.ActualClan;
				if (actualClan != null && !actualClan.IsAtWarWith(town.MapFaction))
				{
					Hero leaderHero = x.LeaderHero;
					return leaderHero != null && leaderHero.GetPerkValue(DefaultPerks.Leadership.Presence);
				}
				return false;
			}).Count<MobileParty>() * DefaultPerks.Leadership.Presence.PrimaryBonus;
			if (num > 0f)
			{
				result.Add(num, DefaultPerks.Leadership.Presence.Name, null);
			}
			if (town.Governor != null && town.Governor.GetPerkValue(DefaultPerks.Roguery.KnowHow))
			{
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Roguery.KnowHow, town, false, ref result);
			}
			PerkHelper.AddPerkBonusForTown(DefaultPerks.OneHanded.ToBeBlunt, town, false, ref result);
			PerkHelper.AddPerkBonusForTown(DefaultPerks.Throwing.Focus, town, false, ref result);
			PerkHelper.AddPerkBonusForTown(DefaultPerks.Polearm.Skewer, town, false, ref result);
			PerkHelper.AddPerkBonusForTown(DefaultPerks.Tactics.Gensdarmes, town, false, ref result);
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x0008828A File Offset: 0x0008648A
		private void CalculateProjectEffectsOnSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x0008828C File Offset: 0x0008648C
		private void CalculateIssueEffectsOnSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			Campaign.Current.Models.IssueModel.GetIssueEffectsOfSettlement(DefaultIssueEffects.SettlementSecurity, town.Settlement, ref explainedNumber);
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x000882AE File Offset: 0x000864AE
		public override float GetLootedNearbyPartySecurityEffect(Town town, float sumOfAttackedPartyStrengths)
		{
			return -1f * sumOfAttackedPartyStrengths * 0.005f;
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x000882BD File Offset: 0x000864BD
		public override float GetNearbyBanditPartyDefeatedSecurityEffect(Town town, float sumOfAttackedPartyStrengths)
		{
			return sumOfAttackedPartyStrengths * 0.005f;
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x000882C8 File Offset: 0x000864C8
		public override void CalculateGoldGainDueToHighSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			float num = MBMath.Map(town.Security, (float)this.ThresholdForTaxBoost, (float)this.MaximumSecurityInSettlement, 0f, (float)this.SettlementTaxBoostPercentage);
			explainedNumber.AddFactor(num * 0.01f, this.Security);
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x00088310 File Offset: 0x00086510
		public override void CalculateGoldCutDueToLowSecurity(Town town, ref ExplainedNumber explainedNumber)
		{
			float num = MBMath.Map(town.Security, (float)this.ThresholdForHigherTaxCorruption, (float)this.ThresholdForTaxCorruption, (float)this.SettlementTaxPenaltyPercentage, 0f);
			explainedNumber.AddFactor(-1f * num * 0.01f, this.CorruptionText);
		}

		// Token: 0x040008DC RID: 2268
		private const float GarrisonHighSecurityGain = 3f;

		// Token: 0x040008DD RID: 2269
		private const float GarrisonLowSecurityPenalty = -3f;

		// Token: 0x040008DE RID: 2270
		private const float NearbyHideoutPenalty = -2f;

		// Token: 0x040008DF RID: 2271
		private const float VillageLootedSecurityEffect = -2f;

		// Token: 0x040008E0 RID: 2272
		private const float UnderSiegeSecurityEffect = -3f;

		// Token: 0x040008E1 RID: 2273
		private const float MaxProsperityEffect = -5f;

		// Token: 0x040008E2 RID: 2274
		private const float PerProsperityEffect = -0.0005f;

		// Token: 0x040008E3 RID: 2275
		private readonly TextObject GarrisonText = GameTexts.FindText("str_garrison", null);

		// Token: 0x040008E4 RID: 2276
		private readonly TextObject LootedVillagesText = GameTexts.FindText("str_looted_villages", null);

		// Token: 0x040008E5 RID: 2277
		private readonly TextObject CorruptionText = GameTexts.FindText("str_corruption", null);

		// Token: 0x040008E6 RID: 2278
		private readonly TextObject NearbyHideoutText = GameTexts.FindText("str_nearby_hideout", null);

		// Token: 0x040008E7 RID: 2279
		private readonly TextObject UnderSiegeText = GameTexts.FindText("str_under_siege", null);

		// Token: 0x040008E8 RID: 2280
		private readonly TextObject ProsperityText = GameTexts.FindText("str_prosperity", null);

		// Token: 0x040008E9 RID: 2281
		private readonly TextObject Security = GameTexts.FindText("str_security", null);

		// Token: 0x040008EA RID: 2282
		private readonly TextObject SecurityDriftText = GameTexts.FindText("str_security_drift", null);

		// Token: 0x040008EB RID: 2283
		private readonly TextObject PatrolPartiesText = GameTexts.FindText("str_patrol_parties", null);
	}
}
