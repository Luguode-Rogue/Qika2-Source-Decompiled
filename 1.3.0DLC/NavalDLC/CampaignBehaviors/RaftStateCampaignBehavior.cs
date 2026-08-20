using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200017A RID: 378
	public class RaftStateCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060018F9 RID: 6393 RVA: 0x000ADFD8 File Offset: 0x000AC1D8
		public override void RegisterEvents()
		{
			CampaignEvents.OnMobilePartyRaftStateChangedEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.OnMobilePartyRaftStateChanged));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.HeroPrisonerReleased.AddNonSerializedListener(this, new Action<Hero, PartyBase, IFaction, EndCaptivityDetail, bool>(this.OnHeroPrisonerReleased));
			CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, new Action<PartyBase, Hero>(this.OnHeroPrisonerTaken));
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
			CampaignEvents.OnShipDestroyedEvent.AddNonSerializedListener(this, new Action<PartyBase, Ship, DestroyShipAction.ShipDestroyDetail>(this.OnShipDestroyed));
			CampaignEvents.OnPartyLeftArmyEvent.AddNonSerializedListener(this, new Action<MobileParty, Army>(this.OnPartyLeftArmy));
			CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
			CampaignEvents.CanHaveCampaignIssuesEvent.AddNonSerializedListener(this, new ReferenceAction<Hero, bool>(this.CanHaveCampaignIssues));
			CampaignEvents.OnPlayerCharacterChangedEvent.AddNonSerializedListener(this, new Action<Hero, Hero, MobileParty, bool>(this.OnPlayerCharacterChanged));
			CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x000AE0E4 File Offset: 0x000AC2E4
		public override void SyncData(IDataStore dataStore)
		{
			if (dataStore.IsLoading && MBSaveLoad.IsUpdatingGameVersion && MBSaveLoad.LastLoadedGameVersion < ApplicationVersion.FromString("v1.5.0.117599", 0))
			{
				Dictionary<Ship, List<ShipUpgradePiece>> dictionary = new Dictionary<Ship, List<ShipUpgradePiece>>();
				AnchorPoint anchorPoint = null;
				dataStore.SyncData<Dictionary<Ship, List<ShipUpgradePiece>>>("_playerCachedShips", ref dictionary);
				dataStore.SyncData<AnchorPoint>("_cachedAnchorPoint", ref anchorPoint);
				MBList<Ship> mblist = new MBList<Ship>();
				foreach (KeyValuePair<Ship, List<ShipUpgradePiece>> keyValuePair in dictionary)
				{
					Ship key = keyValuePair.Key;
					List<ShipUpgradePiece> value = keyValuePair.Value;
					key.CanHaveUnlockedPieces = true;
					foreach (ShipUpgradePiece shipUpgradePiece in value)
					{
						bool flag = false;
						foreach (KeyValuePair<string, ShipSlot> keyValuePair2 in key.ShipHull.AvailableSlots)
						{
							if (shipUpgradePiece.DoesPieceMatchSlot(keyValuePair2.Value) && key.GetPieceAtSlot(keyValuePair2.Key) != shipUpgradePiece)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							key.AddToUnlockedPieces(shipUpgradePiece);
						}
					}
					mblist.Add(key);
				}
				if (mblist.Count > 0 && anchorPoint != null)
				{
					Campaign.Current.PlayerDataForNavalAutoTravel = new PlayerDataForNavalAutoTravel(mblist, anchorPoint, null);
				}
			}
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x000AE27C File Offset: 0x000AC47C
		private void OnGameLoadFinished()
		{
			PlayerDataForNavalAutoTravel playerDataForNavalAutoTravel = Campaign.Current.PlayerDataForNavalAutoTravel;
			if (playerDataForNavalAutoTravel == null)
			{
				return;
			}
			AnchorPoint reservedAnchorPoint = playerDataForNavalAutoTravel.ReservedAnchorPoint;
			if (reservedAnchorPoint == null)
			{
				return;
			}
			reservedAnchorPoint.InitializeOnLoad(MobileParty.MainParty);
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x000AE2A4 File Offset: 0x000AC4A4
		private void OnSessionLaunched(CampaignGameStarter gameStarter)
		{
			gameStarter.AddGameMenu("player_raft_state", "{=5ROdLNNo}You no longer have a seaworthy ship. Your party will land on the nearest shore.", new OnInitDelegate(this.player_raft_state_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			gameStarter.AddGameMenuOption("player_raft_state", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.continue_condition), new GameMenuOption.OnConsequenceDelegate(this.player_raft_state_continue_on_consequence), false, -1, false, null);
			gameStarter.AddGameMenu("player_raft_state_after_prisoner", "{=BF4ybrgP}You are no longer a prisoner. Since you don't have a seaworthy ship, your party will land on the nearest shore.", new OnInitDelegate(this.player_raft_state_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			gameStarter.AddGameMenuOption("player_raft_state_after_prisoner", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.continue_condition), new GameMenuOption.OnConsequenceDelegate(this.player_raft_state_after_prisoner_on_consequence), false, -1, false, null);
			gameStarter.AddWaitGameMenu("player_raft_state_wait", "{=nxA52tGB}Your party is stranded at sea.", null, null, null, new OnTickDelegate(this.player_raft_state_menu_on_tick), GameMenu.MenuAndOptionType.WaitMenuHideProgressAndHoursOption, GameMenu.MenuOverlayType.None, 0f, GameMenu.MenuFlags.None, null);
			gameStarter.AddGameMenu("player_raft_state_end", "{=iQkp5KSA}Your party has washed ashore.", null, GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			gameStarter.AddGameMenuOption("player_raft_state_end", "continue", "{=DM6luo3c}Continue", new GameMenuOption.OnConditionDelegate(this.continue_condition), new GameMenuOption.OnConsequenceDelegate(this.player_raft_state_end_continue_on_consequence), false, -1, false, null);
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x000AE3BE File Offset: 0x000AC5BE
		[GameMenuInitializationHandler("player_raft_state")]
		[GameMenuInitializationHandler("player_raft_state_after_prisoner")]
		[GameMenuInitializationHandler("player_raft_state_wait")]
		public static void game_menu_player_raft_state_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("raft_state");
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x000AE3D0 File Offset: 0x000AC5D0
		[GameMenuInitializationHandler("player_raft_state_end")]
		public static void game_menu_player_raft_state_end_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("captive_at_sea_escape");
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x000AE3E2 File Offset: 0x000AC5E2
		private bool continue_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Continue;
			return true;
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x000AE3F0 File Offset: 0x000AC5F0
		private void player_raft_state_end_continue_on_consequence(MenuCallbackArgs args)
		{
			GameMenu.ExitToLast();
			PlayerDataForNavalAutoTravel playerDataForNavalAutoTravel = Campaign.Current.PlayerDataForNavalAutoTravel;
			MBReadOnlyList<Ship> mbreadOnlyList = (playerDataForNavalAutoTravel != null) ? playerDataForNavalAutoTravel.ReservedShips : null;
			PlayerDataForNavalAutoTravel playerDataForNavalAutoTravel2 = Campaign.Current.PlayerDataForNavalAutoTravel;
			AnchorPoint anchorPoint = (playerDataForNavalAutoTravel2 != null) ? playerDataForNavalAutoTravel2.ReservedAnchorPoint : null;
			if (mbreadOnlyList != null && mbreadOnlyList.Count > 0 && anchorPoint != null)
			{
				this.GiveCachedShipsToMainParty(mbreadOnlyList);
				MobileParty.MainParty.SetAnchor(anchorPoint);
				Campaign.Current.PlayerDataForNavalAutoTravel = null;
			}
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x000AE45C File Offset: 0x000AC65C
		private void player_raft_state_menu_on_tick(MenuCallbackArgs args, CampaignTime dt)
		{
			if (!MobileParty.MainParty.IsCurrentlyAtSea)
			{
				GameMenu.SwitchToMenu("player_raft_state_end");
				MobileParty.MainParty.SetMoveGoToPoint(MobileParty.MainParty.Position, MobileParty.MainParty.NavigationCapability);
			}
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x000AE494 File Offset: 0x000AC694
		private void player_raft_state_after_prisoner_on_consequence(MenuCallbackArgs args)
		{
			Campaign.Current.TimeControlMode = CampaignTimeControlMode.StoppableFastForward;
			if (!MobileParty.MainParty.IsInRaftState)
			{
				if (MobileParty.MainParty.Ships.Count > 0)
				{
					AnchorPoint anchorPoint = new AnchorPoint(MobileParty.MainParty.Anchor);
					MBList<Ship> mblist = new MBList<Ship>();
					for (int i = MobileParty.MainParty.Ships.Count - 1; i >= 0; i--)
					{
						Ship ship = MobileParty.MainParty.Ships[i];
						mblist.Add(ship);
						ChangeShipOwnerAction.ApplyByTemporarilyRemovingShipsFromPlayer(ship);
					}
					Campaign.Current.PlayerDataForNavalAutoTravel = new PlayerDataForNavalAutoTravel(mblist, anchorPoint, null);
				}
				RaftStateCampaignBehavior.HandleRaftStateActivate(MobileParty.MainParty, null);
			}
			GameMenu.SwitchToMenu("player_raft_state_wait");
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x000AE541 File Offset: 0x000AC741
		private void player_raft_state_continue_on_consequence(MenuCallbackArgs args)
		{
			Campaign.Current.TimeControlMode = CampaignTimeControlMode.StoppableFastForward;
			if (!MobileParty.MainParty.IsInRaftState)
			{
				RaftStateCampaignBehavior.HandleRaftStateActivate(MobileParty.MainParty, null);
			}
			GameMenu.SwitchToMenu("player_raft_state_wait");
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x000AE56F File Offset: 0x000AC76F
		private void player_raft_state_on_init(MenuCallbackArgs args)
		{
			Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x000AE57C File Offset: 0x000AC77C
		private static void HandleRaftStateActivate(MobileParty mobileParty, MapEvent mapEvent)
		{
			if (mobileParty.HasLandNavigationCapability)
			{
				RaftStateChangeAction.ActivateRaftStateForParty(mobileParty);
				return;
			}
			if (mobileParty.IsCaravan && mobileParty.LeaderHero != null)
			{
				mobileParty.LeaderHero.ChangeState(Hero.CharacterStates.Fugitive);
			}
			DestroyPartyAction.Apply((mapEvent != null) ? mapEvent.Winner.LeaderParty : null, mobileParty);
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x000AE5CB File Offset: 0x000AC7CB
		private bool ShouldActivateRaftStateForMobileParty(MobileParty mobileParty)
		{
			return mobileParty.IsCurrentlyAtSea && !mobileParty.IsInRaftState && !mobileParty.HasNavalNavigationCapability && mobileParty.IsActive;
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x000AE5ED File Offset: 0x000AC7ED
		private void ConsiderMemberAndArmyRaftStateStatus(MobileParty party, Army army)
		{
			if (this.ShouldActivateRaftStateForMobileParty(party))
			{
				RaftStateCampaignBehavior.HandleRaftStateActivate(party, party.MapEvent);
			}
			if (army != null && army.LeaderParty.IsCurrentlyAtSea && !army.LeaderParty.HasNavalNavigationCapability)
			{
				DisbandArmyAction.ApplyByNoShip(army);
			}
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x000AE627 File Offset: 0x000AC827
		private void ConsiderArmyRaftState(MobileParty mobileParty)
		{
			if (!mobileParty.Army.LeaderParty.HasNavalNavigationCapability)
			{
				DisbandArmyAction.ApplyByNoShip(mobileParty.Army);
				return;
			}
			mobileParty.Army = null;
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x000AE650 File Offset: 0x000AC850
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			foreach (PartyBase partyBase in mapEvent.InvolvedParties.ToList<PartyBase>())
			{
				if (partyBase.IsMobile && this.ShouldActivateRaftStateForMobileParty(partyBase.MobileParty))
				{
					if (partyBase.MobileParty.Army != null)
					{
						this.ConsiderMemberAndArmyRaftStateStatus(partyBase.MobileParty, partyBase.MobileParty.Army);
					}
					else
					{
						RaftStateCampaignBehavior.HandleRaftStateActivate(partyBase.MobileParty, mapEvent);
					}
				}
			}
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000AE6EC File Offset: 0x000AC8EC
		private void OnShipDestroyed(PartyBase owner, Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			if (owner != null && owner.MapEvent == null && owner.IsMobile && this.ShouldActivateRaftStateForMobileParty(owner.MobileParty))
			{
				if (owner.MobileParty.Army != null)
				{
					this.ConsiderMemberAndArmyRaftStateStatus(owner.MobileParty, owner.MobileParty.Army);
					return;
				}
				RaftStateCampaignBehavior.HandleRaftStateActivate(owner.MobileParty, null);
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x000AE74B File Offset: 0x000AC94B
		private void OnPartyLeftArmy(MobileParty party, Army army)
		{
			if (party.IsCurrentlyAtSea || army.LeaderParty.IsCurrentlyAtSea)
			{
				this.ConsiderMemberAndArmyRaftStateStatus(party, army);
			}
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x000AE76A File Offset: 0x000AC96A
		private void OnHeroPrisonerTaken(PartyBase party, Hero hero)
		{
			if (hero == Hero.MainHero && MobileParty.MainParty.IsInRaftState)
			{
				RaftStateChangeAction.DeactivateRaftStateForParty(MobileParty.MainParty);
			}
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x000AE78A File Offset: 0x000AC98A
		private void OnSettlementEntered(MobileParty mobileParty, Settlement settlement, Hero hero)
		{
			if (mobileParty != null && mobileParty.IsInRaftState)
			{
				Debug.FailedAssert("this should not be possible natively.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\RaftStateCampaignBehavior.cs", "OnSettlementEntered", 325);
				RaftStateChangeAction.DeactivateRaftStateForParty(MobileParty.MainParty);
			}
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x000AE7BA File Offset: 0x000AC9BA
		private void OnHeroPrisonerReleased(Hero prisoner, PartyBase party, IFaction capturerFaction, EndCaptivityDetail detail, bool showNotification = true)
		{
			if (prisoner != Hero.MainHero)
			{
				MakeHeroFugitiveAction.Apply(prisoner, false);
				return;
			}
			if (MobileParty.MainParty.IsCurrentlyAtSea)
			{
				GameMenu.ActivateGameMenu("player_raft_state_after_prisoner");
			}
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x000AE7E4 File Offset: 0x000AC9E4
		public void OnPlayerCharacterChanged(Hero oldPlayer, Hero newPlayer, MobileParty newMainParty, bool isMainPartyChanged)
		{
			if (this.ShouldActivateRaftStateForMobileParty(newMainParty))
			{
				RaftStateChangeAction.ActivateRaftStateForParty(newMainParty);
			}
			else
			{
				PlayerDataForNavalAutoTravel playerDataForNavalAutoTravel = Campaign.Current.PlayerDataForNavalAutoTravel;
				bool flag;
				if (playerDataForNavalAutoTravel == null)
				{
					flag = false;
				}
				else
				{
					MBReadOnlyList<Ship> reservedShips = playerDataForNavalAutoTravel.ReservedShips;
					int? num = (reservedShips != null) ? new int?(reservedShips.Count) : null;
					int num2 = 0;
					flag = (num.GetValueOrDefault() > num2 & num != null);
				}
				if (flag)
				{
					this.GiveCachedShipsToMainParty(Campaign.Current.PlayerDataForNavalAutoTravel.ReservedShips);
					Campaign.Current.PlayerDataForNavalAutoTravel = null;
				}
			}
			Army army = newMainParty.Army;
			if (army != null && army.LeaderParty.IsCurrentlyAtSea && !army.LeaderParty.HasNavalNavigationCapability)
			{
				DisbandArmyAction.ApplyByNoShip(army);
			}
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x000AE892 File Offset: 0x000ACA92
		private void OnMobilePartyRaftStateChanged(MobileParty mobileParty)
		{
			if (mobileParty.IsMainParty && mobileParty.IsActive && mobileParty.IsInRaftState)
			{
				GameMenu.ActivateGameMenu("player_raft_state");
			}
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x000AE8B8 File Offset: 0x000ACAB8
		private void GiveCachedShipsToMainParty(MBReadOnlyList<Ship> playerShips)
		{
			foreach (Ship ship in playerShips)
			{
				ChangeShipOwnerAction.ApplyByGivingBackShipsToPlayer(ship);
			}
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x000AE904 File Offset: 0x000ACB04
		private void CanHaveCampaignIssues(Hero hero, ref bool canHaveCampaignIssues)
		{
			if (hero.PartyBelongedTo != null & canHaveCampaignIssues)
			{
				canHaveCampaignIssues = !hero.PartyBelongedTo.IsCurrentlyAtSea;
			}
		}
	}
}
