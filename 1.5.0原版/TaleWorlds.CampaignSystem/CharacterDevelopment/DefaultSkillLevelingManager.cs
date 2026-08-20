using System;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Conversation.Persuasion;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CharacterDevelopment
{
	// Token: 0x020003C1 RID: 961
	public class DefaultSkillLevelingManager : ISkillLevelingManager
	{
		// Token: 0x06003817 RID: 14359 RVA: 0x000E8D58 File Offset: 0x000E6F58
		public void OnCombatHit(CharacterObject affectorCharacter, CharacterObject affectedCharacter, CharacterObject captain, Hero commander, float speedBonusFromMovement, float shotDifficulty, WeaponComponentData affectorWeapon, float hitPointRatio, CombatXpModel.MissionTypeEnum missionType, bool isAffectorMounted, bool isTeamKill, bool isAffectorUnderCommand, float damageAmount, bool isFatal, bool isSiegeEngineHit, bool isHorseCharge, bool isSneakAttack)
		{
			if (isTeamKill)
			{
				return;
			}
			ExplainedNumber explainedNumber = new ExplainedNumber(1f, false, null);
			if (affectorCharacter.IsHero)
			{
				Hero heroObject = affectorCharacter.HeroObject;
				CombatXpModel combatXpModel = Campaign.Current.Models.CombatXpModel;
				CharacterObject characterObject = heroObject.CharacterObject;
				MobileParty partyBelongedTo = heroObject.PartyBelongedTo;
				explainedNumber = new ExplainedNumber(combatXpModel.GetXpFromHit(characterObject, captain, affectedCharacter, (partyBelongedTo != null) ? partyBelongedTo.Party : null, (int)damageAmount, isFatal, missionType).ResultNumber, false, null);
				SkillObject skillObject;
				if (affectorWeapon != null)
				{
					skillObject = Campaign.Current.Models.CombatXpModel.GetSkillForWeapon(affectorWeapon, isSiegeEngineHit);
					float num = (skillObject == DefaultSkills.Bow) ? 0.5f : 1f;
					if (shotDifficulty > 0f)
					{
						explainedNumber.AddFactor(num * Campaign.Current.Models.CombatXpModel.GetXpMultiplierFromShotDifficulty(shotDifficulty), null);
					}
				}
				else
				{
					skillObject = (isHorseCharge ? DefaultSkills.Riding : DefaultSkills.Athletics);
				}
				heroObject.AddSkillXp(skillObject, (float)MBRandom.RoundRandomized((float)explainedNumber.RoundedResultNumber));
				if (!isSiegeEngineHit && !isHorseCharge)
				{
					float num2 = shotDifficulty * 0.15f;
					if (isAffectorMounted)
					{
						float num3 = 0.5f;
						if (num2 > 0f)
						{
							num3 += num2;
						}
						if (speedBonusFromMovement > 0f)
						{
							num3 *= 1f + speedBonusFromMovement;
						}
						if (num3 > 0f)
						{
							DefaultSkillLevelingManager.OnGainingRidingExperience(heroObject, (float)MBRandom.RoundRandomized(num3 * (float)explainedNumber.RoundedResultNumber), heroObject.CharacterObject.Equipment.Horse.Item);
						}
					}
					else
					{
						float num4 = 1f;
						if (num2 > 0f)
						{
							num4 += num2;
						}
						if (speedBonusFromMovement > 0f)
						{
							num4 += 1.5f * speedBonusFromMovement;
						}
						if (num4 > 0f)
						{
							heroObject.AddSkillXp(DefaultSkills.Athletics, (float)MBRandom.RoundRandomized(num4 * explainedNumber.ResultNumber));
						}
					}
				}
				if (isSneakAttack)
				{
					heroObject.AddSkillXp(DefaultSkills.Roguery, 78f);
				}
			}
			if (commander != null && commander != affectorCharacter.HeroObject && commander.PartyBelongedTo != null)
			{
				this.OnTacticsUsed(commander.PartyBelongedTo, (float)MathF.Ceiling(0.02f * (float)explainedNumber.RoundedResultNumber));
			}
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x000E8F7C File Offset: 0x000E717C
		public void OnSiegeEngineDestroyed(MobileParty party, SiegeEngineType destroyedSiegeEngine)
		{
			if (((party != null) ? party.EffectiveEngineer : null) != null)
			{
				float skillXp = (float)destroyedSiegeEngine.ManDayCost * 20f;
				DefaultSkillLevelingManager.OnPartySkillExercised(party, DefaultSkills.Engineering, skillXp, PartyRole.Engineer);
			}
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x000E8FB4 File Offset: 0x000E71B4
		public void OnSimulationCombatKill(CharacterObject affectorCharacter, CharacterObject affectedCharacter, PartyBase affectorParty, PartyBase commanderParty)
		{
			int xpReward = Campaign.Current.Models.PartyTrainingModel.GetXpReward(affectedCharacter);
			if (affectorCharacter.IsHero)
			{
				ItemObject defaultWeapon = CharacterHelper.GetDefaultWeapon(affectorCharacter);
				Hero heroObject = affectorCharacter.HeroObject;
				if (defaultWeapon != null)
				{
					SkillObject skillForWeapon = Campaign.Current.Models.CombatXpModel.GetSkillForWeapon(defaultWeapon.GetWeaponWithUsageIndex(0), false);
					heroObject.AddSkillXp(skillForWeapon, (float)xpReward);
				}
				if (affectorCharacter.IsMounted)
				{
					float f = (float)xpReward * 0.3f;
					DefaultSkillLevelingManager.OnGainingRidingExperience(heroObject, (float)MBRandom.RoundRandomized(f), heroObject.CharacterObject.Equipment.Horse.Item);
				}
				else
				{
					float f2 = (float)xpReward * 0.3f;
					heroObject.AddSkillXp(DefaultSkills.Athletics, (float)MBRandom.RoundRandomized(f2));
				}
			}
			if (commanderParty != null && commanderParty.IsMobile && !commanderParty.MapEvent.IsNavalMapEvent && commanderParty.LeaderHero != null && commanderParty.LeaderHero != affectedCharacter.HeroObject)
			{
				this.OnTacticsUsed(commanderParty.MobileParty, (float)MathF.Ceiling(0.02f * (float)xpReward));
			}
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x000E90C0 File Offset: 0x000E72C0
		public void OnTradeProfitMade(PartyBase party, int tradeProfit)
		{
			if (tradeProfit > 0)
			{
				float skillXp = (float)tradeProfit * 0.5f;
				DefaultSkillLevelingManager.OnPartySkillExercised(party.MobileParty, DefaultSkills.Trade, skillXp, PartyRole.PartyLeader);
			}
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x000E90EC File Offset: 0x000E72EC
		public void OnTradeProfitMade(Hero hero, int tradeProfit)
		{
			if (tradeProfit > 0)
			{
				float skillXp = (float)tradeProfit * 0.5f;
				DefaultSkillLevelingManager.OnPersonalSkillExercised(hero, DefaultSkills.Trade, skillXp, hero == Hero.MainHero);
			}
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x000E911A File Offset: 0x000E731A
		public void OnSettlementProjectFinished(Settlement settlement)
		{
			DefaultSkillLevelingManager.OnSettlementSkillExercised(settlement, DefaultSkills.Steward, 1000f);
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x000E912C File Offset: 0x000E732C
		public void OnSettlementGoverned(Hero governor, Settlement settlement)
		{
			float prosperityChange = settlement.Town.ProsperityChange;
			if (prosperityChange > 0f)
			{
				float skillXp = prosperityChange * 30f;
				DefaultSkillLevelingManager.OnPersonalSkillExercised(governor, DefaultSkills.Steward, skillXp, true);
			}
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000E9164 File Offset: 0x000E7364
		public void OnInfluenceSpent(Hero hero, float amountSpent)
		{
			if (hero.PartyBelongedTo != null)
			{
				float skillXp = 10f * amountSpent;
				DefaultSkillLevelingManager.OnPartySkillExercised(hero.PartyBelongedTo, DefaultSkills.Steward, skillXp, PartyRole.PartyLeader);
			}
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x000E9194 File Offset: 0x000E7394
		public void OnGainRelation(Hero hero, Hero gainedRelationWith, float relationChange, ChangeRelationAction.ChangeRelationDetail detail = ChangeRelationAction.ChangeRelationDetail.Default)
		{
			if ((hero.PartyBelongedTo == null && detail != ChangeRelationAction.ChangeRelationDetail.Emissary) || relationChange <= 0f)
			{
				return;
			}
			int charmExperienceFromRelationGain = Campaign.Current.Models.DiplomacyModel.GetCharmExperienceFromRelationGain(gainedRelationWith, relationChange, detail);
			if (hero.PartyBelongedTo != null)
			{
				DefaultSkillLevelingManager.OnPartySkillExercised(hero.PartyBelongedTo, DefaultSkills.Charm, (float)charmExperienceFromRelationGain, PartyRole.PartyLeader);
				return;
			}
			DefaultSkillLevelingManager.OnPersonalSkillExercised(hero, DefaultSkills.Charm, (float)charmExperienceFromRelationGain, true);
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x000E91FC File Offset: 0x000E73FC
		public void OnTroopRecruited(Hero hero, int amount, int tier)
		{
			if (amount > 0)
			{
				int num = amount * tier * 2;
				DefaultSkillLevelingManager.OnPersonalSkillExercised(hero, DefaultSkills.Leadership, (float)num, true);
			}
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x000E9224 File Offset: 0x000E7424
		public void OnBribeGiven(int amount)
		{
			if (amount > 0)
			{
				float skillXp = (float)amount * 0.1f;
				DefaultSkillLevelingManager.OnPartySkillExercised(MobileParty.MainParty, DefaultSkills.Roguery, skillXp, PartyRole.PartyLeader);
			}
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x000E924F File Offset: 0x000E744F
		public void OnBanditsRecruited(MobileParty mobileParty, CharacterObject bandit, int count)
		{
			if (count > 0)
			{
				DefaultSkillLevelingManager.OnPersonalSkillExercised(mobileParty.LeaderHero, DefaultSkills.Roguery, (float)(count * 2 * bandit.Tier), true);
			}
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x000E9274 File Offset: 0x000E7474
		public void OnMainHeroReleasedFromCaptivity(float captivityTime)
		{
			float skillXp = captivityTime * 0.5f;
			DefaultSkillLevelingManager.OnPersonalSkillExercised(Hero.MainHero, DefaultSkills.Roguery, skillXp, true);
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x000E929C File Offset: 0x000E749C
		public void OnMainHeroTortured()
		{
			float skillXp = MBRandom.RandomFloatRanged(50f, 100f);
			DefaultSkillLevelingManager.OnPersonalSkillExercised(Hero.MainHero, DefaultSkills.Roguery, skillXp, true);
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x000E92CC File Offset: 0x000E74CC
		public void OnMainHeroDisguised(bool isNotCaught)
		{
			float skillXp = isNotCaught ? MBRandom.RandomFloatRanged(10f, 25f) : MBRandom.RandomFloatRanged(1f, 10f);
			DefaultSkillLevelingManager.OnPartySkillExercised(MobileParty.MainParty, DefaultSkills.Roguery, skillXp, PartyRole.PartyLeader);
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x000E9310 File Offset: 0x000E7510
		public void OnRaid(MobileParty attackerParty, ItemRoster lootedItems)
		{
			if (attackerParty.LeaderHero != null)
			{
				float skillXp = (float)lootedItems.TradeGoodsTotalValue * 0.5f + (float)(lootedItems.NumberOfMounts * 100) + (float)(lootedItems.NumberOfLivestockAnimals * 25) + (float)(lootedItems.NumberOfPackAnimals * 25);
				DefaultSkillLevelingManager.OnPersonalSkillExercised(attackerParty.LeaderHero, DefaultSkills.Roguery, skillXp, true);
			}
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x000E9368 File Offset: 0x000E7568
		public void OnLoot(MobileParty attackerParty, MobileParty forcedParty, ItemRoster lootedItems, bool attacked)
		{
			if (attackerParty.LeaderHero != null)
			{
				float num = 0f;
				if (forcedParty.IsVillager)
				{
					num = (attacked ? 0.75f : 0.5f);
				}
				else if (forcedParty.IsCaravan)
				{
					num = (attacked ? 0.15f : 0.1f);
				}
				float skillXp = (float)(lootedItems.TradeGoodsTotalValue + lootedItems.NumberOfMounts * 200 + lootedItems.NumberOfLivestockAnimals * 50 + lootedItems.NumberOfPackAnimals * 50) * num;
				DefaultSkillLevelingManager.OnPersonalSkillExercised(attackerParty.LeaderHero, DefaultSkills.Roguery, skillXp, true);
			}
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x000E93F4 File Offset: 0x000E75F4
		public void OnPrisonerSell(MobileParty mobileParty, in TroopRoster prisonerRoster)
		{
			int num = 0;
			for (int i = 0; i < prisonerRoster.Count; i++)
			{
				num += prisonerRoster.data[i].Character.Tier * prisonerRoster.data[i].Number;
			}
			int num2 = num * 2;
			DefaultSkillLevelingManager.OnPartySkillExercised(mobileParty, DefaultSkills.Roguery, (float)num2, PartyRole.PartyLeader);
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x000E9454 File Offset: 0x000E7654
		public void OnSurgeryApplied(MobileParty party, bool surgerySuccess, int troopTier)
		{
			float skillXp = (float)(surgerySuccess ? (10 * troopTier) : (5 * troopTier));
			DefaultSkillLevelingManager.OnPartySkillExercised(party, DefaultSkills.Medicine, skillXp, PartyRole.Surgeon);
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x000E947C File Offset: 0x000E767C
		public void OnTacticsUsed(MobileParty party, float xp)
		{
			if (xp > 0f)
			{
				DefaultSkillLevelingManager.OnPartySkillExercised(party, DefaultSkills.Tactics, xp, PartyRole.PartyLeader);
			}
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x000E9493 File Offset: 0x000E7693
		public void OnHideoutSpotted(MobileParty party, PartyBase spottedParty)
		{
			DefaultSkillLevelingManager.OnPartySkillExercised(party, DefaultSkills.Scouting, 100f, PartyRole.Scout);
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x000E94A8 File Offset: 0x000E76A8
		public void OnTrackDetected(Track track)
		{
			float skillFromTrackDetected = Campaign.Current.Models.MapTrackModel.GetSkillFromTrackDetected(track);
			DefaultSkillLevelingManager.OnPartySkillExercised(MobileParty.MainParty, DefaultSkills.Scouting, skillFromTrackDetected, PartyRole.Scout);
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x000E94DD File Offset: 0x000E76DD
		public void OnTravelOnFoot(Hero hero, float speed)
		{
			hero.AddSkillXp(DefaultSkills.Athletics, (float)(MBRandom.RoundRandomized(0.2f * speed) + 1));
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x000E94FC File Offset: 0x000E76FC
		public void OnTravelOnHorse(Hero hero, float speed)
		{
			ItemObject item = hero.CharacterObject.Equipment.Horse.Item;
			DefaultSkillLevelingManager.OnGainingRidingExperience(hero, (float)MBRandom.RoundRandomized(0.3f * speed), item);
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x000E9538 File Offset: 0x000E7738
		public void OnHeroHealedWhileWaiting(Hero hero, int healingAmount)
		{
			if (hero.PartyBelongedTo != null && hero.PartyBelongedTo.EffectiveSurgeon != null)
			{
				float num = (float)Campaign.Current.Models.PartyHealingModel.GetSkillXpFromHealingTroop(hero.PartyBelongedTo.Party);
				float num2 = (hero.PartyBelongedTo.CurrentSettlement != null && !hero.PartyBelongedTo.CurrentSettlement.IsCastle) ? 0.2f : 0.1f;
				num *= (float)healingAmount * num2 * (1f + (float)hero.PartyBelongedTo.EffectiveSurgeon.Level * 0.1f);
				DefaultSkillLevelingManager.OnPartySkillExercised(hero.PartyBelongedTo, DefaultSkills.Medicine, num, PartyRole.Surgeon);
			}
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x000E95E4 File Offset: 0x000E77E4
		public void OnRegularTroopHealedWhileWaiting(MobileParty mobileParty, int healedTroopCount, float averageTier)
		{
			float num = (float)(Campaign.Current.Models.PartyHealingModel.GetSkillXpFromHealingTroop(mobileParty.Party) * healedTroopCount) * averageTier;
			float num2 = (mobileParty.CurrentSettlement != null && !mobileParty.CurrentSettlement.IsCastle) ? 2f : 1f;
			num *= num2;
			DefaultSkillLevelingManager.OnPartySkillExercised(mobileParty, DefaultSkills.Medicine, num, PartyRole.Surgeon);
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x000E9644 File Offset: 0x000E7844
		public void OnLeadingArmy(MobileParty mobileParty)
		{
			Army army = mobileParty.Army;
			float skillXp = ((army != null) ? army.EstimatedStrength : mobileParty.Party.EstimatedStrength) * 0.0004f * mobileParty.Army.Morale;
			DefaultSkillLevelingManager.OnPartySkillExercised(mobileParty, DefaultSkills.Leadership, skillXp, PartyRole.PartyLeader);
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x000E9690 File Offset: 0x000E7890
		public void OnHighMorale(MobileParty mobileParty)
		{
			float skillXp = mobileParty.Party.EstimatedStrength * 0.004f * (mobileParty.Morale - Campaign.Current.Models.PartyMoraleModel.HighMoraleValue + 1f);
			DefaultSkillLevelingManager.OnPartySkillExercised(mobileParty, DefaultSkills.Leadership, skillXp, PartyRole.PartyLeader);
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x000E96E0 File Offset: 0x000E78E0
		public void OnSieging(MobileParty mobileParty)
		{
			int num = mobileParty.MemberRoster.TotalManCount;
			if (mobileParty.Army != null && mobileParty.Army.LeaderParty == mobileParty)
			{
				foreach (MobileParty mobileParty2 in mobileParty.Army.Parties)
				{
					if (mobileParty2 != mobileParty)
					{
						num += mobileParty2.MemberRoster.TotalManCount;
					}
				}
			}
			float skillXp = 0.25f * MathF.Sqrt((float)num);
			DefaultSkillLevelingManager.OnPartySkillExercised(mobileParty, DefaultSkills.Engineering, skillXp, PartyRole.Engineer);
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x000E9780 File Offset: 0x000E7980
		public void OnSiegeEngineBuilt(MobileParty mobileParty, SiegeEngineType siegeEngine)
		{
			float skillXp = 30f + 2f * (float)siegeEngine.Difficulty;
			DefaultSkillLevelingManager.OnPartySkillExercised(mobileParty, DefaultSkills.Engineering, skillXp, PartyRole.Engineer);
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x000E97B0 File Offset: 0x000E79B0
		public void OnUpgradeTroops(PartyBase party, CharacterObject troop, CharacterObject upgrade, int numberOfTroops)
		{
			Hero hero = party.LeaderHero ?? party.Owner;
			if (hero != null)
			{
				SkillObject skill = DefaultSkills.Leadership;
				float num = 0.025f;
				if (troop.Occupation == Occupation.Bandit)
				{
					skill = DefaultSkills.Roguery;
					num = 0.05f;
				}
				float xpAmount = (float)Campaign.Current.Models.PartyTroopUpgradeModel.GetXpCostForUpgrade(party, troop, upgrade) * num * (float)numberOfTroops;
				hero.AddSkillXp(skill, xpAmount);
			}
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x000E981C File Offset: 0x000E7A1C
		public void OnPersuasionSucceeded(Hero targetHero, SkillObject skill, PersuasionDifficulty difficulty, int argumentDifficultyBonusCoefficient)
		{
			float num = (float)Campaign.Current.Models.PersuasionModel.GetSkillXpFromPersuasion(difficulty, argumentDifficultyBonusCoefficient);
			if (num > 0f)
			{
				targetHero.AddSkillXp(skill, num);
			}
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x000E9854 File Offset: 0x000E7A54
		public void OnPrisonBreakEnd(Hero prisonerHero, bool isSucceeded)
		{
			float rogueryRewardOnPrisonBreak = Campaign.Current.Models.PrisonBreakModel.GetRogueryRewardOnPrisonBreak(prisonerHero, isSucceeded);
			if (rogueryRewardOnPrisonBreak > 0f)
			{
				Hero.MainHero.AddSkillXp(DefaultSkills.Roguery, rogueryRewardOnPrisonBreak);
			}
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x000E9890 File Offset: 0x000E7A90
		public void OnWallBreached(MobileParty party)
		{
			if (((party != null) ? party.EffectiveEngineer : null) != null)
			{
				DefaultSkillLevelingManager.OnPartySkillExercised(party, DefaultSkills.Engineering, 250f, PartyRole.Engineer);
			}
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x000E98B4 File Offset: 0x000E7AB4
		public void OnForceVolunteers(MobileParty attackerParty, PartyBase forcedParty)
		{
			if (attackerParty.LeaderHero != null)
			{
				int num = MathF.Ceiling(forcedParty.Settlement.Village.Hearth / 10f);
				DefaultSkillLevelingManager.OnPersonalSkillExercised(attackerParty.LeaderHero, DefaultSkills.Roguery, (float)num, true);
			}
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x000E98F8 File Offset: 0x000E7AF8
		public void OnForceSupplies(MobileParty attackerParty, ItemRoster lootedItems, bool attacked)
		{
			if (attackerParty.LeaderHero != null)
			{
				float num = attacked ? 0.75f : 0.5f;
				float skillXp = (float)(lootedItems.TradeGoodsTotalValue + lootedItems.NumberOfMounts * 200 + lootedItems.NumberOfLivestockAnimals * 50 + lootedItems.NumberOfPackAnimals * 50) * num;
				DefaultSkillLevelingManager.OnPersonalSkillExercised(attackerParty.LeaderHero, DefaultSkills.Roguery, skillXp, true);
			}
		}

		// Token: 0x0600383B RID: 14395 RVA: 0x000E995C File Offset: 0x000E7B5C
		public void OnAIPartiesTravel(Hero hero, bool isCaravanParty, TerrainType currentTerrainType)
		{
			int num = (currentTerrainType == TerrainType.Forest) ? MBRandom.RoundRandomized(5f) : MBRandom.RoundRandomized(3f);
			hero.AddSkillXp(DefaultSkills.Scouting, isCaravanParty ? ((float)num / 2f) : ((float)num));
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x000E99A0 File Offset: 0x000E7BA0
		public void OnTraverseTerrain(MobileParty mobileParty, TerrainType currentTerrainType)
		{
			float num = 0f;
			float lastCalculatedSpeed = mobileParty._lastCalculatedSpeed;
			if (lastCalculatedSpeed > 1f)
			{
				bool flag = currentTerrainType == TerrainType.Desert || currentTerrainType == TerrainType.Dune || currentTerrainType == TerrainType.Forest || currentTerrainType == TerrainType.Snow;
				num = lastCalculatedSpeed * (1f + MathF.Pow((float)mobileParty.MemberRoster.TotalManCount, 0.66f)) * (flag ? 0.25f : 0.15f);
			}
			if (mobileParty.IsCaravan)
			{
				num *= 0.5f;
			}
			if (num >= 5f)
			{
				DefaultSkillLevelingManager.OnPartySkillExercised(mobileParty, DefaultSkills.Scouting, num, PartyRole.Scout);
			}
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x000E9A2C File Offset: 0x000E7C2C
		public void OnBattleEnded(PartyBase party, CharacterObject troop, int excessXp)
		{
			Hero hero = party.LeaderHero ?? party.Owner;
			float num = 0.025f;
			SkillObject skill = DefaultSkills.Leadership;
			if (troop.Occupation == Occupation.Bandit)
			{
				num = 0.05f;
				skill = DefaultSkills.Roguery;
			}
			float xpAmount = (float)excessXp * num;
			hero.AddSkillXp(skill, xpAmount);
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x000E9A78 File Offset: 0x000E7C78
		public void OnFoodConsumed(MobileParty mobileParty, bool wasStarving)
		{
			if (!wasStarving && mobileParty.ItemRoster.FoodVariety > 3 && mobileParty.EffectiveQuartermaster != null)
			{
				float skillXp = (float)MathF.Round(-mobileParty.BaseFoodChange * 100f) * ((float)mobileParty.ItemRoster.FoodVariety - 2f) / 3f;
				DefaultSkillLevelingManager.OnPartySkillExercised(mobileParty, DefaultSkills.Steward, skillXp, PartyRole.Quartermaster);
			}
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x000E9AD9 File Offset: 0x000E7CD9
		public void OnAlleyCleared(Alley alley)
		{
			Hero.MainHero.AddSkillXp(DefaultSkills.Roguery, Campaign.Current.Models.AlleyModel.GetInitialXpGainForMainHero());
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x000E9B00 File Offset: 0x000E7D00
		public void OnDailyAlleyTick(Alley alley, Hero alleyLeader)
		{
			Hero.MainHero.AddSkillXp(DefaultSkills.Roguery, Campaign.Current.Models.AlleyModel.GetDailyXpGainForMainHero());
			if (alleyLeader != null && !alleyLeader.IsDead)
			{
				alleyLeader.AddSkillXp(DefaultSkills.Roguery, Campaign.Current.Models.AlleyModel.GetDailyXpGainForAssignedClanMember(alleyLeader));
			}
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x000E9B5C File Offset: 0x000E7D5C
		public void OnBoardGameWonAgainstLord(Hero lord, BoardGameHelper.AIDifficulty difficulty, bool extraXpGain)
		{
			switch (difficulty)
			{
			case BoardGameHelper.AIDifficulty.Easy:
				Hero.MainHero.AddSkillXp(DefaultSkills.Steward, 20f);
				break;
			case BoardGameHelper.AIDifficulty.Normal:
				Hero.MainHero.AddSkillXp(DefaultSkills.Steward, 50f);
				break;
			case BoardGameHelper.AIDifficulty.Hard:
				Hero.MainHero.AddSkillXp(DefaultSkills.Steward, 100f);
				break;
			}
			if (extraXpGain)
			{
				lord.AddSkillXp(DefaultSkills.Steward, 100f);
			}
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x000E9BD0 File Offset: 0x000E7DD0
		public void OnHideoutClearedAsGhost()
		{
			TextObject textObject = new TextObject("{=Obuhsttm}Ghost bonus: {XP} Roguery exp! (Base: {BASE_XP})", null);
			float rogueryXpGainAsGhost = Campaign.Current.Models.HideoutModel.GetRogueryXpGainAsGhost();
			float skillXp = Hero.MainHero.HeroDeveloper.GetSkillXp(DefaultSkills.Roguery);
			Hero.MainHero.AddSkillXp(DefaultSkills.Roguery, rogueryXpGainAsGhost);
			float f = Hero.MainHero.HeroDeveloper.GetSkillXp(DefaultSkills.Roguery) - skillXp;
			textObject.SetTextVariable("BASE_XP", MathF.Floor(rogueryXpGainAsGhost));
			textObject.SetTextVariable("XP", MathF.Floor(f));
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString(), new Color(0f, 0f, 1f, 1f)));
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x000E9C88 File Offset: 0x000E7E88
		public void OnHideoutMissionEnd(bool isSucceeded)
		{
			float rogueryXpGainOnHideoutMissionEnd = Campaign.Current.Models.HideoutModel.GetRogueryXpGainOnHideoutMissionEnd(isSucceeded);
			Hero.MainHero.AddSkillXp(DefaultSkills.Roguery, rogueryXpGainOnHideoutMissionEnd);
		}

		// Token: 0x06003844 RID: 14404 RVA: 0x000E9CBB File Offset: 0x000E7EBB
		public void OnWarehouseProduction(EquipmentElement production)
		{
			Hero.MainHero.AddSkillXp(DefaultSkills.Trade, Campaign.Current.Models.WorkshopModel.GetTradeXpPerWarehouseProduction(production));
		}

		// Token: 0x06003845 RID: 14405 RVA: 0x000E9CE4 File Offset: 0x000E7EE4
		public void OnAIPartyLootCasualties(int goldAmount, Hero winnerPartyLeader, PartyBase defeatedParty)
		{
			if (defeatedParty.IsMobile)
			{
				float num = -1f;
				MobileParty mobileParty = defeatedParty.MobileParty;
				if (mobileParty.IsVillager)
				{
					num = 0.75f;
				}
				else if (mobileParty.IsCaravan)
				{
					num = 0.15f;
				}
				if (num > 0f)
				{
					float rawXp = (float)goldAmount * num;
					winnerPartyLeader.HeroDeveloper.AddSkillXp(DefaultSkills.Roguery, rawXp, true, false);
				}
			}
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x000E9D44 File Offset: 0x000E7F44
		public void OnShipDamaged(Ship ship, float rawDamage, float finalDamage)
		{
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x000E9D46 File Offset: 0x000E7F46
		public void OnShipRepaired(Ship ship, float repairedHitPoints)
		{
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x000E9D48 File Offset: 0x000E7F48
		public void OnTravelOnWater(MobileParty party, float speed)
		{
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x000E9D4A File Offset: 0x000E7F4A
		private static void OnPersonalSkillExercised(Hero hero, SkillObject skill, float skillXp, bool shouldNotify = true)
		{
			if (hero != null)
			{
				hero.HeroDeveloper.AddSkillXp(skill, skillXp, true, shouldNotify);
			}
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x000E9D60 File Offset: 0x000E7F60
		private static void OnSettlementSkillExercised(Settlement settlement, SkillObject skill, float skillXp)
		{
			Town town = settlement.Town;
			Hero hero = ((town != null) ? town.Governor : null) ?? ((settlement.OwnerClan.Leader.CurrentSettlement == settlement) ? settlement.OwnerClan.Leader : null);
			if (hero == null)
			{
				return;
			}
			hero.AddSkillXp(skill, skillXp);
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x000E9DB0 File Offset: 0x000E7FB0
		private static void OnGainingRidingExperience(Hero hero, float baseXpAmount, ItemObject horse)
		{
			if (horse != null)
			{
				float num = 1f + (float)horse.Difficulty * 0.02f;
				hero.AddSkillXp(DefaultSkills.Riding, baseXpAmount * num);
			}
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x000E9DE2 File Offset: 0x000E7FE2
		private static void OnPartySkillExercised(MobileParty party, SkillObject skill, float skillXp, PartyRole partyRole = PartyRole.PartyLeader)
		{
			Hero effectiveRoleHolder = party.GetEffectiveRoleHolder(partyRole);
			if (effectiveRoleHolder == null)
			{
				return;
			}
			effectiveRoleHolder.AddSkillXp(skill, skillXp);
		}

		// Token: 0x0600384E RID: 14414 RVA: 0x000E9DFF File Offset: 0x000E7FFF
		void ISkillLevelingManager.OnPrisonerSell(MobileParty mobileParty, in TroopRoster prisonerRoster)
		{
			this.OnPrisonerSell(mobileParty, prisonerRoster);
		}

		// Token: 0x04001146 RID: 4422
		private const float TacticsXpCoefficient = 0.02f;

		// Token: 0x04001147 RID: 4423
		private const int RogueryXpGainOnSneakAttack = 78;
	}
}
