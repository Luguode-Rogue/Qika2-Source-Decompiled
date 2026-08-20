using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000164 RID: 356
	public class FerryCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600174F RID: 5967 RVA: 0x0009EC95 File Offset: 0x0009CE95
		public override void RegisterEvents()
		{
			CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
			CampaignEvents.CanHeroDieEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.CanHeroDie));
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0009ECC5 File Offset: 0x0009CEC5
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x0009ECC7 File Offset: 0x0009CEC7
		private void CanHeroDie(Hero hero, KillCharacterAction.KillCharacterActionDetail detail, ref bool result)
		{
			if (hero == Hero.MainHero && Mission.Current != null)
			{
				MobileParty mainParty = MobileParty.MainParty;
				if (mainParty != null && mainParty.IsInFerryState)
				{
					result = false;
				}
			}
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0009ECF0 File Offset: 0x0009CEF0
		private void OnAfterSessionLaunched(CampaignGameStarter starter)
		{
			starter.AddGameMenuOption("village", "ferry_target", "{=*}Take a ferry to {FERRY_TARGET} ({FERRY_COST}{GOLD_ICON})", new GameMenuOption.OnConditionDelegate(this.game_menu_ferry_target_on_condition), new GameMenuOption.OnConsequenceDelegate(this.game_menu_ferry_target_on_consequence), false, 6, false, null);
			starter.AddWaitGameMenu("player_ferry_state_wait", "{=vtt5aPvC}Your party is travelling to {FERRY_TARGET} with the ferry.", new OnInitDelegate(this.game_menu_ferry_state_wait_on_init), null, null, new OnTickDelegate(this.player_ferry_state_menu_on_tick), GameMenu.MenuAndOptionType.WaitMenuHideProgressAndHoursOption, GameMenu.MenuOverlayType.None, 0f, GameMenu.MenuFlags.None, null);
			starter.AddGameMenu("player_ferry_state_end", "{=KokKMn9z}Your party arrived to its target.", new OnInitDelegate(this.game_menu_ferry_state_end_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			starter.AddGameMenuOption("player_ferry_state_end", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.continue_condition), new GameMenuOption.OnConsequenceDelegate(this.player_ferry_state_end_continue_on_consequence), false, -1, false, null);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x0009EDB1 File Offset: 0x0009CFB1
		private void game_menu_ferry_state_wait_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
			MBTextManager.SetTextVariable("FERRY_TARGET", Campaign.Current.PlayerDataForNavalAutoTravel.DeparturedVillageWithFerry.FerryTarget.Name, false);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x0009EDE8 File Offset: 0x0009CFE8
		private void game_menu_ferry_state_end_on_init(MenuCallbackArgs args)
		{
			string backgroundMeshName = Campaign.Current.PlayerDataForNavalAutoTravel.DeparturedVillageWithFerry.FerryTarget.Culture.StringId + "_port";
			args.MenuContext.SetBackgroundMeshName(backgroundMeshName);
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x0009EE2A File Offset: 0x0009D02A
		private bool continue_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Continue;
			return true;
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x0009EE38 File Offset: 0x0009D038
		private void player_ferry_state_end_continue_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.ExitToLast();
			MobileParty.MainParty.SetMoveModeHold();
			MobileParty.MainParty.Position = Campaign.Current.PlayerDataForNavalAutoTravel.DeparturedVillageWithFerry.FerryTarget.GatePosition;
			MobileParty.MainParty.IsCurrentlyAtSea = false;
			MobileParty.MainParty.IgnoreByOtherPartiesTill(CampaignTime.HoursFromNow(1f));
			PartyBase.MainParty.SetCustomName(null);
			MBReadOnlyList<Ship> reservedShips = Campaign.Current.PlayerDataForNavalAutoTravel.ReservedShips;
			AnchorPoint reservedAnchorPoint = Campaign.Current.PlayerDataForNavalAutoTravel.ReservedAnchorPoint;
			if (reservedShips != null && reservedShips.Count > 0)
			{
				this.GiveCachedShipsToMainParty(reservedShips);
				if (reservedAnchorPoint != null)
				{
					MobileParty.MainParty.SetAnchor(reservedAnchorPoint);
				}
			}
			Campaign.Current.PlayerDataForNavalAutoTravel = null;
			PartyBase.MainParty.SetVisualAsDirty();
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x0009EEF8 File Offset: 0x0009D0F8
		private void player_ferry_state_menu_on_tick(MenuCallbackArgs args, CampaignTime dt)
		{
			if (MobileParty.MainParty.Position.Distance(Campaign.Current.PlayerDataForNavalAutoTravel.DeparturedVillageWithFerry.FerryTarget.PortPosition) < Campaign.Current.Models.EncounterModel.NeededMaximumNavalDistanceForEncounteringMobileParty)
			{
				GameMenu.SwitchToMenu("player_ferry_state_end");
			}
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x0009EF50 File Offset: 0x0009D150
		private bool game_menu_ferry_target_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.TakeFerry;
			Settlement currentSettlement = Settlement.CurrentSettlement;
			Settlement ferryTarget = currentSettlement.FerryTarget;
			if (ferryTarget != null && !MobileParty.MainParty.IsCurrentlyAtSea)
			{
				int maximumFerryCapacityForPassengers = Campaign.Current.Models.FerryModel.MaximumFerryCapacityForPassengers;
				float resultNumber = Campaign.Current.Models.FerryModel.GetFerryCost(currentSettlement, false).ResultNumber;
				args.Text.SetTextVariable("FERRY_TARGET", ferryTarget.Name);
				args.Text.SetTextVariable("FERRY_COST", resultNumber, 2);
				if (MobileParty.MainParty.Army != null)
				{
					args.Tooltip = new TextObject("{=Q81nGEIU}You cannot use ferries while you are part of an army.", null);
					args.IsEnabled = false;
				}
				else if (MobileParty.MainParty.MemberRoster.TotalManCount + MobileParty.MainParty.PrisonRoster.TotalManCount > maximumFerryCapacityForPassengers)
				{
					args.Tooltip = new TextObject("{=iIbGML5S}The number of troops and prisoners exceed the limit of ferry capacity ({FERRY_CAPACITY}).", null);
					args.Tooltip.SetTextVariable("FERRY_CAPACITY", maximumFerryCapacityForPassengers);
					args.IsEnabled = false;
				}
				else if ((float)MobileParty.MainParty.PartyTradeGold < resultNumber)
				{
					args.Tooltip = new TextObject("{=fvsPnMcM}You don't have enough gold to take a ferry from this village.", null);
					args.IsEnabled = false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x0009F084 File Offset: 0x0009D284
		private void game_menu_ferry_target_on_consequence(MenuCallbackArgs args)
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			Settlement ferryTarget = currentSettlement.FerryTarget;
			float resultNumber = Campaign.Current.Models.FerryModel.GetFerryCost(currentSettlement, false).ResultNumber;
			GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, (int)resultNumber, false);
			PlayerEncounter.Finish(true);
			MBList<Ship> mblist = new MBList<Ship>();
			AnchorPoint anchorPoint = null;
			if (MobileParty.MainParty.Ships.Count > 0)
			{
				anchorPoint = new AnchorPoint(MobileParty.MainParty.Anchor);
				for (int i = MobileParty.MainParty.Ships.Count - 1; i >= 0; i--)
				{
					Ship ship = MobileParty.MainParty.Ships[i];
					mblist.Add(ship);
					ChangeShipOwnerAction.ApplyByTemporarilyRemovingShipsFromPlayer(ship);
				}
			}
			Campaign.Current.PlayerDataForNavalAutoTravel = new PlayerDataForNavalAutoTravel(mblist, anchorPoint, currentSettlement);
			MobileParty.MainParty.Position = currentSettlement.PortPosition;
			MobileParty.MainParty.IsCurrentlyAtSea = true;
			MobileParty.MainParty.IgnoreByOtherPartiesTill(CampaignTime.Never);
			MobileParty.MainParty.SetMoveGoToSettlement(ferryTarget, MobileParty.NavigationType.Naval, true);
			MobileParty.MainParty.Ai.DisableAi();
			PartyBase.MainParty.SetCustomName(new TextObject("{=avb1Niqp}Ferry", null));
			GameMenu.ActivateGameMenu("player_ferry_state_wait");
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x0009F1B8 File Offset: 0x0009D3B8
		private void GiveCachedShipsToMainParty(MBReadOnlyList<Ship> playerShips)
		{
			foreach (Ship ship in playerShips)
			{
				ChangeShipOwnerAction.ApplyByGivingBackShipsToPlayer(ship);
			}
		}
	}
}
