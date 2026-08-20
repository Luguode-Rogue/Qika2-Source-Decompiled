using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.ComponentInterfaces;
using NavalDLC.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200016E RID: 366
	public class NavalForceStartNavalMissionCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001830 RID: 6192 RVA: 0x000A545C File Offset: 0x000A365C
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.OnTick));
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x000A548C File Offset: 0x000A368C
		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			this.AddGameMenus(starter);
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x000A5495 File Offset: 0x000A3695
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x000A5498 File Offset: 0x000A3698
		private void AddGameMenus(CampaignGameStarter starter)
		{
			starter.AddGameMenuOption("encounter", "attack_naval", "{=!}Start Naval Mission (Cheat)", delegate(MenuCallbackArgs args)
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Mission;
				return true;
			}, new GameMenuOption.OnConsequenceDelegate(this.StartNavalBattle), false, 2, false, null);
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x000A54E9 File Offset: 0x000A36E9
		private void OnTick(float dt)
		{
			if (NavalForceStartNavalMissionCampaignBehavior._forceStartNavalMission && GameStateManager.Current.ActiveState is MapState)
			{
				this.StartNavalMissionFromCheats();
				NavalForceStartNavalMissionCampaignBehavior._forceStartNavalMission = false;
			}
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x000A5510 File Offset: 0x000A3710
		private void HealPartiesInPlayerEncounterCheat()
		{
			foreach (MapEventParty mapEventParty in MapEvent.PlayerMapEvent.PartiesOnSide(PlayerEncounter.Current.PlayerSide))
			{
				PartyBase party = mapEventParty.Party;
				for (int i = 0; i < party.MemberRoster.Count; i++)
				{
					TroopRosterElement elementCopyAtIndex = party.MemberRoster.GetElementCopyAtIndex(i);
					if (elementCopyAtIndex.Character.IsHero)
					{
						elementCopyAtIndex.Character.HeroObject.Heal(elementCopyAtIndex.Character.HeroObject.MaxHitPoints, false);
					}
					else
					{
						party.AddToMemberRosterElementAtIndex(i, 0, -party.MemberRoster.GetElementWoundedNumber(i));
					}
				}
			}
			foreach (MapEventParty mapEventParty2 in MapEvent.PlayerMapEvent.PartiesOnSide(PlayerEncounter.Current.OpponentSide))
			{
				PartyBase party2 = mapEventParty2.Party;
				for (int j = 0; j < party2.MemberRoster.Count; j++)
				{
					TroopRosterElement elementCopyAtIndex2 = party2.MemberRoster.GetElementCopyAtIndex(j);
					if (elementCopyAtIndex2.Character.IsHero)
					{
						elementCopyAtIndex2.Character.HeroObject.Heal(elementCopyAtIndex2.Character.HeroObject.MaxHitPoints, false);
					}
					else
					{
						party2.AddToMemberRosterElementAtIndex(j, 0, -party2.MemberRoster.GetElementWoundedNumber(j));
					}
				}
			}
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x000A56A4 File Offset: 0x000A38A4
		private void StartNavalMissionFromCheats()
		{
			this.StartNavalMissionWithHandlingCheat();
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x000A56AC File Offset: 0x000A38AC
		private void StartNavalMissionWithHandlingCheat()
		{
			PartyBase mainParty = PartyBase.MainParty;
			if (PlayerEncounter.Current == null)
			{
				this.SetupTeamForEncounterCheat(TeamSideEnum.PlayerTeam, mainParty);
				if (this._enemyParty == null)
				{
					IEnumerable<MobileParty> e = from x in MobileParty.AllLordParties
					where x.IsActive
					select x;
					this._enemyParty = e.GetRandomElementInefficiently<MobileParty>().Party;
					this._enemyParty.MemberRoster.Clear();
				}
				this.SetupTeamForEncounterCheat(TeamSideEnum.EnemyTeam, this._enemyParty);
				if (this._enemyParty.Position.IsOnLand)
				{
					CampaignVec2 position = NavigationHelper.FindPointAroundPosition((from x in Campaign.Current.Settlements
					where x.HasPort
					select x).GetRandomElementInefficiently<Settlement>().PortPosition, MobileParty.NavigationType.Naval, 10f, 1f, true, false);
					this._enemyParty.MobileParty.Position = position;
				}
				PlayerEncounter.RestartPlayerEncounter(this._enemyParty, mainParty, true, false);
			}
			else if (this._enemyParty == null)
			{
				this._enemyParty = MapEvent.PlayerMapEvent.PartiesOnSide(PlayerEncounter.Current.OpponentSide)[0].Party;
			}
			if (mainParty.Ships.Count == 0)
			{
				NavalForceStartNavalMissionCampaignBehavior.AddShipsToTeamPartyForEncounterCheat(TeamSideEnum.PlayerTeam, mainParty);
			}
			if (this._enemyParty.Ships.Count == 0)
			{
				NavalForceStartNavalMissionCampaignBehavior.AddShipsToTeamPartyForEncounterCheat(TeamSideEnum.EnemyTeam, this._enemyParty);
			}
			if (mainParty.MemberRoster.TotalManCount == 1)
			{
				NavalForceStartNavalMissionCampaignBehavior.AddTroopsToTeamPartyForEncounterCheat(TeamSideEnum.PlayerTeam, mainParty);
			}
			if (this._enemyParty.MemberRoster.TotalManCount == 0)
			{
				NavalForceStartNavalMissionCampaignBehavior.AddTroopsToTeamPartyForEncounterCheat(TeamSideEnum.EnemyTeam, this._enemyParty);
			}
			if (this._enemyParty.Position.IsOnLand != mainParty.Position.IsOnLand)
			{
				if (this._enemyParty.Position.IsOnLand)
				{
					this._enemyParty.MobileParty.Position = mainParty.Position;
				}
				else
				{
					mainParty.MobileParty.Position = this._enemyParty.Position;
				}
			}
			if (!this._enemyParty.MapFaction.IsAtWarWith(Clan.PlayerClan.MapFaction))
			{
				DeclareWarAction.ApplyByDefault(this._enemyParty.MapFaction, Clan.PlayerClan.MapFaction);
			}
			if (PlayerEncounter.Battle == null)
			{
				PlayerEncounter.StartBattle();
			}
			this.HealPartiesInPlayerEncounterCheat();
			string name = (!string.IsNullOrEmpty(NavalForceStartNavalMissionCampaignBehavior._sceneName)) ? NavalForceStartNavalMissionCampaignBehavior._sceneName : "battle_terrain_opensea_northern";
			MissionInitializerRecord rec = new MissionInitializerRecord(name);
			TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(MobileParty.MainParty.CurrentNavigationFace);
			rec.TerrainType = (int)faceTerrainType;
			rec.DamageToFriendsMultiplier = Campaign.Current.Models.DifficultyModel.GetPlayerTroopsReceivedDamageMultiplier();
			rec.DamageFromPlayerToFriendsMultiplier = Campaign.Current.Models.DifficultyModel.GetPlayerTroopsReceivedDamageMultiplier();
			rec.NeedsRandomTerrain = false;
			rec.PlayingInCampaignMode = true;
			rec.RandomTerrainSeed = MBRandom.RandomInt(10000);
			rec.AtmosphereOnCampaign = Campaign.Current.Models.MapWeatherModel.GetAtmosphereModel(MobileParty.MainParty.Position);
			rec.SceneHasMapPatch = false;
			rec.DecalAtlasGroup = 2;
			NavalMissions.OpenNavalBattleMission(rec);
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x000A59C4 File Offset: 0x000A3BC4
		private void SetupTeamForEncounterCheat(TeamSideEnum teamSide, PartyBase teamParty)
		{
			foreach (TroopRosterElement troopRosterElement in teamParty.MemberRoster.GetTroopRoster())
			{
				if (troopRosterElement.Character != CharacterObject.PlayerCharacter)
				{
					teamParty.MemberRoster.RemoveTroop(troopRosterElement.Character, troopRosterElement.Number, default(UniqueTroopDescriptor), 0);
				}
			}
			foreach (Ship ship in teamParty.Ships.ToList<Ship>())
			{
				DestroyShipAction.Apply(ship);
			}
			NavalForceStartNavalMissionCampaignBehavior.AddShipsToTeamPartyForEncounterCheat(teamSide, teamParty);
			NavalForceStartNavalMissionCampaignBehavior.AddTroopsToTeamPartyForEncounterCheat(teamSide, teamParty);
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x000A5A98 File Offset: 0x000A3C98
		private static void AddTroopsToTeamPartyForEncounterCheat(TeamSideEnum teamSide, PartyBase teamParty)
		{
			int count = 0;
			int count2 = 0;
			if (NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts)
			{
				NavalForceStartNavalMissionCampaignBehavior.GetMaximumTroopCountForShipList(teamParty.Ships, out count, out count2);
			}
			else if (teamSide == TeamSideEnum.PlayerTeam)
			{
				count = NavalForceStartNavalMissionCampaignBehavior._playerMeleeTroopCount;
				count2 = NavalForceStartNavalMissionCampaignBehavior._playerRangedTroopCount;
			}
			else if (teamSide == TeamSideEnum.EnemyTeam)
			{
				count = NavalForceStartNavalMissionCampaignBehavior._enemyMeleeTroopCount;
				count2 = NavalForceStartNavalMissionCampaignBehavior._enemyRangedTroopCount;
			}
			else
			{
				Debug.FailedAssert("This team side is not currently supported", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\NavalForceStartNavalMissionCampaignBehavior.cs", "AddTroopsToTeamPartyForEncounterCheat", 287);
			}
			teamParty.MemberRoster.AddToCounts(MBObjectManager.Instance.GetObject<CharacterObject>("imperial_recruit"), count, false, 0, 0, true, -1);
			teamParty.MemberRoster.AddToCounts(MBObjectManager.Instance.GetObject<CharacterObject>("imperial_archer"), count2, false, 0, 0, true, -1);
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x000A5B40 File Offset: 0x000A3D40
		private static MBList<Ship> AddShipsToTeamPartyForEncounterCheat(TeamSideEnum teamSide, PartyBase teamParty)
		{
			MBList<Ship> defaultShipSet = NavalForceStartNavalMissionCampaignBehavior.GetDefaultShipSet(teamSide);
			foreach (Ship ship in defaultShipSet)
			{
				ChangeShipOwnerAction.ApplyByLooting(teamParty, ship);
			}
			return defaultShipSet;
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x000A5B98 File Offset: 0x000A3D98
		private static void GetMaximumTroopCountForShipList(MBReadOnlyList<Ship> shipList, out int maxMeleeTroopCount, out int maxRangedTroopCount)
		{
			int num = shipList.Sum((Ship ship) => ship.TotalCrewCapacity);
			maxRangedTroopCount = num / 2;
			maxMeleeTroopCount = num - NavalForceStartNavalMissionCampaignBehavior._playerRangedTroopCount;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x000A5BD9 File Offset: 0x000A3DD9
		private void StartNavalBattle(MenuCallbackArgs args)
		{
			this.StartNavalMissionWithHandlingCheat();
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x000A5BE4 File Offset: 0x000A3DE4
		private static Ship CreateShip(string shipHullId)
		{
			ShipHull @object = MBObjectManager.Instance.GetObject<ShipHull>(shipHullId);
			if (@object != null)
			{
				return new Ship(@object);
			}
			return null;
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x000A5C08 File Offset: 0x000A3E08
		private static MBList<Ship> GetDefaultShipSet(TeamSideEnum teamSide)
		{
			MBList<Ship> mblist = new MBList<Ship>();
			foreach (string shipHullId in NavalForceStartNavalMissionCampaignBehavior._shipHullIds[(int)teamSide])
			{
				Ship item = NavalForceStartNavalMissionCampaignBehavior.CreateShip(shipHullId);
				mblist.Add(item);
			}
			return mblist;
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x000A5C68 File Offset: 0x000A3E68
		private static string GetMissionSettings()
		{
			string text = "Scene Name: " + NavalForceStartNavalMissionCampaignBehavior._sceneName + "\nTroop Counts Maximized: " + NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts.ToString();
			if (!NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts)
			{
				text = string.Concat(new object[]
				{
					text,
					"\nPlayer Melee Troop Count: ",
					NavalForceStartNavalMissionCampaignBehavior._playerMeleeTroopCount,
					"\nPlayer Ranged Troop Count: ",
					NavalForceStartNavalMissionCampaignBehavior._playerRangedTroopCount,
					"\nEnemy Melee Troop Count: ",
					NavalForceStartNavalMissionCampaignBehavior._enemyMeleeTroopCount,
					"\nEnemy Ranged Troop Count: ",
					NavalForceStartNavalMissionCampaignBehavior._enemyRangedTroopCount
				});
			}
			for (int i = 0; i < NavalForceStartNavalMissionCampaignBehavior._shipHullIds.Length; i++)
			{
				MBList<string> mblist = NavalForceStartNavalMissionCampaignBehavior._shipHullIds[i];
				if (!mblist.IsEmpty<string>())
				{
					TeamSideEnum teamSideEnum = (TeamSideEnum)i;
					text = text + "\n" + teamSideEnum.ToString() + " Mission Ships:";
					int num = mblist.Count - 1;
					for (int j = 0; j < num; j++)
					{
						text = text + mblist[j] + ", ";
					}
					text += mblist[num];
				}
			}
			return text;
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x000A5D81 File Offset: 0x000A3F81
		private static void ResetMissionSettings()
		{
			NavalForceStartNavalMissionCampaignBehavior._sceneName = "battle_terrain_opensea_northern";
			NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts = false;
			NavalForceStartNavalMissionCampaignBehavior._playerMeleeTroopCount = 30;
			NavalForceStartNavalMissionCampaignBehavior._playerRangedTroopCount = 30;
			NavalForceStartNavalMissionCampaignBehavior._enemyMeleeTroopCount = 30;
			NavalForceStartNavalMissionCampaignBehavior._enemyRangedTroopCount = 30;
			NavalForceStartNavalMissionCampaignBehavior.ResetShipHullsToDefault();
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x000A5DB4 File Offset: 0x000A3FB4
		private static void ResetShipHullsToDefault()
		{
			NavalForceStartNavalMissionCampaignBehavior._shipHullIds[0].Clear();
			NavalForceStartNavalMissionCampaignBehavior._shipHullIds[0].AddRange(NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds);
			NavalForceStartNavalMissionCampaignBehavior._shipHullIds[1].Clear();
			NavalForceStartNavalMissionCampaignBehavior._shipHullIds[2].Clear();
			NavalForceStartNavalMissionCampaignBehavior._shipHullIds[2].AddRange(NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds);
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x000A5E07 File Offset: 0x000A4007
		[CommandLineFunctionality.CommandLineArgumentFunction("get_mission_settings", "naval")]
		public static string GetMissionSettings(List<string> strings)
		{
			return NavalForceStartNavalMissionCampaignBehavior.GetMissionSettings();
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x000A5E0E File Offset: 0x000A400E
		[CommandLineFunctionality.CommandLineArgumentFunction("reset_mission_settings", "naval")]
		public static string ResetMissionSettings(List<string> strings)
		{
			NavalForceStartNavalMissionCampaignBehavior.ResetMissionSettings();
			return "Mission settings reset successfully.\n" + NavalForceStartNavalMissionCampaignBehavior.GetMissionSettings();
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x000A5E24 File Offset: 0x000A4024
		[CommandLineFunctionality.CommandLineArgumentFunction("set_mission_scene", "naval")]
		public static string SetMissionScene(List<string> strings)
		{
			if (strings.Count == 1)
			{
				NavalForceStartNavalMissionCampaignBehavior._sceneName = strings[0];
				return "Mission scene is set to " + NavalForceStartNavalMissionCampaignBehavior._sceneName;
			}
			return "usage: naval.set_mission_scene [SceneName]";
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x000A5E50 File Offset: 0x000A4050
		[CommandLineFunctionality.CommandLineArgumentFunction("set_mission_ships", "naval")]
		public static string SetMissionShips(List<string> strings)
		{
			bool flag = false;
			string text = "";
			TeamSideEnum teamSideEnum = TeamSideEnum.None;
			if (strings.Count == 0)
			{
				text += "Invalid number of arguments provided\n";
				flag = true;
			}
			if (strings.Count == 1)
			{
				string text2 = strings[0];
				if (text2.ToLower() == "help")
				{
					flag = true;
				}
				else if (text2.ToLower() == "default")
				{
					teamSideEnum = TeamSideEnum.NumSides;
					NavalForceStartNavalMissionCampaignBehavior.ResetShipHullsToDefault();
				}
				else
				{
					text += "Unable to parse single parameter argument.\nFor single parameter calls, the parameter must either be \"default\" or \"help\"\n";
					flag = true;
				}
			}
			else
			{
				string a = strings[0].ToLower();
				if (a == "player" || a == "playerTeam")
				{
					teamSideEnum = TeamSideEnum.PlayerTeam;
				}
				else if (a == "playerAlly" || a == "playerAllyTeam")
				{
					teamSideEnum = TeamSideEnum.PlayerAllyTeam;
				}
				else if (a == "enemy" || a == "enemyTeam")
				{
					teamSideEnum = TeamSideEnum.EnemyTeam;
				}
				if (teamSideEnum.IsValid())
				{
					int num = (int)teamSideEnum;
					MBList<string> mblist = NavalForceStartNavalMissionCampaignBehavior._shipHullIds[num];
					if (strings.Count == 2 && strings[1].ToLower() == "default")
					{
						mblist.Clear();
						mblist.AddRange(NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds);
					}
					else
					{
						mblist.Clear();
						int num2 = strings.Count - 1;
						if (num2 > 8)
						{
							text += "At most 8 ships hull ids can be passed as parameter\n";
							num2 = 8;
						}
						for (int i = 0; i < num2; i++)
						{
							string text3 = strings[i + 1];
							MBObjectManager instance = MBObjectManager.Instance;
							if (instance != null)
							{
								if (instance.GetObject<ShipHull>(text3) != null)
								{
									mblist.Add(text3);
								}
								else
								{
									text = text + "Passed ship hull id: " + text3 + " does not refer to a valid ship hull. Omitting this\n";
								}
							}
							else
							{
								mblist.Add(text3);
							}
						}
						if (mblist.IsEmpty<string>())
						{
							text += "None of the passed ship hull ids refer to a valid ship hull\n";
							text = text + "Reverting to default ship hulls for " + teamSideEnum.ToString().ToLower() + "\n";
							if (teamSideEnum != TeamSideEnum.PlayerAllyTeam)
							{
								mblist.AddRange(NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds);
							}
						}
					}
				}
				else
				{
					text += "Unable to parse team side argument\nIt must refer to a valid team side like \"player\",\"playerAlly\" or \"enemy\"\n";
					flag = true;
				}
			}
			if (flag)
			{
				text += "Mission will be loaded with the specified ship hulls for the given team\n\nUsage: naval.set_mission_ships [TeamSide] [ShipHullId0] [ShipHullId1] ...\n\n- TeamSide: is the side of the team for which starting ships will be changed.\n  Can be \"player\", \"playerAlly\" or \"enemy\"\n- ShipHullId(s): are the hull id(s) of the ships to be spawned for the given side.\n  These must exist in ShipHulls.xml file.\n\nRemarks: Passing \"default\" as the first parameter will reset ships to default for all teams\n          Passing \"default\" as the second parameter after the TeamSide parameter will set ships to default\n         for only the given team";
			}
			else if (teamSideEnum == TeamSideEnum.NumSides)
			{
				text += "Player and enemy teams will start with their default ships:\n";
				int num3 = NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds.Count - 1;
				for (int j = 0; j < num3; j++)
				{
					text = text + NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds[j] + ", ";
				}
				text = text + NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds[num3] + "\n";
			}
			else if (teamSideEnum.IsValid())
			{
				int num4 = (int)teamSideEnum;
				text = text + teamSideEnum.ToString() + " will use the following ships:\n";
				MBList<string> mblist2 = NavalForceStartNavalMissionCampaignBehavior._shipHullIds[num4];
				int num5 = mblist2.Count - 1;
				for (int k = 0; k < num5; k++)
				{
					text = text + mblist2[k] + ", ";
				}
				text = text + mblist2[num5] + "\n";
			}
			return text;
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x000A6158 File Offset: 0x000A4358
		[CommandLineFunctionality.CommandLineArgumentFunction("set_maximize_troop_counts", "naval")]
		public static string SetMaximizeTroopCounts(List<string> strings)
		{
			bool flag = false;
			string text = "";
			if (strings.Count == 1)
			{
				if (strings[0].ToLower() == "help")
				{
					flag = true;
				}
				else if (strings[0] == "1" || strings[0] == "0")
				{
					NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts = (strings[0] == "1");
				}
				else
				{
					text = "Unable to parse parameter.\n";
					flag = true;
				}
			}
			else
			{
				NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts = !NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts;
			}
			if (flag)
			{
				text += "\nIf set, mission will start with all ships having maximum number of troops\nusage: naval.set_maximize_troop_counts [value]\n- value: If passed 1 setting is enabled, if passed 0 it is disabled. Omitting the parameter toggles the setting";
			}
			else if (NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts)
			{
				text += "Troops counts will be maximized in next mission";
			}
			else
			{
				text = string.Concat(new object[]
				{
					text,
					"Troops counts will be specified manually in next mission\n- Player Melee Troop Count:",
					NavalForceStartNavalMissionCampaignBehavior._playerMeleeTroopCount,
					"\n- Player Ranged Troop Count:",
					NavalForceStartNavalMissionCampaignBehavior._playerRangedTroopCount,
					"\n- Enemy Melee Troop Count:",
					NavalForceStartNavalMissionCampaignBehavior._enemyMeleeTroopCount,
					"\n- Enemy Ranged Troop Count:",
					NavalForceStartNavalMissionCampaignBehavior._enemyRangedTroopCount
				});
			}
			return text;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x000A6274 File Offset: 0x000A4474
		[CommandLineFunctionality.CommandLineArgumentFunction("set_mission_troop_counts", "naval")]
		public static string SetMissionTroopCounts(List<string> strings)
		{
			string text = "";
			bool flag = false;
			if (strings.Count == 1 && strings[0].ToLower() == "help")
			{
				flag = true;
			}
			else if (strings.Count == 4 && int.TryParse(strings[0] ?? "error", out NavalForceStartNavalMissionCampaignBehavior._playerMeleeTroopCount) && int.TryParse(strings[1] ?? "error", out NavalForceStartNavalMissionCampaignBehavior._playerRangedTroopCount) && int.TryParse(strings[2] ?? "error", out NavalForceStartNavalMissionCampaignBehavior._enemyMeleeTroopCount) && int.TryParse(strings[3] ?? "error", out NavalForceStartNavalMissionCampaignBehavior._enemyRangedTroopCount))
			{
				if (NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts)
				{
					NavalForceStartNavalMissionCampaignBehavior._maximizeTroopCounts = false;
					text += "Troop count maximization disabled\n";
				}
				text = string.Concat(new object[]
				{
					text,
					"Mission troop counts are successfully set.\n- Player Melee Troop Count:",
					NavalForceStartNavalMissionCampaignBehavior._playerMeleeTroopCount,
					"\n- Player Ranged Troop Count:",
					NavalForceStartNavalMissionCampaignBehavior._playerRangedTroopCount,
					"\n- Enemy Melee Troop Count:",
					NavalForceStartNavalMissionCampaignBehavior._enemyMeleeTroopCount,
					"\n- Enemy Ranged Troop Count:",
					NavalForceStartNavalMissionCampaignBehavior._enemyRangedTroopCount
				});
			}
			else
			{
				text += "Unable to parse one or more of the parameters.\n";
				flag = true;
			}
			if (flag)
			{
				text += "usage: naval.set_mission_troop_counts [PlayerMeleeTroopCount] [PlayerRangedTroopCount] [EnemyMeleeTroopCount] [EnemyRangedTroopCount]";
			}
			return text;
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x000A63DC File Offset: 0x000A45DC
		[CommandLineFunctionality.CommandLineArgumentFunction("start_mission", "naval")]
		public static string StartMission(List<string> strings)
		{
			if (!NavalForceStartNavalMissionCampaignBehavior._forceStartNavalMission)
			{
				NavalForceStartNavalMissionCampaignBehavior._forceStartNavalMission = true;
				ShipDeploymentModel.IgnoreDeploymentLimits = true;
				if (GameStateManager.Current.ActiveState is InitialState)
				{
					Module.CurrentModule.ExecuteInitialStateOptionWithId("SandBoxNewGame");
				}
				else
				{
					ModuleInfo moduleInfo = ModuleHelper.GetModuleInfo("NavalDLC");
					if (moduleInfo == null || !moduleInfo.IsActive)
					{
						NavalForceStartNavalMissionCampaignBehavior._forceStartNavalMission = false;
						return "Naval DLC module isn't active!";
					}
					Campaign.Current.TimeControlMode = CampaignTimeControlMode.UnstoppableFastForward;
				}
			}
			return "Starting mission with current mission settings...\n" + NavalForceStartNavalMissionCampaignBehavior.GetMissionSettings();
		}

		// Token: 0x04000C51 RID: 3153
		private static bool _forceStartNavalMission = false;

		// Token: 0x04000C52 RID: 3154
		private const string DefaultTestSceneName = "battle_terrain_opensea_northern";

		// Token: 0x04000C53 RID: 3155
		private static string _sceneName = "battle_terrain_opensea_northern";

		// Token: 0x04000C54 RID: 3156
		private static int _enemyMeleeTroopCount = 30;

		// Token: 0x04000C55 RID: 3157
		private static int _enemyRangedTroopCount = 30;

		// Token: 0x04000C56 RID: 3158
		private static int _playerMeleeTroopCount = 30;

		// Token: 0x04000C57 RID: 3159
		private static int _playerRangedTroopCount = 30;

		// Token: 0x04000C58 RID: 3160
		private static bool _maximizeTroopCounts = true;

		// Token: 0x04000C59 RID: 3161
		private static MBList<string> _defaultShipHullIds = new MBList<string>
		{
			"northern_trade_ship",
			"nord_medium_ship",
			"vlandia_heavy_ship"
		};

		// Token: 0x04000C5A RID: 3162
		private static MBList<string>[] _shipHullIds = new MBList<string>[]
		{
			new MBList<string>(NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds),
			new MBList<string>(),
			new MBList<string>(NavalForceStartNavalMissionCampaignBehavior._defaultShipHullIds)
		};

		// Token: 0x04000C5B RID: 3163
		private PartyBase _enemyParty;
	}
}
