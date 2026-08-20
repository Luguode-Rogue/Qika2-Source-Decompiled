using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200013F RID: 319
	public class DefaultPartySizeLimitModel : PartySizeLimitModel
	{
		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x00080AFF File Offset: 0x0007ECFF
		public override int MinimumNumberOfVillagersAtVillagerParty
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x00080BF4 File Offset: 0x0007EDF4
		public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(0f, includeDescriptions, null);
			if (!party.IsMobile)
			{
				return result;
			}
			if (party.MobileParty.IsGarrison)
			{
				return this.CalculateGarrisonPartySizeLimit(party.MobileParty.GarrisonPartyComponent.Settlement, includeDescriptions);
			}
			if (party.MobileParty.IsPatrolParty)
			{
				return this.CalculatePatrolPartySizeLimit(party.MobileParty, includeDescriptions);
			}
			return this.CalculateMobilePartyMemberSizeLimit(party.MobileParty, includeDescriptions);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x00080C68 File Offset: 0x0007EE68
		private ExplainedNumber CalculatePatrolPartySizeLimit(MobileParty mobileParty, bool includeDescriptions)
		{
			new ExplainedNumber(10f, includeDescriptions, null);
			foreach (Building building in mobileParty.HomeSettlement.Town.Buildings)
			{
				if (building.BuildingType == DefaultBuildingTypes.SettlementGuardHouse)
				{
					return new ExplainedNumber((float)this.GetPatrolPartySizeLimitFromGuardHouseLevel(building.CurrentLevel), includeDescriptions, null);
				}
			}
			return new ExplainedNumber(0f, includeDescriptions, null);
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00080D00 File Offset: 0x0007EF00
		private int GetPatrolPartySizeLimitFromGuardHouseLevel(int level)
		{
			return 10 + 5 * level;
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x00080D08 File Offset: 0x0007EF08
		public override ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false)
		{
			if (party.IsSettlement)
			{
				return this.CalculateSettlementPartyPrisonerSizeLimitInternal(party.Settlement, includeDescriptions);
			}
			return this.CalculateMobilePartyPrisonerSizeLimitInternal(party, includeDescriptions);
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x00080D28 File Offset: 0x0007EF28
		private ExplainedNumber CalculateMobilePartyMemberSizeLimit(MobileParty party, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(20f, includeDescriptions, this._baseSizeText);
			if (party.LeaderHero != null && party.LeaderHero.Clan != null && !party.IsCaravan)
			{
				this.CalculateBaseMemberSize(party.LeaderHero, party.MapFaction, party.ActualClan, ref result);
				SkillHelper.AddSkillBonusForParty(DefaultSkillEffects.StewardPartySizeBonus, party, ref result);
				if (DefaultPartySizeLimitModel._addAdditionalPartySizeAsCheat && party.IsMainParty && Game.Current.CheatMode)
				{
					result.Add(5000f, new TextObject("{=!}Additional size from extra party cheat", null), null);
				}
			}
			else if (party.IsCaravan)
			{
				if (party.Party.Owner == Hero.MainHero)
				{
					int num = party.CaravanPartyComponent.IsElite ? 30 : 10;
					if (party.CaravanPartyComponent.CanHaveNavalNavigationCapability)
					{
						num = (party.CaravanPartyComponent.IsElite ? 46 : 33);
					}
					result.Add((float)num, this._randomSizeBonusTemporary, null);
				}
				else
				{
					Hero owner = party.Party.Owner;
					if (owner != null && owner.IsNotable)
					{
						result.Add((float)(10 * ((party.Party.Owner.Power < 100f) ? 1 : ((party.Party.Owner.Power < 200f) ? 2 : 3))), this._randomSizeBonusTemporary, null);
					}
				}
			}
			else if (party.IsVillager)
			{
				result.Add(40f, this._randomSizeBonusTemporary, null);
			}
			if (party.IsCurrentlyAtSea)
			{
				foreach (Ship ship in party.Ships)
				{
					result.AddFactor(ship.CrewCapacityBonusFactor, ship.Name);
				}
			}
			return result;
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x00080F0C File Offset: 0x0007F10C
		public override ExplainedNumber CalculateGarrisonPartySizeLimit(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(200f, includeDescriptions, this._baseSizeText);
			SkillHelper.AddSkillBonusForCharacter(DefaultSkillEffects.LeadershipGarrisonSizeBonus, settlement.OwnerClan.Leader.CharacterObject, ref result);
			if (settlement.IsTown)
			{
				result.Add(200f, this._townBonusText, null);
			}
			this.AddGarrisonOwnerPerkEffects(settlement, ref result);
			this.AddSettlementProjectBonuses(settlement, ref result);
			return result;
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x00080F78 File Offset: 0x0007F178
		private ExplainedNumber CalculateSettlementPartyPrisonerSizeLimitInternal(Settlement settlement, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(60f, includeDescriptions, this._baseSizeText);
			if (settlement.Town != null)
			{
				result.Add(40f, this._baseSizeText, null);
			}
			this.AddSettlementProjectPrisonerBonuses(settlement, ref result);
			return result;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x00080FC0 File Offset: 0x0007F1C0
		private ExplainedNumber CalculateMobilePartyPrisonerSizeLimitInternal(PartyBase party, bool includeDescriptions = false)
		{
			ExplainedNumber result = new ExplainedNumber(10f, includeDescriptions, this._baseSizeText);
			result.Add((float)this.GetCurrentPartySizeEffect(party), this._currentPartySizeBonusText, null);
			this.AddMobilePartyLeaderPrisonerSizePerkEffects(party, ref result);
			if (DefaultPartySizeLimitModel._addAdditionalPrisonerSizeAsCheat && party.IsMobile && party.MobileParty.IsMainParty && Game.Current.CheatMode)
			{
				result.Add(5000f, new TextObject("{=!}Additional size from extra prisoner cheat", null), null);
			}
			return result;
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x00081040 File Offset: 0x0007F240
		private void AddMobilePartyLeaderPrisonerSizePerkEffects(PartyBase party, ref ExplainedNumber result)
		{
			PerkHelper.AddPerkBonusForParty(DefaultPerks.TwoHanded.Terror, party.MobileParty, false, ref result);
			PerkHelper.AddPerkBonusForParty(DefaultPerks.Athletics.Stamina, party.MobileParty, false, ref result);
			PerkHelper.AddPerkBonusForParty(DefaultPerks.Roguery.Manhunter, party.MobileParty, false, ref result);
			PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.VantagePoint, party.MobileParty, false, ref result);
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x00081099 File Offset: 0x0007F299
		private void AddGarrisonOwnerPerkEffects(Settlement currentSettlement, ref ExplainedNumber result)
		{
			if (currentSettlement != null && currentSettlement.IsFortification)
			{
				PerkHelper.AddPerkBonusForTown(DefaultPerks.OneHanded.CorpsACorps, currentSettlement.Town, false, ref result);
				PerkHelper.AddPerkBonusForTown(DefaultPerks.Leadership.VeteransRespect, currentSettlement.Town, true, ref result);
			}
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x000810CC File Offset: 0x0007F2CC
		public override int GetNextClanTierPartySizeEffectChangeForHero(Hero hero)
		{
			int tierEffectInternal = this.GetTierEffectInternal(hero.Clan.Tier, hero.Clan.Leader == hero);
			return this.GetTierEffectInternal(hero.Clan.Tier + 1, hero.Clan.Leader == hero) - tierEffectInternal;
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x0008111C File Offset: 0x0007F31C
		private int GetTierEffectInternal(int tier, bool isHeroClanLeader)
		{
			if (tier < 1)
			{
				return 0;
			}
			if (isHeroClanLeader)
			{
				return 25 * tier;
			}
			return 15 * tier;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x00081130 File Offset: 0x0007F330
		public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(20f, false, this._baseSizeText);
			if (leaderHero != null && leaderHero.Clan != null)
			{
				this.CalculateBaseMemberSize(leaderHero, partyMapFaction, actualClan, ref explainedNumber);
				SkillHelper.AddSkillBonusForSkillLevel(DefaultSkillEffects.StewardPartySizeBonus, ref explainedNumber, leaderHero.GetSkillValue(DefaultSkills.Steward));
			}
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x00081185 File Offset: 0x0007F385
		public override int GetClanTierPartySizeEffectForHero(Hero hero)
		{
			return this.GetTierEffectInternal(hero.Clan.Tier, hero.Clan.Leader == hero);
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000811A6 File Offset: 0x0007F3A6
		private void AddSettlementProjectBonuses(Settlement settlement, ref ExplainedNumber result)
		{
			if (settlement != null && settlement.IsFortification)
			{
				settlement.Town.AddEffectOfBuildings(BuildingEffectEnum.GarrisonCapacity, ref result);
			}
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000811C0 File Offset: 0x0007F3C0
		private void AddSettlementProjectPrisonerBonuses(Settlement settlement, ref ExplainedNumber result)
		{
			if (settlement != null && settlement.IsFortification)
			{
				settlement.Town.AddEffectOfBuildings(BuildingEffectEnum.PrisonCapacity, ref result);
			}
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x000811DB File Offset: 0x0007F3DB
		private int GetCurrentPartySizeEffect(PartyBase party)
		{
			return party.NumberOfHealthyMembers / 2;
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x000811E8 File Offset: 0x0007F3E8
		private void CalculateBaseMemberSize(Hero partyLeader, IFaction partyMapFaction, Clan actualClan, ref ExplainedNumber result)
		{
			if (partyMapFaction != null && partyMapFaction.IsKingdomFaction && partyLeader.MapFaction.Leader == partyLeader)
			{
				result.Add(20f, this._factionLeaderText, null);
			}
			if (partyLeader.PartyBelongedTo != null)
			{
				PerkHelper.AddPerkBonusForParty(DefaultPerks.OneHanded.Prestige, partyLeader.PartyBelongedTo, false, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.TwoHanded.Hope, partyLeader.PartyBelongedTo, false, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Athletics.ImposingStature, partyLeader.PartyBelongedTo, false, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Bow.MerryMen, partyLeader.PartyBelongedTo, true, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Tactics.HordeLeader, partyLeader.PartyBelongedTo, true, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.MountedScouts, partyLeader.PartyBelongedTo, false, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.Authority, partyLeader.PartyBelongedTo, false, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.UpliftingSpirit, partyLeader.PartyBelongedTo, false, ref result);
				PerkHelper.AddPerkBonusForParty(DefaultPerks.Leadership.TalentMagnet, partyLeader.PartyBelongedTo, true, ref result);
			}
			PerkHelper.AddEpicPerkBonusForCharacter(DefaultPerks.Leadership.UltimateLeader, BattleEnvironment.Any, partyLeader.CharacterObject, DefaultSkills.Leadership, true, ref result, Campaign.Current.Models.CharacterDevelopmentModel.MaxSkillRequiredForEpicPerkBonus);
			if (actualClan != null)
			{
				Hero leader = actualClan.Leader;
				bool? flag = (leader != null) ? new bool?(leader.GetPerkValue(DefaultPerks.Leadership.LeaderOfMasses)) : null;
				bool flag2 = true;
				if (flag.GetValueOrDefault() == flag2 & flag != null)
				{
					int num = 0;
					using (List<Settlement>.Enumerator enumerator = actualClan.Settlements.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.IsTown)
							{
								num++;
							}
						}
					}
					float num2 = (float)num * DefaultPerks.Leadership.LeaderOfMasses.PrimaryBonus;
					if (num2 > 0f)
					{
						result.Add(num2, DefaultPerks.Leadership.LeaderOfMasses.Name, null);
					}
				}
			}
			if (partyLeader.Clan.Leader == partyLeader)
			{
				if (partyLeader.Clan.Tier >= 5 && partyMapFaction.IsKingdomFaction && ((Kingdom)partyMapFaction).ActivePolicies.Contains(DefaultPolicies.NobleRetinues))
				{
					result.Add(40f, DefaultPolicies.NobleRetinues.Name, null);
				}
				if (partyMapFaction.IsKingdomFaction && partyMapFaction.Leader == partyLeader && ((Kingdom)partyMapFaction).ActivePolicies.Contains(DefaultPolicies.RoyalGuard))
				{
					result.Add(60f, DefaultPolicies.RoyalGuard.Name, null);
				}
			}
			result.Add((float)Campaign.Current.Models.PartySizeLimitModel.GetClanTierPartySizeEffectForHero(partyLeader), this._clanTierText, null);
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00081480 File Offset: 0x0007F680
		private float GetPartySizeRatioForSize(PartyTemplateObject partyTemplate, int desiredSize)
		{
			int num = partyTemplate.Stacks.Sum((PartyTemplateStack s) => s.MinValue);
			int num2 = partyTemplate.Stacks.Sum((PartyTemplateStack s) => s.MaxValue);
			float result;
			if (desiredSize < num)
			{
				result = (float)desiredSize / (float)num - 1f;
			}
			else if (num <= desiredSize && desiredSize <= num2)
			{
				result = (float)(desiredSize - num) / (float)(num2 - num);
			}
			else
			{
				result = (float)desiredSize / (float)num2;
			}
			return result;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x00081518 File Offset: 0x0007F718
		private float GetInitialPartySizeRatioForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
		{
			float result;
			if (party.IsBandit)
			{
				if (!partyTemplate.ShipHulls.IsEmpty<ShipTemplateStack>())
				{
					result = ((MBRandom.RandomFloat < 0.4f) ? MBRandom.RandomFloatRanged(0f, 0.33f) : MBRandom.RandomFloatRanged(0.66f, 1f));
				}
				else
				{
					float playerProgress = Campaign.Current.PlayerProgress;
					float num = 0.4f + 0.8f * playerProgress;
					float num2 = MBRandom.RandomFloatRanged(0.2f, 0.8f);
					result = num * num2;
				}
			}
			else if (party.IsCaravan && party.Owner == Hero.MainHero)
			{
				result = 1f;
			}
			else if (party.IsPatrolParty)
			{
				result = 1f;
			}
			else
			{
				result = party.RandomFloat();
			}
			return result;
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000815D4 File Offset: 0x0007F7D4
		public override int GetIdealVillagerPartySize(Village village)
		{
			float num = 0f;
			foreach (ValueTuple<ItemObject, float> valueTuple in village.VillageType.Productions)
			{
				float resultNumber = Campaign.Current.Models.VillageProductionCalculatorModel.CalculateDailyProductionAmount(village, valueTuple.Item1).ResultNumber;
				num += resultNumber;
			}
			float num2 = (num > 10f) ? (40f * (1f - (MathF.Min(40f, num) - 10f) / 60f)) : 40f;
			return this.MinimumNumberOfVillagersAtVillagerParty + (int)(village.Hearth / num2);
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x0008169C File Offset: 0x0007F89C
		public override TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
		{
			TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
			float initialPartySizeRatioForMobileParty = this.GetInitialPartySizeRatioForMobileParty(party, partyTemplate);
			for (int i = 0; i < partyTemplate.Stacks.Count; i++)
			{
				int minValue = partyTemplate.Stacks[i].MinValue;
				int maxValue = partyTemplate.Stacks[i].MaxValue;
				int num;
				if (initialPartySizeRatioForMobileParty <= 0f)
				{
					num = minValue;
				}
				else if (initialPartySizeRatioForMobileParty <= 1f)
				{
					num = MBRandom.RoundRandomized((float)minValue + (float)(maxValue - minValue) * initialPartySizeRatioForMobileParty);
				}
				else
				{
					Debug.FailedAssert("initialPartySizeRatio should not be above 1", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\GameComponents\\DefaultPartySizeLimitModel.cs", "FindAppropriateInitialRosterForMobileParty", 494);
					num = maxValue;
				}
				if (party.IsVillager)
				{
					Village village = party.VillagerPartyComponent.Village;
					Settlement bound = village.Bound;
					bool flag;
					if (bound == null)
					{
						flag = (null != null);
					}
					else
					{
						Town town = bound.Town;
						flag = (((town != null) ? town.Governor : null) != null);
					}
					if (flag && village.Bound.Town.Governor.GetPerkValue(DefaultPerks.Scouting.VillageNetwork))
					{
						num = MathF.Round((float)num * (1f + DefaultPerks.Scouting.VillageNetwork.SecondaryBonus));
					}
				}
				if (num > 0)
				{
					CharacterObject character = partyTemplate.Stacks[i].Character;
					troopRoster.AddToCounts(character, num, false, 0, 0, true, -1);
				}
			}
			return troopRoster;
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000817D8 File Offset: 0x0007F9D8
		public override List<Ship> FindAppropriateInitialShipsForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
		{
			List<Ship> list = new List<Ship>();
			float initialPartySizeRatioForMobileParty = this.GetInitialPartySizeRatioForMobileParty(party, partyTemplate);
			if (partyTemplate.ShipHulls != null && partyTemplate.ShipHulls.Count > 0)
			{
				foreach (ShipTemplateStack shipTemplateStack in partyTemplate.ShipHulls)
				{
					int minValue = shipTemplateStack.MinValue;
					int maxValue = shipTemplateStack.MaxValue;
					int num;
					if (initialPartySizeRatioForMobileParty <= 0f)
					{
						num = MBRandom.RoundRandomized(Math.Max(0f, (float)minValue + (float)minValue * initialPartySizeRatioForMobileParty));
					}
					else if (initialPartySizeRatioForMobileParty <= 1f)
					{
						num = MBRandom.RoundRandomized((float)minValue + (float)(maxValue - minValue) * initialPartySizeRatioForMobileParty);
					}
					else
					{
						num = MBRandom.RoundRandomized((float)maxValue * initialPartySizeRatioForMobileParty);
					}
					for (int i = 0; i < num; i++)
					{
						list.Add(new Ship(shipTemplateStack.ShipHull));
					}
				}
			}
			return list;
		}

		// Token: 0x04000868 RID: 2152
		private const int BaseMobilePartySize = 20;

		// Token: 0x04000869 RID: 2153
		private const int BaseMobilePartyPrisonerSize = 10;

		// Token: 0x0400086A RID: 2154
		private const int BaseSettlementPrisonerSize = 60;

		// Token: 0x0400086B RID: 2155
		private const int BaseTownPrisonerSizeBonus = 40;

		// Token: 0x0400086C RID: 2156
		private const int BaseGarrisonPartySize = 200;

		// Token: 0x0400086D RID: 2157
		private const int BasePatrolPartySize = 10;

		// Token: 0x0400086E RID: 2158
		private const int TownGarrisonSizeBonus = 200;

		// Token: 0x0400086F RID: 2159
		private const int AdditionalPartySizeForCheat = 5000;

		// Token: 0x04000870 RID: 2160
		private const int OneVillagerPerHearth = 40;

		// Token: 0x04000871 RID: 2161
		private const int AdditionalPartySizeLimitPerTier = 15;

		// Token: 0x04000872 RID: 2162
		private const int AdditionalPartySizeLimitForLeaderPerTier = 25;

		// Token: 0x04000873 RID: 2163
		private readonly TextObject _leadershipSkillLevelBonusText = GameTexts.FindText("str_leadership_skill_level_bonus", null);

		// Token: 0x04000874 RID: 2164
		private readonly TextObject _leadershipPerkUltimateLeaderBonusText = GameTexts.FindText("str_leadership_perk_bonus", null);

		// Token: 0x04000875 RID: 2165
		private readonly TextObject _wallLevelBonusText = GameTexts.FindText("str_map_tooltip_wall_level", null);

		// Token: 0x04000876 RID: 2166
		private readonly TextObject _baseSizeText = GameTexts.FindText("str_base_size", null);

		// Token: 0x04000877 RID: 2167
		private readonly TextObject _clanTierText = GameTexts.FindText("str_clan_tier_bonus", null);

		// Token: 0x04000878 RID: 2168
		private readonly TextObject _renownText = GameTexts.FindText("str_renown_bonus", null);

		// Token: 0x04000879 RID: 2169
		private readonly TextObject _clanLeaderText = GameTexts.FindText("str_clan_leader_bonus", null);

		// Token: 0x0400087A RID: 2170
		private readonly TextObject _factionLeaderText = GameTexts.FindText("str_faction_leader_bonus", null);

		// Token: 0x0400087B RID: 2171
		private readonly TextObject _leaderLevelText = GameTexts.FindText("str_leader_level_bonus", null);

		// Token: 0x0400087C RID: 2172
		private readonly TextObject _townBonusText = GameTexts.FindText("str_town_bonus", null);

		// Token: 0x0400087D RID: 2173
		private readonly TextObject _minorFactionText = GameTexts.FindText("str_minor_faction_bonus", null);

		// Token: 0x0400087E RID: 2174
		private readonly TextObject _currentPartySizeBonusText = GameTexts.FindText("str_current_party_size_bonus", null);

		// Token: 0x0400087F RID: 2175
		private readonly TextObject _randomSizeBonusTemporary = new TextObject("{=hynFV8jC}Extra size bonus (Perk-like Effect)", null);

		// Token: 0x04000880 RID: 2176
		private static bool _addAdditionalPartySizeAsCheat;

		// Token: 0x04000881 RID: 2177
		private static bool _addAdditionalPrisonerSizeAsCheat;

		// Token: 0x020005C5 RID: 1477
		private enum LimitType
		{
			// Token: 0x04001900 RID: 6400
			MobilePartySizeLimit,
			// Token: 0x04001901 RID: 6401
			GarrisonPartySizeLimit,
			// Token: 0x04001902 RID: 6402
			PrisonerSizeLimit
		}
	}
}
