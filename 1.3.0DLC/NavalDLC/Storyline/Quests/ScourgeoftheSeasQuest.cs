using System;
using NavalDLC.Storyline.CampaignBehaviors;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x0200003F RID: 63
	public class ScourgeoftheSeasQuest : QuestBase
	{
		// Token: 0x06000466 RID: 1126 RVA: 0x0001DF29 File Offset: 0x0001C129
		public ScourgeoftheSeasQuest() : base("scourge_of_the_seas", NavalStorylineData.Gunnar, CampaignTime.Never, 0)
		{
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0001DF41 File Offset: 0x0001C141
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=1EJ1kav2}Scourge of the Seas", null);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0001DF4E File Offset: 0x0001C14E
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0001DF51 File Offset: 0x0001C151
		public override string SpecialQuestType
		{
			get
			{
				return "NavalStoryline";
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001DF58 File Offset: 0x0001C158
		protected override void OnStartQuest()
		{
			if (NavalStorylineData.IsTutorialSkipped())
			{
				this.UpdateProgress(new TextObject("{=PMfKcz6o}You met a Nord warrior named Gunnar, helping him defeat an ambush in a back alley of Ostican. He suggested that you join forces with him to battle the Sea Hounds, a pirate confederacy, and in doing so that you might learn something about your sister. You declined, and he told you that you might find him in Ostican if you ever changed your mind.", null));
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001DF74 File Offset: 0x0001C174
		protected override void RegisterEvents()
		{
			CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, new Action<QuestBase, QuestBase.QuestCompleteDetails>(this.OnQuestCompleted));
			NavalDLCEvents.OnNavalStorylineCanceledEvent.AddNonSerializedListener(this, new Action<NavalStorylineData.StorylineCancelDetail>(this.OnStorylineCanceled));
			NavalDLCEvents.OnSisterRansomRequestedEvent.AddNonSerializedListener(this, new Action(this.OnSisterRansomRequested));
			NavalDLCEvents.OnSisterRansomedEvent.AddNonSerializedListener(this, new Action(this.OnSisterRansomed));
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001DFDD File Offset: 0x0001C1DD
		private void OnStorylineCanceled(NavalStorylineData.StorylineCancelDetail detail)
		{
			if (detail == NavalStorylineData.StorylineCancelDetail.ByRansom)
			{
				base.AddLog(new TextObject("{=lR4a9LMR}You paid the Sea Hounds a ransom for your sister, and were reunited with her. You took your leave of Gunnar. He will continue his war against them, but you are no longer part of it.", null), false);
				base.CompleteQuestWithSuccess();
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001DFFC File Offset: 0x0001C1FC
		private void OnSisterRansomed()
		{
			base.AddLog(new TextObject("{=kOZcZcaR}Gunnar has informed you that he has ransomed your sister, and is waiting for you at Ostican.", null), false);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001E011 File Offset: 0x0001C211
		private void OnSisterRansomRequested()
		{
			this.RemoveGunnarLog();
			base.AddLog(new TextObject("{=UwEzZB5K}You have asked Gunnar to contact the Sea Hounds with an offer to ransom your sister. He will send you a message when he has done so.", null), false);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001E02C File Offset: 0x0001C22C
		private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails details)
		{
			if (details == QuestBase.QuestCompleteDetails.Success)
			{
				if (quest is ReturnToBaseQuest)
				{
					switch (NavalStorylineData.GetStorylineStage())
					{
					case NavalStorylineData.NavalStorylineStage.Act1:
						this.UpdateProgress(new TextObject("{=7HVntRW9}You met a Nord warrior named Gunnar, helping him defeat an ambush in a back alley of Ostican. You decided to join forces with him to battle the Sea Hounds, a pirate confederacy, and hunt for your sister. But no sooner did you set out with him then the two of you were betrayed by his old comrade Purig, who had joined the Sea Hounds. His men were lax, however, and you were able to break out of captivity and make off with one of his ships.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act2:
						this.UpdateProgress(new TextObject("{=vcOPDZ83}Together with Gunnar's kin, you sailed forth in his longship and defeated two Sea Hound vessels lying in wait off of Ostican. You took a prisoner who revealed to you that the Sea Hounds were involved in trading slaves, giving you your first clue in the hunt for your sister.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act3Quest1:
						this.UpdateQuest1Progress();
						return;
					case NavalStorylineData.NavalStorylineStage.Act3Quest2:
						this.UpdateProgress(new TextObject("{=UrAFO5ve}Gunnar introduced you to an Aserai sea-captain named Lahar. He was pursuing one of the Sea Hounds' allies, the Emira al-Fahda, and together you set out in search of your fleet. You brought Fahda to battle in the stormy seas off Charas and took her prisoner. She told of Purig's plans to become leader of the Sea Hounds and in exchange for her life revealed to you his next target, a Sturgian silver-ship.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act3SpeakToSailors:
						this.UpdateProgress(new TextObject("{=5O51VPFJ}Acting on what you learned from Fahda, you and Gunnar sailed to the Sturgian port of Omor. There, you met another of Gunnar's old comrades, Bjolgur, a member of the Skolderbroda mercenary brotherhood. Bjolgur hoped to run the silver-ship past the Sea Hounds and enlisted you in his dangerous but effective plan to crash a fireship into their blockading fleet. In exchange, Bjolgur gave you information about a key Sea Hound ally, the imperial merchant Crusas, who he suspected would know more about your sister.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act3Quest4:
						this.UpdateProgress(new TextObject("{=Mpf7S1ED}You and Gunnar sailed to the barren Skatria islands, where you found Crusas' fleet. He had lashed his ships together into a floating fortress, but you led your fleet in to storm it and took him prisoner. Crusas revealed to you that Purig was holding your sister as a hostage, and could likely be found at his base in a northern fjord. You made plans to attack Purig, using Crusas to allay his lookouts' suspicions as you sailed in close to rescue your sister.", null));
						return;
					case NavalStorylineData.NavalStorylineStage.Act3Quest5:
						this.UpdateFinalQuestProgress();
						return;
					default:
						Debug.FailedAssert("None state is wrong.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\Quests\\ScourgeoftheSeasQuest.cs", "OnQuestCompleted", 92);
						return;
					}
				}
				else
				{
					if (quest is SpeakToGunnarAndSisterQuest)
					{
						this.UpdateOutro();
						return;
					}
					FreeTheSeaHoundsCaptivesQuest freeTheSeaHoundsCaptivesQuest;
					if ((freeTheSeaHoundsCaptivesQuest = (quest as FreeTheSeaHoundsCaptivesQuest)) != null)
					{
						this.UpdateAlternativeFinalQuestProgress(freeTheSeaHoundsCaptivesQuest.BossFightOutCome);
						this.UpdateOutro();
					}
				}
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001E11F File Offset: 0x0001C31F
		private void UpdateQuest1Progress()
		{
			if (NavalStorylineData.IsTutorialSkipped())
			{
				this.UpdateProgress(new TextObject("{=pwVjDfo1}You spoke again to Gunnar in Ostican. He told you that he had been betrayed by an old comrade, Purig, but escaped and learned more about the Sea Hounds' activities. You sailed with Gunnar and his kin to escort a Vlandian merchantman on its homeward voyage from Beinland, hoping that its rich cargo would entice the Sea Hounds into battle. You were not disappointed. Together with the merchants you defeated the attackers, dealing the Sea Hounds a heavy blow.", null));
				return;
			}
			this.UpdateProgress(new TextObject("{=HnNsNEtE}You and Gunnar offered to escort a Vlandian merchantman on its homeward voyage from Beinland, hoping that its rich cargo would entice the Sea Hounds into battle. You were not disappointed. Together with the merchants you defeated the attackers, dealing the Sea Hounds a heavy blow.", null));
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001E14B File Offset: 0x0001C34B
		private void UpdateOutro()
		{
			this.RemoveGunnarLog();
			base.AddLog(new TextObject("{=H5FJWA7W}You bid farewell to Gunnar. He returned to his home in Lagshofn, in Beinland, where hopes that some day you might visit him. Your sister, recovered from her ordeal, stands ready to join you and the rest of your clan as you continue to forge your destiny in Calradia.", null), false);
			base.CompleteQuestWithSuccess();
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001E16C File Offset: 0x0001C36C
		private void UpdateAlternativeFinalQuestProgress(Quest5SetPieceBattleMissionController.BossFightOutComeEnum outcome)
		{
			Campaign.Current.GetCampaignBehavior<NavalStorylineThirdActFifthQuestBehaviour>();
			TextObject text = TextObject.GetEmpty();
			switch (outcome)
			{
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerRefusedTheDuel:
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedTheDuelLostItAndHadPurigKilledAnyway:
				text = new TextObject("{=Y8lIANDP}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship and had your men cut him down. You ended the Sea Hounds' reign of terror, and set your sister free.", null);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedAndWonTheDuel:
				text = new TextObject("{=an8yoGf1}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship and defeated him in a duel. You ended the Sea Hounds' reign of terror, and set your sister free.", null);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerDefeatedWaitingForConversation:
				Debug.FailedAssert("Invalid case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\Quests\\ScourgeoftheSeasQuest.cs", "UpdateAlternativeFinalQuestProgress", 146);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedTheDuelLostItAndLetPurigGo:
				text = new TextObject("{=Y0H43ait}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship but spared his life after he bested you in one-to-one combat. You ended the Sea Hounds' reign of terror, and set your sister free.", null);
				break;
			}
			this.RemoveGunnarLog();
			base.AddLog(text, false);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001E1FC File Offset: 0x0001C3FC
		private void UpdateFinalQuestProgress()
		{
			NavalStorylineThirdActFifthQuestBehaviour campaignBehavior = Campaign.Current.GetCampaignBehavior<NavalStorylineThirdActFifthQuestBehaviour>();
			TextObject text = TextObject.GetEmpty();
			switch (campaignBehavior.GetBossFightOutcome())
			{
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerRefusedTheDuel:
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedTheDuelLostItAndHadPurigKilledAnyway:
				text = new TextObject("{=LxfXj7qE}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship and had your men cut him down. You ended the Sea Hounds' reign of terror, and set your sister free. Gunnar awaits you in Ostican to say his farewells.", null);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedAndWonTheDuel:
				text = new TextObject("{=8aiE63ie}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship and defeated him in a duel. You ended the Sea Hounds' reign of terror, and set your sister free. Gunnar awaits you in Ostican to say his farewells.", null);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerDefeatedWaitingForConversation:
				Debug.FailedAssert("Invalid case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\Quests\\ScourgeoftheSeasQuest.cs", "UpdateFinalQuestProgress", 175);
				break;
			case Quest5SetPieceBattleMissionController.BossFightOutComeEnum.PlayerAcceptedTheDuelLostItAndLetPurigGo:
				text = new TextObject("{=sUvAbm1a}You arrived at Angranfjord and put your plan into action. While Crusas bantered with Purig's men, you and Gunnar swum to his prisoner ship and overcame the guards, sailing your sister to safety. Together with Lahar and Bjolgur you then engaged the Sea Hound fleet in a battle in the fjord. In the end, you fought Purig himself on his flagship but spared his life after he bested you in one-to-one combat. You ended the Sea Hounds' reign of terror, and set your sister free. Gunnar awaits you in Ostican to say his farewells.", null);
				break;
			}
			this.RemoveGunnarLog();
			base.AddLog(text, false);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001E28F File Offset: 0x0001C48F
		protected override void InitializeQuestOnGameLoad()
		{
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001E291 File Offset: 0x0001C491
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001E293 File Offset: 0x0001C493
		private void UpdateProgress(TextObject log)
		{
			base.AddLog(log, false);
			this.UpdateGunnarLog();
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001E2A4 File Offset: 0x0001C4A4
		private void RemoveGunnarLog()
		{
			if (this._gunnarJournal != null)
			{
				base.RemoveLog(this._gunnarJournal);
			}
			this._gunnarJournal = null;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001E2C1 File Offset: 0x0001C4C1
		private void UpdateGunnarLog()
		{
			this.RemoveGunnarLog();
			this._gunnarJournal = base.AddLog(new TextObject("{=vT1aPyAo}Gunnar awaits you in Ostican when you are ready to embark again.", null), false);
		}

		// Token: 0x0400025D RID: 605
		[SaveableField(0)]
		private JournalLog _gunnarJournal;
	}
}
