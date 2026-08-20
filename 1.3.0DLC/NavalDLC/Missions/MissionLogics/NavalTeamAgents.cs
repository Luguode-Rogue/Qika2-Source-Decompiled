using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D8 RID: 216
	internal class NavalTeamAgents
	{
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0007E956 File Offset: 0x0007CB56
		internal IReadOnlyCollection<IAgentOriginBase> AllTroopOrigins
		{
			get
			{
				return this._allTroopOrigins;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0007E95E File Offset: 0x0007CB5E
		internal IReadOnlyCollection<IAgentOriginBase> AllHeroOrigins
		{
			get
			{
				return this._allHeroOrigins;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0007E966 File Offset: 0x0007CB66
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x0007E96E File Offset: 0x0007CB6E
		internal int NumberOfSpawnedAgents { get; private set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0007E977 File Offset: 0x0007CB77
		internal int NumberOfActiveTroops
		{
			get
			{
				return this._agentToShipAgents.Count;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0007E984 File Offset: 0x0007CB84
		internal int NumberOfUnassignedTroops
		{
			get
			{
				return this._unassignedTroops.Count;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0007E991 File Offset: 0x0007CB91
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x0007E999 File Offset: 0x0007CB99
		internal bool SpawnReinforcementsOnTick { get; private set; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0007E9A2 File Offset: 0x0007CBA2
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0007E9AA File Offset: 0x0007CBAA
		public bool RestrictRecentlySwappedAgentTransfers { get; private set; }

		// Token: 0x060010F3 RID: 4339 RVA: 0x0007E9B4 File Offset: 0x0007CBB4
		internal NavalTeamAgents(NavalAgentsLogic agentsLogic, BattleSideEnum battleSide, TeamSideEnum teamSide)
		{
			this.AgentsLogic = agentsLogic;
			this.BattleSide = battleSide;
			this.TeamSide = teamSide;
			this._allTroopOrigins = new HashSet<IAgentOriginBase>();
			this._allHeroOrigins = new HashSet<IAgentOriginBase>();
			this._unassignedTroops = new Dictionary<IAgentOriginBase, NavalTroopAssignment>();
			this._unassignedOrderedTroops = new MBSortedMultiList<int, NavalTroopAssignment>(true);
			this._unassignedTroopCountData = default(NavalTeamAgents.TroopCountData);
			this._unassignedReservedAgents = new Dictionary<Agent, MissionShip>();
			this._allShipAgents = new MBList<NavalShipAgents>();
			this._agentToShipAgents = new Dictionary<Agent, NavalShipAgents>();
			this._tempSpawnedAgentsList = new MBList<Agent>();
			this._tempShipsWithMissingTroops = new MBList<NavalShipAgents>();
			this._tempUnassignedTroops = new MBList<NavalTroopAssignment>();
			this._tempAgentsNotUsingMachines = new MBList<Agent>();
			this._tempIncompatibleAgentsList = new MBList<Agent>();
			this._tempIncompatibleReservesList = new MBList<IAgentOriginBase>();
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0007EA84 File Offset: 0x0007CC84
		internal void AddAgentToShip(Agent agent, MissionShip targetShip)
		{
			MissionShip missionShip;
			bool flag = this.IsAgentOnAnyShip(agent, out missionShip);
			bool flag2 = this._unassignedTroops.ContainsKey(agent.Origin);
			if (!flag && !flag2)
			{
				NavalShipAgents shipAgentsData;
				this.TryGetShipAgents(targetShip, out shipAgentsData);
				this.AddTroopOriginAux(agent.Origin);
				if (this.AgentsLogic.IsDeploymentMode)
				{
					this.MakeSpaceForOneAgent(shipAgentsData, true);
				}
				this.AddAgentAux(agent, shipAgentsData);
			}
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0007EAE4 File Offset: 0x0007CCE4
		internal void RemoveAgentFromShip(Agent agent, MissionShip ship)
		{
			MissionShip missionShip;
			this.IsAgentOnAnyShip(agent, out missionShip);
			NavalShipAgents targetShipAgentsData;
			this.TryGetShipAgents(ship, out targetShipAgentsData);
			this.RemoveAgentAux(agent, targetShipAgentsData);
			this.RemoveTroopOriginAux(agent.Origin);
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0007EB1C File Offset: 0x0007CD1C
		internal int GetNumberOfReservedTroops(bool spawnableOnly)
		{
			int num = 0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				if (navalShipAgents.SpawnReinforcements)
				{
					num += navalShipAgents.ReservedTroopsCount;
				}
			}
			return num;
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0007EB7C File Offset: 0x0007CD7C
		internal bool AddReservedTroopToShip(IAgentOriginBase troopOrigin, MissionShip ship)
		{
			NavalShipAgents shipAgentsData;
			this.TryGetShipAgents(ship, out shipAgentsData);
			return this.AddReservedTroopToShipAux(troopOrigin, shipAgentsData);
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0007EB9C File Offset: 0x0007CD9C
		internal int AddReservedTroopsToShip(MBList<IAgentOriginBase> troopOrigins, MissionShip ship)
		{
			int num = 0;
			NavalShipAgents shipAgentsData;
			this.TryGetShipAgents(ship, out shipAgentsData);
			foreach (IAgentOriginBase agentOrigin in troopOrigins)
			{
				if (this.AddReservedTroopToShipAux(agentOrigin, shipAgentsData))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0007EC00 File Offset: 0x0007CE00
		internal void RemoveReservedTroopFromShip(IAgentOriginBase troopOrigin, MissionShip ship)
		{
			NavalShipAgents shipAgentsData;
			this.TryGetShipAgents(ship, out shipAgentsData);
			this.RemoveReservedTroopFromShipAux(troopOrigin, shipAgentsData);
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0007EC20 File Offset: 0x0007CE20
		internal void RemoveReservedTroopsFromShip(MBList<IAgentOriginBase> troopOrigins, MissionShip ship)
		{
			NavalShipAgents shipAgentsData;
			this.TryGetShipAgents(ship, out shipAgentsData);
			foreach (IAgentOriginBase troopOrigin in troopOrigins)
			{
				this.RemoveReservedTroopFromShipAux(troopOrigin, shipAgentsData);
			}
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0007EC7C File Offset: 0x0007CE7C
		internal int RemoveReservedTroopsFromShip(MissionShip ship, int count)
		{
			int num = 0;
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			if (count <= 0)
			{
				count = navalShipAgents.ReservedTroopsCount;
			}
			else
			{
				count = MathF.Min(navalShipAgents.ReservedTroopsCount, count);
			}
			while (num < count && this.RemoveReservedTroopFromShipAux(navalShipAgents))
			{
				num++;
			}
			return num;
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0007ECC8 File Offset: 0x0007CEC8
		internal void RemoveAllReservedTroopsFromShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			int reservedTroopsCount = navalShipAgents.ReservedTroopsCount;
			this.RemoveReservedTroopsFromShip(ship, reservedTroopsCount);
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0007ECF0 File Offset: 0x0007CEF0
		internal bool TransferAgentToShip(Agent agent, MissionShip targetShip, bool swapAgents)
		{
			NavalShipAgents navalShipAgents;
			this._agentToShipAgents.TryGetValue(agent, out navalShipAgents);
			NavalShipAgents navalShipAgents2;
			this.TryGetShipAgents(targetShip, out navalShipAgents2);
			bool flag = false;
			if (navalShipAgents == navalShipAgents2)
			{
				flag = true;
			}
			else
			{
				if (swapAgents && this.AgentsLogic.IsDeploymentMode && navalShipAgents2.ActiveAgents.Count > 0)
				{
					Agent minimumPriorityActiveAgent = navalShipAgents2.GetMinimumPriorityActiveAgent(this._recentlySwappedAgents);
					this.RemoveAgentAux(minimumPriorityActiveAgent, navalShipAgents2);
					this.MakeSpaceForOneAgent(navalShipAgents2, true);
					this.TransferAgentAux(agent, navalShipAgents, navalShipAgents2);
					this.AddAgentAux(minimumPriorityActiveAgent, navalShipAgents);
					if (this.RestrictRecentlySwappedAgentTransfers && !this._recentlySwappedAgents.Contains(minimumPriorityActiveAgent))
					{
						this._recentlySwappedAgents.Add(minimumPriorityActiveAgent);
					}
					flag = true;
				}
				else if (navalShipAgents2.CanAddMoreAgents || this.AgentsLogic.IsDeploymentMode)
				{
					if (this.AgentsLogic.IsDeploymentMode)
					{
						this.MakeSpaceForOneAgent(navalShipAgents2, true);
					}
					this.TransferAgentAux(agent, navalShipAgents, navalShipAgents2);
					flag = true;
				}
				if (flag)
				{
					Formation formation = navalShipAgents.Ship.Formation;
					if (((formation != null) ? formation.Captain : null) == agent)
					{
						this.SetManagedCaptainOfFormation(null, navalShipAgents.Ship.Formation);
					}
				}
			}
			return flag;
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0007EE00 File Offset: 0x0007D000
		internal void AssignCaptainToShip(Agent captainAgent, MissionShip targetShip, bool swapOnTransfer, MissionShip captainsCurrentShip)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(targetShip, out navalShipAgents);
			Formation formation = navalShipAgents.Ship.Formation;
			if (targetShip.Captain != captainAgent)
			{
				if (targetShip.Captain != null)
				{
					this.UnassignCaptainOfShip(targetShip);
				}
				if (captainAgent != null)
				{
					if (captainsCurrentShip == null)
					{
						this.IsAgentOnAnyShip(captainAgent, out captainsCurrentShip);
					}
					if (captainsCurrentShip != targetShip)
					{
						this.TransferAgentToShip(captainAgent, targetShip, swapOnTransfer);
					}
					this.SetManagedCaptainOfFormation(captainAgent, formation);
				}
			}
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0007EE63 File Offset: 0x0007D063
		internal void UnassignCaptainOfShip(MissionShip targetShip)
		{
			this.SetManagedCaptainOfFormation(null, targetShip.Formation);
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0007EE74 File Offset: 0x0007D074
		internal IAgentOriginBase FindTroopOrigin(Predicate<IAgentOriginBase> predicate)
		{
			foreach (IAgentOriginBase agentOriginBase in this._allTroopOrigins)
			{
				if (predicate(agentOriginBase))
				{
					return agentOriginBase;
				}
			}
			return null;
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0007EED0 File Offset: 0x0007D0D0
		internal int FindTroopOrigins(Predicate<IAgentOriginBase> predicate, ref MBList<IAgentOriginBase> foundOrigins)
		{
			if (foundOrigins == null)
			{
				foundOrigins = new MBList<IAgentOriginBase>();
			}
			foundOrigins.Clear();
			foreach (IAgentOriginBase agentOriginBase in this._allTroopOrigins)
			{
				if (predicate(agentOriginBase))
				{
					foundOrigins.Add(agentOriginBase);
				}
			}
			return foundOrigins.Count;
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0007EF48 File Offset: 0x0007D148
		internal bool IsTroopUnassigned(IAgentOriginBase troopOrigin)
		{
			return this._unassignedTroops.ContainsKey(troopOrigin);
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x0007EF58 File Offset: 0x0007D158
		internal bool IsTroopInShipReserves(IAgentOriginBase origin, out MissionShip ship)
		{
			ship = null;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				if (navalShipAgents.IsOriginInReserves(origin))
				{
					ship = navalShipAgents.Ship;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x0007EFC0 File Offset: 0x0007D1C0
		internal bool IsAgentOnAnyShip(IAgentOriginBase origin, out Agent agent, out MissionShip ship)
		{
			agent = null;
			ship = null;
			Func<Agent, bool> <>9__0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				MBReadOnlyList<Agent> mbreadOnlyList = origin.Troop.IsHero ? navalShipAgents.ActiveHeroAgents : navalShipAgents.ActiveNonHeroAgents;
				IEnumerable<Agent> source = mbreadOnlyList;
				Func<Agent, bool> predicate;
				if ((predicate = <>9__0) == null)
				{
					predicate = (<>9__0 = ((Agent agnt) => agnt.Origin == origin));
				}
				agent = source.FirstOrDefault(predicate);
				if (agent != null)
				{
					ship = navalShipAgents.Ship;
					break;
				}
			}
			return agent != null;
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x0007F07C File Offset: 0x0007D27C
		internal bool IsAgentOnAnyShip(Agent agent, out MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			if (this._agentToShipAgents.TryGetValue(agent, out navalShipAgents))
			{
				ship = navalShipAgents.Ship;
				return true;
			}
			ship = null;
			return false;
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x0007F0A8 File Offset: 0x0007D2A8
		internal bool IsAgentOnShip(Agent agent, MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			return this._agentToShipAgents.TryGetValue(agent, out navalShipAgents) && navalShipAgents.Ship == ship;
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0007F0D0 File Offset: 0x0007D2D0
		internal MBReadOnlyList<Agent> GetActiveAgents()
		{
			MBList<Agent> mblist = new MBList<Agent>();
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				mblist.AddRange(navalShipAgents.ActiveAgents);
			}
			return mblist;
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0007F130 File Offset: 0x0007D330
		internal int GetActiveTroopsCountOfShip(MissionShip ship)
		{
			return this.GetActiveAgentsOfShip(ship).Count;
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0007F140 File Offset: 0x0007D340
		internal MBReadOnlyList<Agent> GetActiveAgentsOfShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			if (navalShipAgents == null)
			{
				return null;
			}
			return navalShipAgents.ActiveAgents;
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0007F164 File Offset: 0x0007D364
		internal int GetTotalTroopsCountOfShip(MissionShip ship, bool spawnableReservesOnly)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			int num = navalShipAgents.ActiveAgents.Count;
			if (!spawnableReservesOnly || navalShipAgents.SpawnReinforcements)
			{
				num += navalShipAgents.ReservedTroopsCount;
			}
			return num;
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0007F19C File Offset: 0x0007D39C
		internal int GetReservedTroopsCountOfShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			return navalShipAgents.ReservedTroopsCount;
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0007F1BC File Offset: 0x0007D3BC
		internal void FillReservedTroopsOfShip(MissionShip ship, MBList<IAgentOriginBase> reservedTroops)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.FillReservedTroops(reservedTroops);
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0007F1DC File Offset: 0x0007D3DC
		internal MBReadOnlyList<Agent> GetActiveHeroesOfShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			return navalShipAgents.ActiveHeroAgents;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0007F1FC File Offset: 0x0007D3FC
		internal void AutoComputeDesiredTroopCountsPerShip(bool loadBalanceShips, int troopLimitFromBattleSize)
		{
			if (loadBalanceShips)
			{
				int num = 0;
				foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
				{
					num += navalShipAgents.Ship.TotalCrewCapacity;
				}
				int num2 = Math.Min(troopLimitFromBattleSize, this._allTroopOrigins.Count);
				float num3 = (float)num2 / (float)num;
				float num4 = (float)troopLimitFromBattleSize / (float)this._allShipAgents.Count;
				int num5 = 0;
				foreach (NavalShipAgents navalShipAgents2 in this._allShipAgents)
				{
					float num6 = MathF.Min((float)navalShipAgents2.Ship.TotalCrewCapacity * num3, (float)navalShipAgents2.Ship.TotalCrewCapacity);
					if (num6 < (float)navalShipAgents2.Ship.ShipOrigin.SkeletalCrewCapacity)
					{
						num6 = (float)navalShipAgents2.Ship.ShipOrigin.SkeletalCrewCapacity;
					}
					if (num6 > num4)
					{
						num6 = num4;
					}
					int num7 = (int)num6;
					navalShipAgents2.SetDesiredTroopCount(num7);
					num5 += num7;
				}
				int num8 = Math.Min(num2, num) - num5;
				bool flag = true;
				while (flag)
				{
					if (num8 <= 0)
					{
						return;
					}
					flag = false;
					float num9 = float.MaxValue;
					int num10 = -1;
					for (int i = 0; i < this._allShipAgents.Count; i++)
					{
						NavalShipAgents navalShipAgents3 = this._allShipAgents[i];
						if (navalShipAgents3.DesiredTroopCount < navalShipAgents3.Ship.TotalCrewCapacity)
						{
							float num11 = (float)navalShipAgents3.DesiredTroopCount / (float)navalShipAgents3.Ship.ShipOrigin.SkeletalCrewCapacity;
							if (num9 > num11)
							{
								num9 = num11;
								num10 = i;
							}
						}
					}
					if (num10 != -1)
					{
						NavalShipAgents navalShipAgents4 = this._allShipAgents[num10];
						navalShipAgents4.SetDesiredTroopCount(navalShipAgents4.DesiredTroopCount + 1);
						num5++;
						num8--;
						flag = true;
					}
				}
			}
			else
			{
				foreach (NavalShipAgents navalShipAgents5 in this._allShipAgents)
				{
					navalShipAgents5.SetDesiredTroopCount(navalShipAgents5.Ship.TotalCrewCapacity);
				}
			}
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x0007F444 File Offset: 0x0007D644
		internal void SetDesiredTroopCountOfShip(MissionShip ship, int desiredTroopCount)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetDesiredTroopCount(desiredTroopCount);
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0007F464 File Offset: 0x0007D664
		internal int GetDesiredTroopCountOfShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			return navalShipAgents.DesiredTroopCount;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0007F484 File Offset: 0x0007D684
		internal void SetIgnoreTroopCapacities(bool value)
		{
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				navalShipAgents.SetIgnoreCapacityChecks(value);
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0007F4D8 File Offset: 0x0007D6D8
		internal void SetIgnoreTroopCapacities(MissionShip ship, bool value)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetIgnoreCapacityChecks(value);
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x0007F4F8 File Offset: 0x0007D6F8
		internal int SpawnNextBatch(bool isReinforcement, MBList<Agent> spawnedAgents = null)
		{
			int num = 0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				ValueTuple<int, int> valueTuple = navalShipAgents.SpawnNextBatch(isReinforcement, this._tempSpawnedAgentsList);
				int item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				num += item + item2;
				this.NumberOfSpawnedAgents += item;
				foreach (Agent key in this._tempSpawnedAgentsList)
				{
					this._agentToShipAgents[key] = navalShipAgents;
				}
				if (spawnedAgents != null)
				{
					spawnedAgents.AddRange(this._tempSpawnedAgentsList);
				}
				this._tempSpawnedAgentsList.Clear();
			}
			return num;
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x0007F5E4 File Offset: 0x0007D7E4
		internal void SetSpawnReinforcementsOnTick(bool value, bool resetShips)
		{
			this.SpawnReinforcementsOnTick = value;
			if (resetShips)
			{
				foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
				{
					navalShipAgents.SetSpawnReinforcements(value);
				}
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0007F640 File Offset: 0x0007D840
		internal void SetSpawnReinforcementsForShip(MissionShip ship, bool value)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetSpawnReinforcements(value);
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0007F660 File Offset: 0x0007D860
		internal bool GetSpawnReinforcementsForShip(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			return navalShipAgents.SpawnReinforcements;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0007F680 File Offset: 0x0007D880
		internal int CheckSpawnReinforcements(MBList<Agent> spawnedAgents = null)
		{
			int num = 0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				if (navalShipAgents.SpawnReinforcements)
				{
					int num2 = navalShipAgents.CheckSpawnReinforcements(this._tempSpawnedAgentsList);
					num += num2;
					this.NumberOfSpawnedAgents += num2;
					foreach (Agent key in this._tempSpawnedAgentsList)
					{
						this._agentToShipAgents[key] = navalShipAgents;
					}
					if (spawnedAgents != null)
					{
						spawnedAgents.AddRange(this._tempSpawnedAgentsList);
					}
					this._tempSpawnedAgentsList.Clear();
				}
			}
			return num;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0007F764 File Offset: 0x0007D964
		internal void InitializeReinforcementTimers(bool randomizeTimers, bool autoComputeDurations)
		{
			if (autoComputeDurations)
			{
				foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
				{
					navalShipAgents.SetReinforcementSpawnDuration(0f);
				}
			}
			foreach (NavalShipAgents navalShipAgents2 in this._allShipAgents)
			{
				navalShipAgents2.InitializeReinforcementTimer(randomizeTimers);
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0007F7FC File Offset: 0x0007D9FC
		internal void SetReinforcementSpawnDurationOfShip(MissionShip ship, float duration)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetReinforcementSpawnDuration(duration);
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0007F81C File Offset: 0x0007DA1C
		internal void AutoComputeReinforcementSpawnDurations()
		{
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				navalShipAgents.SetReinforcementSpawnDuration(0f);
			}
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0007F874 File Offset: 0x0007DA74
		internal void ClearRecentlySwappedAgents()
		{
			this._recentlySwappedAgents.Clear();
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0007F884 File Offset: 0x0007DA84
		internal void OnAgentRemoved(Agent agent)
		{
			NavalShipAgents targetShipAgentsData;
			if (this._agentToShipAgents.TryGetValue(agent, out targetShipAgentsData))
			{
				this.RemoveAgentAux(agent, targetShipAgentsData);
				this.RemoveTroopOriginAux(agent.Origin);
			}
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0007F8B8 File Offset: 0x0007DAB8
		internal void OnShipSpawned(MissionShip ship, bool ignoreTroopCapacities)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents = new NavalShipAgents(ship, this);
			navalShipAgents.SetIgnoreCapacityChecks(ignoreTroopCapacities);
			this._allShipAgents.Add(navalShipAgents);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0007F8EC File Offset: 0x0007DAEC
		internal void OnShipRemoved(MissionShip ship)
		{
			NavalShipAgents navalShipAgents;
			if (this.TryGetShipAgents(ship, out navalShipAgents))
			{
				if (this.AgentsLogic.IsDeploymentMode && !this.AgentsLogic.IsMissionEnding)
				{
					while (navalShipAgents.ActiveAgents.Count > 0)
					{
						Agent agent = navalShipAgents.ActiveAgents.Last<Agent>();
						this.UnassignAgentAux(navalShipAgents, agent);
					}
					while (navalShipAgents.ReservedTroopsCount > 0)
					{
						NavalTroopAssignment navalTroopAssignment = this.DequeueReservedTroop(navalShipAgents);
						this.EnqueueUnassignedTroop(navalTroopAssignment);
					}
				}
				else
				{
					while (navalShipAgents.ActiveAgents.Count > 0)
					{
						Agent agent2 = navalShipAgents.ActiveAgents.Last<Agent>();
						this.RemoveAgentAux(agent2, navalShipAgents);
						this.RemoveTroopOriginAux(agent2.Origin);
						if (agent2 != Agent.Main)
						{
							agent2.FadeOut(true, true);
						}
					}
					while (navalShipAgents.ReservedTroopsCount > 0)
					{
						NavalTroopAssignment navalTroopAssignment2 = this.DequeueReservedTroop(navalShipAgents);
						this.RemoveTroopOriginAux(navalTroopAssignment2.Origin);
					}
				}
				this._allShipAgents.RemoveAll((NavalShipAgents sAgentsData) => sAgentsData.Ship == ship);
			}
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0007F9F4 File Offset: 0x0007DBF4
		internal void OnShipCaptured(MissionShip ship, MissionShip ship2)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.OnShipCaptured(ship2);
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0007FA14 File Offset: 0x0007DC14
		internal void OnShipTransferredToFormation(MissionShip ship, Formation oldFormation)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			foreach (Agent agent in navalShipAgents.ActiveAgents)
			{
				bool flag = agent == oldFormation.Captain;
				this.SetManagedAgentFormation(agent, ship.Formation);
				if (flag)
				{
					this.SetManagedCaptainOfFormation(agent, ship.Formation);
				}
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0007FA90 File Offset: 0x0007DC90
		internal void OnEndDeploymentMode()
		{
			int num = 0;
			while (this.NumberOfUnassignedTroops > 0)
			{
				NavalTroopAssignment navalTroopAssignment;
				this.DequeueUnassignedTroop(out navalTroopAssignment);
				IAgentOriginBase origin = navalTroopAssignment.Origin;
				if (navalTroopAssignment.HasAgent)
				{
					navalTroopAssignment.Agent.FadeOut(true, true);
					num++;
				}
				this.RemoveTroopOriginAux(origin);
			}
			foreach (KeyValuePair<Agent, MissionShip> keyValuePair in this._unassignedReservedAgents)
			{
				keyValuePair.Key.FadeOut(true, true);
				num++;
			}
			this._unassignedReservedAgents.Clear();
			this.NumberOfSpawnedAgents -= num;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				navalShipAgents.OnEndDeploymentMode();
			}
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0007FB88 File Offset: 0x0007DD88
		internal void SetManagedAgentFormation(Agent agent, Formation formation)
		{
			Formation formation2 = agent.Formation;
			if (formation2 != formation)
			{
				if (formation2 != null && formation2.Captain == agent)
				{
					this.SetManagedCaptainOfFormation(null, formation2);
				}
				agent.Formation = formation;
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0007FBBB File Offset: 0x0007DDBB
		internal void SetManagedCaptainOfFormation(Agent captain, Formation formation)
		{
			if (formation.Captain != captain)
			{
				formation.Captain = captain;
			}
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0007FBD0 File Offset: 0x0007DDD0
		internal void AddTroopOrigin(IAgentOriginBase origin)
		{
			this.AddTroopOriginAux(origin);
			NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Create(origin, null);
			this.EnqueueUnassignedTroop(navalTroopAssignment);
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0007FBF4 File Offset: 0x0007DDF4
		internal bool SpawnExistingHero(IAgentOriginBase heroOrigin, MissionShip ship, out Agent spawnedHero)
		{
			spawnedHero = null;
			Agent agent;
			MissionShip missionShip;
			if (this.IsAgentOnAnyShip(heroOrigin, out agent, out missionShip))
			{
				return false;
			}
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			if (this.AgentsLogic.IsDeploymentMode)
			{
				this.MakeSpaceForOneAgent(navalShipAgents, true);
			}
			NavalTroopAssignment navalTroopAssignment;
			bool flag = this._unassignedTroops.TryGetValue(heroOrigin, out navalTroopAssignment);
			if (flag && navalTroopAssignment.HasAgent)
			{
				spawnedHero = this.ReassignAgentAux(navalShipAgents, navalTroopAssignment.Agent);
			}
			else
			{
				NavalTroopAssignment navalTroopAssignment2 = NavalTroopAssignment.Invalid();
				bool flag2;
				if (flag)
				{
					this.DequeueUnassignedTroop(navalTroopAssignment.Origin, out navalTroopAssignment2);
					flag2 = true;
				}
				else
				{
					NavalShipAgents navalShipAgents2 = null;
					foreach (NavalShipAgents navalShipAgents3 in this._allShipAgents)
					{
						if (navalShipAgents3.IsOriginInReserves(heroOrigin))
						{
							navalShipAgents2 = navalShipAgents3;
							break;
						}
					}
					this.DequeueReservedTroop(heroOrigin, navalShipAgents2, out navalTroopAssignment2);
					if (navalShipAgents2 != navalShipAgents)
					{
						NavalTroopAssignment navalTroopAssignment3;
						if (navalShipAgents.ReservedTroopsCount > 0)
						{
							this.TransferReservedTroop(navalShipAgents, navalShipAgents2, null);
						}
						else if (this.AgentsLogic.IsDeploymentMode && this.DequeueUnassignedTroop(out navalTroopAssignment3))
						{
							this.EnqueueReservedTroop(navalTroopAssignment3, navalShipAgents2);
						}
					}
					flag2 = true;
				}
				if (flag2)
				{
					this.EnqueueReservedTroop(navalTroopAssignment2, navalShipAgents);
					bool flag3;
					spawnedHero = navalShipAgents.SpawnHeroFromReserve(heroOrigin, out flag3);
					this._agentToShipAgents[spawnedHero] = navalShipAgents;
					if (!flag3)
					{
						int numberOfSpawnedAgents = this.NumberOfSpawnedAgents;
						this.NumberOfSpawnedAgents = numberOfSpawnedAgents + 1;
					}
				}
			}
			return spawnedHero != null;
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0007FD64 File Offset: 0x0007DF64
		internal void AssignAndTeleportCrewToShipMachines(MissionShip targetShip)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(targetShip, out navalShipAgents);
			navalShipAgents.AssignAndTeleportCrewToShipMachines();
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0007FD84 File Offset: 0x0007DF84
		internal void AssignAndTeleportCrewToShipMachines()
		{
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				navalShipAgents.AssignAndTeleportCrewToShipMachines();
			}
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0007FDD4 File Offset: 0x0007DFD4
		internal void UnassignTroops()
		{
			this.UnassignIncompatibleTroops();
			this.UnassignExcessTroopsFromShips();
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0007FDE4 File Offset: 0x0007DFE4
		internal void SetTroopTraitsFilter(MissionShip ship, TroopTraitsMask troopTraitsFilter)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetTroopTraitsFilter(troopTraitsFilter);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0007FE04 File Offset: 0x0007E004
		private void UnassignIncompatibleTroops()
		{
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				foreach (Agent agent in navalShipAgents.ActiveAgents)
				{
					if (!navalShipAgents.IsAgentCompatibleWithShip(agent, false))
					{
						this._tempIncompatibleAgentsList.Add(agent);
						agent.Formation.OnBatchUnitRemovalStart();
					}
				}
				foreach (Agent agent2 in this._tempIncompatibleAgentsList)
				{
					this.UnassignAgentAux(navalShipAgents, agent2);
				}
				foreach (Team team in Mission.Current.Teams)
				{
					foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
					{
						formation.OnBatchUnitRemovalEnd();
					}
				}
				this._tempIncompatibleAgentsList.Clear();
				foreach (NavalTroopAssignment navalTroopAssignment in navalShipAgents.ReservedTroops)
				{
					IAgentOriginBase origin = navalTroopAssignment.Origin;
					if (!navalShipAgents.IsTroopCompatibleWithShip(origin))
					{
						this._tempIncompatibleReservesList.Add(origin);
					}
				}
				foreach (IAgentOriginBase troopOrigin in this._tempIncompatibleReservesList)
				{
					NavalTroopAssignment navalTroopAssignment2;
					this.DequeueReservedTroop(troopOrigin, navalShipAgents, out navalTroopAssignment2);
					this.EnqueueUnassignedTroop(navalTroopAssignment2);
				}
				this._tempIncompatibleReservesList.Clear();
			}
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00080088 File Offset: 0x0007E288
		private void UnassignExcessTroopsFromShips()
		{
			int num = 0;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				num += navalShipAgents.MissingTroopCount;
			}
			int num2 = 0;
			bool flag = true;
			while (num2 < num && flag)
			{
				flag = false;
				float num3 = 0f;
				NavalShipAgents navalShipAgents2 = null;
				foreach (NavalShipAgents navalShipAgents3 in this._allShipAgents)
				{
					if (navalShipAgents3.TroopFillRatio >= num3)
					{
						num3 = navalShipAgents3.TroopFillRatio;
						navalShipAgents2 = navalShipAgents3;
					}
				}
				if (navalShipAgents2 != null)
				{
					if (navalShipAgents2.ActiveAgents.Count > 0)
					{
						Agent agent = null;
						if (!navalShipAgents2.ActiveNonHeroAgents.IsEmpty<Agent>())
						{
							agent = navalShipAgents2.ActiveNonHeroAgents.MinBy((Agent a2) => NavalAgentsLogic.GetAgentPriority(a2));
						}
						if (agent == null)
						{
							agent = navalShipAgents2.ActiveHeroAgents.MinBy((Agent a) => NavalAgentsLogic.GetAgentPriority(a));
						}
						if (!agent.IsMainAgent && !agent.IsPlayerTroop && agent != navalShipAgents2.Ship.Formation.Captain)
						{
							this.UnassignAgentAux(navalShipAgents2, agent);
							num2++;
							flag = true;
						}
					}
					if (!flag && navalShipAgents2.ReservedTroopsCount > 0)
					{
						NavalTroopAssignment navalTroopAssignment = this.DequeueReservedTroop(navalShipAgents2);
						this.EnqueueUnassignedTroop(navalTroopAssignment);
						num2++;
						flag = true;
					}
				}
			}
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0008023C File Offset: 0x0007E43C
		internal void SetTroopClassFilter(MissionShip ship, TroopTraitsMask troopClassFilter)
		{
			NavalShipAgents navalShipAgents;
			this.TryGetShipAgents(ship, out navalShipAgents);
			navalShipAgents.SetTroopClassFilter(troopClassFilter);
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x0008025A File Offset: 0x0007E45A
		private void AddTroopOriginAux(IAgentOriginBase troopOrigin)
		{
			this._allTroopOrigins.Add(troopOrigin);
			if (troopOrigin.Troop.IsHero)
			{
				this._allHeroOrigins.Add(troopOrigin);
			}
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x00080283 File Offset: 0x0007E483
		public void RemoveTroopOriginAux(IAgentOriginBase troopOrigin)
		{
			this._allTroopOrigins.Remove(troopOrigin);
			if (troopOrigin.Troop.IsHero)
			{
				this._allHeroOrigins.Remove(troopOrigin);
			}
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x000802AC File Offset: 0x0007E4AC
		private bool AddReservedTroopToShipAux(IAgentOriginBase agentOrigin, NavalShipAgents shipAgentsData)
		{
			if (shipAgentsData.IsOriginInReserves(agentOrigin))
			{
				return true;
			}
			if (this.AgentsLogic.IsDeploymentMode || shipAgentsData.CanAddMoreReserves)
			{
				NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Invalid();
				if (shipAgentsData.CanAddMoreReserves && !this._allTroopOrigins.Contains(agentOrigin))
				{
					this.AddTroopOriginAux(agentOrigin);
					navalTroopAssignment = NavalTroopAssignment.Create(agentOrigin, null);
				}
				else if (this.AgentsLogic.IsDeploymentMode)
				{
					this.DequeueUnassignedTroop(agentOrigin, out navalTroopAssignment);
				}
				if (navalTroopAssignment.IsValid)
				{
					this.EnqueueReservedTroop(navalTroopAssignment, shipAgentsData);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x00080334 File Offset: 0x0007E534
		private bool RemoveReservedTroopFromShipAux(NavalShipAgents shipAgentsData)
		{
			if (shipAgentsData.ReservedTroopsCount > 0)
			{
				NavalTroopAssignment navalTroopAssignment = this.DequeueReservedTroop(shipAgentsData);
				if (this.AgentsLogic.IsDeploymentMode)
				{
					this.EnqueueUnassignedTroop(navalTroopAssignment);
				}
				else
				{
					this.RemoveTroopOriginAux(navalTroopAssignment.Origin);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x00080378 File Offset: 0x0007E578
		private void UpdateTemporaryShipsWithMissingTroopsAux(int shipIndex, NavalShipAgents shipAgentsData)
		{
			if (shipAgentsData.HasMissingTroops)
			{
				int num = shipIndex;
				while (num > 0 && this._tempShipsWithMissingTroops[num - 1].TroopFillRatio < shipAgentsData.TroopFillRatio)
				{
					this._tempShipsWithMissingTroops[num] = this._tempShipsWithMissingTroops[num - 1];
					num--;
				}
				if (num != shipIndex)
				{
					this._tempShipsWithMissingTroops[num] = shipAgentsData;
					return;
				}
			}
			else
			{
				this._tempShipsWithMissingTroops.RemoveAt(shipIndex);
			}
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x000803EC File Offset: 0x0007E5EC
		private bool TryGetShipAgents(MissionShip ship, out NavalShipAgents shipAgents)
		{
			shipAgents = null;
			foreach (NavalShipAgents navalShipAgents in this._allShipAgents)
			{
				if (navalShipAgents.Ship == ship)
				{
					shipAgents = navalShipAgents;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x00080450 File Offset: 0x0007E650
		private void EnqueueUnassignedTroop(in NavalTroopAssignment troop)
		{
			this._unassignedTroops.Add(troop.Origin, troop);
			MBSortedMultiList<int, NavalTroopAssignment> unassignedOrderedTroops = this._unassignedOrderedTroops;
			NavalTroopAssignment navalTroopAssignment = troop;
			unassignedOrderedTroops.Add(navalTroopAssignment.Priority, troop);
			this._unassignedTroopCountData.Add(troop);
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x000804A0 File Offset: 0x0007E6A0
		private bool DequeueUnassignedTroop(IAgentOriginBase troopOrigin, out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._unassignedOrderedTroops.Count > 0)
			{
				int num = this._unassignedOrderedTroops.FindIndex((KeyValuePair<int, NavalTroopAssignment> tuple) => tuple.Value.Origin == troopOrigin, !troopOrigin.Troop.IsHero);
				if (num >= 0)
				{
					dequeuedTroop = this._unassignedOrderedTroops[num];
					this._unassignedOrderedTroops.RemoveAt(num);
					this._unassignedTroops.Remove(dequeuedTroop.Origin);
					this._unassignedTroopCountData.Remove(dequeuedTroop);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x00080544 File Offset: 0x0007E744
		private bool DequeueUnassignedTroop(out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._unassignedOrderedTroops.Count > 0)
			{
				dequeuedTroop = this._unassignedOrderedTroops.LastValue;
				this._unassignedOrderedTroops.RemoveLast();
				this._unassignedTroops.Remove(dequeuedTroop.Origin);
				this._unassignedTroopCountData.Remove(dequeuedTroop);
				return true;
			}
			return false;
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x000805A8 File Offset: 0x0007E7A8
		internal void AssignTroops(bool useDynamicTroopTraits = false)
		{
			this._tempShipsWithMissingTroops.Clear();
			using (List<NavalShipAgents>.Enumerator enumerator = this._allShipAgents.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					NavalShipAgents navalShipAgents = enumerator.Current;
					if (navalShipAgents.HasMissingTroops)
					{
						int num = 0;
						while (num < this._tempShipsWithMissingTroops.Count && navalShipAgents.TroopFillRatio < this._tempShipsWithMissingTroops[num].TroopFillRatio)
						{
							num++;
						}
						this._tempShipsWithMissingTroops.Insert(num, navalShipAgents);
					}
				}
				goto IL_141;
			}
			IL_81:
			int num2 = -1;
			int num3 = -1;
			NavalTroopAssignment navalTroopAssignment;
			this.DequeueUnassignedTroop(out navalTroopAssignment);
			TroopTraitsMask traitsMask;
			if (useDynamicTroopTraits && navalTroopAssignment.Agent != null)
			{
				traitsMask = navalTroopAssignment.Agent.GetTraitsMask();
			}
			else
			{
				traitsMask = navalTroopAssignment.Origin.GetTraitsMask();
			}
			for (int i = this._tempShipsWithMissingTroops.Count - 1; i >= 0; i--)
			{
				NavalShipAgents navalShipAgents2 = this._tempShipsWithMissingTroops[i];
				if (navalShipAgents2.IsTroopCompatibleWithClassFilter(traitsMask))
				{
					int traitsFilterPriority = navalShipAgents2.GetTraitsFilterPriority(navalTroopAssignment, false);
					if (traitsFilterPriority > num2)
					{
						num2 = traitsFilterPriority;
						num3 = i;
					}
				}
			}
			if (num3 >= 0)
			{
				NavalShipAgents shipAgentsData = this._tempShipsWithMissingTroops[num3];
				this.EnqueueReservedTroop(navalTroopAssignment, shipAgentsData);
				this.UpdateTemporaryShipsWithMissingTroopsAux(num3, shipAgentsData);
			}
			else
			{
				this._tempUnassignedTroops.Add(navalTroopAssignment);
			}
			IL_141:
			if (this.NumberOfUnassignedTroops <= 0)
			{
				int num4 = 0;
				while (num4 < this._tempUnassignedTroops.Count && this._tempShipsWithMissingTroops.Count > 0)
				{
					NavalTroopAssignment navalTroopAssignment2 = this._tempUnassignedTroops[num4];
					int num5 = this._tempShipsWithMissingTroops.Count - 1;
					NavalShipAgents shipAgentsData2 = this._tempShipsWithMissingTroops[num5];
					this.EnqueueReservedTroop(navalTroopAssignment2, shipAgentsData2);
					this.UpdateTemporaryShipsWithMissingTroopsAux(num5, shipAgentsData2);
					this._tempUnassignedTroops[num4] = NavalTroopAssignment.Invalid();
					num4++;
				}
				if (this._tempUnassignedTroops.Count > 0)
				{
					foreach (NavalTroopAssignment navalTroopAssignment3 in this._tempUnassignedTroops)
					{
						if (navalTroopAssignment3.IsValid)
						{
							this.EnqueueUnassignedTroop(navalTroopAssignment3);
						}
					}
					this._tempUnassignedTroops.Clear();
				}
				return;
			}
			goto IL_81;
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x000807F4 File Offset: 0x0007E9F4
		private bool DequeueUnassignedAgent(out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._unassignedOrderedTroops.Count > 0)
			{
				int num = this._unassignedOrderedTroops.FindIndex((KeyValuePair<int, NavalTroopAssignment> tuple) => tuple.Value.HasAgent, false);
				if (num >= 0)
				{
					dequeuedTroop = this._unassignedOrderedTroops[num];
					this._unassignedOrderedTroops.RemoveAt(num);
					this._unassignedTroops.Remove(dequeuedTroop.Origin);
					this._unassignedTroopCountData.Remove(dequeuedTroop);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0008088C File Offset: 0x0007EA8C
		private void EnqueueReservedTroop(in NavalTroopAssignment troop, NavalShipAgents shipAgentsData)
		{
			shipAgentsData.EnqueueReservedTroop(troop);
			NavalTroopAssignment navalTroopAssignment = troop;
			if (navalTroopAssignment.HasAgent)
			{
				this._unassignedReservedAgents.Add(troop.Agent, shipAgentsData.Ship);
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x000808C8 File Offset: 0x0007EAC8
		private bool RemoveReservedTroopFromShipAux(IAgentOriginBase troopOrigin, NavalShipAgents shipAgentsData)
		{
			NavalTroopAssignment navalTroopAssignment;
			if (shipAgentsData.ReservedTroopsCount > 0 && this.DequeueReservedTroop(troopOrigin, shipAgentsData, out navalTroopAssignment))
			{
				if (this.AgentsLogic.IsDeploymentMode)
				{
					this.EnqueueUnassignedTroop(navalTroopAssignment);
				}
				else
				{
					this.RemoveTroopOriginAux(navalTroopAssignment.Origin);
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00080910 File Offset: 0x0007EB10
		private NavalTroopAssignment DequeueReservedTroop(NavalShipAgents shipAgentsData)
		{
			NavalTroopAssignment navalTroopAssignment;
			shipAgentsData.DequeueReservedTroop(out navalTroopAssignment);
			if (navalTroopAssignment.HasAgent)
			{
				this._unassignedReservedAgents.Remove(navalTroopAssignment.Agent);
			}
			return navalTroopAssignment;
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x00080942 File Offset: 0x0007EB42
		private bool DequeueReservedTroop(IAgentOriginBase troopOrigin, NavalShipAgents shipAgentsData, out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (shipAgentsData.DequeueReservedTroop(troopOrigin, out dequeuedTroop))
			{
				if (dequeuedTroop.HasAgent)
				{
					this._unassignedReservedAgents.Remove(dequeuedTroop.Agent);
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00080978 File Offset: 0x0007EB78
		private void TransferReservedTroop(NavalShipAgents fromShipAgentsData, NavalShipAgents toShipAgentsData, IAgentOriginBase troopOrigin = null)
		{
			NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Invalid();
			if (troopOrigin != null)
			{
				fromShipAgentsData.DequeueReservedTroop(troopOrigin, out navalTroopAssignment);
			}
			else
			{
				fromShipAgentsData.DequeueReservedTroop(out navalTroopAssignment);
			}
			toShipAgentsData.EnqueueReservedTroop(navalTroopAssignment);
			if (navalTroopAssignment.HasAgent)
			{
				this._unassignedReservedAgents[navalTroopAssignment.Agent] = toShipAgentsData.Ship;
			}
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x000809CC File Offset: 0x0007EBCC
		private void UnassignAgentAux(NavalShipAgents shipAgentsData, Agent agent)
		{
			this.RemoveAgentAux(agent, shipAgentsData);
			MissionShip ship = shipAgentsData.Ship;
			agent.SetDetachableFromFormation(false);
			agent.SetRenderCheckEnabled(false);
			agent.AgentVisuals.SetVisible(false);
			agent.SetIsPhysicsForceClosed(true);
			AgentNavalComponent component = agent.GetComponent<AgentNavalComponent>();
			agent.RemoveComponent(component);
			AgentNavalAIComponent component2 = agent.GetComponent<AgentNavalAIComponent>();
			agent.RemoveComponent(component2);
			NavalMissionDeploymentPlanningLogic navalMissionDeploymentPlanningLogic;
			Mission.Current.GetDeploymentPlan<NavalMissionDeploymentPlanningLogic>(out navalMissionDeploymentPlanningLogic);
			Vec2 vec;
			navalMissionDeploymentPlanningLogic.GetMeanBoundaryPosition(agent.Team, out vec, 0);
			agent.TeleportToPosition(vec.ToVec3(500f));
			NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Create(agent.Origin, agent);
			this.EnqueueUnassignedTroop(navalTroopAssignment);
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x00080A6C File Offset: 0x0007EC6C
		internal Agent ReassignAgentAux(NavalShipAgents shipAgentsData, Agent agent = null)
		{
			NavalTroopAssignment navalTroopAssignment = NavalTroopAssignment.Invalid();
			if (agent == null)
			{
				this.DequeueUnassignedAgent(out navalTroopAssignment);
			}
			else if (this._unassignedReservedAgents.ContainsKey(agent))
			{
				this._unassignedReservedAgents.Remove(agent);
				navalTroopAssignment = NavalTroopAssignment.Create(agent.Origin, agent);
			}
			else
			{
				this.DequeueUnassignedTroop(agent.Origin, out navalTroopAssignment);
			}
			agent = navalTroopAssignment.Agent;
			AgentNavalComponent agentNavalComponent = agent.GetComponent<AgentNavalComponent>();
			AgentNavalAIComponent agentComponent = agent.GetComponent<AgentNavalAIComponent>();
			agentNavalComponent = new AgentNavalComponent(agent);
			agent.AddComponent(agentNavalComponent);
			agentComponent = new AgentNavalAIComponent(agent);
			agent.AddComponent(agentComponent);
			agentNavalComponent.Initialize();
			agent.AgentVisuals.SetVisible(true);
			agent.SetRenderCheckEnabled(true);
			agent.SetIsPhysicsForceClosed(false);
			if (!agent.IsPlayerTroop)
			{
				agent.SetDetachableFromFormation(true);
			}
			this.AddAgentAux(agent, shipAgentsData);
			return agent;
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00080B30 File Offset: 0x0007ED30
		internal void SetRestrictRecentlySwappedAgentTransfers(bool value)
		{
			if (this.RestrictRecentlySwappedAgentTransfers && !value)
			{
				this.ClearRecentlySwappedAgents();
			}
			this.RestrictRecentlySwappedAgentTransfers = value;
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00080B4A File Offset: 0x0007ED4A
		private void AddAgentAux(Agent agent, NavalShipAgents shipAgentsData)
		{
			shipAgentsData.AddAgent(agent);
			this._agentToShipAgents[agent] = shipAgentsData;
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x00080B60 File Offset: 0x0007ED60
		private void RemoveAgentAux(Agent agent, NavalShipAgents targetShipAgentsData)
		{
			targetShipAgentsData.RemoveAgent(agent);
			this._agentToShipAgents.Remove(agent);
			if (this._recentlySwappedAgents.Count > 0)
			{
				this._recentlySwappedAgents.Remove(agent);
			}
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x00080B91 File Offset: 0x0007ED91
		private void TransferAgentAux(Agent agent, NavalShipAgents originShipAgentsData, NavalShipAgents targetShipAgentsData)
		{
			if (originShipAgentsData != null)
			{
				originShipAgentsData.RemoveAgent(agent);
			}
			targetShipAgentsData.AddAgent(agent);
			this._agentToShipAgents[agent] = targetShipAgentsData;
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x00080BB4 File Offset: 0x0007EDB4
		private void MakeSpaceForOneAgent(NavalShipAgents shipAgentsData, bool ignorePlayerTroop = true)
		{
			while (shipAgentsData.MissingAgentCountOnMainDeck == 0 && shipAgentsData.ActiveAgents.Count > 0)
			{
				Agent minimumPriorityActiveAgent = shipAgentsData.GetMinimumPriorityActiveAgent(null);
				if (ignorePlayerTroop && minimumPriorityActiveAgent.IsPlayerTroop)
				{
					break;
				}
				this.UnassignAgentAux(shipAgentsData, minimumPriorityActiveAgent);
			}
			this.MakeSpaceInReserves(shipAgentsData);
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00080BFB File Offset: 0x0007EDFB
		private void MakeSpaceInReserves(NavalShipAgents shipAgentsData)
		{
			while (shipAgentsData.MissingTroopCount == 0 && shipAgentsData.ReservedTroopsCount > 0)
			{
				this.RemoveReservedTroopFromShipAux(shipAgentsData);
			}
		}

		// Token: 0x04000A12 RID: 2578
		internal readonly BattleSideEnum BattleSide;

		// Token: 0x04000A13 RID: 2579
		internal readonly TeamSideEnum TeamSide;

		// Token: 0x04000A14 RID: 2580
		internal readonly NavalAgentsLogic AgentsLogic;

		// Token: 0x04000A18 RID: 2584
		private readonly HashSet<IAgentOriginBase> _allTroopOrigins;

		// Token: 0x04000A19 RID: 2585
		private readonly HashSet<IAgentOriginBase> _allHeroOrigins;

		// Token: 0x04000A1A RID: 2586
		private readonly MBList<NavalShipAgents> _allShipAgents;

		// Token: 0x04000A1B RID: 2587
		private readonly Dictionary<IAgentOriginBase, NavalTroopAssignment> _unassignedTroops;

		// Token: 0x04000A1C RID: 2588
		private readonly Dictionary<Agent, NavalShipAgents> _agentToShipAgents;

		// Token: 0x04000A1D RID: 2589
		private readonly MBSortedMultiList<int, NavalTroopAssignment> _unassignedOrderedTroops;

		// Token: 0x04000A1E RID: 2590
		private NavalTeamAgents.TroopCountData _unassignedTroopCountData;

		// Token: 0x04000A1F RID: 2591
		private readonly Dictionary<Agent, MissionShip> _unassignedReservedAgents;

		// Token: 0x04000A20 RID: 2592
		private MBList<Agent> _tempSpawnedAgentsList;

		// Token: 0x04000A21 RID: 2593
		private MBList<NavalTroopAssignment> _tempUnassignedTroops;

		// Token: 0x04000A22 RID: 2594
		private MBList<NavalShipAgents> _tempShipsWithMissingTroops;

		// Token: 0x04000A23 RID: 2595
		private MBList<Agent> _tempIncompatibleAgentsList;

		// Token: 0x04000A24 RID: 2596
		private MBList<IAgentOriginBase> _tempIncompatibleReservesList;

		// Token: 0x04000A25 RID: 2597
		private MBList<Agent> _tempAgentsNotUsingMachines;

		// Token: 0x04000A26 RID: 2598
		private MBList<Agent> _recentlySwappedAgents = new MBList<Agent>();

		// Token: 0x0200026A RID: 618
		private struct TroopCountData
		{
			// Token: 0x1700041F RID: 1055
			// (get) Token: 0x06001C7A RID: 7290 RVA: 0x000C17EC File Offset: 0x000BF9EC
			public int NonHeroOriginsCount
			{
				get
				{
					return this._nonHeroOriginsCount;
				}
			}

			// Token: 0x17000420 RID: 1056
			// (get) Token: 0x06001C7B RID: 7291 RVA: 0x000C17F4 File Offset: 0x000BF9F4
			public int HeroOriginsCount
			{
				get
				{
					return this._heroOriginsCount;
				}
			}

			// Token: 0x17000421 RID: 1057
			// (get) Token: 0x06001C7C RID: 7292 RVA: 0x000C17FC File Offset: 0x000BF9FC
			public int NonHeroAgentsCount
			{
				get
				{
					return this._nonHeroAgentsCount;
				}
			}

			// Token: 0x17000422 RID: 1058
			// (get) Token: 0x06001C7D RID: 7293 RVA: 0x000C1804 File Offset: 0x000BFA04
			public int HeroAgentsCount
			{
				get
				{
					return this._heroAgentsCount;
				}
			}

			// Token: 0x17000423 RID: 1059
			// (get) Token: 0x06001C7E RID: 7294 RVA: 0x000C180C File Offset: 0x000BFA0C
			public int OriginsCount
			{
				get
				{
					return this._nonHeroOriginsCount + this._heroOriginsCount;
				}
			}

			// Token: 0x17000424 RID: 1060
			// (get) Token: 0x06001C7F RID: 7295 RVA: 0x000C181B File Offset: 0x000BFA1B
			public int AgentsCount
			{
				get
				{
					return this._nonHeroAgentsCount + this._heroAgentsCount;
				}
			}

			// Token: 0x06001C80 RID: 7296 RVA: 0x000C182C File Offset: 0x000BFA2C
			public void Add(in NavalTroopAssignment troop)
			{
				NavalTroopAssignment navalTroopAssignment = troop;
				if (navalTroopAssignment.HasAgent)
				{
					if (troop.Agent.IsHero)
					{
						this._heroAgentsCount++;
						return;
					}
					this._nonHeroAgentsCount++;
					return;
				}
				else
				{
					if (troop.Origin.Troop.IsHero)
					{
						this._heroOriginsCount++;
						return;
					}
					this._nonHeroOriginsCount++;
					return;
				}
			}

			// Token: 0x06001C81 RID: 7297 RVA: 0x000C18A4 File Offset: 0x000BFAA4
			public void Remove(in NavalTroopAssignment troop)
			{
				NavalTroopAssignment navalTroopAssignment = troop;
				if (navalTroopAssignment.HasAgent)
				{
					if (troop.Agent.IsHero)
					{
						this._heroAgentsCount--;
						return;
					}
					this._nonHeroAgentsCount--;
					return;
				}
				else
				{
					if (troop.Origin.Troop.IsHero)
					{
						this._heroOriginsCount--;
						return;
					}
					this._nonHeroOriginsCount--;
					return;
				}
			}

			// Token: 0x06001C82 RID: 7298 RVA: 0x000C191C File Offset: 0x000BFB1C
			public bool Equals(in NavalTeamAgents.TroopCountData other)
			{
				int heroOriginsCount = this._heroOriginsCount;
				NavalTeamAgents.TroopCountData troopCountData = other;
				if (heroOriginsCount == troopCountData.HeroOriginsCount)
				{
					int nonHeroOriginsCount = this._nonHeroOriginsCount;
					troopCountData = other;
					if (nonHeroOriginsCount == troopCountData.NonHeroOriginsCount)
					{
						int heroAgentsCount = this._heroAgentsCount;
						troopCountData = other;
						if (heroAgentsCount == troopCountData.HeroAgentsCount)
						{
							int nonHeroAgentsCount = this._nonHeroAgentsCount;
							troopCountData = other;
							return nonHeroAgentsCount == troopCountData.NonHeroAgentsCount;
						}
					}
				}
				return false;
			}

			// Token: 0x040010F9 RID: 4345
			private int _nonHeroOriginsCount;

			// Token: 0x040010FA RID: 4346
			private int _heroOriginsCount;

			// Token: 0x040010FB RID: 4347
			private int _nonHeroAgentsCount;

			// Token: 0x040010FC RID: 4348
			private int _heroAgentsCount;
		}
	}
}
