using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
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
	// Token: 0x02000005 RID: 5
	public class NavalCustomBattleScoreboardVM : CustomBattleScoreboardVM
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00003E10 File Offset: 0x00002010
		public static NavalCustomBattleScoreboardVM Create(Mission mission, BattleScoreContext scoreboardContext = null)
		{
			return new NavalCustomBattleScoreboardVM(scoreboardContext ?? new CustomBattleScoreContext(mission));
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003E22 File Offset: 0x00002022
		private NavalCustomBattleScoreboardVM(BattleScoreContext scoreboardContext) : base(scoreboardContext)
		{
			SPScoreboardShipVM.GetTooltip = new Func<SPScoreboardShipVM, List<TooltipProperty>>(this.GetShipTooltip);
			base.IsNavalBattle = true;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003E4E File Offset: 0x0000204E
		public override void Initialize(IMissionScreen missionScreen, Mission mission, Action releaseSimulationSources, Action<bool> onToggle)
		{
			base.Initialize(missionScreen, mission, releaseSimulationSources, onToggle);
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003E6C File Offset: 0x0000206C
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._navalShipsLogic != null)
			{
				this.UpdateTeamShips(false, true, false);
				for (int i = 0; i < base.Attackers.Ships.Count; i++)
				{
					SPScoreboardShipVM spscoreboardShipVM = base.Attackers.Ships[i];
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
					spscoreboardShipVM.IsRetreated = !flag;
				}
				for (int j = 0; j < base.Defenders.Ships.Count; j++)
				{
					SPScoreboardShipVM spscoreboardShipVM3 = base.Defenders.Ships[j];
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
					spscoreboardShipVM3.IsRetreated = !flag2;
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003FA0 File Offset: 0x000021A0
		public override void OnFinalize()
		{
			base.OnFinalize();
			SPScoreboardShipVM.GetTooltip = null;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003FAE File Offset: 0x000021AE
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this.UpdateTeamShips(true, true, true);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00003FC0 File Offset: 0x000021C0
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
					base.Attackers.GetShipAddIfNotExists(missionShip.ShipOrigin, missionShip.ShipOrigin.Hull.Type.ToString(), null, Mission.Current.AttackerTeam.TeamSide, (int)missionShip.FormationIndex);
				}
				for (int l = 0; l < mblist2.Count; l++)
				{
					MissionShip missionShip2 = mblist2[l];
					base.Attackers.GetShipAddIfNotExists(missionShip2.ShipOrigin, missionShip2.ShipOrigin.Hull.Type.ToString(), null, Mission.Current.AttackerAllyTeam.TeamSide, (int)missionShip2.FormationIndex);
				}
				for (int m = 0; m < mblist3.Count; m++)
				{
					MissionShip missionShip3 = mblist3[m];
					base.Defenders.GetShipAddIfNotExists(missionShip3.ShipOrigin, missionShip3.ShipOrigin.Hull.Type.ToString(), null, Mission.Current.DefenderTeam.TeamSide, (int)missionShip3.FormationIndex);
				}
				for (int n = 0; n < mblist4.Count; n++)
				{
					MissionShip missionShip4 = mblist4[n];
					base.Defenders.GetShipAddIfNotExists(missionShip4.ShipOrigin, missionShip4.ShipOrigin.Hull.Type.ToString(), null, Mission.Current.DefenderAllyTeam.TeamSide, (int)missionShip4.FormationIndex);
				}
			}
			if (sort)
			{
				base.Attackers.Ships.Sort(this._scoreboardShipComparer);
				base.Defenders.Ships.Sort(this._scoreboardShipComparer);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000042FC File Offset: 0x000024FC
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

		// Token: 0x04000004 RID: 4
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000005 RID: 5
		private readonly NavalCustomBattleScoreboardVM.ScoreboardShipComparer _scoreboardShipComparer = new NavalCustomBattleScoreboardVM.ScoreboardShipComparer();

		// Token: 0x02000045 RID: 69
		private class ScoreboardShipComparer : IComparer<SPScoreboardShipVM>
		{
			// Token: 0x060004F0 RID: 1264 RVA: 0x000163EC File Offset: 0x000145EC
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
				return this.ResolveEquality(x, y);
			}

			// Token: 0x060004F1 RID: 1265 RVA: 0x00016458 File Offset: 0x00014658
			private int ResolveEquality(SPScoreboardShipVM x, SPScoreboardShipVM y)
			{
				return y.Ship.MaxHitPoints.CompareTo(x.Ship.MaxHitPoints);
			}
		}
	}
}
