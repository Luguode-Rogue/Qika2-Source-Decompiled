using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x0200003C RID: 60
	public class ReturnToBaseQuest : QuestBase
	{
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0001D5F1 File Offset: 0x0001B7F1
		public override string SpecialQuestType
		{
			get
			{
				return "NavalStoryline";
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0001D5F8 File Offset: 0x0001B7F8
		public override TextObject Title
		{
			get
			{
				TextObject textObject = new TextObject("{=B9l3S9qh}Return to {SETTLEMENT_NAME}", null);
				textObject.SetTextVariable("SETTLEMENT_NAME", NavalStorylineData.HomeSettlement.Name);
				return textObject;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0001D61B File Offset: 0x0001B81B
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0001D61E File Offset: 0x0001B81E
		private TextObject _descriptionLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=vmWnfbJb}Sail back to {SETTLEMENT_LINK} and prepare for your next move.", null);
				textObject.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0001D641 File Offset: 0x0001B841
		private TextObject _successLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=NJcCXXu9}You have returned to {SETTLEMENT_LINK} and agreed to meet with Gunnar in the port after getting some much-needed rest.", null);
				textObject.SetTextVariable("SETTLEMENT_LINK", NavalStorylineData.HomeSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001D664 File Offset: 0x0001B864
		public ReturnToBaseQuest(string questId, Hero questGiver) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			base.AddLog(this._descriptionLogText, false);
			base.AddTrackedObject(NavalStorylineData.HomeSettlement);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001D68D File Offset: 0x0001B88D
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001D68F File Offset: 0x0001B88F
		protected override void InitializeQuestOnGameLoad()
		{
			this.AddGameMenus();
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001D698 File Offset: 0x0001B898
		protected override void OnStartQuest()
		{
			this.AddGameMenus();
			this._popupShown = (NavalStorylineData.GetStorylineStage() < NavalStorylineData.NavalStorylineStage.Act2 || this.GetDistanceToOstican() < Campaign.Current.EstimatedAverageLordPartySpeed * 0.8f * (float)CampaignTime.HoursInDay);
			if (!this._popupShown)
			{
				Campaign.Current.GameMenuManager.SetNextMenu("return_to_base_placeholder");
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001D6F8 File Offset: 0x0001B8F8
		private void ShowReturnPopUp()
		{
			object obj = new TextObject("{=VxcduBO7}Return to Ostican", null);
			TextObject textObject = new TextObject("{=g1ZFrb3E}Do you want to go to Ostican right away?", null);
			TextObject textObject2 = new TextObject("{=7Hj13O18}Yes, take me to Ostican", null);
			TextObject textObject3 = new TextObject("{=l3eSbQJM}No, I will go there myself", null);
			InformationManager.ShowInquiry(new InquiryData(obj.ToString(), textObject.ToString(), true, true, textObject2.ToString(), textObject3.ToString(), new Action(this.FinishQuest), null, "", 0f, null, null, null), true, false);
			if (Campaign.Current.CurrentMenuContext != null)
			{
				GameMenu.ExitToLast();
			}
			this._popupShown = true;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001D78B File Offset: 0x0001B98B
		private void AddGameMenus()
		{
			base.AddGameMenu("return_to_base_placeholder", new TextObject("{=!}TEMP", null), new OnInitDelegate(this.return_to_ostican_menu_on_init), GameMenu.MenuOverlayType.Encounter, GameMenu.MenuFlags.None);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001D7B1 File Offset: 0x0001B9B1
		private void return_to_ostican_menu_on_init(MenuCallbackArgs args)
		{
			this.ShowReturnPopUp();
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0001D7B9 File Offset: 0x0001B9B9
		protected override void HourlyTick()
		{
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001D7BB File Offset: 0x0001B9BB
		protected override void RegisterEvents()
		{
			CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, new Action<MenuCallbackArgs>(this.OnGameMenuOpened));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.Tick));
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001D7EB File Offset: 0x0001B9EB
		private void Tick(float dt)
		{
			if (!this._popupShown)
			{
				this.ShowReturnPopUp();
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001D7FC File Offset: 0x0001B9FC
		private void OnGameMenuOpened(MenuCallbackArgs args)
		{
			if (MobileParty.MainParty.CurrentSettlement == NavalStorylineData.HomeSettlement && base.IsOngoing)
			{
				this.FinishQuest();
				return;
			}
			PlayerEncounter playerEncounter = PlayerEncounter.Current;
			if (((playerEncounter != null) ? playerEncounter.EncounterSettlementAux : null) == NavalStorylineData.HomeSettlement && base.IsOngoing)
			{
				this.FinishQuest();
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001D84F File Offset: 0x0001BA4F
		private void FinishQuest()
		{
			base.CompleteQuestWithSuccess();
			NavalStorylineData.DeactivateNavalStoryline();
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001D85C File Offset: 0x0001BA5C
		protected override void OnCompleteWithSuccess()
		{
			base.AddLog(this._successLogText, false);
			if (!Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(ScourgeoftheSeasQuest)))
			{
				new ScourgeoftheSeasQuest().StartQuest();
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001D894 File Offset: 0x0001BA94
		private float GetDistanceToOstican()
		{
			return MobileParty.MainParty.Position.Distance(NavalStorylineData.HomeSettlement.PortPosition);
		}

		// Token: 0x04000252 RID: 594
		private const string QuestFinishInvisibleMenuId = "return_to_base_placeholder";

		// Token: 0x04000253 RID: 595
		[SaveableField(0)]
		private bool _popupShown;
	}
}
