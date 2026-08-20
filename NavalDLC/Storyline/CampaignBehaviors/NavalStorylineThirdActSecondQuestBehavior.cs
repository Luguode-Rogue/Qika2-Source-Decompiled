using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x0200007A RID: 122
	public class NavalStorylineThirdActSecondQuestBehavior : CampaignBehaviorBase
	{
		// Token: 0x060008BC RID: 2236 RVA: 0x0003D604 File Offset: 0x0003B804
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
				NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action<NavalStorylineData.StorylineCancelDetail>(this.OnNavalStorylineCanceled));
			}
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0003D63B File Offset: 0x0003B83B
		private void OnNavalStorylineCanceled(NavalStorylineData.StorylineCancelDetail detail)
		{
			CampaignEventDispatcher.Instance.RemoveListeners(this);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0003D648 File Offset: 0x0003B848
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddGameMenus(starter);
			this.AddDialogs(starter);
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0003D658 File Offset: 0x0003B858
		private void AddGameMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenu("naval_storyline_act_3_quest_2_conversation_menu", string.Empty, new OnInitDelegate(this.naval_storyline_act_3_quest_2_conversation_menu_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0003D679 File Offset: 0x0003B879
		private void naval_storyline_act_3_quest_2_conversation_menu_on_init(MenuCallbackArgs args)
		{
			if (this._isQuestAcceptedThroughMission && Mission.Current == null)
			{
				this.StartQuest();
				this._isQuestAcceptedThroughMission = false;
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0003D698 File Offset: 0x0003B898
		private void AddDialogs(CampaignGameStarter starter)
		{
			TextObject textObject = new TextObject("{=TlgUi5Sh}[if:convo_merry][ib:confident2]{PLAYER.NAME}... Word spreads fast among sailors. We seem to have made a bit of a name for ourselves with that victory off of Hvalvik. I have someone for you to meet.", null);
			textObject.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, false);
			TextObject npcText = new TextObject("{=AGY68GQE}[ib:confident][if:convo_approving]So… You are the captain who thrashed those so-called Sea Hounds up north. I have a proposal that I hope would be of interest.", null);
			TextObject textObject2 = new TextObject("{=pUZTxrEy}[ib:closed]I am Lahar, of Quyaz, on the Jade Sea. I am here because one of the great families of our city has been having some troubles. The head of one branch, the lady Fahda, has quarreled over her inheritance with her uncles. The elders of the town backed the uncles, so she took to the sea with her retainers and vowed to ravage their shipping.", null);
			textObject2.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest2TargetSettlement.EncyclopediaLinkWithName);
			TextObject text = new TextObject("{=MM0mXw6o}How formidable a foe is this Fahda?", null);
			TextObject textObject3 = new TextObject("{=x3EgmkF8}[if:convo_pondering]The lady is good at her craft. Fahda has been sailing since she was a child. She always wears a sailor’s cap, and underneath she is as bald as an egg. She persuaded her late father to take her to sea, so the story goes, by cutting off all of her long shining hair lest it catch in the rigging. She has taken several Quyazi ships, and I would be reluctant to fight her alone.", null);
			textObject3.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.Act3Quest2TargetSettlement.EncyclopediaLinkWithName);
			TextObject text2 = new TextObject("{=s7CSGwZ5}What does this have to do with our quarrel with the Sea Hounds?", null);
			TextObject npcText2 = new TextObject("{=JBOE2x1a}[ib:demure][if:convo_evil_smile]The lady Fahda has reportedly joined up with these Sea Hounds, as pirates often band together. She has been prowling about the Gulf of Charas, taking Quyazi vessels. You wish to continue hunting Sea Hounds, do you not? Those would be good waters in which to hunt, and if you are going there, I would like to come with you and lend my assistance.", null);
			TextObject npcText3 = new TextObject("{=pUZPt8Po}[ib:closed][if:convo_thinking]Fahda also traffics in captives with the Sea Hounds. She may have bought or held your sister at some point, or if not, at least she may be able to tell us more about the Sea Hounds' trade in slaves.", null);
			TextObject text3 = new TextObject("{=TUmPKK8P}Lahar - what will we gain by helping you catch her?", null);
			TextObject npcText4 = new TextObject("{=fbKlKR0v}If you wish to weaken these Sea Hounds, you may want to strike at their allies first. And of course the elders of Quyaz will be most happy to pay a handsome reward, of which you and Gunnar would receive your fair share.", null);
			TextObject text4 = new TextObject("{=jo3s90PF}What will you bring on our hunt?", null);
			TextObject npcText5 = new TextObject("{=w9ar5Ldc}[ib:hip][if:convo_approving]I have my loyal crew and a swift liburna, outfitted with a ram, which I think you might put to good purpose. It would be especially useful if we encounter any slow but powerful ships that would be costly to take by boarding.", null);
			TextObject text5 = new TextObject("{=jSaUTBbW}I am ready to set out.", null);
			TextObject text6 = new TextObject("{=ZUAvYPpg}That sounds promising, but I am not yet ready to depart.", null);
			TextObject npcText6 = new TextObject("{=8T2uf1ay}Can I tell Lahar that we are ready to sail? The tide and winds are with us, and it would be a pity if someone else were to hunt down Fahda and claim the bounty.", null);
			TextObject text7 = new TextObject("{=hcm7PZLK}Order the men to their ships. We sail at once.", null);
			TextObject text8 = new TextObject("{=vxLowgvR}I am not quite ready. Let us pray that the good winds last a little longer.", null);
			TextObject npcText7 = new TextObject("{=OSZozYIR}Talk with Gunnar when you're ready to depart.", null);
			string text9;
			string text10;
			string text11;
			string text12;
			string text13;
			string text14;
			string text15;
			DialogFlow dialogFlow = DialogFlow.CreateDialogFlow("start", 1200).GenerateToken(out text9).GenerateToken(out text10).GenerateToken(out text11).GenerateToken(out text12).GenerateToken(out text13).GenerateToken(out text14).GenerateToken(out text15).NpcLine(textObject, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).Condition(new ConversationSentence.OnConditionDelegate(this.MultiAgentConversationCondition)).NpcLine(npcText, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(textObject2, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text9).BeginPlayerOptions(text9, false).PlayerOption(text, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject3, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text11).PlayerOption(text2, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(npcText2, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text10).EndPlayerOptions().BeginPlayerOptions(text10, false).PlayerOption(text, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(textObject3, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(npcText3, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text12).EndPlayerOptions().BeginPlayerOptions(text11, false).PlayerOption(text2, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(npcText2, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).NpcLine(npcText3, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text12).EndPlayerOptions().BeginPlayerOptions(text12, false).PlayerOption(text3, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(npcText4, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text14).PlayerOption(text4, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(npcText5, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text13).EndPlayerOptions().BeginPlayerOptions(text13, false).PlayerOption(text3, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(npcText4, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text15).EndPlayerOptions().BeginPlayerOptions(text14, false).PlayerOption(text4, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), null, null).NpcLine(npcText5, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).GotoDialogState(text15).EndPlayerOptions().BeginPlayerOptions(text15, false).PlayerOption(text5, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), null, null).Consequence(delegate
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += delegate()
				{
					NavalStorylineData.OnPlayerAcceptsQuest(new Action(this.QuestAccepted), new Action(NavalStorylineData.OnPlayerPostponedQuestStart));
				};
			}).CloseDialog().PlayerOption(text6, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), null, null).Consequence(delegate
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += NavalStorylineData.OnPlayerPostponedQuestStart;
			}).CloseDialog().PlayerOption("{=aEKNUI45}This war on the Sea Hounds is too risky. There must be another way to get my sister back.", null, null, null).GotoDialogState("gunnar_ransom_sister").EndPlayerOptions();
			DialogFlow dialogFlow2 = DialogFlow.CreateDialogFlow("start", 1200).NpcLine(npcText6, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), null, null, null).Condition(() => NavalStorylineData.Lahar.HasMet && this.IsAct3Quest2ReadyToStart(NavalStorylineData.Gunnar)).BeginPlayerOptions(null, false).PlayerOption(text7, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), null, null).Consequence(delegate
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += delegate()
				{
					NavalStorylineData.OnPlayerAcceptsQuest(new Action(this.QuestAccepted), new Action(NavalStorylineData.OnPlayerPostponedQuestStart));
				};
			}).CloseDialog().PlayerOption(text8, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsGunnar), null, null).Consequence(delegate
			{
				Campaign.Current.ConversationManager.ConversationEndOneShot += NavalStorylineData.OnPlayerPostponedQuestStart;
			}).CloseDialog().PlayerOption("{=aEKNUI45}This war on the Sea Hounds is too risky. There must be another way to get my sister back.", null, null, null).GotoDialogState("gunnar_ransom_sister").EndPlayerOptions();
			DialogFlow dialogFlow3 = DialogFlow.CreateDialogFlow("start", 1200).NpcLine(npcText7, new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsLahar), new ConversationSentence.OnMultipleConversationConsequenceDelegate(this.IsMainHero), null, null).Condition(() => NavalStorylineData.Lahar.HasMet && this.IsAct3Quest2ReadyToStart(NavalStorylineData.Lahar)).CloseDialog();
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow, null);
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow2, null);
			Campaign.Current.ConversationManager.AddDialogFlow(dialogFlow3, null);
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0003DCC8 File Offset: 0x0003BEC8
		private bool MultiAgentConversationCondition()
		{
			StringHelpers.SetCharacterProperties("PLAYER", CharacterObject.PlayerCharacter, null, false);
			if (this.IsAct3Quest2ReadyToStart(NavalStorylineData.Gunnar) && Mission.Current != null && !NavalStorylineData.Lahar.HasMet)
			{
				NavalStorylineData.Lahar.SetHasMet();
				Agent agent = null;
				foreach (Agent agent2 in Mission.Current.GetNearbyAgents(Agent.Main.Position.AsVec2, 100f, new MBList<Agent>()))
				{
					if (agent2.Character == NavalStorylineData.Gunnar.CharacterObject)
					{
						agent = agent2;
						break;
					}
				}
				if (agent != null)
				{
					Agent agent3 = this.SpawnLahar(agent);
					agent3.SetLookAgent(Agent.Main);
					Campaign.Current.ConversationManager.AddConversationAgents(new List<Agent>
					{
						agent3
					}, true);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0003DDCC File Offset: 0x0003BFCC
		private bool IsAct3Quest2ReadyToStart(Hero conversationHero)
		{
			return NavalStorylineData.IsStorylineActivationPossible() && NavalStorylineData.HasCompletedLast(NavalStorylineData.NavalStorylineStage.Act3Quest1) && Hero.OneToOneConversationHero == conversationHero && Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SailToTheGulfOfCharasQuest)) && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(HuntDownTheEmiraAlFahdaAndTheCorsairsQuest));
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0003DE35 File Offset: 0x0003C035
		private bool IsGunnar(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Gunnar.CharacterObject;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0003DE49 File Offset: 0x0003C049
		private bool IsLahar(IAgent agent)
		{
			return agent.Character == NavalStorylineData.Lahar.CharacterObject;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0003DE5D File Offset: 0x0003C05D
		private bool IsMainHero(IAgent agent)
		{
			return agent.Character == CharacterObject.PlayerCharacter;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0003DE6C File Offset: 0x0003C06C
		private Agent SpawnLahar(Agent gunnar)
		{
			AgentBuildData agentBuildData = new AgentBuildData(NavalStorylineData.Lahar.CharacterObject);
			agentBuildData.TroopOrigin(new SimpleAgentOrigin(agentBuildData.AgentCharacter, -1, null, default(UniqueTroopDescriptor)));
			Vec3 v = gunnar.Position - Agent.Main.Position;
			v.RotateAboutZ(0.34906584f);
			v += Agent.Main.Position;
			int num = 250;
			for (;;)
			{
				Mission mission = Mission.Current;
				UIntPtr? uintPtr;
				if (mission == null)
				{
					uintPtr = null;
				}
				else
				{
					Scene scene = mission.Scene;
					uintPtr = ((scene != null) ? new UIntPtr?(scene.GetNavigationMeshForPosition(v)) : null);
				}
				UIntPtr? uintPtr2 = uintPtr;
				UIntPtr zero = UIntPtr.Zero;
				if (uintPtr2 == null || (uintPtr2 != null && !(uintPtr2.GetValueOrDefault() == zero)) || num == 0)
				{
					break;
				}
				if (MBRandom.RandomFloat > 0.5f)
				{
					v.RotateAboutZ(0.017453292f * (float)MBRandom.RandomInt(20, 45));
				}
				else
				{
					v.RotateAboutZ(0.017453292f * (float)MBRandom.RandomInt(-45, -20));
				}
				num--;
			}
			if (num == 0)
			{
				Debug.FailedAssert("Couldn't find a valid position for Lahar around Gunnar", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\CampaignBehaviors\\NavalStorylineThirdActSecondQuestBehavior.cs", "SpawnLahar", 284);
				v = Mission.Current.GetRandomPositionAroundPoint(gunnar.Position, 1f, 3f, true);
			}
			agentBuildData.InitialPosition(v);
			AgentBuildData agentBuildData2 = agentBuildData;
			Vec2 vec = Agent.Main.LookDirection.AsVec2;
			vec = -vec.Normalized();
			agentBuildData2.InitialDirection(vec);
			agentBuildData.NoHorses(true);
			agentBuildData.CivilianEquipment(true);
			return Mission.Current.SpawnAgent(agentBuildData, false, null, null);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0003E019 File Offset: 0x0003C219
		private void QuestAccepted()
		{
			this._isQuestAcceptedThroughMission = true;
			GameMenu.ActivateGameMenu("naval_storyline_act_3_quest_2_conversation_menu");
			Mission.Current.EndMission();
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0003E038 File Offset: 0x0003C238
		private void StartQuest()
		{
			if (!Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SailToTheGulfOfCharasQuest)))
			{
				CampaignVec2 campaignVec = new CampaignVec2(new Vec2(194.4578f, 359.8387f), false);
				if (!NavigationHelper.IsPositionValidForNavigationType(campaignVec, MobileParty.NavigationType.Naval))
				{
					campaignVec = NavigationHelper.FindReachablePointAroundPosition(campaignVec, MobileParty.NavigationType.Naval, 10f, 0f, false);
				}
				new SailToTheGulfOfCharasQuest("naval_storyline_act3_quest2_1", NavalStorylineData.Gunnar, campaignVec).StartQuest();
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0003E0A8 File Offset: 0x0003C2A8
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000511 RID: 1297
		private const string _questConversationMenuId = "naval_storyline_act_3_quest_2_conversation_menu";

		// Token: 0x04000512 RID: 1298
		private bool _isQuestAcceptedThroughMission;
	}
}
