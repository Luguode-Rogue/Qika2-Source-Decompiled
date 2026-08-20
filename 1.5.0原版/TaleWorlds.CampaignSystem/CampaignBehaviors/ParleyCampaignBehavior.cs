using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000442 RID: 1090
	public class ParleyCampaignBehavior : CampaignBehaviorBase, IParleyCampaignBehavior
	{
		// Token: 0x06004616 RID: 17942 RVA: 0x00154E51 File Offset: 0x00153051
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06004617 RID: 17943 RVA: 0x00154E6A File Offset: 0x0015306A
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<PartyBase>("_parleyedParty", ref this._parleyedParty);
		}

		// Token: 0x06004618 RID: 17944 RVA: 0x00154E7E File Offset: 0x0015307E
		public void StartParley(PartyBase partyBase)
		{
			if (partyBase.IsSettlement)
			{
				this._parleyedParty = partyBase;
				GameMenu.ActivateGameMenu("request_meeting_parley");
				return;
			}
			Debug.FailedAssert("MobileParty parley not implemented yet!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\CampaignBehaviors\\ParleyCampaignBehavior.cs", "StartParley", 35);
		}

		// Token: 0x06004619 RID: 17945 RVA: 0x00154EB0 File Offset: 0x001530B0
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddMenus(campaignGameStarter);
		}

		// Token: 0x0600461A RID: 17946 RVA: 0x00154EBC File Offset: 0x001530BC
		private void AddMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenu("request_meeting_parley", "{=pBAx7jTM}With whom do you want to meet?", new OnInitDelegate(this.game_menu_town_menu_request_meeting_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("request_meeting_parley", "request_meeting_with", "{=!}{HERO_TO_MEET.LINK}", new GameMenuOption.OnConditionDelegate(this.game_menu_request_meeting_with_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_request_meeting_with_on_consequence), false, -1, true, null);
			campaignGameStarter.AddGameMenuOption("request_meeting_parley", "meeting_town_leave", "{=3sRdGQou}Leave", new GameMenuOption.OnConditionDelegate(this.game_meeting_town_leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_request_meeting_town_leave_on_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenuOption("request_meeting_parley", "meeting_castle_leave", "{=3sRdGQou}Leave", new GameMenuOption.OnConditionDelegate(this.game_meeting_castle_leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_request_meeting_castle_leave_on_consequence), true, -1, false, null);
		}

		// Token: 0x0600461B RID: 17947 RVA: 0x00154F7C File Offset: 0x0015317C
		private void game_menu_town_menu_request_meeting_on_init(MenuCallbackArgs args)
		{
			List<Hero> heroesToMeetInTown = TownHelpers.GetHeroesToMeetInTown(this._parleyedParty.Settlement);
			args.MenuContext.SetRepeatObjectList(heroesToMeetInTown);
			args.MenuContext.SetBackgroundMeshName(this._parleyedParty.Settlement.SettlementComponent.WaitMeshName);
		}

		// Token: 0x0600461C RID: 17948 RVA: 0x00154FC8 File Offset: 0x001531C8
		private bool game_menu_request_meeting_with_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Conversation;
			Hero hero = args.MenuContext.GetCurrentRepeatableObject() as Hero;
			if (this._parleyedParty != null && hero != null)
			{
				StringHelpers.SetCharacterProperties("HERO_TO_MEET", hero.CharacterObject, null, false);
				MenuHelper.SetIssueAndQuestDataForHero(args, hero);
				return true;
			}
			return false;
		}

		// Token: 0x0600461D RID: 17949 RVA: 0x00155016 File Offset: 0x00153216
		private void game_menu_request_meeting_town_leave_on_consequence(MenuCallbackArgs args)
		{
			this.SettlementMenuLeaveConsequenceCommon();
		}

		// Token: 0x0600461E RID: 17950 RVA: 0x0015501E File Offset: 0x0015321E
		private void game_menu_request_meeting_castle_leave_on_consequence(MenuCallbackArgs args)
		{
			this.SettlementMenuLeaveConsequenceCommon();
		}

		// Token: 0x0600461F RID: 17951 RVA: 0x00155026 File Offset: 0x00153226
		private void SettlementMenuLeaveConsequenceCommon()
		{
			GameMenu.ExitToLast();
			this._parleyedParty = null;
		}

		// Token: 0x06004620 RID: 17952 RVA: 0x00155034 File Offset: 0x00153234
		private void game_menu_request_meeting_with_on_consequence(MenuCallbackArgs args)
		{
			string sceneLevels;
			string meetingScene = this.GetMeetingScene(out sceneLevels);
			Hero hero = (Hero)args.MenuContext.GetSelectedObject();
			ConversationCharacterData playerCharacterData = new ConversationCharacterData(Hero.MainHero.CharacterObject, PartyBase.MainParty, false, false, false, false, false, false);
			CharacterObject characterObject = hero.CharacterObject;
			MobileParty partyBelongedTo = hero.PartyBelongedTo;
			ConversationCharacterData conversationPartnerData = new ConversationCharacterData(characterObject, (partyBelongedTo != null) ? partyBelongedTo.Party : null, true, false, false, false, false, false);
			CampaignMission.OpenConversationMission(playerCharacterData, conversationPartnerData, meetingScene, sceneLevels, false);
		}

		// Token: 0x06004621 RID: 17953 RVA: 0x001550A4 File Offset: 0x001532A4
		private string GetMeetingScene(out string sceneLevel)
		{
			string sceneID = GameSceneDataManager.Instance.MeetingScenes.GetRandomElementWithPredicate((MeetingSceneData x) => x.Culture == this._parleyedParty.Settlement.Culture).SceneID;
			if (string.IsNullOrEmpty(sceneID))
			{
				sceneID = GameSceneDataManager.Instance.MeetingScenes.GetRandomElement<MeetingSceneData>().SceneID;
			}
			sceneLevel = "";
			if (this._parleyedParty.Settlement.IsFortification)
			{
				sceneLevel = Campaign.Current.Models.LocationModel.GetUpgradeLevelTag(this._parleyedParty.Settlement.Town.GetWallLevel());
			}
			return sceneID;
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x0015513A File Offset: 0x0015333A
		private bool game_meeting_town_leave_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return this._parleyedParty.Settlement.IsTown;
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x00155154 File Offset: 0x00153354
		private bool game_meeting_castle_leave_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return this._parleyedParty.Settlement.IsCastle;
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x0015516E File Offset: 0x0015336E
		public PartyBase GetParleyedParty()
		{
			return this._parleyedParty;
		}

		// Token: 0x04001423 RID: 5155
		private PartyBase _parleyedParty;
	}
}
