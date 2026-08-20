using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CE RID: 206
	public class NavalAgentsLogic : MissionLogic
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000F65 RID: 3941 RVA: 0x000776B0 File Offset: 0x000758B0
		// (remove) Token: 0x06000F66 RID: 3942 RVA: 0x000776E8 File Offset: 0x000758E8
		public event Action<IAgentOriginBase, MissionShip> TroopAddedToReserves;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000F67 RID: 3943 RVA: 0x00077720 File Offset: 0x00075920
		// (remove) Token: 0x06000F68 RID: 3944 RVA: 0x00077758 File Offset: 0x00075958
		public event Action<IAgentOriginBase, MissionShip> TroopRemovedFromReserves;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000F69 RID: 3945 RVA: 0x00077790 File Offset: 0x00075990
		// (remove) Token: 0x06000F6A RID: 3946 RVA: 0x000777C8 File Offset: 0x000759C8
		public event Action<Agent, MissionShip> AgentAddedToShip;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000F6B RID: 3947 RVA: 0x00077800 File Offset: 0x00075A00
		// (remove) Token: 0x06000F6C RID: 3948 RVA: 0x00077838 File Offset: 0x00075A38
		public event Action<Agent, MissionShip> AgentRemovedFromShip;

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x0007786D File Offset: 0x00075A6D
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x00077875 File Offset: 0x00075A75
		public NavalShipsLogic NavalShipsLogic { get; private set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x0007787E File Offset: 0x00075A7E
		public bool IsDeploymentMode
		{
			get
			{
				return this._isDeploymentMode;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x00077886 File Offset: 0x00075A86
		public bool IsDeploymentFinished
		{
			get
			{
				return base.Mission.IsDeploymentFinished;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x00077893 File Offset: 0x00075A93
		public bool IsMissionEnding
		{
			get
			{
				return this.NavalShipsLogic.IsMissionEnding;
			}
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x000778A0 File Offset: 0x00075AA0
		public NavalAgentsLogic()
		{
			this._teamAgentsData = new MBList<NavalTeamAgents>();
			this._ignoreTroopCapacities = new bool[3];
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x000778C0 File Offset: 0x00075AC0
		public override void OnBehaviorInitialize()
		{
			this.NavalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			base.Mission.GetAgentTroopClass_Override += this.GetNavalMissionTroopClass;
			this.NavalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
			this.NavalShipsLogic.ShipRemovedEvent += this.OnShipRemoved;
			this.NavalShipsLogic.ShipTransferredToFormationEvent += this.OnShipTransferredToFormation;
			this.NavalShipsLogic.ShipTransferredToTeamEvent += this.OnShipTransferredToTeam;
			this.NavalShipsLogic.ShipCapturedEvent += this.OnShipCaptured;
			this.NavalShipsLogic.ShipTeleportedEvent += this.OnShipTeleported;
			this.NavalShipsLogic.ShipPreparedForAbandonmentEvent += this.OnShipPreparedForAbandonment;
			this.NavalShipsLogic.MissionEndEvent += this.OnMissionEnd;
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000779AD File Offset: 0x00075BAD
		public override void OnAgentCreated(Agent agent)
		{
			base.OnAgentCreated(agent);
			agent.AddComponent(new AgentNavalComponent(agent));
			if (agent.IsHuman)
			{
				agent.AddComponent(new AgentNavalAIComponent(agent));
			}
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x000779D8 File Offset: 0x00075BD8
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			NavalTeamAgents navalTeamAgents;
			if (affectedAgent.IsHuman && this.GetTeamAgents(affectedAgent.Team.TeamSide, out navalTeamAgents))
			{
				navalTeamAgents.OnAgentRemoved(affectedAgent);
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00077A09 File Offset: 0x00075C09
		public override void EarlyStart()
		{
			this.UpdateTeamAgentsData();
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00077A14 File Offset: 0x00075C14
		public void UpdateTeamAgentsData()
		{
			this._teamAgentsData.Clear();
			foreach (Team team in base.Mission.Teams)
			{
				this._teamAgentsData.Add(new NavalTeamAgents(this, team.Side, team.TeamSide));
			}
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00077A90 File Offset: 0x00075C90
		public override void OnMissionTick(float dt)
		{
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				if (navalTeamAgents.SpawnReinforcementsOnTick)
				{
					navalTeamAgents.CheckSpawnReinforcements(null);
				}
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00077AEC File Offset: 0x00075CEC
		public void SetSpawnReinforcementsOnTick(bool value, bool resetShips = true)
		{
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				navalTeamAgents.SetSpawnReinforcementsOnTick(value, resetShips);
			}
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00077B40 File Offset: 0x00075D40
		private void SetSpawnReinforcementsForShip(MissionShip ship, bool value)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetSpawnReinforcementsForShip(ship, value);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00077B6C File Offset: 0x00075D6C
		public override void OnMissionStateFinalized()
		{
			base.Mission.GetAgentTroopClass_Override -= this.GetNavalMissionTroopClass;
			this.NavalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
			this.NavalShipsLogic.ShipRemovedEvent -= this.OnShipRemoved;
			this.NavalShipsLogic.ShipTransferredToFormationEvent -= this.OnShipTransferredToFormation;
			this.NavalShipsLogic.ShipTransferredToTeamEvent -= this.OnShipTransferredToTeam;
			this.NavalShipsLogic.ShipCapturedEvent -= this.OnShipCaptured;
			this.NavalShipsLogic.ShipTeleportedEvent -= this.OnShipTeleported;
			this.NavalShipsLogic.ShipPreparedForAbandonmentEvent -= this.OnShipPreparedForAbandonment;
			this.NavalShipsLogic.MissionEndEvent -= this.OnMissionEnd;
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00077C48 File Offset: 0x00075E48
		public void SetSpawnReinforcementsOnTick(TeamSideEnum teamSide, bool value, bool resetShips = true)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.SetSpawnReinforcementsOnTick(value, resetShips);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00077C68 File Offset: 0x00075E68
		public bool GetSpawnReinforcementsOnTick(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.SpawnReinforcementsOnTick;
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00077C88 File Offset: 0x00075E88
		public void SetIgnoreTroopCapacities(bool value)
		{
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				this._ignoreTroopCapacities[(int)navalTeamAgents.TeamSide] = value;
				navalTeamAgents.SetIgnoreTroopCapacities(value);
			}
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00077CEC File Offset: 0x00075EEC
		public void SetIgnoreTroopCapacities(MissionShip ship, bool value)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetIgnoreTroopCapacities(ship, value);
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00077D18 File Offset: 0x00075F18
		public void SetRestrictRecentlySwappedAgentTransfers(TeamSideEnum teamSide, bool value)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.SetRestrictRecentlySwappedAgentTransfers(value);
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00077D38 File Offset: 0x00075F38
		public bool GetRestrictRecentlySwappedAgentTransfers(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.RestrictRecentlySwappedAgentTransfers;
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00077D58 File Offset: 0x00075F58
		public void ClearRecentlySwappedAgentsData(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.ClearRecentlySwappedAgents();
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00077D78 File Offset: 0x00075F78
		public IAgentOriginBase FindTroopOrigin(TeamSideEnum teamSide, Predicate<IAgentOriginBase> predicate)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.FindTroopOrigin(predicate);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00077D98 File Offset: 0x00075F98
		public int FindTroopOrigins(TeamSideEnum teamSide, Predicate<IAgentOriginBase> predicate, ref MBList<IAgentOriginBase> foundOrigins)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.FindTroopOrigins(predicate, ref foundOrigins);
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00077DB8 File Offset: 0x00075FB8
		public IReadOnlyCollection<IAgentOriginBase> GetTeamTroopOrigins(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.AllTroopOrigins;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00077DD8 File Offset: 0x00075FD8
		public IReadOnlyCollection<IAgentOriginBase> GetTeamHeroOrigins(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.AllHeroOrigins;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00077DF8 File Offset: 0x00075FF8
		public int GetNumberOfSpawnedAgents(BattleSideEnum side)
		{
			int num = 0;
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				if (navalTeamAgents.BattleSide == side)
				{
					num += navalTeamAgents.NumberOfSpawnedAgents;
				}
			}
			return num;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00077E5C File Offset: 0x0007605C
		public int GetNumberOfActiveAgents(BattleSideEnum side)
		{
			int num = 0;
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				if (navalTeamAgents.BattleSide == side)
				{
					num += navalTeamAgents.NumberOfActiveTroops;
				}
			}
			return num;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00077EC0 File Offset: 0x000760C0
		internal int GetNumberOfReservedTroops(BattleSideEnum side, bool spawnableOnly = false)
		{
			int num = 0;
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				if (navalTeamAgents.BattleSide == side)
				{
					num += navalTeamAgents.GetNumberOfReservedTroops(spawnableOnly);
				}
			}
			return num;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00077F24 File Offset: 0x00076124
		public MBReadOnlyList<Agent> GetActiveAgentsOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetActiveAgentsOfShip(ship);
			}
			return null;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00077F58 File Offset: 0x00076158
		public int GetReservedTroopsCountOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetReservedTroopsCountOfShip(ship);
			}
			return 0;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00077F8C File Offset: 0x0007618C
		internal int GetTotalTroopCountOfShip(MissionShip ship, bool spawnableReservesOnly = false)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetTotalTroopsCountOfShip(ship, spawnableReservesOnly);
			}
			return 0;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00077FBF File Offset: 0x000761BF
		public FormationClass GetNavalMissionTroopClass(BattleSideEnum battleSide, BasicCharacterObject agentCharacter)
		{
			return agentCharacter.GetFormationClass().DismountedClass();
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00077FCC File Offset: 0x000761CC
		public void FillReservedTroopsOfShip(MissionShip ship, MBList<IAgentOriginBase> reservedTroops)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.FillReservedTroopsOfShip(ship, reservedTroops);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00077FF8 File Offset: 0x000761F8
		public MBReadOnlyList<Agent> GetActiveHeroesOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetActiveHeroesOfShip(ship);
			}
			return null;
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0007802C File Offset: 0x0007622C
		public bool IsAgentOnAnyShip(Agent agent, out MissionShip onShip, TeamSideEnum teamSide = TeamSideEnum.None)
		{
			if (teamSide == TeamSideEnum.None)
			{
				using (List<NavalTeamAgents>.Enumerator enumerator = this._teamAgentsData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsAgentOnAnyShip(agent, out onShip))
						{
							return true;
						}
					}
				}
				onShip = null;
				return false;
			}
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.IsAgentOnAnyShip(agent, out onShip);
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000780A4 File Offset: 0x000762A4
		public int GetActiveHeroCountOfShip(MissionShip ship)
		{
			return this.GetActiveHeroesOfShip(ship).Count;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x000780B4 File Offset: 0x000762B4
		public bool IsTroopOriginInShipReserves(TeamSideEnum teamSide, IAgentOriginBase troopOrigin, out MissionShip onShip)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.IsTroopInShipReserves(troopOrigin, out onShip);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x000780D4 File Offset: 0x000762D4
		public void AddAgentToShip(Agent agent, MissionShip targetShip)
		{
			TeamSideEnum teamSide = targetShip.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AddAgentToShip(agent, targetShip);
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00078100 File Offset: 0x00076300
		public void RemoveAgentFromShip(Agent agent, MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.RemoveAgentFromShip(agent, ship);
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0007812C File Offset: 0x0007632C
		public bool AddReservedTroopToShip(IAgentOriginBase troopOrigin, MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.AddReservedTroopToShip(troopOrigin, ship);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00078158 File Offset: 0x00076358
		public bool IsAgentOnAnyShip(IAgentOriginBase agentOrigin, out Agent foundAgent, out MissionShip onShip, TeamSideEnum teamSide = TeamSideEnum.None)
		{
			if (teamSide == TeamSideEnum.None)
			{
				using (List<NavalTeamAgents>.Enumerator enumerator = this._teamAgentsData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsAgentOnAnyShip(agentOrigin, out foundAgent, out onShip))
						{
							return true;
						}
					}
				}
				foundAgent = null;
				onShip = null;
				return false;
			}
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.IsAgentOnAnyShip(agentOrigin, out foundAgent, out onShip);
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000781D4 File Offset: 0x000763D4
		public int GetActiveAgentCountOfShip(MissionShip ship)
		{
			if (ship.Team != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
				return navalTeamAgents.GetActiveTroopsCountOfShip(ship);
			}
			return 0;
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00078208 File Offset: 0x00076408
		public void RemoveAllReservedTroopsFromShip(MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.RemoveAllReservedTroopsFromShip(ship);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x00078234 File Offset: 0x00076434
		public bool TransferAgentToShip(Agent agent, MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.TransferAgentToShip(agent, ship, false);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00078260 File Offset: 0x00076460
		public int SpawnNextBatch(TeamSideEnum teamSide, bool isReinforcement = false, MBList<Agent> spawnedAgents = null)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.SpawnNextBatch(isReinforcement, spawnedAgents);
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00078280 File Offset: 0x00076480
		public int CheckSpawnReinforcements(TeamSideEnum teamSide, MBList<Agent> spawnedAgents = null)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.CheckSpawnReinforcements(spawnedAgents);
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x000782A0 File Offset: 0x000764A0
		public void InitializeReinforcementTimers(TeamSideEnum teamSide, bool randomizeTimers = true, bool autoComputeDurations = true)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.InitializeReinforcementTimers(randomizeTimers, autoComputeDurations);
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x000782C0 File Offset: 0x000764C0
		internal void AssignCaptainToShip(Agent agent, MissionShip ship, MissionShip captainsCurrentShip = null)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignCaptainToShip(agent, ship, false, captainsCurrentShip);
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x000782F0 File Offset: 0x000764F0
		internal void AssignCaptainToShipForDeploymentMode(Agent agent, MissionShip targetShip, MissionShip captainsCurrentShip = null)
		{
			TeamSideEnum teamSide = targetShip.Team.TeamSide;
			MissionShip formationShip = agent.GetComponent<AgentNavalComponent>().FormationShip;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignCaptainToShip(agent, targetShip, true, captainsCurrentShip);
			navalTeamAgents.AssignAndTeleportCrewToShipMachines(targetShip);
			if (formationShip != targetShip)
			{
				navalTeamAgents.AssignAndTeleportCrewToShipMachines(formationShip);
			}
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0007833C File Offset: 0x0007653C
		internal void UnassignCaptainOfShip(MissionShip targetShip)
		{
			TeamSideEnum teamSide = targetShip.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.UnassignCaptainOfShip(targetShip);
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00078368 File Offset: 0x00076568
		internal void UnassignCaptainOfShipForDeploymentMode(MissionShip targetShip)
		{
			TeamSideEnum teamSide = targetShip.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.UnassignCaptainOfShip(targetShip);
			navalTeamAgents.AssignAndTeleportCrewToShipMachines(targetShip);
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0007839C File Offset: 0x0007659C
		public void SetDeploymentMode(bool value)
		{
			if (this._isDeploymentMode != value)
			{
				if (!value)
				{
					foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
					{
						navalTeamAgents.OnEndDeploymentMode();
					}
				}
				this._isDeploymentMode = value;
			}
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00078400 File Offset: 0x00076600
		public void AddTroopOrigin(TeamSideEnum teamSide, IAgentOriginBase troopOrigin)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AddTroopOrigin(troopOrigin);
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00078420 File Offset: 0x00076620
		public void AddTroopOrigins(TeamSideEnum teamSide, MBList<IAgentOriginBase> troopOrigins)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			foreach (IAgentOriginBase origin in troopOrigins)
			{
				navalTeamAgents.AddTroopOrigin(origin);
			}
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x00078478 File Offset: 0x00076678
		public void UnassignTroops(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.UnassignTroops();
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x00078498 File Offset: 0x00076698
		public bool SpawnExistingHero(IAgentOriginBase heroOrigin, MissionShip ship, out Agent spawnedHero)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.SpawnExistingHero(heroOrigin, ship, out spawnedHero);
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x000784C4 File Offset: 0x000766C4
		public void AutoComputeDesiredTroopCountsPerShip(TeamSideEnum teamSide, bool loadBalanceShips = true)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			int troopLimitFromBattleSize = this.ComputeTeamTroopLimitAccordingToBattleSize(teamSide);
			navalTeamAgents.AutoComputeDesiredTroopCountsPerShip(loadBalanceShips, troopLimitFromBattleSize);
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x000784EC File Offset: 0x000766EC
		public void AssignTroops(TeamSideEnum teamSide, bool useDynamicTroopTraits = false)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignTroops(useDynamicTroopTraits);
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0007850A File Offset: 0x0007670A
		internal void InvokeAgentRemovedFromShip(Agent agent, MissionShip ship)
		{
			ship.InvalidateActiveFormationTroopOnShipCache();
			Action<Agent, MissionShip> agentRemovedFromShip = this.AgentRemovedFromShip;
			if (agentRemovedFromShip == null)
			{
				return;
			}
			agentRemovedFromShip(agent, ship);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00078524 File Offset: 0x00076724
		internal void InvokeAgentAddedToShip(Agent agent, MissionShip ship)
		{
			ship.InvalidateActiveFormationTroopOnShipCache();
			Action<Agent, MissionShip> agentAddedToShip = this.AgentAddedToShip;
			if (agentAddedToShip == null)
			{
				return;
			}
			agentAddedToShip(agent, ship);
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0007853E File Offset: 0x0007673E
		internal void InvokeTroopRemovedFromReserves(IAgentOriginBase troop, MissionShip ship)
		{
			Action<IAgentOriginBase, MissionShip> troopRemovedFromReserves = this.TroopRemovedFromReserves;
			if (troopRemovedFromReserves == null)
			{
				return;
			}
			troopRemovedFromReserves(troop, ship);
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00078552 File Offset: 0x00076752
		internal void InvokeTroopAddedToReserves(IAgentOriginBase troop, MissionShip ship)
		{
			Action<IAgentOriginBase, MissionShip> troopAddedToReserves = this.TroopAddedToReserves;
			if (troopAddedToReserves == null)
			{
				return;
			}
			troopAddedToReserves(troop, ship);
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00078568 File Offset: 0x00076768
		public bool IsAgentUnassigned(Agent agent, TeamSideEnum teamSide = TeamSideEnum.None)
		{
			if (teamSide == TeamSideEnum.None)
			{
				using (List<NavalTeamAgents>.Enumerator enumerator = this._teamAgentsData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsTroopUnassigned(agent.Origin))
						{
							return true;
						}
					}
				}
				return false;
			}
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			return navalTeamAgents.IsTroopUnassigned(agent.Origin);
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x000785E4 File Offset: 0x000767E4
		private int ComputeTeamTroopLimitAccordingToBattleSize(TeamSideEnum teamSide)
		{
			int realBattleSizeForNaval = BannerlordConfig.GetRealBattleSizeForNaval();
			int num = 0;
			int num2 = 0;
			foreach (NavalTeamAgents navalTeamAgents in this._teamAgentsData)
			{
				num += navalTeamAgents.AllTroopOrigins.Count;
				if (navalTeamAgents.TeamSide == teamSide)
				{
					num2 = navalTeamAgents.AllTroopOrigins.Count;
				}
			}
			float num3 = (float)num2 * (float)realBattleSizeForNaval / (float)num;
			int num4 = (int)num3;
			float num5 = (float)(num - num2) * (float)realBattleSizeForNaval / (float)num;
			int num6 = (int)num5;
			if (num4 + num6 < realBattleSizeForNaval)
			{
				float num7 = num3 - (float)num4;
				float num8 = num5 - (float)num6;
				if (num7 > num8)
				{
					num4++;
				}
			}
			return num4;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x000786A4 File Offset: 0x000768A4
		public void SetDesiredTroopCountOfShip(MissionShip ship, int desiredTroopCount)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetDesiredTroopCountOfShip(ship, desiredTroopCount);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x000786D0 File Offset: 0x000768D0
		public void SetTroopClassFilter(MissionShip ship, TroopTraitsMask troopClassFilter)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetTroopClassFilter(ship, troopClassFilter);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x000786FC File Offset: 0x000768FC
		public void SetTroopTraitsFilter(MissionShip ship, TroopTraitsMask troopTraitsFilter)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.SetTroopTraitsFilter(ship, troopTraitsFilter);
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00078728 File Offset: 0x00076928
		internal void AssignAndTeleportCrewToShipMachines(MissionShip ship)
		{
			TeamSideEnum teamSide = ship.Team.TeamSide;
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignAndTeleportCrewToShipMachines(ship);
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00078754 File Offset: 0x00076954
		internal void AssignAndTeleportCrewToShipMachines(TeamSideEnum teamSide)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(teamSide, out navalTeamAgents);
			navalTeamAgents.AssignAndTeleportCrewToShipMachines();
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00078774 File Offset: 0x00076974
		private bool GetTeamAgents(TeamSideEnum teamSide, out NavalTeamAgents teamAgents)
		{
			teamAgents = this._teamAgentsData.FirstOrDefault((NavalTeamAgents mts) => mts.TeamSide == teamSide);
			return teamAgents != null;
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x000787AC File Offset: 0x000769AC
		internal void OnAgentSteppedShipChanged(Agent agent, MissionShip newShip)
		{
			agent.UpdateAgentStats();
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x000787B4 File Offset: 0x000769B4
		private void OnShipSpawned(MissionShip ship)
		{
			NavalTeamAgents navalTeamAgents;
			if (this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents))
			{
				navalTeamAgents.OnShipSpawned(ship, this._ignoreTroopCapacities[(int)navalTeamAgents.TeamSide]);
			}
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x000787EA File Offset: 0x000769EA
		public static float ComputeReinforcementSpawnDuration(int reservedTroopCount)
		{
			return 0.5f + 2.5f / (float)(1 + reservedTroopCount / 50);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x00078800 File Offset: 0x00076A00
		private void OnShipRemoved(MissionShip ship)
		{
			NavalTeamAgents navalTeamAgents;
			if (ship.Team != null && this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents))
			{
				navalTeamAgents.OnShipRemoved(ship);
			}
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x00078834 File Offset: 0x00076A34
		private void OnShipTransferredToFormation(MissionShip ship, Formation oldFormation)
		{
			NavalTeamAgents navalTeamAgents;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents);
			navalTeamAgents.OnShipTransferredToFormation(ship, oldFormation);
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00078860 File Offset: 0x00076A60
		private void OnShipTransferredToTeam(MissionShip ship, Team oldTeam, Formation oldFormation)
		{
			if (oldTeam != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(oldTeam.TeamSide, out navalTeamAgents);
				navalTeamAgents.OnShipRemoved(ship);
			}
			NavalTeamAgents navalTeamAgents2;
			this.GetTeamAgents(ship.Team.TeamSide, out navalTeamAgents2);
			navalTeamAgents2.OnShipSpawned(ship, this._ignoreTroopCapacities[(int)navalTeamAgents2.TeamSide]);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x000788B0 File Offset: 0x00076AB0
		private void OnShipCaptured(MissionShip ship, MissionShip ship2, Formation formation, Formation formation2)
		{
			if (formation != null)
			{
				NavalTeamAgents navalTeamAgents;
				this.GetTeamAgents(formation.Team.TeamSide, out navalTeamAgents);
				navalTeamAgents.OnShipCaptured(ship, ship2);
				formation.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					agent.GetComponent<AgentNavalComponent>().OnShipCaptured();
				}, null);
			}
			NavalTeamAgents navalTeamAgents2;
			this.GetTeamAgents(formation2.Team.TeamSide, out navalTeamAgents2);
			navalTeamAgents2.OnShipCaptured(ship2, ship);
			formation2.ApplyActionOnEachUnit(delegate(Agent agent)
			{
				agent.GetComponent<AgentNavalComponent>().OnShipCaptured();
			}, null);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00078948 File Offset: 0x00076B48
		private void OnShipTeleported(MissionShip ship, MatrixFrame oldFrame, MatrixFrame targetFrame)
		{
			MBReadOnlyList<Agent> activeAgentsOfShip = this.GetActiveAgentsOfShip(ship);
			if (activeAgentsOfShip != null)
			{
				foreach (Agent agent in activeAgentsOfShip)
				{
					MatrixFrame matrixFrame = agent.GetWorldFrame().ToGroundMatrixFrame();
					MatrixFrame matrixFrame2 = oldFrame.TransformToLocal(matrixFrame);
					MatrixFrame matrixFrame3 = targetFrame.TransformToParent(matrixFrame2);
					NavalAgentsLogic.TeleportAgentToFrame(agent, matrixFrame3);
				}
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x000789C8 File Offset: 0x00076BC8
		private void OnShipPreparedForAbandonment(MissionShip ship)
		{
			this.SetSpawnReinforcementsForShip(ship, false);
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x000789D4 File Offset: 0x00076BD4
		internal static float GetAgentPriority(Agent agent)
		{
			if (agent.IsMainAgent)
			{
				return 500f;
			}
			if (agent.IsPlayerTroop)
			{
				return 400f;
			}
			if (agent.Formation != null && agent == agent.Formation.Captain)
			{
				return 300f;
			}
			return (agent.IsHero ? 100f : 0f) + agent.Origin.Troop.GetPower();
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00078A3E File Offset: 0x00076C3E
		private void OnMissionEnd()
		{
			this.SetDeploymentMode(false);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00078A48 File Offset: 0x00076C48
		internal static void TeleportAgentToFrame(Agent agent, in MatrixFrame teleportFrame)
		{
			Vec2 vec;
			Vec3 f;
			if (agent.Position.NearlyEquals(teleportFrame.origin, 0.001f))
			{
				vec = agent.GetMovementDirection();
				f = teleportFrame.rotation.f;
				if (vec.NearlyEquals(f.AsVec2, 0.001f))
				{
					return;
				}
			}
			agent.TeleportToPosition(teleportFrame.origin);
			agent.LookDirection = teleportFrame.rotation.f;
			f = teleportFrame.rotation.f;
			vec = f.AsVec2;
			vec = vec.Normalized();
			agent.SetMovementDirection(vec);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00078ADC File Offset: 0x00076CDC
		internal static void TeleportAndAssignAgentToMachine(Agent agent, NavalShipAgents agentShip, UsableMachine shipMachine)
		{
			NavalAgentsLogic.TryStopMachineUseAndReattachAgent(agent);
			bool flag;
			NavalAgentsLogic.TryUseMachineAndDetachAgent(agent, agentShip, shipMachine, true, out flag);
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x00078AFB File Offset: 0x00076CFB
		internal static void TryStopMachineUseAndReattachAgent(Agent agent)
		{
			if (agent.IsDetachedFromFormation)
			{
				agent.TryAttachToFormation();
			}
			if (agent.InteractingWithAnyGameObject() && !(agent.CurrentlyUsedGameObject is SpawnedItemEntity))
			{
				agent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00078B2C File Offset: 0x00076D2C
		internal static bool TryUseMachineAndDetachAgent(Agent agent, NavalShipAgents ownerShipAgents, UsableMachine machine, bool teleportAndUseInstantly, out bool isDetached)
		{
			isDetached = false;
			if (machine.PilotAgent == null && !machine.PilotStandingPoint.IsAIMovingTo(agent))
			{
				if (agent.IsAIControlled && agent.IsDetachableFromFormation && ownerShipAgents.Ship.Formation != null && ownerShipAgents.Ship.Formation == agent.Formation)
				{
					machine.AddAgentAtSlotIndex(agent, 0);
					isDetached = true;
				}
				agent.UseGameObject(machine.PilotStandingPoint, -1);
				if (teleportAndUseInstantly)
				{
					machine.OnPilotAssignedDuringSpawn();
				}
				return true;
			}
			return false;
		}

		// Token: 0x04000999 RID: 2457
		public const float MinReinforcementsDuration = 0.5f;

		// Token: 0x0400099A RID: 2458
		public const float MaxReinforcementsDuration = 3f;

		// Token: 0x0400099F RID: 2463
		private readonly bool[] _ignoreTroopCapacities;

		// Token: 0x040009A1 RID: 2465
		private readonly MBList<NavalTeamAgents> _teamAgentsData;

		// Token: 0x040009A2 RID: 2466
		private bool _isDeploymentMode;
	}
}
