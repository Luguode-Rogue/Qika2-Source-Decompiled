using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x02000075 RID: 117
	public class NavalStorylinePlayerTownVisitCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000836 RID: 2102 RVA: 0x0003A92F File Offset: 0x00038B2F
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnAfterSessionLaunched));
			}
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0003A94F File Offset: 0x00038B4F
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0003A951 File Offset: 0x00038B51
		private void OnAfterSessionLaunched(CampaignGameStarter campaignGameSystemStarter)
		{
			this.AddGameMenus(campaignGameSystemStarter);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0003A95C File Offset: 0x00038B5C
		private void AddGameMenus(CampaignGameStarter campaignGameSystemStarter)
		{
			campaignGameSystemStarter.AddGameMenu("naval_storyline_virtualport", "{=!}{VIRTUAL_PORT_TEXT}", new OnInitDelegate(this.virtual_port_menu_on_init), GameMenu.MenuOverlayType.SettlementWithCharacters, GameMenu.MenuFlags.None, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "repair_ships", "{=hqGD0o4E}Repair ships ({TOTAL_AMOUNT}{GOLD_ICON})", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_repair_ships_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_port_menu_repair_ships_on_consequence), false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "gather_reinforcements", "{=2NRLzk5K}Gather Reinforcements", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_gather_reinforcements_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_port_menu_gather_reinforcements_on_consequence), false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "trade", "{=GmcgoiGy}Trade", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_trade_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_port_menu_trade_on_consequence), false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "visit_port", "{=sq7Qoh4Z}Visit the port", new GameMenuOption.OnConditionDelegate(this.visit_port_menu_on_condition), new GameMenuOption.OnConsequenceDelegate(this.visit_port_menu_on_consequence), false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "naval_storyline_exit", "{=0hA4wOqV}Exit Story Mode", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_naval_storyline_exit_on_condition), delegate(MenuCallbackArgs x)
			{
				GameMenu.SwitchToMenu("naval_storyline_exit");
			}, false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_virtualport", "port_leave", "{=fbCbFqyj}Set sail", new GameMenuOption.OnConditionDelegate(this.virtual_port_menu_leave_on_condition), new GameMenuOption.OnConsequenceDelegate(this.virtual_port_menu_leave_on_consequence), true, -1, false, null);
			campaignGameSystemStarter.AddGameMenu("naval_storyline_exit", "{=dV92VE8i}When you leave story mode, you will be returned to Ostican. You can speak to Gunnar in port to try again later. Do you wish to continue?", null, GameMenu.MenuOverlayType.SettlementWithCharacters, GameMenu.MenuFlags.None, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_exit", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.naval_storyline_exit_continue_on_condition), delegate(MenuCallbackArgs x)
			{
				this.ExitStoryMode();
			}, false, -1, false, null);
			campaignGameSystemStarter.AddGameMenuOption("naval_storyline_exit", "cancel", "{=3CpNUnVl}Cancel", new GameMenuOption.OnConditionDelegate(this.naval_storyline_exit_cancel_on_condition), delegate(MenuCallbackArgs x)
			{
				GameMenu.SwitchToMenu("naval_storyline_virtualport");
			}, true, -1, false, null);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0003AB4C File Offset: 0x00038D4C
		public void virtual_port_menu_on_init(MenuCallbackArgs args)
		{
			MBTextManager.SetTextVariable("VIRTUAL_PORT_TEXT", new TextObject("{=2p7Z6OAb}You are at the port", null), false);
			if (MenuHelper.CheckAndOpenNextLocation(args))
			{
				return;
			}
			string backgroundMeshName = Settlement.CurrentSettlement.Culture.StringId + "_port";
			args.MenuContext.SetBackgroundMeshName(backgroundMeshName);
			args.MenuContext.SetAmbientSound("event:/map/ambient/node/settlements/2d/port");
			this.UpdateMenuLocations();
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				MBTextManager.SetTextVariable("VIRTUAL_PORT_TEXT", new TextObject("{=fs3uB3y4}Gunnar says to return after the siege is over.", null), false);
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0003ABD1 File Offset: 0x00038DD1
		private void UpdateMenuLocations()
		{
			Campaign.Current.GameMenuManager.MenuLocations.Clear();
			Campaign.Current.GameMenuManager.MenuLocations.Add(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("port"));
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0003AC0F File Offset: 0x00038E0F
		private static bool IsPortInteractionDisabled()
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			return currentSettlement == null || currentSettlement.IsUnderSiege;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0003AC24 File Offset: 0x00038E24
		private bool visit_port_menu_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			List<Location> locations = Settlement.CurrentSettlement.LocationComplex.FindAll((string x) => x == "port").ToList<Location>();
			MenuHelper.SetIssueAndQuestDataForLocations(args, locations);
			args.optionLeaveType = GameMenuOption.LeaveType.Mission;
			return true;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0003AC80 File Offset: 0x00038E80
		private void visit_port_menu_on_consequence(MenuCallbackArgs args)
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			Campaign.Current.GameMenuManager.NextLocation = LocationComplex.Current.GetLocationWithId("port");
			Campaign.Current.GameMenuManager.PreviousLocation = LocationComplex.Current.GetLocationWithId("center");
			PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(Campaign.Current.GameMenuManager.NextLocation, null, null, null);
			Campaign.Current.GameMenuManager.NextLocation = null;
			Campaign.Current.GameMenuManager.PreviousLocation = null;
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0003AD0C File Offset: 0x00038F0C
		private bool virtual_port_menu_repair_ships_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			float goldCostToRepairShips = this.GetGoldCostToRepairShips();
			if (goldCostToRepairShips > 0f)
			{
				if (goldCostToRepairShips > (float)Hero.MainHero.Gold)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=d0kbtGYn}You don't have enough gold.", null);
				}
				MBTextManager.SetTextVariable("TOTAL_AMOUNT", (int)goldCostToRepairShips);
				return true;
			}
			return false;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0003AD68 File Offset: 0x00038F68
		private float GetGoldCostToRepairShips()
		{
			float num = 0f;
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					num += Campaign.Current.Models.ShipCostModel.GetShipRepairCost(ship, PartyBase.MainParty);
				}
			}
			return num;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0003ADEC File Offset: 0x00038FEC
		private void virtual_port_menu_repair_ships_on_consequence(MenuCallbackArgs args)
		{
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.HitPoints < ship.MaxHitPoints)
				{
					RepairShipAction.Apply(ship, Settlement.CurrentSettlement);
				}
			}
			args.MenuContext.Refresh();
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0003AE60 File Offset: 0x00039060
		private bool virtual_port_menu_gather_reinforcements_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			args.optionLeaveType = GameMenuOption.LeaveType.DonateTroops;
			NavalStorylinePartyData navalStorylinePartyData;
			if (MobileParty.MainParty.IsNavalStorylineQuestParty(out navalStorylinePartyData) && navalStorylinePartyData != null && navalStorylinePartyData.IsQuestParty)
			{
				int num = (from s in PartyBase.MainParty.Ships
				where s.IsUsedByQuest
				select s).Count<Ship>();
				int num2 = 0;
				foreach (ShipTemplateStack shipTemplateStack in navalStorylinePartyData.Template.ShipHulls)
				{
					num2 += shipTemplateStack.MaxValue;
				}
				if (MobileParty.MainParty.MemberRoster.TotalManCount >= MobileParty.MainParty.Party.PartySizeLimit && num2 <= num)
				{
					args.IsEnabled = false;
					args.Tooltip = new TextObject("{=Tbg46Xm3}Party does not need any more reinforcement.", null);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0003AF64 File Offset: 0x00039164
		private void virtual_port_menu_gather_reinforcements_on_consequence(MenuCallbackArgs args)
		{
			NavalStorylinePartyData navalStorylinePartyData;
			if (MobileParty.MainParty.Party.IsNavalStorylineQuestParty(out navalStorylinePartyData) && navalStorylinePartyData != null && navalStorylinePartyData.IsQuestParty)
			{
				this.ReinforceMainParty(navalStorylinePartyData);
				args.MenuContext.Refresh();
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0003AFA4 File Offset: 0x000391A4
		private void ReinforceMainParty(NavalStorylinePartyData data)
		{
			int totalManCount = MobileParty.MainParty.MemberRoster.TotalManCount;
			int num = data.PartySize - totalManCount;
			int num2 = (int)NavalDLCHelpers.GetMaxPartySizeLimitFromTemplate(data.Template).ResultNumber;
			float num3 = (float)num / (float)num2;
			foreach (PartyTemplateStack partyTemplateStack in data.Template.Stacks)
			{
				CharacterObject character = partyTemplateStack.Character;
				int num4 = MathF.Floor((float)partyTemplateStack.MaxValue * num3);
				num -= num4;
				MobileParty.MainParty.MemberRoster.AddToCounts(character, num4, false, 0, 0, true, -1);
			}
			for (int i = 0; i < num; i++)
			{
				int index = MBRandom.RandomInt(data.Template.Stacks.Count);
				CharacterObject character2 = data.Template.Stacks[index].Character;
				MobileParty.MainParty.MemberRoster.AddToCounts(character2, 1, false, 0, 0, true, -1);
			}
			List<Ship> source = (from s in PartyBase.MainParty.Ships
			where s.IsUsedByQuest
			select s).ToList<Ship>();
			using (List<ShipTemplateStack>.Enumerator enumerator2 = data.Template.ShipHulls.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ShipTemplateStack stack = enumerator2.Current;
					int num5 = (from s in source
					where s.ShipHull.StringId == stack.ShipHull.StringId
					select s).Count<Ship>();
					if (num5 < stack.MaxValue)
					{
						for (int j = 0; j < stack.MaxValue - num5; j++)
						{
							Ship ship = new Ship(stack.ShipHull)
							{
								IsTradeable = false,
								IsUsedByQuest = true
							};
							ChangeShipOwnerAction.ApplyByMobilePartyCreation(PartyBase.MainParty, ship);
						}
					}
				}
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0003B1B8 File Offset: 0x000393B8
		private bool virtual_port_menu_trade_on_condition(MenuCallbackArgs args)
		{
			if (NavalStorylinePlayerTownVisitCampaignBehavior.IsPortInteractionDisabled())
			{
				return false;
			}
			bool shouldBeDisabled;
			TextObject disabledText;
			bool canPlayerDo = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, SettlementAccessModel.SettlementAction.Trade, out shouldBeDisabled, out disabledText);
			args.optionLeaveType = GameMenuOption.LeaveType.Trade;
			return MenuHelper.SetOptionProperties(args, canPlayerDo, shouldBeDisabled, disabledText);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0003B1FE File Offset: 0x000393FE
		private void virtual_port_menu_trade_on_consequence(MenuCallbackArgs args)
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			InventoryScreenHelper.OpenScreenAsTrade(Settlement.CurrentSettlement.ItemRoster, Settlement.CurrentSettlement.Town, InventoryScreenHelper.InventoryCategoryType.None, null);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0003B221 File Offset: 0x00039421
		private bool naval_storyline_exit_continue_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Continue;
			return true;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0003B22C File Offset: 0x0003942C
		private bool naval_storyline_exit_cancel_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return true;
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0003B237 File Offset: 0x00039437
		private bool virtual_port_menu_naval_storyline_exit_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Surrender;
			return true;
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0003B242 File Offset: 0x00039442
		private void ExitStoryMode()
		{
			NavalStorylineData.DeactivateNavalStoryline();
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0003B249 File Offset: 0x00039449
		private bool virtual_port_menu_leave_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.SetSail;
			return true;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0003B254 File Offset: 0x00039454
		private void virtual_port_menu_leave_on_consequence(MenuCallbackArgs args)
		{
			MobileParty.MainParty.SetSailAtPosition(Settlement.CurrentSettlement.PortPosition);
			PlayerEncounter.Finish(true);
		}
	}
}
