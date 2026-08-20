using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.Missions;
using NavalDLC.Storyline;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000176 RID: 374
	public class NavalTransitionCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001892 RID: 6290 RVA: 0x000AB5BE File Offset: 0x000A97BE
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x000AB5D7 File Offset: 0x000A97D7
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameSystemStarter)
		{
			this.AddGameMenus(campaignGameSystemStarter);
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x000AB5E0 File Offset: 0x000A97E0
		private void AddGameMenus(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddGameMenuOption("town", "port", "{=JTZ3L8gS}Go to the port", new GameMenuOption.OnConditionDelegate(this.visit_port_condition), new GameMenuOption.OnConsequenceDelegate(this.visit_port_consequence), false, 1, false, null);
			campaignGameStarter.AddGameMenu("port_menu", "{=AZajdfxc}You are at the port.", new OnInitDelegate(this.port_game_menu_on_init), GameMenu.MenuOverlayType.SettlementWithBoth, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "leave_option", "{=VJ4CUSE9}Go to the town center", new GameMenuOption.OnConditionDelegate(this.visit_town_condition), new GameMenuOption.OnConsequenceDelegate(this.visit_town_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "leave_option_isleave", "{=VJ4CUSE9}Go to the town center", new GameMenuOption.OnConditionDelegate(this.visit_town_isleave_condition), new GameMenuOption.OnConsequenceDelegate(this.visit_town_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "call_fleet", "{=GsDF9PJb}Call fleet", new GameMenuOption.OnConditionDelegate(this.call_fleet_condition), new GameMenuOption.OnConsequenceDelegate(this.call_fleet_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "inspect_fleet", "{=KuOj4IWq}Browse shipyard", new GameMenuOption.OnConditionDelegate(this.inspect_fleet_condition), new GameMenuOption.OnConsequenceDelegate(this.inspect_fleet_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "manage_fleet", "{=rQp1JolW}Manage fleet", new GameMenuOption.OnConditionDelegate(this.manage_fleet_condition), new GameMenuOption.OnConsequenceDelegate(this.manage_fleet_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "repair_ships", "{=hqGD0o4E}Repair ships ({TOTAL_AMOUNT}{GOLD_ICON})", new GameMenuOption.OnConditionDelegate(this.repair_ships_condition), new GameMenuOption.OnConsequenceDelegate(this.repair_ships_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "trade", "{=GmcgoiGy}Trade", new GameMenuOption.OnConditionDelegate(this.trade_on_condition), new GameMenuOption.OnConsequenceDelegate(this.trade_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "enter_port", "{=PwV5gaLa}Take a walk around the port", new GameMenuOption.OnConditionDelegate(this.enter_port_condition), new GameMenuOption.OnConsequenceDelegate(this.enter_port_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "port_wait", "{=zEoHYEUS}Wait here for some time", new GameMenuOption.OnConditionDelegate(this.wait_here_on_condition), new GameMenuOption.OnConsequenceDelegate(this.wait_here_on_consequence), false, -1, false, null);
			campaignGameStarter.AddGameMenuOption("port_menu", "sail_option", "{=fbCbFqyj}Set sail", new GameMenuOption.OnConditionDelegate(this.set_sail_condition), new GameMenuOption.OnConsequenceDelegate(this.set_sail_consequence), true, -1, false, null);
			campaignGameStarter.AddWaitGameMenu("port_wait_menu", "{=VqVYMGIP}You are waiting at the port of {CURRENT_SETTLEMENT}. {FURTHER_EXPLANATION}", new OnInitDelegate(this.wait_menu_on_init), new OnConditionDelegate(this.wait_menu_on_condition), null, new OnTickDelegate(this.wait_menu_on_tick), GameMenu.MenuAndOptionType.WaitMenuHideProgressAndHoursOption, GameMenu.MenuOverlayType.SettlementWithBoth, 0f, GameMenu.MenuFlags.None, null);
			campaignGameStarter.AddGameMenuOption("port_wait_menu", "wait_leave", "{=UqDNAZqM}Stop waiting", new GameMenuOption.OnConditionDelegate(this.wait_menu_back_on_condition), delegate(MenuCallbackArgs args)
			{
				PlayerEncounter.Current.IsPlayerWaiting = false;
				GameMenu.SwitchToMenu("port_menu");
			}, true, -1, false, null);
			campaignGameStarter.AddGameMenuOption("castle", "leave_at_sea", "{=3sRdGQou}Leave", new GameMenuOption.OnConditionDelegate(NavalTransitionCampaignBehavior.game_menu_leave_at_sea_on_condition), new GameMenuOption.OnConsequenceDelegate(this.set_sail_consequence), true, -1, false, null);
			campaignGameStarter.AddGameMenuOption("village", "leave_at_sea", "{=3sRdGQou}Leave", new GameMenuOption.OnConditionDelegate(NavalTransitionCampaignBehavior.game_menu_leave_at_sea_on_condition), new GameMenuOption.OnConsequenceDelegate(this.set_sail_consequence), true, -1, false, null);
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x000AB90B File Offset: 0x000A9B0B
		private static bool game_menu_leave_at_sea_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return MobileParty.MainParty.IsCurrentlyAtSea && (MobileParty.MainParty.Army == null || MobileParty.MainParty.Army.LeaderParty == MobileParty.MainParty);
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x000AB948 File Offset: 0x000A9B48
		[GameMenuInitializationHandler("port_menu")]
		[GameMenuInitializationHandler("port_wait_menu")]
		public static void port_menu_on_init(MenuCallbackArgs args)
		{
			string backgroundMeshName = Settlement.CurrentSettlement.Culture.StringId + "_port";
			args.MenuContext.SetBackgroundMeshName(backgroundMeshName);
			args.MenuContext.SetAmbientSound("event:/map/ambient/node/settlements/2d/port");
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x000AB98B File Offset: 0x000A9B8B
		private void call_fleet_consequence(MenuCallbackArgs args)
		{
			MobileParty.MainParty.Anchor.CallFleet(Settlement.CurrentSettlement);
			Campaign.Current.GameMenuManager.RefreshMenuOptions(args.MenuContext);
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x000AB9B8 File Offset: 0x000A9BB8
		private bool call_fleet_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.CallFleet;
			if (!MobileParty.MainParty.HasNavalNavigationCapability || MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement))
			{
				return false;
			}
			args.Tooltip = this.GetWaitingForFleetText();
			args.IsEnabled = !this.IsFleetMovingToCurrentSettlement();
			return true;
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x000ABA10 File Offset: 0x000A9C10
		private TextObject GetWaitingForFleetText()
		{
			if (MobileParty.MainParty.Anchor == null || !MobileParty.MainParty.HasNavalNavigationCapability)
			{
				return null;
			}
			if (MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement))
			{
				return new TextObject("{=1DY0jYK1}Your fleet has arrived.", null);
			}
			TextObject textObject = this.IsFleetMovingToCurrentSettlement() ? new TextObject("{=u6UWSZMW}Your fleet is on its way and is {ETA}.", null) : new TextObject("{=nywEqaW2}Your fleet is {ETA}.", null);
			textObject.SetTextVariable("ETA", this.GetETAText());
			return textObject;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x000ABA8C File Offset: 0x000A9C8C
		private TextObject GetETAText()
		{
			int num = this.IsFleetMovingToCurrentSettlement() ? Math.Max(1, (int)Math.Ceiling((MobileParty.MainParty.Anchor.ArrivalTime - CampaignTime.Now).ToHours)) : ((int)Math.Ceiling(Campaign.Current.Models.PartyTransitionModel.GetFleetTravelTimeToSettlement(MobileParty.MainParty, Settlement.CurrentSettlement).ToHours));
			if ((float)num < 6f)
			{
				TextObject textObject = new TextObject("{=QDWuxaQI}{HOURS} {?(HOURS > 1)}hours{?}hour{\\?} away", null);
				textObject.SetTextVariable("HOURS", num);
				return textObject;
			}
			if ((float)num < 16f)
			{
				return new TextObject("{=Q4lKFt80}half a day away", null);
			}
			if ((float)num < 28f)
			{
				return new TextObject("{=QFaGoMkg}a day away", null);
			}
			if ((float)num < 36f)
			{
				return new TextObject("{=CIggfIra}more than a day away", null);
			}
			TextObject textObject2 = new TextObject("{=AX96ftdN}{DAYS} days away", null);
			textObject2.SetTextVariable("DAYS", MathF.Round((float)num / 24f));
			return textObject2;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x000ABB84 File Offset: 0x000A9D84
		private void port_game_menu_on_init(MenuCallbackArgs args)
		{
			if (MenuHelper.CheckAndOpenNextLocation(args))
			{
				return;
			}
			Campaign.Current.GameMenuManager.MenuLocations.Clear();
			Campaign.Current.GameMenuManager.MenuLocations.Add(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("port"));
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x000ABBD8 File Offset: 0x000A9DD8
		private bool visit_port_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.VisitPort;
			bool flag = MobileParty.MainParty.CurrentSettlement != null && MobileParty.MainParty.CurrentSettlement.HasPort && MobileParty.MainParty.CurrentSettlement.IsTown;
			if (flag)
			{
				bool flag2;
				TextObject tooltip;
				bool isEnabled = Campaign.Current.Models.SettlementAccessModel.CanMainHeroAccessLocation(Settlement.CurrentSettlement, "port", out flag2, out tooltip);
				List<Location> locations = Settlement.CurrentSettlement.LocationComplex.FindAll((string x) => x == "port").ToList<Location>();
				MenuHelper.SetIssueAndQuestDataForLocations(args, locations);
				args.IsEnabled = isEnabled;
				args.Tooltip = tooltip;
			}
			return flag;
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x000ABC8B File Offset: 0x000A9E8B
		private void visit_port_consequence(MenuCallbackArgs args)
		{
			GameMenu.ActivateGameMenu("port_menu");
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x000ABC97 File Offset: 0x000A9E97
		private void SetSail()
		{
			MobileParty.MainParty.SetSailAtPosition(Settlement.CurrentSettlement.PortPosition);
			PlayerEncounter.Finish(true);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x000ABCB3 File Offset: 0x000A9EB3
		private bool IsFleetMovingToCurrentSettlement()
		{
			return MobileParty.MainParty.Anchor != null && MobileParty.MainParty.Anchor.IsMovingToPoint && MobileParty.MainParty.Anchor.IsTargetingSettlement(Settlement.CurrentSettlement);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x000ABCE8 File Offset: 0x000A9EE8
		private float GetGoldCostToRepairShips()
		{
			int num = 0;
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					num += (int)Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, PartyBase.MainParty);
				}
			}
			return (float)num;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x000ABD68 File Offset: 0x000A9F68
		private bool GetIsSetSailEnabled()
		{
			return (MobileParty.MainParty.Army == null || MobileParty.MainParty.Army.LeaderParty == MobileParty.MainParty) && MobileParty.MainParty.HasNavalNavigationCapability && MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement);
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x000ABDBC File Offset: 0x000A9FBC
		private bool repair_ships_condition(MenuCallbackArgs args)
		{
			if (MobileParty.MainParty.Ships.Count == 0)
			{
				return false;
			}
			args.optionLeaveType = GameMenuOption.LeaveType.RepairShips;
			if (MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement))
			{
				float goldCostToRepairShips = this.GetGoldCostToRepairShips();
				if (goldCostToRepairShips > 0f)
				{
					if (goldCostToRepairShips > (float)Hero.MainHero.Gold)
					{
						args.IsEnabled = false;
						args.Tooltip = new TextObject("{=d0kbtGYn}You don't have enough gold.", null);
					}
					MBTextManager.SetTextVariable("TOTAL_AMOUNT", goldCostToRepairShips, 2);
				}
				else if (goldCostToRepairShips == 0f)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=Zgv6NCze}None of your ships are damaged.", null);
					MBTextManager.SetTextVariable("TOTAL_AMOUNT", goldCostToRepairShips, 2);
				}
				else
				{
					Debug.FailedAssert("There is a problem in here with ship repair cost calculation", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\NavalTransitionCampaignBehavior.cs", "repair_ships_condition", 261);
				}
			}
			else
			{
				args.IsEnabled = false;
				args.Tooltip = new TextObject("{=EtTUPPeM}None of your ships are docked at this port.", null);
				MBTextManager.SetTextVariable("TOTAL_AMOUNT", 0);
			}
			return true;
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x000ABEB0 File Offset: 0x000AA0B0
		private void repair_ships_consequence(MenuCallbackArgs args)
		{
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.Apply(ship, Settlement.CurrentSettlement);
				}
			}
			Campaign.Current.GameMenuManager.RefreshMenuOptions(args.MenuContext);
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x000ABF30 File Offset: 0x000AA130
		private bool set_sail_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.SetSail;
			if (MobileParty.MainParty.Army != null && MobileParty.MainParty.Army.LeaderParty != MobileParty.MainParty)
			{
				args.Tooltip = new TextObject("{=*}You cannot set sail while you're a member of an army.", null);
				args.IsEnabled = false;
			}
			else if (!MobileParty.MainParty.HasNavalNavigationCapability)
			{
				args.Tooltip = new TextObject("{=HUUd7Ohd}You don't own any ships!", null);
				args.IsEnabled = false;
			}
			else if (!MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement))
			{
				args.Tooltip = new TextObject("{=LmTqrE8x}Your fleet is not docked at this settlement.", null);
				args.IsEnabled = false;
			}
			return true;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x000ABFD6 File Offset: 0x000AA1D6
		private void set_sail_consequence(MenuCallbackArgs args)
		{
			this.SetSail();
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x000ABFE0 File Offset: 0x000AA1E0
		private bool enter_port_condition(MenuCallbackArgs args)
		{
			bool shouldBeDisabled;
			TextObject disabledText;
			bool canPlayerDo = Campaign.Current.Models.SettlementAccessModel.CanMainHeroAccessLocation(Settlement.CurrentSettlement, "port", out shouldBeDisabled, out disabledText);
			List<Location> locations = Settlement.CurrentSettlement.LocationComplex.FindAll((string x) => x == "port").ToList<Location>();
			MenuHelper.SetIssueAndQuestDataForLocations(args, locations);
			args.optionLeaveType = GameMenuOption.LeaveType.Mission;
			return MenuHelper.SetOptionProperties(args, canPlayerDo, shouldBeDisabled, disabledText);
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x000AC05C File Offset: 0x000AA25C
		private void enter_port_consequence(MenuCallbackArgs args)
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			if (Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest)))
			{
				NavalMissions.OpenNavalFinalConversationMission();
				return;
			}
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(LocationComplex.Current.GetLocationWithId("port"), null, null, null);
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x000AC0BC File Offset: 0x000AA2BC
		private bool inspect_fleet_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.ManageFleet;
			MBReadOnlyList<Ship> availableShips = Settlement.CurrentSettlement.Town.AvailableShips;
			bool flag = availableShips != null && availableShips.Count > 0;
			MBReadOnlyList<Ship> ships = MobileParty.MainParty.Ships;
			bool flag2 = ships != null && ships.Count > 0;
			if ((!MobileParty.MainParty.Anchor.IsMovingToPoint && MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement)) || !flag2)
			{
				return false;
			}
			if (!flag)
			{
				args.IsEnabled = false;
				TextObject textObject = new TextObject("{=kc2wu8UH}{SETTLEMENT} does not have any available ships and your fleet is away.", null);
				textObject.SetTextVariable("SETTLEMENT", Settlement.CurrentSettlement.Name.ToString());
				args.Tooltip = textObject;
			}
			else
			{
				args.Tooltip = new TextObject("{=CuhXWzub}You can only view ships at the port while your fleet is away.", null);
			}
			return true;
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x000AC185 File Offset: 0x000AA385
		private void inspect_fleet_consequence(MenuCallbackArgs args)
		{
			PortStateHelper.OpenAsRestricted(Settlement.CurrentSettlement.Town, new TextObject("{=wkm1Jxap}Your fleet is not in this settlement", null));
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x000AC1A4 File Offset: 0x000AA3A4
		private bool manage_fleet_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.ManageFleet;
			MBReadOnlyList<Ship> availableShips = Settlement.CurrentSettlement.Town.AvailableShips;
			bool flag = availableShips != null && availableShips.Count > 0;
			MBReadOnlyList<Ship> ships = MobileParty.MainParty.Ships;
			bool flag2 = ships != null && ships.Count > 0;
			if ((MobileParty.MainParty.Anchor.IsMovingToPoint || !MobileParty.MainParty.Anchor.IsAtSettlement(Settlement.CurrentSettlement)) && flag2)
			{
				return false;
			}
			if (!flag && !flag2)
			{
				args.IsEnabled = false;
				args.Tooltip = new TextObject("{=bBT9xyQQ}Both you and the town have no available ships", null);
			}
			return true;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x000AC242 File Offset: 0x000AA442
		private void manage_fleet_consequence(MenuCallbackArgs args)
		{
			PortStateHelper.OpenAsTrade(Settlement.CurrentSettlement.Town);
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x000AC253 File Offset: 0x000AA453
		private void visit_town_consequence(MenuCallbackArgs args)
		{
			GameMenu.ActivateGameMenu("town");
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x000AC25F File Offset: 0x000AA45F
		private bool visit_town_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.VisitTown;
			return this.GetIsSetSailEnabled();
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x000AC26F File Offset: 0x000AA46F
		private bool visit_town_isleave_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.VisitTown;
			return !this.GetIsSetSailEnabled();
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x000AC284 File Offset: 0x000AA484
		private bool wait_here_on_condition(MenuCallbackArgs args)
		{
			bool shouldBeDisabled;
			TextObject disabledText;
			bool canPlayerDo = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, SettlementAccessModel.SettlementAction.WaitInSettlement, out shouldBeDisabled, out disabledText);
			args.optionLeaveType = GameMenuOption.LeaveType.Wait;
			return MenuHelper.SetOptionProperties(args, canPlayerDo, shouldBeDisabled, disabledText);
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x000AC2C1 File Offset: 0x000AA4C1
		private void wait_here_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.SwitchToMenu("port_wait_menu");
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x000AC2D0 File Offset: 0x000AA4D0
		private void wait_menu_on_init(MenuCallbackArgs args)
		{
			if (MenuHelper.CheckAndOpenNextLocation(args))
			{
				return;
			}
			Campaign.Current.GameMenuManager.MenuLocations.Clear();
			Campaign.Current.GameMenuManager.MenuLocations.Add(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("port"));
			if (PlayerEncounter.Current != null)
			{
				PlayerEncounter.Current.IsPlayerWaiting = true;
			}
			this._isWaitingForFleet = this.IsFleetMovingToCurrentSettlement();
			MBTextManager.SetTextVariable("FURTHER_EXPLANATION", this.GetWaitingForFleetText(), false);
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x000AC351 File Offset: 0x000AA551
		private bool wait_menu_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Wait;
			MBTextManager.SetTextVariable("CURRENT_SETTLEMENT", Settlement.CurrentSettlement.EncyclopediaLinkWithName, false);
			return true;
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x000AC371 File Offset: 0x000AA571
		private bool wait_menu_back_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return true;
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x000AC37C File Offset: 0x000AA57C
		private void wait_menu_on_tick(MenuCallbackArgs args, CampaignTime dt)
		{
			MBTextManager.SetTextVariable("FURTHER_EXPLANATION", this.GetWaitingForFleetText(), false);
			this.SwitchToMenuIfThereIsAnInterrupt(args.MenuContext.GameMenu.StringId);
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x000AC3A8 File Offset: 0x000AA5A8
		private void SwitchToMenuIfThereIsAnInterrupt(string currentMenuId)
		{
			string text = Campaign.Current.Models.EncounterGameMenuModel.GetGenericStateMenu();
			if (text == "town_wait_menus")
			{
				text = "port_wait_menu";
			}
			if (!(text != currentMenuId))
			{
				if (this._isWaitingForFleet)
				{
					AnchorPoint anchor = MobileParty.MainParty.Anchor;
					if (anchor != null && anchor.IsAtSettlement(Settlement.CurrentSettlement))
					{
						PlayerEncounter.Current.IsPlayerWaiting = false;
						GameMenu.SwitchToMenu("port_menu");
					}
				}
				return;
			}
			if (!string.IsNullOrEmpty(text))
			{
				PlayerEncounter.Current.IsPlayerWaiting = false;
				GameMenu.SwitchToMenu(text);
				return;
			}
			PlayerEncounter.Current.IsPlayerWaiting = false;
			GameMenu.SwitchToMenu("port_menu");
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x000AC450 File Offset: 0x000AA650
		private bool trade_on_condition(MenuCallbackArgs args)
		{
			bool shouldBeDisabled;
			TextObject disabledText;
			bool canPlayerDo = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, SettlementAccessModel.SettlementAction.Trade, out shouldBeDisabled, out disabledText);
			args.optionLeaveType = GameMenuOption.LeaveType.Trade;
			return MenuHelper.SetOptionProperties(args, canPlayerDo, shouldBeDisabled, disabledText);
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x000AC48D File Offset: 0x000AA68D
		private void trade_on_consequence(MenuCallbackArgs args)
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			InventoryScreenHelper.OpenScreenAsTrade(Settlement.CurrentSettlement.ItemRoster, Settlement.CurrentSettlement.Town, InventoryScreenHelper.InventoryCategoryType.None, null);
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x000AC4B0 File Offset: 0x000AA6B0
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04000C6E RID: 3182
		private bool _isWaitingForFleet;
	}
}
