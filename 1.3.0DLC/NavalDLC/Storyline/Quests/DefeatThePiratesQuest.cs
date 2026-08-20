using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000036 RID: 54
	public class DefeatThePiratesQuest : NavalStorylineQuestBase
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00018362 File Offset: 0x00016562
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act2;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000345 RID: 837 RVA: 0x00018365 File Offset: 0x00016565
		public override bool WillProgressStoryline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00018368 File Offset: 0x00016568
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act_2_main_party_template";
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0001836F File Offset: 0x0001656F
		public int PirateTroopCount
		{
			get
			{
				return this._pirateTemplate.Stacks.Sum((PartyTemplateStack t) => t.MaxValue);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000348 RID: 840 RVA: 0x000183A0 File Offset: 0x000165A0
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=wKBtraSp}Defeat the Sea Hounds", null);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000183AD File Offset: 0x000165AD
		public DefeatThePiratesQuest(string questId, Hero questGiver) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._pirateTemplate = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act_2_sea_hounds_template");
			base.AddLog(this._descriptionLogText, false);
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600034A RID: 842 RVA: 0x000183E5 File Offset: 0x000165E5
		private TextObject _descriptionLogText
		{
			get
			{
				return new TextObject("{=VWK3jIqG}Defeat the two Sea Hound vessels that are lying in wait outside of Ostican.", null);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x000183F4 File Offset: 0x000165F4
		protected override void SetDialogs()
		{
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=NW5vE1xa}That's one Sea Hound defeated, but the other can't be too far away. We've captured a second ship, though. It's a snekkja - it should be quick and nimble. How about you cross over and take the helm? I'll keep command of our old knarr.", null, null, null, null).Condition(delegate
			{
				Mission mission = Mission.Current;
				PirateBattleMissionController pirateBattleMissionController = (mission != null) ? mission.GetMissionBehavior<PirateBattleMissionController>() : null;
				return Hero.OneToOneConversationHero == NavalStorylineData.Gunnar && pirateBattleMissionController != null && pirateBattleMissionController.IsFirstShipCleared;
			}).BeginPlayerOptions(null, false).PlayerOption("{=alDwmQtB}I'll go do that.", null, null, null).Consequence(delegate
			{
				PirateBattleMissionController missionBehavior = Mission.Current.GetMissionBehavior<PirateBattleMissionController>();
				Campaign.Current.ConversationManager.ConversationEndOneShot += missionBehavior.OnPlayerSelectedSecondShipToCommand;
			}).NpcLine("{=qauwgx3r}[if:convo_huge_smile][ib:hip]Splendid. Let's go chase down that second Sea Hound.", null, null, null, null).CloseDialog().PlayerOption("{=cnjTiMmv}Very good. I'll keep command of our old knarr. You captain this agile snekkja.", null, null, null).Consequence(delegate
			{
				PirateBattleMissionController missionBehavior = Mission.Current.GetMissionBehavior<PirateBattleMissionController>();
				Campaign.Current.ConversationManager.ConversationEndOneShot += missionBehavior.OnPlayerSelectedFirstShipToCommand;
			}).NpcLine("{=qauwgx3r}[if:convo_huge_smile][ib:hip]Splendid. Let's go chase down that second Sea Hound.", null, null, null, null).CloseDialog().EndPlayerOptions().CloseDialog(), this);
			string outputToken = "";
			Campaign.Current.ConversationManager.AddDialogFlow(DialogFlow.CreateDialogFlow("start", 1200).NpcLine("{=dF7jeK5a}[ib:weary][if:convo_beaten]I'm new at this, my {?PLAYER.GENDER}lady{?}lord{\\?}! I'm just a farmer who fell on hard times. I signed on with this ship in Varcheg a month ago. They told me we'd be trading grain and ivory across the Byalic. I didn't know we'd be attacking honest folk like yourselves!", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).Condition(delegate
			{
				StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, null, false);
				CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
				MobileParty pirateParty = this._pirateParty;
				return oneToOneConversationCharacter == ConversationHelper.GetConversationCharacterPartyLeader((pirateParty != null) ? pirateParty.Party : null);
			}).Consequence(delegate
			{
				AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Gunnar.CharacterObject);
				agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
				Vec3 globalPosition = Mission.Current.Scene.FindEntityWithName("free_infantry_spawn_point_0").GlobalPosition;
				agentBuildData.InitialPosition(globalPosition);
				AgentBuildData agentBuildData2 = agentBuildData;
				Vec2 vec = Agent.Main.LookDirection.AsVec2;
				vec = vec.Normalized();
				agentBuildData2.InitialDirection(vec);
				if (Mission.Current != null)
				{
					Agent item = Mission.Current.SpawnAgent(agentBuildData, false, null, null);
					Campaign.Current.ConversationManager.AddConversationAgents(new List<IAgent>
					{
						item
					}, true);
				}
			}).NpcLine("{=GsPj9ptT}[if:convo_nervous2]Listen - these Sea Hounds are trolls and demons, not men! I want no part of this any more! Spare me, and I promise I'll go back to my old life.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).BeginPlayerOptions(null, false).PlayerOption("{=LBoq4sXI}Tell me the truth, and I'll let you live.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, outputToken).PlayerOption("{=wTEbf3gc}I am looking for my sister. Let me know how to find her, and we will spare your life.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, outputToken).EndPlayerOptions().GenerateToken(out outputToken).NpcLine("{=Q3bpobtL}[if:convo_nervous]We purchased some slaves from some bandits in Ostican. We were planning on selling them onward to another buyer further south along the coast. Perhaps your sister was one of them? Will you spare me?", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, null, null).NpcLine("{=b1saAIdA}[ib:hip]Are you really a farmer, now? Callouses such as those on your hands are made by oars, not ploughs. And I see a scar on your sword-arm that doesn't look like it came from the kick of a mule. Indeed, I might even recall your name. Hralgar Eel-Nose, is it not?", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, null).NpcLine("{=tiHQafDb}[if:convo_predatory][ib:aggressive]Gunnar of Langshofn… Three of your old shipmates have we visited while reeving. One died well. The others… It's said that your people are mean and stingy hosts, but those two gave us some fine entertainment.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), null, null).NpcLine("{=yhEKOBfT}[ib:warrior]As for you, friend of Gunnar... I told you where to seek your sister. Best rescue her quick, or she may take a liking to one of our brave lads and give you a litter of Sea Puppies. So there you have it… I fulfilled my end of the bargain. Put me ashore.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).BeginPlayerOptions(null, false).PlayerOption("{=00iNZpwG}You lied. The bargain is void. Gunnar, do what you will with him.", null, null, null).Consequence(delegate
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnOption1Chosen;
			}).CloseDialog().PlayerOption("{=RSBjrwHG}We will spare your life, but the sea may have other plans for you. Over the side you go.", new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsPirate), null, null).Consequence(delegate
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnOption2Chosen;
			}).CloseDialog().PlayerOption("{=KfQHGUID}I keep my bargains, however loathsome they may be. We shall put you ashore.", null, null, null).Consequence(delegate
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += this.OnOption3Chosen;
			}).CloseDialog().EndPlayerOptions().CloseDialog(), this);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000186DC File Offset: 0x000168DC
		private void AddGameMenus()
		{
			base.AddGameMenu("quest3_retry_menu", new TextObject("{=etH1IHNZ}You manage to put some distance between you and your enemies, and you have a moment to consider how to proceed.", null), new OnInitDelegate(this.retry_menu_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None);
			base.AddGameMenuOption("quest3_retry_menu", "try_again_option", new TextObject("{=YHMDy3lQ}Try again", null), new GameMenuOption.OnConditionDelegate(this.retry_menu_try_again_on_condition), new GameMenuOption.OnConsequenceDelegate(this.retry_menu_try_again_on_consequence), false, -1);
			base.AddGameMenuOption("quest3_retry_menu", "leave_option", new TextObject("{=3sRdGQou}Leave", null), new GameMenuOption.OnConditionDelegate(this.leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.leave_on_consequence), true, -1);
			base.AddGameMenu("quest3_encounter_menu", new TextObject("{=Mv2qMTmx}As you sail out of Ostican harbor you spot a single ship, anchored just offshore. As soon as it sights you it runs out its oars and steers to intercept your course. It is not waiting for its partner, and is probably not expecting you to put up much of a fight.", null), new OnInitDelegate(this.encounter_menu_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None);
			base.AddGameMenuOption("quest3_encounter_menu", "fight_option", new TextObject("{=Ky03jg94}Fight", null), new GameMenuOption.OnConditionDelegate(this.encounter_menu_attack_on_condition), new GameMenuOption.OnConsequenceDelegate(this.encounter_menu_attack_on_consequence), false, -1);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000187D0 File Offset: 0x000169D0
		private bool retry_menu_try_again_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
			return this._battleFinished && !this._battleWon;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000187ED File Offset: 0x000169ED
		private void retry_menu_try_again_on_consequence(MenuCallbackArgs args)
		{
			this.OnRetry();
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000187F5 File Offset: 0x000169F5
		private bool leave_on_condition(MenuCallbackArgs args)
		{
			args.Tooltip = new TextObject("{=wmTjX28f}This will exit story mode and return you to the Sandbox. You can continue the storyline later by talking to Gunnar in the port again.", null);
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return true;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00018811 File Offset: 0x00016A11
		private void leave_on_consequence(MenuCallbackArgs args)
		{
			base.CompleteQuestWithCancel(null);
			NavalStorylineData.DeactivateNavalStoryline();
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0001881F File Offset: 0x00016A1F
		private void retry_menu_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
			if (this._battleFinished && this._battleWon)
			{
				this.OnPlayerWon();
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00018847 File Offset: 0x00016A47
		private void encounter_menu_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
			NavalStorylineData.OnCheckpointReached(NavalStorylineData.NavalStorylineCheckpoint.Act2EncounterMenu);
			MobileParty.MainParty.SetMoveModeHold();
			MobileParty pirateParty = this._pirateParty;
			if (pirateParty == null)
			{
				return;
			}
			pirateParty.SetMoveModeHold();
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00018879 File Offset: 0x00016A79
		private bool encounter_menu_attack_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
			return true;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00018884 File Offset: 0x00016A84
		private void encounter_menu_attack_on_consequence(MenuCallbackArgs args)
		{
			this.StartBattle();
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0001888C File Offset: 0x00016A8C
		private bool IsGunnar(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Gunnar.CharacterObject;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000188A0 File Offset: 0x00016AA0
		private bool IsPirate(IAgent agent)
		{
			return agent.Character.StringId == "sea_hounds";
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000188B7 File Offset: 0x00016AB7
		private bool IsMainHero(IAgent agent)
		{
			return agent.Character == CharacterObject.PlayerCharacter;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000188C6 File Offset: 0x00016AC6
		private void OnOption1Chosen()
		{
			GainRenownAction.Apply(Hero.MainHero, 10f, false);
			TraitLevelingHelper.OnIssueSolvedThroughQuest(Hero.MainHero, DefaultTraits.Honor, -5);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x06000359 RID: 857 RVA: 0x000188EF File Offset: 0x00016AEF
		private void OnOption2Chosen()
		{
			GainRenownAction.Apply(Hero.MainHero, 5f, false);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00018907 File Offset: 0x00016B07
		private void OnOption3Chosen()
		{
			TraitLevelingHelper.OnIssueSolvedThroughQuest(Hero.MainHero, DefaultTraits.Honor, 20);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00018920 File Offset: 0x00016B20
		protected override void InitializeQuestOnGameLoadInternal()
		{
			this._pirateTemplate = Campaign.Current.ObjectManager.GetObject<PartyTemplateObject>("storyline_act_2_sea_hounds_template");
			this.AddGameMenus();
			this.SetDialogs();
			if (MobileParty.MainParty.IsActive)
			{
				NavalDLCHelpers.SetCustomSailPatternOfPartyShips(MobileParty.MainParty, "generated_square__h4_09");
			}
			if (this._pirateParty != null && this._pirateParty.IsActive)
			{
				NavalDLCHelpers.SetCustomSailPatternOfPartyShips(this._pirateParty, "generated_square_l1_h4_10");
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00018994 File Offset: 0x00016B94
		protected override void OnStartQuestInternal()
		{
			this.SetDialogs();
			this.AddGameMenus();
			this.SpawnPirates(NavalStorylineData.HomeSettlement);
			MobileParty.MainParty.IgnoreByOtherPartiesTill(base.QuestDueTime);
			NavalDLCHelpers.SetCustomSailPatternOfPartyShips(MobileParty.MainParty, "generated_square__h4_09");
			NavalDLCHelpers.AddUpgradePiecesToPartyShips(MobileParty.MainParty, DefeatThePiratesQuest.PlayerShipUpgradePieces, null);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000189E8 File Offset: 0x00016BE8
		protected override void HourlyTick()
		{
			if (this._pirateParty != null && MobileParty.MainParty.Position.DistanceSquared(this._pirateParty.Position) <= Campaign.Current.Models.EncounterModel.GetEncounterJoiningRadius * Campaign.Current.Models.EncounterModel.GetEncounterJoiningRadius * 1.5f)
			{
				GameMenu.ActivateGameMenu("quest3_encounter_menu");
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00018A58 File Offset: 0x00016C58
		private void StartBattle()
		{
			foreach (Ship ship in this._pirateParty.Ships)
			{
				ship.IsInvulnerable = false;
			}
			PlayerEncounter.RestartPlayerEncounter(PartyBase.MainParty, this._pirateParty.Party, false, false);
			PlayerEncounter.StartBattle();
			GameMenu.ActivateGameMenu("quest3_retry_menu");
			this.OpenPirateBattleMission();
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00018ADC File Offset: 0x00016CDC
		private void OpenPirateBattleMission()
		{
			MissionInitializerRecord navalMissionInitializerTemplate = NavalStorylineData.GetNavalMissionInitializerTemplate("naval_storyline_act_2_tutorial");
			navalMissionInitializerTemplate.PlayingInCampaignMode = true;
			navalMissionInitializerTemplate.AtmosphereOnCampaign = Campaign.Current.Models.MapWeatherModel.GetAtmosphereModel(MobileParty.MainParty.Position);
			NavalMissions.OpenNavalStorylinePirateBattleMission(navalMissionInitializerTemplate, this._pirateParty, this.PirateTroopCount);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00018B34 File Offset: 0x00016D34
		protected override void RegisterEventsInternal()
		{
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, new Action<MobileParty, Settlement>(this.OnSettlementLeft));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00018B88 File Offset: 0x00016D88
		private void OnSettlementLeft(MobileParty party, Settlement settlement)
		{
			if (party == MobileParty.MainParty && this._pirateParty != null)
			{
				this._pirateParty.Ai.SetDoNotMakeNewDecisions(false);
				this._pirateParty.SetMoveEngageParty(MobileParty.MainParty, MobileParty.NavigationType.Naval);
				this._pirateParty.Ai.SetDoNotMakeNewDecisions(true);
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00018BD8 File Offset: 0x00016DD8
		private void OnMissionEnded(IMission mission)
		{
			if (PlayerEncounter.Current != null)
			{
				PartyBase encounteredParty = PlayerEncounter.EncounteredParty;
				MobileParty pirateParty = this._pirateParty;
				if (encounteredParty == ((pirateParty != null) ? pirateParty.Party : null))
				{
					this._battleFinished = true;
					this._battleWon = false;
					if (PlayerEncounter.Battle != null && PlayerEncounter.BattleState == BattleState.DefenderVictory)
					{
						this._battleWon = true;
					}
					Hero.MainHero.Heal(Hero.MainHero.MaxHitPoints, false);
				}
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00018C40 File Offset: 0x00016E40
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (party == MobileParty.MainParty && this._pirateParty != null)
			{
				this._pirateParty.Ai.SetDoNotMakeNewDecisions(false);
				this._pirateParty.SetMovePatrolAroundPoint(settlement.PortPosition, MobileParty.NavigationType.Naval);
				this._pirateParty.Ai.SetDoNotMakeNewDecisions(true);
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00018C94 File Offset: 0x00016E94
		protected override void OnFinalizeInternal()
		{
			if (PlayerEncounter.Battle != null && PlayerEncounter.Battle.InvolvedParties.Contains(this._pirateParty.Party))
			{
				PlayerEncounter.Finish(true);
			}
			if (this._pirateParty != null)
			{
				if (this._pirateParty.IsActive)
				{
					this._pirateParty.Ai.DisableAi();
					DestroyPartyAction.Apply(null, this._pirateParty);
				}
				this._pirateParty = null;
			}
			MobileParty.MainParty.IgnoreByOtherPartiesTill(CampaignTime.Now);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00018D11 File Offset: 0x00016F11
		protected override void OnCompleteWithSuccessInternal()
		{
			NavalStorylineData.OnCheckpointReached(NavalStorylineData.NavalStorylineCheckpoint.Act2Finalized);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00018D19 File Offset: 0x00016F19
		private void OnPlayerWon()
		{
			this.StartConversationWithPirate();
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00018D24 File Offset: 0x00016F24
		private void StartConversationWithPirate()
		{
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("sea_hounds");
			this._pirateParty.Party.AddElementToMemberRoster(@object, 1, false);
			CharacterObject conversationCharacterPartyLeader = ConversationHelper.GetConversationCharacterPartyLeader(this._pirateParty.Party);
			ConversationCharacterData playerCharacterData = new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, false, false, false, false, true);
			ConversationCharacterData conversationPartnerData = new ConversationCharacterData(conversationCharacterPartyLeader, this._pirateParty.Party, true, false, false, false, false, true);
			CampaignMission.OpenConversationMission(playerCharacterData, conversationPartnerData, "conversation_scene_sea_multi_agent", "", true);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00018DAB File Offset: 0x00016FAB
		private void OnRetry()
		{
			this.RefreshPiratePartyForces();
			this._battleFinished = false;
			this._battleWon = false;
			this.OpenPirateBattleMission();
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00018DC8 File Offset: 0x00016FC8
		private void SpawnPirates(Settlement settlement)
		{
			Clan clan = Clan.All.FirstOrDefault((Clan t) => t.StringId == "northern_pirates");
			CampaignVec2 position = NavigationHelper.FindReachablePointAroundPosition(settlement.PortPosition, MobileParty.NavigationType.Naval, 20f, 10f, false);
			TextObject textObject = new TextObject("{=SKC3FeGR}Sea Hounds", null);
			this._pirateParty = CustomPartyComponent.CreateCustomPartyWithPartyTemplate(position, 0.5f, SettlementHelper.FindRandomHideout((Settlement t) => t.IsHideout), textObject, clan, this._pirateTemplate, NavalStorylineData.Purig, "", "", 0f, false);
			this._pirateParty.Party.SetCustomName(textObject);
			this._pirateParty.InitializeMobilePartyAtPosition(position);
			this._pirateParty.SetLandNavigationAccess(false);
			this._pirateParty.Party.SetVisualAsDirty();
			this._pirateParty.ActualClan = clan;
			this._pirateParty.SetPartyUsedByQuest(true);
			this._pirateParty.Party.SetCustomBanner(NavalStorylineData.CorsairBanner);
			(this._pirateParty.PartyComponent as CustomPartyComponent).SetBaseSpeed(2.5f);
			this._pirateParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
			this._pirateParty.SetMoveEngageParty(MobileParty.MainParty, MobileParty.NavigationType.Naval);
			this._pirateParty.Ai.SetDoNotMakeNewDecisions(true);
			NavalDLCHelpers.AddUpgradePiecesToPartyShips(this._pirateParty, DefeatThePiratesQuest.PirateShipUpgradePieces, null);
			NavalDLCHelpers.SetCustomSailPatternOfPartyShips(this._pirateParty, "generated_square_l1_h4_10");
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00018F48 File Offset: 0x00017148
		private void RefreshPiratePartyForces()
		{
			this._pirateParty.MemberRoster.Clear();
			CharacterObject @object = Campaign.Current.ObjectManager.GetObject<CharacterObject>("sea_hounds");
			this._pirateParty.AddElementToMemberRoster(@object, this.PirateTroopCount * 2, false);
			foreach (Ship ship in this._pirateParty.Ships.ToList<Ship>())
			{
				ship.Owner = null;
			}
			foreach (ShipTemplateStack shipTemplateStack in this._pirateTemplate.ShipHulls)
			{
				Ship ship2 = new Ship(shipTemplateStack.ShipHull);
				ship2.Owner = this._pirateParty.Party;
				ship2.IsInvulnerable = true;
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00019040 File Offset: 0x00017240
		public bool IsPiratePartyVisible()
		{
			return this._pirateParty != null && this._pirateParty.IsActive && this._pirateParty.IsVisible;
		}

		// Token: 0x0400020A RID: 522
		private const string EncounterMenuId = "quest3_encounter_menu";

		// Token: 0x0400020B RID: 523
		private const string RetryMenuId = "quest3_retry_menu";

		// Token: 0x0400020C RID: 524
		private const string PiratePartyTemplateStringId = "storyline_act_2_sea_hounds_template";

		// Token: 0x0400020D RID: 525
		private const string PirateConversationCharacterId = "sea_hounds";

		// Token: 0x0400020E RID: 526
		public const string PlayerPartySailPatternId = "generated_square__h4_09";

		// Token: 0x0400020F RID: 527
		public const string PiratePartySailPatternId = "generated_square_l1_h4_10";

		// Token: 0x04000210 RID: 528
		private static readonly Dictionary<string, string> PlayerShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000211 RID: 529
		private static readonly Dictionary<string, string> PirateShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000212 RID: 530
		[SaveableField(1)]
		private MobileParty _pirateParty;

		// Token: 0x04000213 RID: 531
		[SaveableField(2)]
		private bool _battleWon;

		// Token: 0x04000214 RID: 532
		[SaveableField(3)]
		private bool _battleFinished;

		// Token: 0x04000215 RID: 533
		private PartyTemplateObject _pirateTemplate;
	}
}
