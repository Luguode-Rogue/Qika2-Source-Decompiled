using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200016C RID: 364
	public class NavalDLCTutorialBoxCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x000A4D2A File Offset: 0x000A2F2A
		public MBReadOnlyList<CampaignTutorial> AvailableTutorials
		{
			get
			{
				return this._availableTutorials;
			}
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x000A4D34 File Offset: 0x000A2F34
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.OnTutorialCompletedEvent.AddNonSerializedListener(this, new Action<string>(this.OnTutorialCompleted));
			CampaignEvents.CollectAvailableTutorialsEvent.AddNonSerializedListener(this, new Action<List<CampaignTutorial>>(this.OnTutorialListRequested));
			CampaignEvents.OnQuestStartedEvent.AddNonSerializedListener(this, new Action<QuestBase>(this.OnQuestStarted));
			CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, new Action<QuestBase, QuestBase.QuestCompleteDetails>(this.OnQuestCompleted));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
			Game.Current.EventManager.RegisterEvent<ResetAllTutorialsEvent>(new Action<ResetAllTutorialsEvent>(this.OnResetAllTutorials));
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(Input.OnGamepadActiveStateChanged, new Action(NavalDLCTutorialBoxCampaignBehavior.UpdateKeyTexts));
			HotKeyManager.OnKeybindsChanged += NavalDLCTutorialBoxCampaignBehavior.UpdateKeyTexts;
			NavalDLCTutorialBoxCampaignBehavior.UpdateKeyTexts();
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x000A4E1C File Offset: 0x000A301C
		private void OnMissionEnded(IMission obj)
		{
			if (this._tutorialsToResetAfterMission.Count > 0)
			{
				foreach (CampaignTutorial campaignTutorial in this._tutorialsToResetAfterMission)
				{
					this._availableTutorials.Add(campaignTutorial);
					this._shownTutorials.Remove(campaignTutorial.TutorialTypeId);
					if (!this._tutorialBackup.ContainsKey(campaignTutorial.TutorialTypeId))
					{
						this._tutorialBackup.Add(campaignTutorial.TutorialTypeId, campaignTutorial.Priority);
					}
				}
				this._availableTutorials.Sort((CampaignTutorial x, CampaignTutorial y) => x.Priority.CompareTo(y.Priority));
				this._tutorialsToResetAfterMission.Clear();
			}
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x000A4EF8 File Offset: 0x000A30F8
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<List<string>>("_shownTutorials", ref this._shownTutorials);
			dataStore.SyncData<Dictionary<string, int>>("_tutorialBackup", ref this._tutorialBackup);
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x000A4F20 File Offset: 0x000A3120
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddTutorial("ShipControlTutorial", 1);
			this.AddTutorial("ShipOarsmanTutorial", 2);
			this.AddTutorial("ShipCameraTutorial", 3);
			this.AddTutorial("ShipSailTutorial", 4);
			this.AddTutorial("ShipCloseSailTutorial", 5);
			this.AddTutorial("ShipBoardingApproachTutorial", 6);
			this.AddTutorial("ShipBoardingAttemptBoardingTutorial", 7);
			this.AddTutorial("ShipBoardingTroopChargeTutorial", 8);
			this.AddTutorial("ShipCutLooseTutorial", 9);
			this.AddTutorial("ShipCommandingShipsTutorial", 10);
			this._availableTutorials.Sort((CampaignTutorial x, CampaignTutorial y) => x.Priority.CompareTo(y.Priority));
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x000A4FD1 File Offset: 0x000A31D1
		private void OnQuestStarted(QuestBase quest)
		{
			this._availableTutorials.Sort((CampaignTutorial x, CampaignTutorial y) => x.Priority.CompareTo(y.Priority));
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x000A4FFD File Offset: 0x000A31FD
		private void OnQuestCompleted(QuestBase quest, QuestBase.QuestCompleteDetails detail)
		{
			this._availableTutorials.Sort((CampaignTutorial x, CampaignTutorial y) => x.Priority.CompareTo(y.Priority));
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x000A502C File Offset: 0x000A322C
		private void OnTutorialCompleted(string completedTutorialType)
		{
			CampaignTutorial campaignTutorial = this._availableTutorials.Find((CampaignTutorial t) => t.TutorialTypeId == completedTutorialType);
			if (campaignTutorial != null)
			{
				if (campaignTutorial.TutorialTypeId == "ShipControlTutorial" || campaignTutorial.TutorialTypeId == "ShipSailTutorial" || campaignTutorial.TutorialTypeId == "ShipOarsmanTutorial" || campaignTutorial.TutorialTypeId == "ShipBoardingApproachTutorial" || campaignTutorial.TutorialTypeId == "ShipBoardingAttemptBoardingTutorial" || campaignTutorial.TutorialTypeId == "ShipBoardingTroopChargeTutorial" || campaignTutorial.TutorialTypeId == "ShipCutLooseTutorial" || campaignTutorial.TutorialTypeId == "ShipCommandingShipsTutorial" || campaignTutorial.TutorialTypeId == "ShipCameraTutorial" || campaignTutorial.TutorialTypeId == "ShipCloseSailTutorial")
				{
					this._tutorialsToResetAfterMission.Add(campaignTutorial);
				}
				this._availableTutorials.Remove(campaignTutorial);
				this._shownTutorials.Add(completedTutorialType);
				this._tutorialBackup.Remove(completedTutorialType);
			}
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x000A515C File Offset: 0x000A335C
		private void OnTutorialListRequested(List<CampaignTutorial> campaignTutorials)
		{
			foreach (CampaignTutorial item in this.AvailableTutorials)
			{
				campaignTutorials.Add(item);
			}
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x000A51B0 File Offset: 0x000A33B0
		private void BackupTutorial(string tutorialTypeId, int priority)
		{
			if (!this._shownTutorials.Contains(tutorialTypeId) && !this._tutorialBackup.ContainsKey(tutorialTypeId))
			{
				this._tutorialBackup.Add(tutorialTypeId, priority);
			}
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x000A51DC File Offset: 0x000A33DC
		private void AddTutorial(string tutorialTypeId, int priority)
		{
			if (!this._shownTutorials.Contains(tutorialTypeId))
			{
				CampaignTutorial item = new CampaignTutorial(tutorialTypeId, priority);
				this._availableTutorials.Add(item);
				if (!this._tutorialBackup.ContainsKey(tutorialTypeId))
				{
					this._tutorialBackup.Add(tutorialTypeId, priority);
				}
			}
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000A5226 File Offset: 0x000A3426
		public void OnResetAllTutorials(ResetAllTutorialsEvent obj)
		{
			this._shownTutorials.Clear();
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x000A5234 File Offset: 0x000A3434
		private static void UpdateKeyTexts()
		{
			string keyHyperlinkText = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", 110), 1f);
			GameTexts.SetVariable("TOGGLE_SAIL_KEY", keyHyperlinkText);
			string keyHyperlinkText2 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", 111), 1f);
			GameTexts.SetVariable("TOGGLE_OARSMEN_KEY", keyHyperlinkText2);
			string keyHyperlinkText3 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", 112), 1f);
			GameTexts.SetVariable("TOGGLE_CAMERA_KEY", keyHyperlinkText3);
			string keyHyperlinkText4 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", 111), 1f);
			GameTexts.SetVariable("CUT_LOOSE_KEY", keyHyperlinkText4);
			string keyHyperlinkText5 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("NavalShipControlsHotKeyCategory", 114), 1f);
			GameTexts.SetVariable("ATTEMPT_BOARDING_KEY", keyHyperlinkText5);
		}

		// Token: 0x04000C4D RID: 3149
		private List<string> _shownTutorials = new List<string>();

		// Token: 0x04000C4E RID: 3150
		private readonly MBList<CampaignTutorial> _availableTutorials = new MBList<CampaignTutorial>();

		// Token: 0x04000C4F RID: 3151
		private Dictionary<string, int> _tutorialBackup = new Dictionary<string, int>();

		// Token: 0x04000C50 RID: 3152
		private List<CampaignTutorial> _tutorialsToResetAfterMission = new List<CampaignTutorial>();
	}
}
