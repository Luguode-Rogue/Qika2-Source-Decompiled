using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.Missions.BattleScore;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using SandBox.ViewModelCollection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.BattleScore;
using TaleWorlds.MountAndBlade.ViewModelCollection;
using TaleWorlds.MountAndBlade.ViewModelCollection.Scoreboard;

namespace NavalDLC.ViewModelCollection
{
	// Token: 0x02000006 RID: 6
	public class NavalScoreboardVM : SPScoreboardVM
	{
		// Token: 0x06000013 RID: 19 RVA: 0x0000465C File Offset: 0x0000285C
		public new static NavalScoreboardVM CreateSimulation(BattleSimulation simulation)
		{
			return new NavalScoreboardVM(new NavalSimulationBattleScoreContext(simulation), simulation);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000466A File Offset: 0x0000286A
		public new static NavalScoreboardVM CreateMission(Mission mission)
		{
			return new NavalScoreboardVM(new NavalBattleScoreContext(mission), null);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00004678 File Offset: 0x00002878
		public new static NavalScoreboardVM CreateCustom(BattleScoreContext battleScoreContext, BattleSimulation simulation = null)
		{
			return new NavalScoreboardVM(battleScoreContext, simulation);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00004681 File Offset: 0x00002881
		private NavalScoreboardVM(BattleScoreContext scoreboardContext, BattleSimulation simulation) : base(scoreboardContext, simulation)
		{
			SPScoreboardShipVM.GetTooltip = new Func<SPScoreboardShipVM, List<TooltipProperty>>(this.GetShipTooltip);
			base.IsNavalBattle = true;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000046B0 File Offset: 0x000028B0
		public override void Initialize(IMissionScreen missionScreen, Mission mission, Action releaseSimulationSources, Action<bool> onToggle)
		{
			base.Initialize(missionScreen, mission, releaseSimulationSources, onToggle);
			if (base.IsSimulation)
			{
				MobileParty mainParty = MobileParty.MainParty;
				MapEvent mapEvent = (mainParty != null) ? mainParty.MapEvent : null;
				if (mapEvent == null || (!mapEvent.IsNavalMapEvent && !MapEventHelper.IsNavalRaid(mapEvent)))
				{
					Debug.FailedAssert("Naval scoreboard initialized in simulation mode, but the current map event isn't naval!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalScoreboardVM.cs", "Initialize", 58);
					return;
				}
			}
			else
			{
				Mission mission2 = Mission.Current;
				if (mission2 == null || (!mission2.IsNavalBattle && !mission2.IsNavalRaidBattle))
				{
					Debug.FailedAssert("Naval scoreboard initialized in mission mode, but the current mission isn't naval!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC.ViewModelCollection\\NavalScoreboardVM.cs", "Initialize", 68);
					return;
				}
			}
			if (base.IsSimulation)
			{
				bool flag = MobileParty.MainParty.MapEvent.PlayerSide == BattleSideEnum.Attacker;
				foreach (Ship ship in MobileParty.MainParty.MapEvent.AttackerSide.SimulationShipList)
				{
					TeamSideEnum teamSideEnum;
					if (flag)
					{
						if (ship.Owner != PartyBase.MainParty)
						{
							Army army = MobileParty.MainParty.Army;
							if (army == null || !army.DoesLeaderPartyAndAttachedPartiesContain(ship.Owner.MobileParty))
							{
								teamSideEnum = TeamSideEnum.PlayerAllyTeam;
								goto IL_104;
							}
						}
						teamSideEnum = TeamSideEnum.PlayerTeam;
					}
					else
					{
						teamSideEnum = TeamSideEnum.EnemyTeam;
					}
					IL_104:
					base.Attackers.GetShipAddIfNotExists(ship, ship.ShipHull.Type.ToString(), ship.Owner, teamSideEnum, 10);
				}
				MobileParty mainParty2 = MobileParty.MainParty;
				if (!MapEventHelper.IsNavalRaid((mainParty2 != null) ? mainParty2.MapEvent : null))
				{
					foreach (Ship ship2 in MobileParty.MainParty.MapEvent.DefenderSide.SimulationShipList)
					{
						TeamSideEnum teamSideEnum2;
						if (flag)
						{
							teamSideEnum2 = TeamSideEnum.EnemyTeam;
						}
						else
						{
							if (ship2.Owner != PartyBase.MainParty)
							{
								Army army2 = MobileParty.MainParty.Army;
								if (army2 == null || !army2.DoesLeaderPartyAndAttachedPartiesContain(ship2.Owner.MobileParty))
								{
									teamSideEnum2 = TeamSideEnum.PlayerAllyTeam;
									goto IL_1D6;
								}
							}
							teamSideEnum2 = TeamSideEnum.PlayerTeam;
						}
						IL_1D6:
						base.Defenders.GetShipAddIfNotExists(ship2, ship2.ShipHull.Type.ToString(), ship2.Owner, teamSideEnum2, 10);
					}
				}
				base.Attackers.Ships.Sort(this._scoreboardShipComparer);
				base.Defenders.Ships.Sort(this._scoreboardShipComparer);
				return;
			}
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000493C File Offset: 0x00002B3C
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (base.IsSimulation)
			{
				for (int i = 0; i < base.Attackers.Ships.Count; i++)
				{
					base.Attackers.Ships[i].CurrentHealth = base.Attackers.Ships[i].Ship.HitPoints;
				}
				for (int j = 0; j < base.Defenders.Ships.Count; j++)
				{
					base.Defenders.Ships[j].CurrentHealth = base.Defenders.Ships[j].Ship.HitPoints;
				}
				return;
			}
			if (this._navalShipsLogic != null)
			{
				this.UpdateTeamShips(false, true, false);
				for (int k = 0; k < base.Attackers.Ships.Count; k++)
				{
					SPScoreboardShipVM spscoreboardShipVM = base.Attackers.Ships[k];
					ShipAssignment shipAssignment;
					bool flag = this._navalShipsLogic.FindAssignmentOfShipOrigin(spscoreboardShipVM.Ship, out shipAssignment);
					spscoreboardShipVM.CurrentHealth = spscoreboardShipVM.Ship.HitPoints;
					SPScoreboardShipVM spscoreboardShipVM2 = spscoreboardShipVM;
					bool isInactive;
					if (flag)
					{
						Formation formation = shipAssignment.Formation;
						isInactive = (formation != null && formation.CountOfUnits == 0);
					}
					else
					{
						isInactive = true;
					}
					spscoreboardShipVM2.IsInactive = isInactive;
					spscoreboardShipVM.IsRetreated = (!flag && spscoreboardShipVM.CurrentHealth > 0f);
				}
				for (int l = 0; l < base.Defenders.Ships.Count; l++)
				{
					SPScoreboardShipVM spscoreboardShipVM3 = base.Defenders.Ships[l];
					ShipAssignment shipAssignment2;
					bool flag2 = this._navalShipsLogic.FindAssignmentOfShipOrigin(spscoreboardShipVM3.Ship, out shipAssignment2);
					spscoreboardShipVM3.CurrentHealth = spscoreboardShipVM3.Ship.HitPoints;
					SPScoreboardShipVM spscoreboardShipVM4 = spscoreboardShipVM3;
					bool isInactive2;
					if (flag2)
					{
						Formation formation2 = shipAssignment2.Formation;
						isInactive2 = (formation2 != null && formation2.CountOfUnits == 0);
					}
					else
					{
						isInactive2 = true;
					}
					spscoreboardShipVM4.IsInactive = isInactive2;
					spscoreboardShipVM3.IsRetreated = (!flag2 && spscoreboardShipVM3.CurrentHealth > 0f);
				}
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00004B3D File Offset: 0x00002D3D
		public override void OnFinalize()
		{
			base.OnFinalize();
			SPScoreboardShipVM.GetTooltip = null;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004B4B File Offset: 0x00002D4B
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this.UpdateTeamShips(true, true, true);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004B5C File Offset: 0x00002D5C
		private void UpdateTeamShips(bool removeOld, bool addNew, bool sort)
		{
			if (removeOld)
			{
				for (int i = base.Attackers.Ships.Count - 1; i >= 0; i--)
				{
					ShipAssignment shipAssignment;
					if (!this._navalShipsLogic.FindAssignmentOfShipOrigin(base.Attackers.Ships[i].Ship, out shipAssignment))
					{
						base.Attackers.Ships.RemoveAt(i);
					}
				}
				for (int j = base.Defenders.Ships.Count - 1; j >= 0; j--)
				{
					ShipAssignment shipAssignment;
					if (!this._navalShipsLogic.FindAssignmentOfShipOrigin(base.Defenders.Ships[j].Ship, out shipAssignment))
					{
						base.Defenders.Ships.RemoveAt(j);
					}
				}
			}
			if (addNew)
			{
				MBList<MissionShip> mblist = new MBList<MissionShip>();
				this._navalShipsLogic.FillTeamShips(Mission.Current.AttackerTeam.TeamSide, mblist);
				MBList<MissionShip> mblist2 = new MBList<MissionShip>();
				if (Mission.Current.AttackerAllyTeam != null)
				{
					this._navalShipsLogic.FillTeamShips(Mission.Current.AttackerAllyTeam.TeamSide, mblist2);
				}
				MBList<MissionShip> mblist3 = new MBList<MissionShip>();
				this._navalShipsLogic.FillTeamShips(Mission.Current.DefenderTeam.TeamSide, mblist3);
				MBList<MissionShip> mblist4 = new MBList<MissionShip>();
				if (Mission.Current.DefenderAllyTeam != null)
				{
					this._navalShipsLogic.FillTeamShips(Mission.Current.DefenderAllyTeam.TeamSide, mblist4);
				}
				for (int k = 0; k < mblist.Count; k++)
				{
					MissionShip missionShip = mblist[k];
					base.Attackers.GetShipAddIfNotExists(missionShip.ShipOrigin, missionShip.ShipOrigin.Hull.Type.ToString(), (missionShip.ShipOrigin as Ship).Owner, Mission.Current.AttackerTeam.TeamSide, (int)missionShip.FormationIndex);
				}
				for (int l = 0; l < mblist2.Count; l++)
				{
					MissionShip missionShip2 = mblist2[l];
					base.Attackers.GetShipAddIfNotExists(missionShip2.ShipOrigin, missionShip2.ShipOrigin.Hull.Type.ToString(), (missionShip2.ShipOrigin as Ship).Owner, Mission.Current.AttackerAllyTeam.TeamSide, (int)missionShip2.FormationIndex);
				}
				for (int m = 0; m < mblist3.Count; m++)
				{
					MissionShip missionShip3 = mblist3[m];
					base.Defenders.GetShipAddIfNotExists(missionShip3.ShipOrigin, missionShip3.ShipOrigin.Hull.Type.ToString(), (missionShip3.ShipOrigin as Ship).Owner, Mission.Current.DefenderTeam.TeamSide, (int)missionShip3.FormationIndex);
				}
				for (int n = 0; n < mblist4.Count; n++)
				{
					MissionShip missionShip4 = mblist4[n];
					base.Defenders.GetShipAddIfNotExists(missionShip4.ShipOrigin, missionShip4.ShipOrigin.Hull.Type.ToString(), (missionShip4.ShipOrigin as Ship).Owner, Mission.Current.DefenderAllyTeam.TeamSide, (int)missionShip4.FormationIndex);
				}
			}
			if (sort)
			{
				base.Attackers.Ships.Sort(this._scoreboardShipComparer);
				base.Defenders.Ships.Sort(this._scoreboardShipComparer);
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00004ED8 File Offset: 0x000030D8
		private List<TooltipProperty> GetShipTooltip(SPScoreboardShipVM shipVM)
		{
			IShipOrigin ship = shipVM.Ship;
			List<TooltipProperty> list = new List<TooltipProperty>
			{
				new TooltipProperty(ship.Name.ToString(), string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.Title)
			};
			if (shipVM.IsRetreated)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=w6Wa3lSL}Retreated", null).ToString(), -1, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			else if (shipVM.IsDestroyed)
			{
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=w8Yzf0F0}Destroyed", null).ToString(), -1, false, TooltipProperty.TooltipPropertyFlags.None));
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			if (shipVM.Owner != null)
			{
				list.Add(new TooltipProperty(GameTexts.FindText("str_owner", null).ToString(), shipVM.Owner.Name.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			list.Add(new TooltipProperty(new TextObject("{=wEmx6fZi}Hull", null).ToString(), ship.Hull.Name.ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			list.Add(new TooltipProperty(new TextObject("{=sqdzHOPe}Class", null).ToString(), GameTexts.FindText("str_ship_type", ship.Hull.Type.ToString().ToLowerInvariant()).ToString(), 0, false, TooltipProperty.TooltipPropertyFlags.None));
			string value = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null).SetTextVariable("LEFT", (int)ship.HitPoints).SetTextVariable("RIGHT", (int)ship.MaxHitPoints).ToString();
			list.Add(new TooltipProperty(new TextObject("{=oBbiVeKE}Hit Points", null).ToString(), value, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			ShipAssignment shipAssignment;
			if (this._navalShipsLogic != null && this._navalShipsLogic.FindAssignmentOfShipOrigin(ship, out shipAssignment) && shipAssignment.MissionShip != null)
			{
				TextObject textObject = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null);
				string tag = "LEFT";
				Formation formation = shipAssignment.MissionShip.Formation;
				string value2 = textObject.SetTextVariable(tag, (formation != null) ? formation.CountOfUnits : 0).SetTextVariable("RIGHT", shipAssignment.MissionShip.CrewSizeOnMainDeck).ToString();
				list.Add(new TooltipProperty(new TextObject("{=aClquusd}Troop Count", null).ToString(), value2, 0, false, TooltipProperty.TooltipPropertyFlags.None));
			}
			List<ShipSlotAndPieceName> shipSlotAndPieceNames = ship.GetShipSlotAndPieceNames();
			if (shipSlotAndPieceNames.Count > 0)
			{
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.DefaultSeperator)
				{
					OnlyShowWhenExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, new TextObject("{=zMvUzdKR}Ship Upgrades", null).ToString(), -1, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenExtended = true
				});
				foreach (ShipSlotAndPieceName shipSlotAndPieceName in shipSlotAndPieceNames)
				{
					list.Add(new TooltipProperty(shipSlotAndPieceName.SlotName, shipSlotAndPieceName.PieceName, 0, false, TooltipProperty.TooltipPropertyFlags.None)
					{
						OnlyShowWhenExtended = true
					});
				}
			}
			if (shipSlotAndPieceNames.Count > 0)
			{
				if (Input.IsGamepadActive)
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.GetHotKeyGameText("MapHotKeyCategory", "MapFollowModifier").ToString());
				}
				else
				{
					GameTexts.SetVariable("EXTEND_KEY", Game.Current.GameTextManager.FindText("str_game_key_text", "anyalt").ToString());
				}
				list.Add(new TooltipProperty(string.Empty, string.Empty, 0, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenNotExtended = true
				});
				list.Add(new TooltipProperty(string.Empty, GameTexts.FindText("str_map_tooltip_info", null).ToString(), -1, false, TooltipProperty.TooltipPropertyFlags.None)
				{
					OnlyShowWhenNotExtended = true
				});
			}
			return list;
		}

		// Token: 0x04000006 RID: 6
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000007 RID: 7
		private readonly NavalScoreboardVM.ScoreboardShipComparer _scoreboardShipComparer = new NavalScoreboardVM.ScoreboardShipComparer();

		// Token: 0x02000046 RID: 70
		private class ScoreboardShipComparer : IComparer<SPScoreboardShipVM>
		{
			// Token: 0x060004F3 RID: 1267 RVA: 0x0001648C File Offset: 0x0001468C
			public int Compare(SPScoreboardShipVM x, SPScoreboardShipVM y)
			{
				int num = y.IsPlayerTeam.CompareTo(x.IsPlayerTeam);
				if (num != 0)
				{
					return num;
				}
				num = y.FormationIndex.CompareTo(x.FormationIndex);
				if (num != 0)
				{
					return num;
				}
				bool isPlayerShip = x.Ship.IsPlayerShip;
				num = y.Ship.IsPlayerShip.CompareTo(isPlayerShip);
				if (num != 0)
				{
					return num;
				}
				IBattleCombatant owner = x.Owner;
				string text = ((owner != null) ? owner.Name.ToString() : null) ?? string.Empty;
				IBattleCombatant owner2 = y.Owner;
				string strB = ((owner2 != null) ? owner2.Name.ToString() : null) ?? string.Empty;
				num = text.CompareTo(strB);
				if (num != 0)
				{
					return num;
				}
				return this.ResolveEquality(x, y);
			}

			// Token: 0x060004F4 RID: 1268 RVA: 0x00016548 File Offset: 0x00014748
			private int ResolveEquality(SPScoreboardShipVM x, SPScoreboardShipVM y)
			{
				return (y.Ship as Ship).ShipHull.Value.CompareTo((x.Ship as Ship).ShipHull.Value);
			}
		}
	}
}
