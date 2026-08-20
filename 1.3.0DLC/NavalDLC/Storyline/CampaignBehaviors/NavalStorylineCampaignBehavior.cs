using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Helpers;
using NavalDLC.Storyline.Quests;
using SandBox;
using SandBox.GameComponents;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using StoryMode;
using StoryMode.StoryModeObjects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x02000073 RID: 115
	public class NavalStorylineCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060007C9 RID: 1993 RVA: 0x00037F00 File Offset: 0x00036100
		private void OnNewGameCreated(CampaignGameStarter starter)
		{
			if (NavalStorylineData.Gunnar.IsDisabled || NavalStorylineData.Gunnar.IsNotSpawned)
			{
				NavalStorylineData.Gunnar.ChangeState(Hero.CharacterStates.Active);
			}
			if (NavalStorylineData.Gunnar.PartyBelongedTo == null && NavalStorylineData.Gunnar.StayingInSettlement == null)
			{
				EnterSettlementAction.ApplyForCharacterOnly(NavalStorylineData.Gunnar, NavalStorylineData.HomeSettlement);
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00037F58 File Offset: 0x00036158
		public override void RegisterEvents()
		{
			if (!this._isNavalStorylineCanceled)
			{
				CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
				CampaignEvents.OnHeirSelectionOverEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeirSelectionOver));
				CampaignEvents.CanHeroDieEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.CanHeroDie));
				CampaignEvents.CanHeroBecomePrisonerEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, bool>(this.CanHeroBecomePrisoner));
				CampaignEvents.CanHaveCampaignIssuesEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, bool>(this.CanHaveCampaignIssues));
				CampaignEvents.OnMobilePartyNavigationStateChangedEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnMobilePartyNavigationStateChanged));
				CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
				CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTick));
				CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, new Action<QuestBase, QuestBase.QuestCompleteDetails>(this.OnQuestCompleted));
				CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
				CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
				NavalDLCEvents.OnNavalStorylineTutorialSkippedEvent.AddNonSerializedListener(this, new Action(this.OnNavalStorylineSkipped));
				NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action<NavalStorylineData.StorylineCancelDetail>(this.OnNavalStorylineCanceled));
				CampaignEvents.AfterMissionStarted.AddNonSerializedListener(this, new Action<IMission>(this.AfterMissionStarted));
				CampaignEvents.MissionTickEvent.AddNonSerializedListener(this, new Action<float>(this.MissionTickEvent));
				CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
				CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
				CampaignEvents.HeroComesOfAgeEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnHeroComesOfAge));
				CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.OnHeroKilled));
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0003813C File Offset: 0x0003633C
		private void OnMissionEnded(IMission mission)
		{
			if (this._isNavalStorylineActive && this._activeMissionType != NavalStorylineData.NavalStorylineSetPieceBattleMissionTypes.None)
			{
				this._activeMissionType = NavalStorylineData.NavalStorylineSetPieceBattleMissionTypes.None;
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00038158 File Offset: 0x00036358
		private void HourlyTick()
		{
			if (MobileParty.MainParty.MapEvent == null && MobileParty.MainParty.SiegeEvent == null && Hero.MainHero.IsActive && !MobileParty.MainParty.IsInNavalAutoTravel && this.IsWaitingForSistersReturn() && this._sisterReturnTime.IsPast)
			{
				this.ShowSisterPopUp();
				this._sisterReturnTime = CampaignTime.Zero;
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000381BC File Offset: 0x000363BC
		private void ShowSisterPopUp()
		{
			object obj = new TextObject("{=FdXpi6Ql}Word from Gunnar", null);
			TextObject textObject = new TextObject("{=9AjMDDOJ}You receive a message from Gunnar urging you to hurry back to Ostican. He has found and ransomed your sister.", null);
			TextObject textObject2 = new TextObject("{=DM6luo3c}Continue", null);
			InformationManager.ShowInquiry(new InquiryData(obj.ToString(), textObject.ToString(), true, false, textObject2.ToString(), string.Empty, new Action(this.OnSisterRansomed), null, "", 0f, null, null, null), true, false);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0003822A File Offset: 0x0003642A
		private void OnSisterRansomed()
		{
			NavalStorylineData.Gunnar.ChangeState(Hero.CharacterStates.Active);
			TeleportHeroAction.ApplyImmediateTeleportToSettlement(NavalStorylineData.Gunnar, NavalStorylineData.HomeSettlement);
			this._lastCompletedStorylineStage = NavalStorylineData.NavalStorylineStage.Act3SpeakToGunnarAndSister;
			NavalDLCEvents.Instance.OnSisterRansomed();
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00038257 File Offset: 0x00036457
		private bool IsSister(IAgent agent)
		{
			return agent.Character == StoryModeHeroes.LittleSister.CharacterObject;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0003826B File Offset: 0x0003646B
		private bool IsGunnar(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Gunnar.CharacterObject;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0003827F File Offset: 0x0003647F
		private bool IsPlayer(IAgent agent)
		{
			return agent.Character == Hero.MainHero.CharacterObject;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00038293 File Offset: 0x00036493
		private void OnHeroComesOfAge(Hero hero)
		{
			if (hero == StoryModeHeroes.LittleSister && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest5))
			{
				StoryModeHelpers.SetPlayerSiblingsSkillsIfNeeded(hero);
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000382AC File Offset: 0x000364AC
		private void OnGameLoadFinished()
		{
			if (MBSaveLoad.IsUpdatingGameVersion)
			{
				if (StoryModeHeroes.LittleSister.IsAlive && MBSaveLoad.IsUpdatingGameVersion && MBSaveLoad.LastLoadedGameVersion < ApplicationVersion.FromString("v1.3.15.109185", 0))
				{
					AgingCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<AgingCampaignBehavior>();
					FieldInfo field = typeof(AgingCampaignBehavior).GetField("_heroesYoungerThanHeroComesOfAge", BindingFlags.Instance | BindingFlags.NonPublic);
					Dictionary<Hero, int> dictionary = (campaignBehavior != null) ? ((Dictionary<Hero, int>)field.GetValue(campaignBehavior)) : null;
					bool flag = NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest5);
					if (StoryModeHeroes.LittleSister.Age < (float)Campaign.Current.Models.AgeModel.HeroComesOfAge)
					{
						if (!StoryModeHeroes.LittleSister.IsDisabled && !StoryModeHeroes.LittleSister.IsNotSpawned)
						{
							if (flag)
							{
								StoryModeHeroes.LittleSister.ChangeState(Hero.CharacterStates.NotSpawned);
							}
							else
							{
								DisableHeroAction.Apply(StoryModeHeroes.LittleSister);
							}
						}
						if (!StoryModeHeroes.LittleSister.IsDisabled && dictionary != null && !dictionary.ContainsKey(StoryModeHeroes.LittleSister))
						{
							dictionary.Add(StoryModeHeroes.LittleSister, (int)StoryModeHeroes.LittleSister.Age);
							field.SetValue(campaignBehavior, dictionary);
						}
					}
					else if (flag)
					{
						if (dictionary != null && dictionary.ContainsKey(StoryModeHeroes.LittleSister))
						{
							dictionary.Remove(StoryModeHeroes.LittleSister);
						}
						this.CheckPlayerSiblingsEducationStages(StoryModeHeroes.LittleSister);
						this.CheckStoryModeHeroStateAndUpdateIfNeeded(StoryModeHeroes.LittleSister);
						StoryModeHelpers.SetPlayerSiblingsSkillsIfNeeded(StoryModeHeroes.LittleSister);
					}
					else if (!StoryModeHeroes.LittleSister.IsDisabled)
					{
						DisableHeroAction.Apply(StoryModeHeroes.LittleSister);
						if (StoryModeHeroes.LittleSister.GovernorOf != null)
						{
							ChangeGovernorAction.RemoveGovernorOf(StoryModeHeroes.LittleSister);
						}
					}
					this.CheckAndUpdateGovernorStatusOfStoryModeHero(StoryModeHeroes.LittleSister);
				}
				if (MBSaveLoad.LastLoadedGameVersion.IsOlderThan(ApplicationVersion.FromString("v1.3.15", 0)))
				{
					if (NavalStorylineData.GetStorylineStage() >= NavalStorylineData.NavalStorylineStage.Act3Quest5 && !NavalStorylineData.Gunnar.IsDead)
					{
						Settlement currentSettlement = NavalStorylineData.Gunnar.CurrentSettlement;
						Village village = Village.All.FirstOrDefault((Village x) => x.Settlement.StringId == "village_N1_2");
						if (village != null && currentSettlement != village.Settlement)
						{
							TeleportHeroAction.ApplyImmediateTeleportToSettlement(NavalStorylineData.Gunnar, village.Settlement);
						}
					}
					NavalStorylineData.SetHeroText(NavalStorylineData.Gunnar);
					NavalStorylineData.SetHeroText(NavalStorylineData.Purig);
					NavalStorylineData.SetHeroText(NavalStorylineData.Lahar);
					NavalStorylineData.SetHeroText(NavalStorylineData.EmiraAlFahda);
					NavalStorylineData.SetHeroText(NavalStorylineData.Prusas);
					NavalStorylineData.SetHeroText(NavalStorylineData.Bjolgur);
					if (NavalStorylineData.Purig.IsDead)
					{
						this.SetOnPurigKilledTexts();
					}
				}
				if (MBSaveLoad.LastLoadedGameVersion.IsOlderThan(ApplicationVersion.FromString("v1.4.0", 0)) && this._isNavalStorylineActive)
				{
					for (int i = Campaign.Current.QuestManager.Quests.Count - 1; i >= 0; i--)
					{
						QuestBase questBase = Campaign.Current.QuestManager.Quests[i];
						if (NavalStorylineData.ShouldIssueQuestCancelled(questBase))
						{
							questBase.CompleteQuestWithCancel(GameTexts.FindText("str_quest_cancellation_due_to_naval_storyline", null));
						}
					}
				}
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0003859C File Offset: 0x0003679C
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

		// Token: 0x060007D5 RID: 2005 RVA: 0x0003860C File Offset: 0x0003680C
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

		// Token: 0x060007D6 RID: 2006 RVA: 0x00038678 File Offset: 0x00036878
		private void CheckAndUpdateGovernorStatusOfStoryModeHero(Hero hero)
		{
			if (hero.GovernorOf != null && hero.CurrentSettlement != hero.GovernorOf.Settlement)
			{
				Debug.FailedAssert("Last governor check might be unnecessary, check this case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\CampaignBehaviors\\NavalStorylineCampaignBehavior.cs", "CheckAndUpdateGovernorStatusOfStoryModeHero", 361);
				ChangeGovernorAction.RemoveGovernorOf(StoryModeHeroes.LittleSister);
			}
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000386B8 File Offset: 0x000368B8
		private bool IsHeroAttributesInitialized(Hero hero)
		{
			return hero.CharacterAttributes.GetPropertyValue(DefaultCharacterAttributes.Vigor) != 0 || hero.CharacterAttributes.GetPropertyValue(DefaultCharacterAttributes.Control) != 0 || hero.CharacterAttributes.GetPropertyValue(DefaultCharacterAttributes.Endurance) != 0 || hero.CharacterAttributes.GetPropertyValue(DefaultCharacterAttributes.Cunning) != 0 || hero.CharacterAttributes.GetPropertyValue(DefaultCharacterAttributes.Social) != 0 || hero.CharacterAttributes.GetPropertyValue(DefaultCharacterAttributes.Intelligence) != 0;
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00038734 File Offset: 0x00036934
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

		// Token: 0x060007D9 RID: 2009 RVA: 0x00038810 File Offset: 0x00036A10
		private void MissionTickEvent(float dt)
		{
			if (this._removeCrimeHandler)
			{
				this.RemoveCrimeHandler(Mission.Current);
				this._removeCrimeHandler = false;
			}
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0003882C File Offset: 0x00036A2C
		private void AfterMissionStarted(IMission mission)
		{
			if (this._isNavalStorylineActive && LocationComplex.Current != null && Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown && Campaign.Current.Models.CrimeModel.IsPlayerCrimeRatingSevere(Settlement.CurrentSettlement.MapFaction))
			{
				this._removeCrimeHandler = true;
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00038882 File Offset: 0x00036A82
		private void OnHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification = true)
		{
			if (victim == NavalStorylineData.Purig)
			{
				this.SetOnPurigKilledTexts();
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00038894 File Offset: 0x00036A94
		private void SetOnPurigKilledTexts()
		{
			TextObject textObject = new TextObject("{=QPn1OTcd}Purig was a Nord warrior who fought in the rebellion against Volbjorn, first ruler of the Nordvyg. Following the king's victory he joined with other defeated rebels to form the Sea Hounds, a pirate confederation that terrorized the northern seas of Calradia, but he was defeated and slain by {PLAYER.NAME}.", null);
			StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, textObject, false);
			NavalStorylineData.Purig.EncyclopediaText = textObject;
			TextObject textObject2 = new TextObject("{=8NxBfsY1}Gunnar of Lagshofn is a Nord warrior from the island of Beinland. He won a reputation for courage fighting in a rebellion against Volbjorn, first king of the Nordvyg, but after the rebels' defeat he made his peace with the victors. He then joined with {PLAYER.NAME} to vanquish the Sea Hounds, a pirate confederation led by Purig that had terrorized the northern seas of Calradia.", null);
			StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, textObject2, false);
			NavalStorylineData.Gunnar.EncyclopediaText = textObject2;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x000388F3 File Offset: 0x00036AF3
		private void OnNavalStorylineCanceled(NavalStorylineData.StorylineCancelDetail detail)
		{
			this._isNavalStorylineCanceled = true;
			CampaignEventDispatcher.Instance.RemoveListeners(this);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00038908 File Offset: 0x00036B08
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (party == MobileParty.MainParty && NavalStorylineData.Gunnar.StayingInSettlement == settlement && settlement.StringId.Equals("village_N1_2"))
			{
				Monster monsterWithSuffix = TaleWorlds.Core.FaceGen.GetMonsterWithSuffix(NavalStorylineData.Gunnar.CharacterObject.Race, "_settlement");
				ValueTuple<string, Monster> valueTuple = new ValueTuple<string, Monster>(ActionSetCode.GenerateActionSetNameWithSuffix(monsterWithSuffix, NavalStorylineData.Gunnar.CharacterObject.IsFemale, "_lord"), monsterWithSuffix);
				IFaction mapFaction = NavalStorylineData.Gunnar.MapFaction;
				uint color = (mapFaction != null) ? mapFaction.Color : 4291609515U;
				IFaction mapFaction2 = NavalStorylineData.Gunnar.MapFaction;
				uint color2 = (mapFaction2 != null) ? mapFaction2.Color : 4291609515U;
				AgentData agentData = new AgentData(new SimpleAgentOrigin(NavalStorylineData.Gunnar.CharacterObject, -1, null, default(UniqueTroopDescriptor))).Monster(valueTuple.Item2).NoHorses(true).ClothingColor1(color).ClothingColor2(color2);
				LocationComplex.Current.GetLocationWithId("village_center").AddCharacter(new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "sp_notable", true, LocationCharacter.CharacterRelations.Friendly, valueTuple.Item1, true, false, null, false, false, true, null, false));
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00038A3C File Offset: 0x00036C3C
		private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails details)
		{
			NavalStorylineQuestBase navalStorylineQuestBase;
			if ((navalStorylineQuestBase = (quest as NavalStorylineQuestBase)) != null && navalStorylineQuestBase.WillProgressStoryline)
			{
				if (details == QuestBase.QuestCompleteDetails.Cancel)
				{
					this.ChangeNavalStorylineActivity(false);
					return;
				}
				if (navalStorylineQuestBase.Stage < NavalStorylineData.NavalStorylineStage.Act3Quest5)
				{
					new ReturnToBaseQuest("naval_storyline_return_to_base", NavalStorylineData.Gunnar).StartQuest();
				}
				this._lastCompletedStorylineStage = navalStorylineQuestBase.Stage;
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00038A90 File Offset: 0x00036C90
		private void CanHeroBecomePrisoner(Hero hero, ref bool result)
		{
			if (this._isNavalStorylineActive && NavalStorylineData.IsNavalStorylineHero(hero))
			{
				result = false;
			}
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00038AA5 File Offset: 0x00036CA5
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			if (party == MobileParty.MainParty && this._isNavalStorylineActive)
			{
				Campaign.Current.SaveHandler.ForceAutoSave();
				if (!MobileParty.MainParty.IsCurrentlyAtSea)
				{
					this.ChangeNavalStorylineActivity(false);
				}
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00038AD9 File Offset: 0x00036CD9
		private void OnMobilePartyNavigationStateChanged(MobileParty mobileParty)
		{
			if (this._isNavalStorylineActive && mobileParty.IsMainParty && !mobileParty.IsCurrentlyAtSea && PlayerEncounter.EncounterSettlement == null)
			{
				this.ChangeNavalStorylineActivity(false);
			}
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00038B01 File Offset: 0x00036D01
		private void OnHeirSelectionOver(Hero hero)
		{
			if (this._isNavalStorylineActive)
			{
				this.ChangeNavalStorylineActivity(false);
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00038B12 File Offset: 0x00036D12
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddGameMenus(starter);
			this.AddDialogues();
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00038B21 File Offset: 0x00036D21
		private void AddDialogues()
		{
			this.AddGunnarSeaDefaultConversations();
			this.AddGunnarTownDefaultConversations();
			this.AddGunnarRansomConversations();
			this.AddGunnarSisterRansomConversations();
			this.AddGunnarStorylineActivationNotPossibleConversation();
			this.AddBjolgurDefaultConversations();
			this.AddLaharDefaultConversations();
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00038B50 File Offset: 0x00036D50
		private void AddGunnarSeaDefaultConversations()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 200).NpcLine("{=0zTShzbi}Keep an eye on the horizon, and look for sails.", null, null, null, null).Condition(() => Hero.OneToOneConversationHero == NavalStorylineData.Gunnar && Settlement.CurrentSettlement == null && MobileParty.MainParty.IsCurrentlyAtSea && Hero.OneToOneConversationHero.PartyBelongedTo == MobileParty.MainParty).CloseDialog(), null);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00038BB4 File Offset: 0x00036DB4
		private void AddGunnarTownDefaultConversations()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 200).NpcLine("{=Si6F4bdz}I'm waiting for more news. Soon, I may have more to tell you.", null, null, null, null).Condition(() => Hero.OneToOneConversationHero == NavalStorylineData.Gunnar && Settlement.CurrentSettlement != null).CloseDialog(), null);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00038C18 File Offset: 0x00036E18
		private void AddGunnarStorylineActivationNotPossibleConversation()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 30000).NpcLine("{=njVdva7h}This isn't the right time to pursue our war against the Sea Hounds, but believe me, I am not about to abandon it.", null, null, null, null).Condition(() => Hero.OneToOneConversationHero == NavalStorylineData.Gunnar && !NavalStorylineData.IsStorylineActivationPossible()).PlayerLine("{=KrsZJv1e}I shall return, hopefully under better circumstances.", null, null, null).CloseDialog(), null);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00038C88 File Offset: 0x00036E88
		private void AddGunnarRansomConversations()
		{
			string text;
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("gunnar_ransom_sister", 1200).NpcLine("{=F94IaWhk}[ib:demure][if:convo_grave]Ah... So be it. I understand why you must put your sister's safety above other considerations. I know people who can pass a message to the Sea Hounds, and I can make inquiries about a ransom, if you like.", null, null, null, null).ClickableCondition(new ConversationSentence.OnClickableConditionDelegate(this.CanRansomSister)).GenerateToken(out text).BeginPlayerOptions(null, false).PlayerOption("{=JIoiP1Is}Do that.", null, null, null).GotoDialogState(text).PlayerOption("{=NvCbw6VY}No. I will not pay money to pirates.", null, null, null).NpcLine("{=BpQZOVIp}[ib:confident][if:convo_approving]I am glad that you see things that way.", null, null, null, null).CloseDialog().EndPlayerOptions().NpcLine("{=R9byg5mp}[ib:closed]Very well. But I should warn you... By now, I am sure, the Sea Hounds know your name. You are building a bit of a reputation. I doubt that they’d give up your sister as cheaply as they would some common captive. If you left me {GOLD}{GOLD_ICON} denars, I'm sure that would suffice, but that kind of money may be hard to come by.", null, null, text, null).Condition(delegate
			{
				MBTextManager.SetTextVariable("GOLD", 10000);
				MBTextManager.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"6\">", false);
				return true;
			}).BeginPlayerOptions(null, false).PlayerOption("{=rFaOeL2M}Here - this is {GOLD}{GOLD_ICON} denars. Take it, and make your inquiries.", null, null, null).ClickableCondition(new ConversationSentence.OnClickableConditionDelegate(this.DoesPlayerHaveEnoughGoldToRansomSister)).NpcLine("{=nSWqf79K}Right... I will send word when I know more.", null, null, null, null).Consequence(new ConversationSentence.OnConsequenceDelegate(this.RequestRansomSister)).CloseDialog().PlayerOption("{=UgWdVbxn}Somehow, I will raise the money.", null, null, null).NpcLine("{=S5cioFLJ}[ib:normal]Very well. If you are able to raise the money, and still wish to proceed with the ransom, then let me know. I owe you my life, and I am always ready to help you in whatever course you choose.", null, null, null, null).CloseDialog().PlayerOption("{=OONSEXb2}I will never pay that kind of money to brigands.", null, null, null).NpcLine("{=BpQZOVIp}[ib:confident][if:convo_approving]I am glad that you see things that way.", null, null, null, null).CloseDialog().EndPlayerOptions(), null);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00038DDC File Offset: 0x00036FDC
		private void AddLaharDefaultConversations()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 200).NpcLine("{=TAiPuK1n}When you're at sea, you long to be on shore. When you're on shore, shuffling about and waiting for things to be made ready, you'd give anything to be back at sea, running fast before the wind. That's always how it is.", null, null, null, null).Condition(() => Hero.OneToOneConversationHero == NavalStorylineData.Lahar).CloseDialog(), null);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00038E40 File Offset: 0x00037040
		private void AddGunnarSisterRansomConversations()
		{
			string text;
			string text2;
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=Gkmt02Zo}{PLAYER.NAME}... I have someone who is eager to see you again!", null, null, null, null).Condition(delegate
			{
				bool flag = Hero.OneToOneConversationHero == NavalStorylineData.Gunnar && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && this._lastCompletedStorylineStage == NavalStorylineData.NavalStorylineStage.Act3SpeakToGunnarAndSister;
				if (flag)
				{
					StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, null, false);
				}
				return flag;
			}).Consequence(delegate
			{
				this.SpawnSister(this.GetSisterTeleportPosition());
			}).NpcLine("{=MmGO1qT4}{?PLAYER.GENDER}[if:convo_astonished]Sister{?}Brother{\\?}! Is that you? Heaven's mercy! I had all but given up hope, and then they told me that you had arranged for my ransom. Thank you, from the bottom of my heart, thank you!", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsSister), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPlayer), null, null).GenerateToken(out text).GenerateToken(out text2).BeginPlayerOptions(null, false).PlayerOption("{=ZYtba6KE}My sister... Of course I could not leave you in the hands of those cruel men.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsSister), null, null).GotoDialogState(text).PlayerOption("{=5Drb4hBh}A small price to pay for your safety. Well, maybe not that small...", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsSister), null, null).GotoDialogState(text).EndPlayerOptions().NpcLine("{=QunHWmAo}[ib:demure][if:convo_grateful]That terrible night... Father, mother... Those vile slavers, dragging me from port to port. I won’t speak of it now. But Gunnar says that you have risen in the world, that our fortunes have changed. Know that I am ready to do my part, for our family and our future...", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsSister), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPlayer), text, null).NpcLine("{=LZSRoGTN}[if:convo_grave][ib:confident]{PLAYER.NAME}... I am glad to have helped you reunite your family, and I hope it repays part of my debt to you. But now I must take my leave. I have unfinished business with the Sea Hounds, and with Purig in particular. I do not think we shall meet again.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPlayer), null, null).BeginPlayerOptions(null, false).PlayerOption("{=I2Ab1kzZ}Good hunting, Gunnar. Give that bastard Purig one from me.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), null, null).GotoDialogState(text2).PlayerOption("{=agCqAQuA}It seems a bit of a doomed errand, but good luck anyway.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), null, null).GotoDialogState(text2).EndPlayerOptions().NpcLine("{=2g2FhKb5}[ib:normal]Farewell.", null, null, text2, null).Consequence(new ConversationSentence.OnConsequenceDelegate(this.EndStorylineByRansom)).CloseDialog(), null);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00038FCC File Offset: 0x000371CC
		private void SpawnSister(Vec3 spawnPosition)
		{
			Agent agent = Mission.Current.Agents.FirstOrDefault((Agent x) => this.IsSister(x));
			if (agent == null)
			{
				AgentBuildData agentBuildData = new AgentBuildData(StoryModeHeroes.LittleSister.CharacterObject);
				agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
				agentBuildData.InitialPosition(spawnPosition);
				AgentBuildData agentBuildData2 = agentBuildData;
				Vec2 vec = Agent.Main.LookDirection.AsVec2;
				vec = -vec.Normalized();
				agentBuildData2.InitialDirection(vec);
				agentBuildData.NoHorses(true);
				agentBuildData.CivilianEquipment(true);
				agent = Mission.Current.SpawnAgent(agentBuildData, false, null, null);
			}
			Campaign.Current.ConversationManager.AddConversationAgents(new MBList<IAgent>
			{
				agent
			}, true);
			this.RemoveWalkingBehavior(StoryModeHeroes.LittleSister.CharacterObject);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000390A8 File Offset: 0x000372A8
		private void RemoveWalkingBehavior(CharacterObject character)
		{
			Agent agent = Mission.Current.Agents.FirstOrDefault((Agent x) => x.Character == character);
			CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
			agent.ClearTargetFrame();
			AgentNavigator agentNavigator = component.AgentNavigator;
			if (agentNavigator == null)
			{
				return;
			}
			DailyBehaviorGroup behaviorGroup = agentNavigator.GetBehaviorGroup<DailyBehaviorGroup>();
			if (behaviorGroup == null)
			{
				return;
			}
			behaviorGroup.RemoveBehavior<WalkingBehavior>();
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00039104 File Offset: 0x00037304
		private Vec3 GetSisterTeleportPosition()
		{
			Vec3 randomPositionAroundPoint = Mission.Current.GetRandomPositionAroundPoint(Agent.Main.Position + Agent.Main.LookRotation.s * 3f, 1f, 1.5f, false);
			int num = 20;
			while (Mission.Current.Scene.GetNavigationMeshForPosition(randomPositionAroundPoint) == UIntPtr.Zero && num > 0)
			{
				randomPositionAroundPoint = Mission.Current.GetRandomPositionAroundPoint(Agent.Main.Position + Agent.Main.LookRotation.s * 3f, 1f, 1.5f, false);
				num--;
			}
			return randomPositionAroundPoint;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x000391B8 File Offset: 0x000373B8
		private void EndStorylineByRansom()
		{
			NavalDLCEvents.Instance.OnNavalStorylineCanceled(NavalStorylineData.StorylineCancelDetail.ByRansom);
			Campaign.Current.ConversationManager.ConversationEndOneShot += delegate()
			{
				Mission.Current.EndMission();
			};
			LocationComplex locationComplex = LocationComplex.Current;
			if (locationComplex != null)
			{
				locationComplex.RemoveCharacterIfExists(NavalStorylineData.Gunnar);
			}
			DisableHeroAction.Apply(NavalStorylineData.Gunnar);
			NavalDLCHelpers.AddSisterToClan();
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00039224 File Offset: 0x00037424
		private bool DoesPlayerHaveEnoughGoldToRansomSister(out TextObject tooltip)
		{
			bool flag = Hero.MainHero.Gold >= 10000;
			if (!flag)
			{
				tooltip = new TextObject("{=d0kbtGYn}You don't have enough gold.", null);
			}
			else
			{
				tooltip = TextObject.GetEmpty();
			}
			MBTextManager.SetTextVariable("GOLD", 10000);
			MBTextManager.SetTextVariable("GOLD_ICON", "{=!}<img src=\"General\\Icons\\Coin@2x\" extend=\"6\">", false);
			return flag;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00039280 File Offset: 0x00037480
		private void RequestRansomSister()
		{
			if (!Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(ScourgeoftheSeasQuest)))
			{
				new ScourgeoftheSeasQuest().StartQuest();
			}
			GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, 10000, false);
			this._sisterReturnTime = CampaignTime.WeeksFromNow(3f);
			LocationComplex locationComplex = LocationComplex.Current;
			if (locationComplex != null)
			{
				locationComplex.RemoveCharacterIfExists(NavalStorylineData.Gunnar);
			}
			DisableHeroAction.Apply(NavalStorylineData.Gunnar);
			Campaign.Current.ConversationManager.ConversationEndOneShot += delegate()
			{
				Mission.Current.EndMission();
			};
			NavalDLCEvents.Instance.OnSisterRansomRequested();
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0003932A File Offset: 0x0003752A
		private bool CanRansomSister(out TextObject tooltip)
		{
			tooltip = TextObject.GetEmpty();
			return Hero.OneToOneConversationHero == NavalStorylineData.Gunnar && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && !NavalStorylineData.IsNavalStorylineCanceled() && !NavalStorylineData.IsNavalStoryLineActive();
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0003935C File Offset: 0x0003755C
		private void AddBjolgurDefaultConversations()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 200).NpcLine("{=fzhTwmvM}A battle at sea is a fine thing. Cowards have nowhere to run, and the fish do your cleaning-up for you.", null, null, null, null).Condition(() => Hero.OneToOneConversationHero == NavalStorylineData.Bjolgur).CloseDialog(), null);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x000393C0 File Offset: 0x000375C0
		private void home_settlement_encounter_init(MenuCallbackArgs args)
		{
			TextObject text = new TextObject("{=lqy3wHWi}You have returned to Ostican harbor. Gunnar takes his leave to see if any new information about the Sea Hounds has arrived, or any new allies to join you in your fight. He tells you to look for him in the harbor when you are ready to proceed.", null);
			if (this._isFirstReturnToOstican)
			{
				text = new TextObject("{=7UmbvMKi}You return to Ostican harbor, and tie your ship up at the pier. Besides the Vlandian traders and fishing vessels lies a small Nordic longship. Gunnar tells you that some of his comrades have responded to his call to hunt the Sea Hounds. He tells you he needs to dictate a letter to some others, and asks you to meet him later in the port.", null);
			}
			MBTextManager.SetTextVariable("MENU_TEXT", text, false);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x000393FC File Offset: 0x000375FC
		private void leave_on_consequence(MenuCallbackArgs args)
		{
			if (this._isFirstReturnToOstican)
			{
				this._isFirstReturnToOstican = false;
			}
			Settlement settlement = Settlement.CurrentSettlement ?? PlayerEncounter.EncounterSettlement;
			if (settlement == null)
			{
				GameMenu.ExitToLast();
				return;
			}
			bool flag;
			bool flag2;
			GameMenu.SwitchToMenu((MobileParty.MainParty.HasNavalNavigationCapability && MobileParty.MainParty.Anchor.IsAtSettlement(settlement)) ? "naval_town_outside" : Campaign.Current.Models.EncounterGameMenuModel.GetEncounterMenu(PartyBase.MainParty, settlement.Party, out flag, out flag2));
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00039480 File Offset: 0x00037680
		private bool leave_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return true;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0003948C File Offset: 0x0003768C
		private void AddGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenu("naval_storyline_encounter_blocking", "{=LptlZGpR}The seas are rough, and it is difficult to bring your ship within hailing distance. Gunnar urges you not to waste time here, as you are in some haste.", new OnInitDelegate(this.virtual_encounter_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_encounter_blocking", "continue", "{=3sRdGQou}Leave", new GameMenuOption.OnConditionDelegate(this.leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_encounter_end_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenu("naval_storyline_outside_town", "{MENU_TEXT}", new OnInitDelegate(this.home_settlement_encounter_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_outside_town", "talk_to_gunnar", "{=fJP8DJcB}Talk to Gunnar in port", new GameMenuOption.OnConditionDelegate(this.talk_to_gunnar_on_condition), new GameMenuOption.OnConsequenceDelegate(this.talk_to_gunnar_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_outside_town", "continue", "{=8nP7PcCQ}Continue the story later", new GameMenuOption.OnConditionDelegate(this.leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.leave_on_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenu("naval_storyline_encounter_meeting", "{=!}.", new OnInitDelegate(this.game_menu_naval_storyline_encounter_meeting_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenu("naval_storyline_encounter", "{=!}{ENCOUNTER_TEXT}", new OnInitDelegate(this.game_menu_naval_storyline_encounter_on_init), GameMenu.MenuOverlayType.Encounter, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_encounter", "attack", "{=zxMOqlhs}Attack", new GameMenuOption.OnConditionDelegate(this.game_menu_naval_storyline_encounter_attack_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_naval_storyline_encounter_attack_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_encounter", "leave", "{=2YYRyrOO}Leave...", new GameMenuOption.OnConditionDelegate(this.game_menu_naval_storyline_encounter_leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_naval_storyline_encounter_leave_on_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenu("naval_storyline_join_encounter", "{=jKWJpIES}{JOIN_ENCOUNTER_TEXT}. You decide to...", new OnInitDelegate(this.game_menu_join_naval_storyline_encounter_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_join_encounter", "join_encounter_help_attackers", "{=h3yEHb4U}Help {ATTACKER}.", new GameMenuOption.OnConditionDelegate(this.game_menu_join_naval_storyline_encounter_help_attackers_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_join_naval_storyline_encounter_help_attackers_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_join_encounter", "join_encounter_help_defenders", "{=FwIgakj8}Help {DEFENDER}.", new GameMenuOption.OnConditionDelegate(this.game_menu_join_naval_storyline_encounter_help_defenders_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_join_naval_storyline_encounter_help_defenders_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_storyline_join_encounter", "join_encounter_leave", "{=!}{LEAVE_TEXT}", new GameMenuOption.OnConditionDelegate(this.game_menu_join_naval_storyline_encounter_leave_no_army_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_join_naval_storyline_encounter_leave_on_condition), true, -1, false, null);
			campaignGameStarter.AddGameMenuOption("town_outside", "contact_gunnar", "{=KStpUvo2}Hail Gunnar's contact for entry", new GameMenuOption.OnConditionDelegate(this.talk_to_gunnar_town_outside_on_condition), new GameMenuOption.OnConsequenceDelegate(this.contact_gunnar_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("naval_town_outside", "contact_gunnar", "{=KStpUvo2}Hail Gunnar's contact for entry", new GameMenuOption.OnConditionDelegate(this.talk_to_gunnar_town_outside_on_condition), new GameMenuOption.OnConsequenceDelegate(this.contact_gunnar_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenu("talk_to_gunnar_restricted", "{=sNybnI5O}Gunnar's contact snuck you into the town and lead you to him.", new OnInitDelegate(this.talk_to_gunnar_restricted_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("talk_to_gunnar_restricted", "talk_to_gunnar_restricted_continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.talk_to_gunnar_restricted_continue), new GameMenuOption.OnConsequenceDelegate(this.talk_to_gunnar_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("talk_to_gunnar_restricted", "leave", "{=3sRdGQou}Leave", null, new GameMenuOption.OnConsequenceDelegate(this.contact_gunnar_leave_on_consequence), false, -1, false, null);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00039794 File Offset: 0x00037994
		private void talk_to_gunnar_restricted_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName(Settlement.CurrentSettlement.SettlementComponent.WaitMeshName);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x000397B0 File Offset: 0x000379B0
		private bool talk_to_gunnar_town_outside_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Continue;
			NavalStorylineData.NavalStorylineStage storylineStage = NavalStorylineData.GetStorylineStage();
			Settlement currentSettlement = Settlement.CurrentSettlement;
			LocationComplex locationComplex = LocationComplex.Current;
			if (storylineStage >= NavalStorylineData.NavalStorylineStage.Act1 && storylineStage != NavalStorylineData.NavalStorylineStage.Act3Quest5 && !NavalStorylineData.IsMainPartyAllowed() && locationComplex != null)
			{
				if (locationComplex.GetListOfCharacters().AnyQ((LocationCharacter t) => t.Character != null && t.Character.IsHero && t.Character.HeroObject == NavalStorylineData.Gunnar) && currentSettlement != null && !currentSettlement.IsUnderSiege)
				{
					return currentSettlement == NavalStorylineData.HomeSettlement;
				}
			}
			return false;
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0003982A File Offset: 0x00037A2A
		private bool talk_to_gunnar_restricted_continue(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Conversation;
			return true;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00039835 File Offset: 0x00037A35
		private void contact_gunnar_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("talk_to_gunnar_restricted");
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00039844 File Offset: 0x00037A44
		private void contact_gunnar_leave_on_consequence(MenuCallbackArgs args)
		{
			Settlement settlement = Settlement.CurrentSettlement ?? PlayerEncounter.EncounterSettlement;
			bool flag;
			bool flag2;
			GameMenu.SwitchToMenu((MobileParty.MainParty.HasNavalNavigationCapability && MobileParty.MainParty.Anchor.IsAtSettlement(settlement)) ? "naval_town_outside" : Campaign.Current.Models.EncounterGameMenuModel.GetEncounterMenu(PartyBase.MainParty, settlement.Party, out flag, out flag2));
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x000398B0 File Offset: 0x00037AB0
		private void game_menu_naval_storyline_encounter_meeting_on_init(MenuCallbackArgs args)
		{
			if (PlayerEncounter.Current == null || ((PlayerEncounter.Battle == null || PlayerEncounter.Battle.AttackerSide.LeaderParty == PartyBase.MainParty || PlayerEncounter.Battle.DefenderSide.LeaderParty == PartyBase.MainParty) && !PlayerEncounter.MeetingDone))
			{
				PlayerEncounter.DoMeeting();
				return;
			}
			if (PlayerEncounter.LeaveEncounter)
			{
				PlayerEncounter.Finish(true);
				return;
			}
			if (PlayerEncounter.Battle == null)
			{
				PlayerEncounter.StartBattle();
			}
			if (PlayerEncounter.BattleChallenge)
			{
				GameMenu.SwitchToMenu("duel_starter_menu");
				return;
			}
			MBTextManager.SetTextVariable("ENCOUNTER_TEXT", GameTexts.FindText("str_you_have_encountered_PARTY", null), false);
			GameMenu.SwitchToMenu("naval_storyline_encounter");
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00039954 File Offset: 0x00037B54
		private void game_menu_naval_storyline_encounter_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetPanelSound("event:/ui/panels/battle/slide_in");
			if (PlayerEncounter.Battle == null)
			{
				if (MobileParty.MainParty.MapEvent != null)
				{
					PlayerEncounter.Init();
				}
				else
				{
					PlayerEncounter.StartBattle();
				}
			}
			PlayerEncounter.Update();
			if (PlayerEncounter.Current == null)
			{
				Campaign.Current.SaveHandler.SignalAutoSave();
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x000399AC File Offset: 0x00037BAC
		private bool game_menu_naval_storyline_encounter_attack_on_condition(MenuCallbackArgs args)
		{
			MenuCallbackArgs args2 = new MenuCallbackArgs(args.MapState, TextObject.GetEmpty());
			CampaignBattleResult campaignBattleResult = PlayerEncounter.CampaignBattleResult;
			if (campaignBattleResult != null && !campaignBattleResult.PlayerVictory && Hero.MainHero.IsWounded && !PlayerEncounter.PlayerSurrender)
			{
				PlayerEncounter.PlayerSurrender = true;
				PlayerEncounter.Update();
				return false;
			}
			if (MenuHelper.EncounterOrderAttackCondition(args2) && Hero.MainHero.HitPoints < Hero.MainHero.WoundedHealthLimit + 1)
			{
				Hero.MainHero.HitPoints = Hero.MainHero.WoundedHealthLimit + 1;
			}
			MenuHelper.CheckEnemyAttackableHonorably(args);
			return MenuHelper.EncounterAttackCondition(args);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00039A42 File Offset: 0x00037C42
		private void game_menu_naval_storyline_encounter_attack_on_consequence(MenuCallbackArgs args)
		{
			MenuHelper.EncounterAttackConsequence(args);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00039A4A File Offset: 0x00037C4A
		private bool game_menu_naval_storyline_encounter_leave_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return true;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00039A55 File Offset: 0x00037C55
		private void game_menu_naval_storyline_encounter_leave_on_consequence(MenuCallbackArgs args)
		{
			MenuHelper.EncounterLeaveConsequence();
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00039A5C File Offset: 0x00037C5C
		private void game_menu_join_naval_storyline_encounter_on_init(MenuCallbackArgs args)
		{
			MapEvent encounteredBattle = PlayerEncounter.EncounteredBattle;
			PartyBase leaderParty = encounteredBattle.GetLeaderParty(BattleSideEnum.Attacker);
			PartyBase leaderParty2 = encounteredBattle.GetLeaderParty(BattleSideEnum.Defender);
			if (leaderParty.IsMobile && leaderParty.MobileParty.Army != null)
			{
				MBTextManager.SetTextVariable("ATTACKER", leaderParty.MobileParty.ArmyName, false);
			}
			else
			{
				MBTextManager.SetTextVariable("ATTACKER", leaderParty.Name, false);
			}
			if (leaderParty2.IsMobile && leaderParty2.MobileParty.Army != null)
			{
				MBTextManager.SetTextVariable("DEFENDER", leaderParty2.MobileParty.ArmyName, false);
			}
			else
			{
				MBTextManager.SetTextVariable("DEFENDER", leaderParty2.Name, false);
			}
			MBTextManager.SetTextVariable("JOIN_ENCOUNTER_TEXT", GameTexts.FindText("str_come_across_battle", null), false);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00039B0F File Offset: 0x00037D0F
		private void game_menu_join_naval_storyline_encounter_leave_on_condition(MenuCallbackArgs args)
		{
			PlayerEncounter.Finish(true);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00039B17 File Offset: 0x00037D17
		private bool game_menu_join_naval_storyline_encounter_help_attackers_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.DefendAction;
			return PlayerEncounter.EncounteredBattle.CanPartyJoinBattle(PartyBase.MainParty, BattleSideEnum.Attacker);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00039B31 File Offset: 0x00037D31
		private void game_menu_join_naval_storyline_encounter_help_attackers_on_consequence(MenuCallbackArgs args)
		{
			PlayerEncounter.JoinBattle(BattleSideEnum.Attacker);
			GameMenu.SwitchToMenu("naval_storyline_encounter");
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00039B43 File Offset: 0x00037D43
		private bool game_menu_join_naval_storyline_encounter_help_defenders_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.DefendAction;
			return PlayerEncounter.EncounteredBattle.CanPartyJoinBattle(PartyBase.MainParty, BattleSideEnum.Defender);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00039B5D File Offset: 0x00037D5D
		private void game_menu_join_naval_storyline_encounter_help_defenders_on_consequence(MenuCallbackArgs args)
		{
			PlayerEncounter.JoinBattle(BattleSideEnum.Defender);
			GameMenu.ActivateGameMenu("naval_storyline_encounter");
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00039B6F File Offset: 0x00037D6F
		private bool game_menu_join_naval_storyline_encounter_leave_no_army_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			MBTextManager.SetTextVariable("LEAVE_TEXT", "{=ebUwP3Q3}Don't get involved.", false);
			return true;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00039B8A File Offset: 0x00037D8A
		[GameMenuInitializationHandler("naval_storyline_encounter")]
		private static void game_menu_naval_storyline_encounter_on_init_background(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00039B9C File Offset: 0x00037D9C
		[GameMenuInitializationHandler("naval_storyline_encounter_meeting")]
		private static void game_menu_naval_storyline_encounter_meeting_on_init_background(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00039BB0 File Offset: 0x00037DB0
		[GameMenuInitializationHandler("naval_storyline_join_encounter")]
		private static void game_menu_naval_storyline_join_encounter_on_init_background(MenuCallbackArgs args)
		{
			string encounterCultureBackgroundMesh = MenuHelper.GetEncounterCultureBackgroundMesh(PlayerEncounter.EncounteredParty.MapFaction.Culture);
			args.MenuContext.SetBackgroundMeshName(encounterCultureBackgroundMesh);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00039BE0 File Offset: 0x00037DE0
		private void talk_to_gunnar_on_consequence(MenuCallbackArgs args)
		{
			this.leave_on_consequence(args);
			Mission mission;
			if (LocationComplex.Current != null && PlayerEncounter.LocationEncounter != null)
			{
				mission = (Mission)PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("port"), null, NavalStorylineData.Gunnar.CharacterObject, null);
			}
			else
			{
				Location locationWithId = NavalStorylineData.HomeSettlement.LocationComplex.GetLocationWithId("port");
				mission = (Mission)CampaignMission.OpenConversationMission(new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, true, false, false, false, true), new ConversationCharacterData(NavalStorylineData.Gunnar.CharacterObject, PartyBase.MainParty, true, true, false, false, false, true), locationWithId.GetSceneName(NavalStorylineData.HomeSettlement.Town.GetWallLevel()), "", false);
			}
			this.RemoveCrimeHandler(mission);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00039CA2 File Offset: 0x00037EA2
		[GameMenuInitializationHandler("naval_storyline_encounter_blocking")]
		private static void naval_storyline_encounter_meeting_blocking_on_init_background(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName(SettlementHelper.FindNearestHideoutToMobileParty(MobileParty.MainParty, MobileParty.NavigationType.All, null).WaitMeshName);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00039CC0 File Offset: 0x00037EC0
		private void RemoveCrimeHandler(Mission mission)
		{
			MissionCrimeHandler missionBehavior = mission.GetMissionBehavior<MissionCrimeHandler>();
			if (missionBehavior != null)
			{
				mission.RemoveMissionBehavior(missionBehavior);
			}
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00039CDE File Offset: 0x00037EDE
		[GameMenuInitializationHandler("naval_storyline_outside_town")]
		private static void naval_storyline_outside_town_on_init_background(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName(NavalStorylineData.HomeSettlement.SettlementComponent.WaitMeshName);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00039CFA File Offset: 0x00037EFA
		private bool talk_to_gunnar_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Mission;
			return true;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00039D04 File Offset: 0x00037F04
		private void virtual_encounter_end_consequence(MenuCallbackArgs args)
		{
			PlayerEncounter.Finish(true);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00039D0C File Offset: 0x00037F0C
		private void virtual_encounter_init(MenuCallbackArgs args)
		{
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00039D0E File Offset: 0x00037F0E
		private void CanHaveCampaignIssues(Hero hero, ref bool result)
		{
			if (NavalStorylineData.IsNavalStorylineHero(hero))
			{
				result = false;
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00039D1B File Offset: 0x00037F1B
		private void OnNavalStorylineSkipped()
		{
			this._lastCompletedStorylineStage = NavalStorylineData.NavalStorylineStage.Act2;
			this._isTutorialSkipped = true;
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00039D2C File Offset: 0x00037F2C
		private void Tick(float dt)
		{
			if (!this._inquiryFired && !MobileParty.MainParty.IsInNavalAutoTravel && this._isNavalStorylineActive && MobileParty.MainParty.IsCurrentlyAtSea && MobileParty.MainParty.IsTransitionInProgress)
			{
				InformationManager.ShowInquiry(new InquiryData(new TextObject("{=461jcc87}Leaving Story Mode", null).ToString(), new TextObject("{=dV92VE8i}When you leave story mode, you will be returned to Ostican. You can speak to Gunnar in port to try again later. Do you wish to continue?", null).ToString(), true, true, GameTexts.FindText("str_ok", null).ToString(), GameTexts.FindText("str_cancel", null).ToString(), new Action(this.OnAcceptDeactivatingNavalStoryline), new Action(this.OnRejectDeactivatingNavalStoryline), "", 0f, null, null, null), true, false);
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00039DE9 File Offset: 0x00037FE9
		private void OnAcceptDeactivatingNavalStoryline()
		{
			this._inquiryFired = true;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00039DF2 File Offset: 0x00037FF2
		private void OnRejectDeactivatingNavalStoryline()
		{
			MobileParty.MainParty.SetMoveModeHold();
			MobileParty.MainParty.CancelNavigationTransition();
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00039E08 File Offset: 0x00038008
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<bool>("_isActive", ref this._isNavalStorylineActive);
			dataStore.SyncData<TroopRoster>("_troops", ref this._troops);
			dataStore.SyncData<List<Ship>>("_ships", ref this._ships);
			dataStore.SyncData<TroopRoster>("_prisoners", ref this._prisoners);
			dataStore.SyncData<bool>("_inquiryFired", ref this._inquiryFired);
			dataStore.SyncData<AnchorPoint>("_cachedAnchor", ref this._cachedAnchor);
			dataStore.SyncData<NavalStorylineData.NavalStorylineStage>("_storylineStage", ref this._lastCompletedStorylineStage);
			dataStore.SyncData<bool>("_isNavalStorylineCanceled", ref this._isNavalStorylineCanceled);
			dataStore.SyncData<bool>("_isFirstReturnToOstican", ref this._isFirstReturnToOstican);
			dataStore.SyncData<bool>("_isTutorialSkipped", ref this._isTutorialSkipped);
			dataStore.SyncData<int>("_foodStage", ref this._foodStage);
			dataStore.SyncData<CampaignTime>("_sisterReturnTime", ref this._sisterReturnTime);
			dataStore.SyncData<NavalStorylineData.NavalStorylineCheckpoint>("_lastSavedCheckpoint", ref this._lastSavedCheckpoint);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00039EFF File Offset: 0x000380FF
		public bool IsNavalStorylineActive()
		{
			return this._isNavalStorylineActive;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00039F07 File Offset: 0x00038107
		private void CanHeroDie(Hero hero, KillCharacterAction.KillCharacterActionDetail causeOfDeath, ref bool result)
		{
			if (!this._isNavalStorylineCanceled && NavalStorylineData.IsNavalStorylineHero(hero) && !NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest5))
			{
				result = false;
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00039F24 File Offset: 0x00038124
		public NavalStorylineData.NavalStorylineSetPieceBattleMissionTypes GetNavalStorylineSetPieceBattleMissionType()
		{
			return this._activeMissionType;
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00039F2C File Offset: 0x0003812C
		public void SetNavalStorylineSetPieceBattleMissionType(NavalStorylineData.NavalStorylineSetPieceBattleMissionTypes missionType)
		{
			this._activeMissionType = missionType;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00039F35 File Offset: 0x00038135
		public NavalStorylineData.NavalStorylineStage GetNavalStorylineStage()
		{
			return this._lastCompletedStorylineStage;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00039F3D File Offset: 0x0003813D
		public bool GetIsNavalStorylineCanceled()
		{
			return this._isNavalStorylineCanceled;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00039F45 File Offset: 0x00038145
		public bool IsTutorialSkipped()
		{
			return this._isTutorialSkipped;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00039F4D File Offset: 0x0003814D
		public void OnCheckpointReached(NavalStorylineData.NavalStorylineCheckpoint checkpoint)
		{
			if (checkpoint != this._lastSavedCheckpoint)
			{
				this._lastSavedCheckpoint = checkpoint;
				Campaign.Current.SaveHandler.ForceAutoSave();
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00039F6E File Offset: 0x0003816E
		public void ChangeNavalStorylineActivity(bool activity)
		{
			if (this._isNavalStorylineActive != activity)
			{
				this._isNavalStorylineActive = activity;
				this.OnActivityChanged(this._isNavalStorylineActive);
			}
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00039F8E File Offset: 0x0003818E
		private void OnActivityChanged(bool newState)
		{
			this._inquiryFired = false;
			if (newState)
			{
				this.CacheTroopsAndShips();
			}
			else
			{
				this.ClearRosters();
				this.GetTroopsAndShipsFromCache();
				NavalStorylineData.TeleportMainHeroAndGunnarBackToBase();
			}
			MobileParty.MainParty.MemberRoster.UpdateVersion();
			NavalDLCEvents.Instance.OnNavalStorylineActivityChanged(newState);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00039FCD File Offset: 0x000381CD
		public bool IsWaitingForSistersReturn()
		{
			return this._sisterReturnTime != CampaignTime.Zero;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00039FE0 File Offset: 0x000381E0
		public void GiveProvisionsToPlayer()
		{
			int num = (int)(this._lastCompletedStorylineStage + 1);
			if (this._foodStage < num)
			{
				this.GiveProvisionsToPlayerInternal();
				this._foodStage = (int)(this._lastCompletedStorylineStage + 1);
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0003A014 File Offset: 0x00038214
		private void GiveProvisionsToPlayerInternal()
		{
			float num = (this._lastCompletedStorylineStage == NavalStorylineData.NavalStorylineStage.Act3Quest2) ? 7f : 5.5f;
			float num2 = num * MathF.Abs(MobileParty.MainParty.FoodChange);
			if (num2 > 0f)
			{
				ItemRosterElement itemRosterElement = new ItemRosterElement(DefaultItems.Grain, (int)(num2 / 2f), null);
				MobileParty.MainParty.ItemRoster.Add(itemRosterElement);
				ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("fish");
				if (@object != null)
				{
					ItemRosterElement itemRosterElement2 = new ItemRosterElement(@object, (int)(num2 / 2f), null);
					MobileParty.MainParty.ItemRoster.Add(itemRosterElement2);
				}
			}
			int num3 = (int)((float)MobileParty.MainParty.TotalWage * num);
			num3 = (int)(Math.Round((double)((float)num3 / 100f)) * 100.0);
			GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, num3, false);
			InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=wJefidrb}Gunnar has secured some provisions for the journey.", null).ToString(), new Color(0f, 1f, 0f, 1f)));
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0003A118 File Offset: 0x00038318
		private void GetTroopsAndShipsFromCache()
		{
			MBList<TroopRosterElement> troopRoster = this._troops.GetTroopRoster();
			for (int i = troopRoster.Count - 1; i >= 0; i--)
			{
				TroopRosterElement troopRosterElement = troopRoster[i];
				if (troopRosterElement.Character.IsHero)
				{
					troopRosterElement.Character.HeroObject.ChangeState(Hero.CharacterStates.Active);
				}
				MobileParty.MainParty.MemberRoster.AddToCounts(troopRosterElement.Character, troopRosterElement.Number, false, troopRosterElement.WoundedNumber, troopRosterElement.Xp, true, -1);
			}
			MBList<TroopRosterElement> troopRoster2 = this._prisoners.GetTroopRoster();
			for (int j = troopRoster2.Count - 1; j >= 0; j--)
			{
				TroopRosterElement troopRosterElement2 = troopRoster2[j];
				if (troopRosterElement2.Character.IsHero)
				{
					troopRosterElement2.Character.HeroObject.ChangeState(Hero.CharacterStates.Prisoner);
				}
				MobileParty.MainParty.PrisonRoster.AddToCounts(troopRosterElement2.Character, troopRosterElement2.Number, false, troopRosterElement2.WoundedNumber, 0, true, -1);
			}
			this._troops.Clear();
			this._prisoners.Clear();
			for (int k = this._ships.Count - 1; k >= 0; k--)
			{
				ChangeShipOwnerAction.ApplyByGivingBackShipsToPlayer(this._ships[k]);
			}
			if (this._cachedAnchor != null)
			{
				MobileParty.MainParty.SetAnchor(this._cachedAnchor);
				this._cachedAnchor = null;
			}
			else
			{
				MobileParty.MainParty.Anchor.ResetPosition();
			}
			this._ships.Clear();
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0003A290 File Offset: 0x00038490
		private void ClearRosters()
		{
			MBList<TroopRosterElement> troopRoster = MobileParty.MainParty.MemberRoster.GetTroopRoster();
			for (int i = troopRoster.Count - 1; i >= 0; i--)
			{
				TroopRosterElement troopRosterElement = troopRoster[i];
				if (troopRosterElement.Character != CharacterObject.PlayerCharacter)
				{
					MobileParty.MainParty.MemberRoster.AddToCounts(troopRosterElement.Character, -troopRosterElement.Number, false, -troopRosterElement.WoundedNumber, 0, true, -1);
				}
				if (troopRosterElement.Character.IsHero)
				{
					foreach (IMissionPlayerFollowerHandler missionPlayerFollowerHandler in Campaign.Current.CampaignBehaviorManager.GetBehaviors<IMissionPlayerFollowerHandler>())
					{
						missionPlayerFollowerHandler.RemoveFollowingHero(troopRosterElement.Character.HeroObject);
					}
				}
			}
			MBList<TroopRosterElement> troopRoster2 = MobileParty.MainParty.PrisonRoster.GetTroopRoster();
			for (int j = troopRoster2.Count - 1; j >= 0; j--)
			{
				TroopRosterElement troopRosterElement2 = troopRoster2[j];
				MobileParty.MainParty.PrisonRoster.AddToCounts(troopRosterElement2.Character, -troopRosterElement2.Number, false, -troopRosterElement2.WoundedNumber, 0, true, -1);
			}
			for (int k = PartyBase.MainParty.Ships.Count - 1; k >= 0; k--)
			{
				DestroyShipAction.Apply(PartyBase.MainParty.Ships[k]);
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0003A3FC File Offset: 0x000385FC
		private void CacheTroopsAndShips()
		{
			MBList<TroopRosterElement> troopRoster = MobileParty.MainParty.MemberRoster.GetTroopRoster();
			for (int i = troopRoster.Count - 1; i >= 0; i--)
			{
				TroopRosterElement troopRosterElement = troopRoster[i];
				if (troopRosterElement.Character != CharacterObject.PlayerCharacter)
				{
					this._troops.Add(troopRosterElement);
					if (troopRosterElement.Character.IsHero)
					{
						troopRosterElement.Character.HeroObject.ChangeState(Hero.CharacterStates.Disabled);
					}
					MobileParty.MainParty.MemberRoster.AddToCountsAtIndex(i, -troopRosterElement.Number, -troopRosterElement.WoundedNumber, 0, true);
				}
			}
			MBList<TroopRosterElement> troopRoster2 = MobileParty.MainParty.PrisonRoster.GetTroopRoster();
			for (int j = troopRoster2.Count - 1; j >= 0; j--)
			{
				TroopRosterElement troopRosterElement2 = troopRoster2[j];
				this._prisoners.Add(troopRosterElement2);
				if (troopRosterElement2.Character.IsHero)
				{
					troopRosterElement2.Character.HeroObject.ChangeState(Hero.CharacterStates.Disabled);
				}
				MobileParty.MainParty.PrisonRoster.AddToCountsAtIndex(j, -troopRosterElement2.Number, -troopRosterElement2.WoundedNumber, 0, true);
			}
			this._cachedAnchor = (MobileParty.MainParty.Anchor.IsValid ? new AnchorPoint(MobileParty.MainParty.Anchor) : null);
			for (int k = MobileParty.MainParty.Ships.Count - 1; k >= 0; k--)
			{
				Ship ship = MobileParty.MainParty.Ships[k];
				ChangeShipOwnerAction.ApplyByTemporarilyRemovingShipsFromPlayer(ship);
				this._ships.Add(ship);
			}
			MobileParty.MainParty.Anchor.ResetPosition();
		}

		// Token: 0x040004E9 RID: 1257
		private const int RansomGoldCost = 10000;

		// Token: 0x040004EA RID: 1258
		private bool _isNavalStorylineActive;

		// Token: 0x040004EB RID: 1259
		private NavalStorylineData.NavalStorylineSetPieceBattleMissionTypes _activeMissionType = NavalStorylineData.NavalStorylineSetPieceBattleMissionTypes.None;

		// Token: 0x040004EC RID: 1260
		private bool _isNavalStorylineCanceled;

		// Token: 0x040004ED RID: 1261
		private TroopRoster _troops = TroopRoster.CreateDummyTroopRoster();

		// Token: 0x040004EE RID: 1262
		private TroopRoster _prisoners = TroopRoster.CreateDummyTroopRoster();

		// Token: 0x040004EF RID: 1263
		private List<Ship> _ships = new List<Ship>();

		// Token: 0x040004F0 RID: 1264
		private bool _inquiryFired;

		// Token: 0x040004F1 RID: 1265
		private AnchorPoint _cachedAnchor;

		// Token: 0x040004F2 RID: 1266
		private NavalStorylineData.NavalStorylineStage _lastCompletedStorylineStage = NavalStorylineData.NavalStorylineStage.None;

		// Token: 0x040004F3 RID: 1267
		private bool _isFirstReturnToOstican = true;

		// Token: 0x040004F4 RID: 1268
		private bool _isTutorialSkipped;

		// Token: 0x040004F5 RID: 1269
		private CampaignTime _sisterReturnTime = CampaignTime.Zero;

		// Token: 0x040004F6 RID: 1270
		private bool _removeCrimeHandler;

		// Token: 0x040004F7 RID: 1271
		private int _foodStage = 1;

		// Token: 0x040004F8 RID: 1272
		private NavalStorylineData.NavalStorylineCheckpoint _lastSavedCheckpoint;
	}
}
