using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using StoryMode.Quests.PlayerClanQuests;
using StoryMode.StoryModeObjects;
using StoryMode.StoryModePhases;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;

namespace StoryMode.GameComponents.CampaignBehaviors
{
	// Token: 0x02000050 RID: 80
	public class MainStorylineCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x0001BA94 File Offset: 0x00019C94
		public override void RegisterEvents()
		{
			CampaignEvents.CanHeroDieEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.CanHeroDie));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdom));
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
			CampaignEvents.HeroComesOfAgeEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeroComesOfAge));
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001BAFD File Offset: 0x00019CFD
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001BAFF File Offset: 0x00019CFF
		private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification = true)
		{
			if (clan == Clan.PlayerClan && newKingdom != null && (detail == ChangeKingdomAction.ChangeKingdomActionDetail.CreateKingdom || detail == ChangeKingdomAction.ChangeKingdomActionDetail.JoinKingdom))
			{
				Clan.PlayerClan.IsNoble = true;
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001BB24 File Offset: 0x00019D24
		private void CanHeroDie(Hero hero, KillCharacterAction.KillCharacterActionDetail causeOfDeath, ref bool result)
		{
			if (hero == StoryModeHeroes.Radagos && StoryModeManager.Current.MainStoryLine.TutorialPhase.IsCompleted && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(RescueFamilyQuestBehavior.RescueFamilyQuest)) && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(RebuildPlayerClanQuest)) && causeOfDeath == KillCharacterAction.KillCharacterActionDetail.Executed)
			{
				result = true;
				return;
			}
			if (hero.IsSpecial && hero != StoryModeHeroes.RadagosHenchman && !StoryModeManager.Current.MainStoryLine.IsCompleted)
			{
				result = false;
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001BBB1 File Offset: 0x00019DB1
		private void OnHeroComesOfAge(Hero hero)
		{
			if (hero == StoryModeHeroes.LittleBrother || (hero == StoryModeHeroes.LittleSister && !ModuleHelper.IsModuleActive("NavalDLC")))
			{
				StoryModeHelpers.SetPlayerSiblingsSkillsIfNeeded(hero);
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001BBD8 File Offset: 0x00019DD8
		private void OnGameLoadFinished()
		{
			if (MBSaveLoad.IsUpdatingGameVersion)
			{
				if (MBSaveLoad.LastLoadedGameVersion < ApplicationVersion.FromString("v1.3.13.105456", 0))
				{
					if (Clan.PlayerClan.Kingdom != null && !Clan.PlayerClan.IsUnderMercenaryService && !Clan.PlayerClan.IsNoble)
					{
						Clan.PlayerClan.IsNoble = true;
					}
					bool flag = StoryModeManager.Current.MainStoryLine.FamilyRescued && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(RescueFamilyQuestBehavior.RescueFamilyQuest));
					this.HandlePlayerSiblingsStatesOnLoad(StoryModeHeroes.LittleSister, flag);
					this.HandlePlayerSiblingsStatesOnLoad(StoryModeHeroes.LittleBrother, flag);
					if (flag)
					{
						this.CheckStoryModeHeroStateAndUpdateIfNeeded(StoryModeHeroes.ElderBrother);
						MainStorylineCampaignBehavior.CheckAndUpdateGovernorStatusOfStoryModeHero(StoryModeHeroes.ElderBrother);
					}
				}
				if (MBSaveLoad.LastLoadedGameVersion < ApplicationVersion.FromString("v1.2.0", 0))
				{
					FirstPhase instance = FirstPhase.Instance;
					if (instance != null && instance.AllPiecesCollected)
					{
						ItemObject @object = Campaign.Current.ObjectManager.GetObject<ItemObject>("dragon_banner");
						bool flag2 = false;
						foreach (ItemRosterElement itemRosterElement in MobileParty.MainParty.ItemRoster)
						{
							if (itemRosterElement.EquipmentElement.Item == @object)
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							FirstPhase firstPhase = StoryModeManager.Current.MainStoryLine.FirstPhase;
							if (firstPhase != null)
							{
								firstPhase.MergeDragonBanner();
							}
						}
					}
				}
				if (MBSaveLoad.LastLoadedGameVersion.IsOlderThan(ApplicationVersion.FromString("v1.2.9.35367", 0)))
				{
					List<EquipmentElement> list = new List<EquipmentElement>();
					foreach (ItemRosterElement itemRosterElement2 in MobileParty.MainParty.ItemRoster)
					{
						ItemObject item = itemRosterElement2.EquipmentElement.Item;
						string a = (item != null) ? item.StringId : null;
						if (!itemRosterElement2.EquipmentElement.IsQuestItem && (a == "dragon_banner_center" || a == "dragon_banner_dragonhead" || a == "dragon_banner_handle" || a == "dragon_banner"))
						{
							list.Add(itemRosterElement2.EquipmentElement);
						}
					}
					if (list.Any<EquipmentElement>())
					{
						foreach (EquipmentElement rosterElement in list)
						{
							MobileParty.MainParty.ItemRoster.AddToCounts(rosterElement, -1);
							MobileParty.MainParty.ItemRoster.AddToCounts(new EquipmentElement(rosterElement.Item, null, null, true), 1);
						}
					}
				}
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001BE9C File Offset: 0x0001A09C
		private void HandlePlayerSiblingsStatesOnLoad(Hero hero, bool isPlayerFamilyRescued)
		{
			if (hero.IsAlive && (hero == StoryModeHeroes.LittleBrother || (hero == StoryModeHeroes.LittleSister && !ModuleHelper.IsModuleActive("NavalDLC"))))
			{
				AgingCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<AgingCampaignBehavior>();
				FieldInfo field = typeof(AgingCampaignBehavior).GetField("_heroesYoungerThanHeroComesOfAge", BindingFlags.Instance | BindingFlags.NonPublic);
				Dictionary<Hero, int> dictionary = (campaignBehavior != null) ? ((Dictionary<Hero, int>)field.GetValue(campaignBehavior)) : null;
				if (hero.Age < (float)Campaign.Current.Models.AgeModel.HeroComesOfAge)
				{
					if (!hero.IsDisabled && !hero.IsNotSpawned)
					{
						if (isPlayerFamilyRescued)
						{
							hero.ChangeState(Hero.CharacterStates.NotSpawned);
						}
						else
						{
							DisableHeroAction.Apply(hero);
						}
					}
					if (!hero.IsDisabled && dictionary != null && !dictionary.ContainsKey(hero))
					{
						dictionary.Add(hero, (int)hero.Age);
						field.SetValue(campaignBehavior, dictionary);
					}
				}
				else if (isPlayerFamilyRescued)
				{
					if (dictionary != null && dictionary.ContainsKey(hero))
					{
						dictionary.Remove(hero);
					}
					this.CheckPlayerSiblingsEducationStages(hero);
					this.CheckStoryModeHeroStateAndUpdateIfNeeded(hero);
					StoryModeHelpers.SetPlayerSiblingsSkillsIfNeeded(hero);
				}
				else if (!hero.IsDisabled)
				{
					DisableHeroAction.Apply(hero);
					if (hero.GovernorOf != null)
					{
						ChangeGovernorAction.RemoveGovernorOf(hero);
					}
				}
				MainStorylineCampaignBehavior.CheckAndUpdateGovernorStatusOfStoryModeHero(hero);
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001BFC8 File Offset: 0x0001A1C8
		private void CheckPlayerSiblingsEducationStages(Hero hero)
		{
			EducationCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<EducationCampaignBehavior>();
			if (campaignBehavior != null)
			{
				Type typeFromHandle = typeof(EducationCampaignBehavior);
				if (((Dictionary<Hero, short>)typeFromHandle.GetField("_previousEducations", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(campaignBehavior)).ContainsKey(hero) || !this.IsHeroAttributesInitialized(hero))
				{
					typeFromHandle.GetMethod("OnHeroComesOfAge", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(campaignBehavior, new object[]
					{
						hero
					});
				}
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001C038 File Offset: 0x0001A238
		private void CheckStoryModeHeroStateAndUpdateIfNeeded(Hero hero)
		{
			if (hero.IsNotSpawned || hero.IsDisabled)
			{
				Settlement settlementToSpawnForPlayerRelative = this.GetSettlementToSpawnForPlayerRelative(hero);
				if (hero.BornSettlement == null)
				{
					hero.BornSettlement = settlementToSpawnForPlayerRelative;
				}
				TeleportHeroAction.ApplyImmediateTeleportToSettlement(hero, settlementToSpawnForPlayerRelative);
				if (!hero.IsActive)
				{
					hero.ChangeState(Hero.CharacterStates.Active);
				}
			}
			if (hero.Clan == null)
			{
				hero.Clan = Clan.PlayerClan;
				if (!hero.IsFugitive)
				{
					MakeHeroFugitiveAction.Apply(hero, false);
				}
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001C0A4 File Offset: 0x0001A2A4
		private static void CheckAndUpdateGovernorStatusOfStoryModeHero(Hero hero)
		{
			if (hero.GovernorOf != null && hero.CurrentSettlement != hero.GovernorOf.Settlement)
			{
				ChangeGovernorAction.RemoveGovernorOf(hero);
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001C0C8 File Offset: 0x0001A2C8
		private bool IsHeroAttributesInitialized(Hero hero)
		{
			foreach (CharacterAttribute charAttribute in Attributes.All)
			{
				if (hero.GetAttributeValue(charAttribute) != 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001C124 File Offset: 0x0001A324
		private Settlement GetSettlementToSpawnForPlayerRelative(Hero hero)
		{
			if (hero.GovernorOf != null)
			{
				return hero.GovernorOf.Settlement;
			}
			if (!hero.HomeSettlement.OwnerClan.IsAtWarWith(Clan.PlayerClan.MapFaction))
			{
				return hero.HomeSettlement;
			}
			if (!Clan.PlayerClan.MapFaction.Settlements.IsEmpty<Settlement>())
			{
				return Clan.PlayerClan.MapFaction.Settlements.GetRandomElement<Settlement>();
			}
			foreach (Settlement settlement in Settlement.All)
			{
				if (!settlement.MapFaction.IsAtWarWith(Clan.PlayerClan.MapFaction))
				{
					return settlement;
				}
			}
			return Village.All.GetRandomElement<Village>().Settlement;
		}
	}
}
