using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D5 RID: 213
	internal class NavalShipAgents
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x0007B0CF File Offset: 0x000792CF
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x0007B0D7 File Offset: 0x000792D7
		public TroopTraitsMask TroopClassFilter { get; private set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0007B0E0 File Offset: 0x000792E0
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x0007B0E8 File Offset: 0x000792E8
		public TroopTraitsMask TroopTraitsFilter { get; private set; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x0007B0F1 File Offset: 0x000792F1
		internal MBReadOnlyList<Agent> ActiveAgents
		{
			get
			{
				return this._activeAgents;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x0007B0F9 File Offset: 0x000792F9
		internal MBReadOnlyList<Agent> ActiveHeroAgents
		{
			get
			{
				return this._activeHeroAgents;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0007B101 File Offset: 0x00079301
		internal MBReadOnlyList<Agent> ActiveNonHeroAgents
		{
			get
			{
				return this._activeNonHeroAgents;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x0007B109 File Offset: 0x00079309
		internal MBSortedMultiList<int, NavalTroopAssignment> ReservedTroops
		{
			get
			{
				return this._reservedOrderedTroops;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0007B111 File Offset: 0x00079311
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x0007B119 File Offset: 0x00079319
		internal int ReservedHeroesCount { get; private set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0007B122 File Offset: 0x00079322
		internal int ReservedNonHeroesCount
		{
			get
			{
				return this._reservedTroops.Count - this.ReservedHeroesCount;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0007B136 File Offset: 0x00079336
		internal int ReservedTroopsCount
		{
			get
			{
				return this._reservedTroops.Count;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0007B143 File Offset: 0x00079343
		internal int AllTroopsCount
		{
			get
			{
				return this._reservedTroops.Count + this._activeAgents.Count;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x0007B15C File Offset: 0x0007935C
		// (set) Token: 0x06001029 RID: 4137 RVA: 0x0007B164 File Offset: 0x00079364
		internal MissionShip Ship { get; private set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0007B16D File Offset: 0x0007936D
		internal bool CanAddMoreReserves
		{
			get
			{
				return this.IgnoreCapacityChecks || this.HasMissingTroops;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0007B17F File Offset: 0x0007937F
		internal bool CanAddMoreAgents
		{
			get
			{
				return this.IgnoreCapacityChecks || (this.HasMissingAgentsOnMainDeck && this.HasMissingTroops);
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x0007B19B File Offset: 0x0007939B
		// (set) Token: 0x0600102D RID: 4141 RVA: 0x0007B1A3 File Offset: 0x000793A3
		internal bool SpawnReinforcements { get; private set; } = true;

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x0007B1AC File Offset: 0x000793AC
		// (set) Token: 0x0600102F RID: 4143 RVA: 0x0007B1B4 File Offset: 0x000793B4
		internal bool IgnoreCapacityChecks { get; private set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x0007B1BD File Offset: 0x000793BD
		internal bool HasPlayerAgent
		{
			get
			{
				return Agent.Main != null && this._activeHeroAgents.Contains(Agent.Main);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0007B1D8 File Offset: 0x000793D8
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x0007B1E0 File Offset: 0x000793E0
		internal int DesiredTroopCount { get; private set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0007B1E9 File Offset: 0x000793E9
		internal bool HasMissingTroops
		{
			get
			{
				return this.MissingTroopCount > 0;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0007B1F4 File Offset: 0x000793F4
		internal int MissingTroopCount
		{
			get
			{
				return MathF.Max(0, MathF.Min(this.DesiredTroopCount, this.Ship.TotalCrewCapacity) - this.AllTroopsCount);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x0007B219 File Offset: 0x00079419
		internal int MissingAgentCountOnMainDeck
		{
			get
			{
				return MathF.Max(0, MathF.Min(this.DesiredTroopCount, this.Ship.CrewSizeOnMainDeck) - this.ActiveAgents.Count);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x0007B243 File Offset: 0x00079443
		internal bool HasMissingAgentsOnMainDeck
		{
			get
			{
				return this.MissingAgentCountOnMainDeck > 0;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0007B24E File Offset: 0x0007944E
		internal float TroopFillRatio
		{
			get
			{
				if (this.DesiredTroopCount > 0)
				{
					return (float)this.AllTroopsCount / (float)this.DesiredTroopCount;
				}
				if (this.AllTroopsCount != 0)
				{
					return float.MaxValue;
				}
				return 0f;
			}
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x0007B27C File Offset: 0x0007947C
		internal NavalShipAgents(MissionShip ship, NavalTeamAgents teamAgents)
		{
			this.Ship = ship;
			this._teamAgents = teamAgents;
			this.DesiredTroopCount = this.Ship.TotalCrewCapacity;
			this._reinforcementTimer = new MissionTimer(0f);
			this.SetTroopClassFilter(TroopTraitsMask.Melee | TroopTraitsMask.Ranged);
			this.SetTroopTraitsFilter(TroopTraitsMask.None);
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x0007B30B File Offset: 0x0007950B
		internal void InitializeReinforcementTimer(bool randomizeTimers)
		{
			if (randomizeTimers)
			{
				this._reinforcementTimer.Set(MBRandom.RandomFloat * this._reinforcementTimer.GetTimerDuration());
				return;
			}
			this._reinforcementTimer.Reset();
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x0007B338 File Offset: 0x00079538
		internal void SetReinforcementSpawnDuration(float duration = 0f)
		{
			if (duration <= 0f)
			{
				duration = NavalAgentsLogic.ComputeReinforcementSpawnDuration(this.ReservedTroopsCount);
			}
			this._reinforcementTimer.SetDuration(duration);
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x0007B35B File Offset: 0x0007955B
		internal void SetIgnoreCapacityChecks(bool value)
		{
			this.IgnoreCapacityChecks = value;
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x0007B364 File Offset: 0x00079564
		internal void SetSpawnReinforcements(bool value)
		{
			if (this.SpawnReinforcements != value)
			{
				this.SpawnReinforcements = value;
			}
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x0007B376 File Offset: 0x00079576
		internal void SetTroopClassFilter(TroopTraitsMask troopClassFilter)
		{
			this.TroopClassFilter = troopClassFilter;
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x0007B37F File Offset: 0x0007957F
		internal void SetTroopTraitsFilter(TroopTraitsMask troopTraitsFilter)
		{
			this.TroopTraitsFilter = troopTraitsFilter;
			this._compatibilityTraitsFilter = (troopTraitsFilter & ~(TroopTraitsMask.LowTier | TroopTraitsMask.HighTier));
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0007B398 File Offset: 0x00079598
		internal bool IsAgentCompatibleWithShip(Agent agent, bool checkDynamicCompatibility = false)
		{
			if (agent == this.Ship.Captain || agent.IsPlayerTroop)
			{
				return true;
			}
			TroopTraitsMask troopTraitsMask = checkDynamicCompatibility ? agent.GetTraitsMask() : agent.Origin.GetTraitsMask();
			return this.IsTroopCompatibleWithClassFilter(troopTraitsMask) && this.IsTroopCompatibleWithTraitsFilter(troopTraitsMask, agent.Character.GetBattleTier());
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0007B3F4 File Offset: 0x000795F4
		internal bool IsTroopCompatibleWithShip(IAgentOriginBase troopOrigin)
		{
			if (troopOrigin.Troop.IsPlayerCharacter)
			{
				return true;
			}
			TroopTraitsMask traitsMask = troopOrigin.GetTraitsMask();
			bool flag = this.IsTroopCompatibleWithClassFilter(traitsMask);
			bool flag2 = this.IsTroopCompatibleWithTraitsFilter(traitsMask, troopOrigin.Troop.GetBattleTier());
			return flag && flag2;
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x0007B434 File Offset: 0x00079634
		internal int GetTraitsFilterPriority(NavalTroopAssignment troopAssignment, bool checkDynamicCompatibility = false)
		{
			int troopPriority;
			if (troopAssignment.Agent != null && checkDynamicCompatibility)
			{
				Agent agent = troopAssignment.Agent;
				troopPriority = TroopFilteringUtilities.GetTroopPriority(agent.GetTraitsMask(), agent.Origin.Troop.GetBattleTier(), this.TroopTraitsFilter);
			}
			else
			{
				IAgentOriginBase origin = troopAssignment.Origin;
				troopPriority = TroopFilteringUtilities.GetTroopPriority(origin.GetTraitsMask(), origin.Troop.GetBattleTier(), this.TroopTraitsFilter);
			}
			return troopPriority;
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x0007B49E File Offset: 0x0007969E
		internal bool IsTroopCompatibleWithClassFilter(TroopTraitsMask troopClassMask)
		{
			return (troopClassMask & this.TroopClassFilter) > TroopTraitsMask.None;
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x0007B4AC File Offset: 0x000796AC
		internal bool IsTroopCompatibleWithTraitsFilter(TroopTraitsMask troopTraitsMask, int troopBattleTier)
		{
			if (this.TroopTraitsFilter == TroopTraitsMask.None)
			{
				return true;
			}
			if ((troopTraitsMask & this._compatibilityTraitsFilter) == this._compatibilityTraitsFilter)
			{
				float num = (float)troopBattleTier;
				float num2 = 3.5f;
				if ((this.TroopTraitsFilter & TroopTraitsMask.HighTier) != TroopTraitsMask.None && num >= num2)
				{
					return true;
				}
				if ((this.TroopTraitsFilter & TroopTraitsMask.LowTier) != TroopTraitsMask.None && num <= num2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0007B508 File Offset: 0x00079708
		public void OnShipCaptured(MissionShip newShip)
		{
			int num = (newShip != null) ? newShip.TotalCrewCapacity : 0;
			int num2 = (newShip != null) ? newShip.CrewSizeOnMainDeck : 0;
			this.DesiredTroopCount = ((this.DesiredTroopCount == this.Ship.TotalCrewCapacity) ? num : Math.Min(this.DesiredTroopCount, num));
			this.Ship = newShip;
			int num3 = num - num2;
			while (this.ReservedTroopsCount > num3)
			{
				NavalTroopAssignment navalTroopAssignment;
				this.DequeueReservedTroop(out navalTroopAssignment);
				this._teamAgents.RemoveTroopOriginAux(navalTroopAssignment.Origin);
			}
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0007B587 File Offset: 0x00079787
		internal void SetDesiredTroopCount(int value)
		{
			this.DesiredTroopCount = value;
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x0007B590 File Offset: 0x00079790
		internal bool IsOriginInReserves(IAgentOriginBase origin)
		{
			return this._reservedTroops.ContainsKey(origin);
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x0007B5A0 File Offset: 0x000797A0
		internal void EnqueueReservedTroop(in NavalTroopAssignment troop)
		{
			MBSortedMultiList<int, NavalTroopAssignment> reservedOrderedTroops = this._reservedOrderedTroops;
			NavalTroopAssignment navalTroopAssignment = troop;
			reservedOrderedTroops.Add(navalTroopAssignment.Priority, troop);
			this._reservedTroops.Add(troop.Origin, troop);
			if (troop.Origin.Troop.IsHero)
			{
				int reservedHeroesCount = this.ReservedHeroesCount;
				this.ReservedHeroesCount = reservedHeroesCount + 1;
			}
			this._teamAgents.AgentsLogic.InvokeTroopAddedToReserves(troop.Origin, this.Ship);
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x0007B624 File Offset: 0x00079824
		internal bool DequeueReservedTroop(out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._reservedOrderedTroops.Count > 0)
			{
				dequeuedTroop = this._reservedOrderedTroops.LastValue;
				this._reservedOrderedTroops.RemoveLast();
				this._reservedTroops.Remove(dequeuedTroop.Origin);
				if (dequeuedTroop.Origin.Troop.IsHero)
				{
					int reservedHeroesCount = this.ReservedHeroesCount;
					this.ReservedHeroesCount = reservedHeroesCount - 1;
				}
			}
			if (dequeuedTroop.IsValid)
			{
				this._teamAgents.AgentsLogic.InvokeTroopRemovedFromReserves(dequeuedTroop.Origin, this.Ship);
			}
			return dequeuedTroop.IsValid;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0007B6C4 File Offset: 0x000798C4
		internal bool DequeueReservedTroop(IAgentOriginBase origin, out NavalTroopAssignment dequeuedTroop)
		{
			dequeuedTroop = NavalTroopAssignment.Invalid();
			if (this._reservedTroops.TryGetValue(origin, out dequeuedTroop))
			{
				int priority = NavalTroopAssignment.GetPriority(dequeuedTroop.Origin, dequeuedTroop.Agent);
				int i = this._reservedOrderedTroops.FirstIndexOf(priority);
				while (i <= this._reservedOrderedTroops.Count)
				{
					if (this._reservedOrderedTroops[i].Origin == origin)
					{
						this._reservedOrderedTroops.RemoveAt(i);
						this._reservedTroops.Remove(origin);
						if (origin.Troop.IsHero)
						{
							int reservedHeroesCount = this.ReservedHeroesCount;
							this.ReservedHeroesCount = reservedHeroesCount - 1;
							break;
						}
						break;
					}
					else
					{
						i++;
					}
				}
			}
			if (dequeuedTroop.IsValid)
			{
				this._teamAgents.AgentsLogic.InvokeTroopRemovedFromReserves(origin, this.Ship);
			}
			return dequeuedTroop.IsValid;
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x0007B790 File Offset: 0x00079990
		internal void FillReservedTroops(MBList<IAgentOriginBase> reservedTroops)
		{
			foreach (KeyValuePair<IAgentOriginBase, NavalTroopAssignment> keyValuePair in this._reservedTroops)
			{
				reservedTroops.Add(keyValuePair.Key);
			}
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0007B7EC File Offset: 0x000799EC
		internal void AddAgent(Agent agent)
		{
			this._teamAgents.SetManagedAgentFormation(agent, this.Ship.Formation);
			this._activeAgents.Add(agent);
			if (agent.IsHero)
			{
				this._activeHeroAgents.Add(agent);
			}
			else
			{
				this._activeNonHeroAgents.Add(agent);
			}
			this._teamAgents.AgentsLogic.InvokeAgentAddedToShip(agent, this.Ship);
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0007B858 File Offset: 0x00079A58
		internal void RemoveAgent(Agent agent)
		{
			NavalAgentsLogic.TryStopMachineUseAndReattachAgent(agent);
			agent.TryRemoveAllDetachmentScores();
			if (agent.IsHero)
			{
				this._activeHeroAgents.Remove(agent);
			}
			else
			{
				this._activeNonHeroAgents.Remove(agent);
			}
			this._activeAgents.Remove(agent);
			this._teamAgents.SetManagedAgentFormation(agent, null);
			this._teamAgents.AgentsLogic.InvokeAgentRemovedFromShip(agent, this.Ship);
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0007B8C8 File Offset: 0x00079AC8
		[return: TupleElementNames(new string[]
		{
			"spawnedCount",
			"reassignedCount"
		})]
		internal ValueTuple<int, int> SpawnNextBatch(bool isReinforcement, MBList<Agent> spawnedAgents)
		{
			int i = 0;
			int num = 0;
			int num2 = MathF.Min(this.ReservedTroopsCount, this.MissingAgentCountOnMainDeck);
			if (isReinforcement && num2 > 0)
			{
				num2 = Math.Min(this.Ship.CrewSpawnLocalFrames.Count, num2);
			}
			if (num2 > 0)
			{
				while (i < num2)
				{
					NavalTroopAssignment navalTroopAssignment;
					this.DequeueReservedTroop(out navalTroopAssignment);
					Agent item;
					if (navalTroopAssignment.Agent != null)
					{
						item = this.ReassignFromUnassignedReserves(navalTroopAssignment);
					}
					else
					{
						item = this.SpawnAgentAux(navalTroopAssignment.Origin, isReinforcement);
						num++;
					}
					i++;
					spawnedAgents.Add(item);
				}
			}
			int item2 = i - num;
			return new ValueTuple<int, int>(num, item2);
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0007B95C File Offset: 0x00079B5C
		internal int CheckSpawnReinforcements(MBList<Agent> spawnedAgents)
		{
			int num = 0;
			if (this._reinforcementTimer.Check(true))
			{
				MissionShip ship = this.Ship;
				if (((ship != null) ? ship.Team : null) != null && !this.Ship.IsShipNavmeshDisabled)
				{
					num = this.SpawnNextBatch(true, spawnedAgents).Item1;
					if (num > 0)
					{
						float duration = NavalAgentsLogic.ComputeReinforcementSpawnDuration(this.ReservedTroopsCount);
						this._reinforcementTimer.SetDuration(duration);
					}
				}
			}
			return num;
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0007B9C8 File Offset: 0x00079BC8
		internal Agent SpawnHeroFromReserve(IAgentOriginBase heroOrigin, out bool isReassigned)
		{
			NavalTroopAssignment navalTroopAssignment;
			this.DequeueReservedTroop(heroOrigin, out navalTroopAssignment);
			isReassigned = false;
			Agent result;
			if (navalTroopAssignment.Agent != null)
			{
				result = this.ReassignFromUnassignedReserves(navalTroopAssignment);
				isReassigned = true;
			}
			else
			{
				result = this.SpawnAgentAux(heroOrigin, false);
			}
			return result;
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0007BA04 File Offset: 0x00079C04
		internal void AssignAndTeleportCrewToShipMachines()
		{
			Mission mission = this._teamAgents.AgentsLogic.Mission;
			ShipControllerMachine shipControllerMachine = this.Ship.ShipControllerMachine;
			this.Ship.ShipOrder.ManageShipDetachments();
			if (this.Ship.ShipPlacementDetachment.IsUsedByFormation(this.Ship.Formation))
			{
				do
				{
					this.Ship.ShipPlacementDetachment.Tick();
				}
				while (this.Ship.ShipPlacementDetachment.IsTickRequired);
			}
			bool isTeleportingAgents = mission.IsTeleportingAgents;
			mission.IsTeleportingAgents = true;
			if (shipControllerMachine.PilotStandingPoint.HasAIMovingTo)
			{
				shipControllerMachine.PilotStandingPoint.MovingAgent.UseGameObject(shipControllerMachine.PilotStandingPoint, -1);
				shipControllerMachine.OnPilotAssignedDuringSpawn();
			}
			if (this.Ship.Captain != null && shipControllerMachine.PilotAgent != this.Ship.Captain && (this.Ship.Captain != Agent.Main || !this.Ship.HasPlayerStandingPointEntity) && (this.Ship.Captain.IsAIControlled ? (!shipControllerMachine.IsDisabledForAI) : (!shipControllerMachine.PilotStandingPoint.IsDisabledForPlayers)))
			{
				this.Ship.Captain.UseGameObject(shipControllerMachine.PilotStandingPoint, -1);
				shipControllerMachine.OnPilotAssignedDuringSpawn();
			}
			foreach (ShipOarMachine shipOarMachine in this.Ship.ShipOarMachines)
			{
				if (shipOarMachine.PilotStandingPoint.HasAIMovingTo)
				{
					shipOarMachine.PilotStandingPoint.MovingAgent.UseGameObject(shipOarMachine.PilotStandingPoint, -1);
					shipOarMachine.OnPilotAssignedDuringSpawn();
				}
			}
			if (this.Ship.ShipSiegeWeapon != null)
			{
				RangedSiegeWeapon shipSiegeWeapon = this.Ship.ShipSiegeWeapon;
				if (shipSiegeWeapon.PilotStandingPoint.HasAIMovingTo)
				{
					shipSiegeWeapon.PilotStandingPoint.MovingAgent.UseGameObject(shipSiegeWeapon.PilotStandingPoint, -1);
					shipSiegeWeapon.OnPilotAssignedDuringSpawn();
				}
			}
			Agent main;
			if (this.Ship.HasPlayerStandingPointEntity && this.Ship.IsPlayerShip && (main = Agent.Main) != null)
			{
				MatrixFrame globalFrame = this.Ship.PlayerStandingPointEntity.GetGlobalFrame();
				Vec3 origin = globalFrame.origin;
				Vec2 vec = globalFrame.rotation.f.AsVec2.Normalized();
				main.TeleportToPosition(origin);
				main.SetMovementDirection(vec);
			}
			foreach (Agent agent in this._activeAgents)
			{
				if (agent.IsAIControlled && !agent.InteractingWithAnyGameObject())
				{
					agent.ForceUpdateCachedAndFormationValues(true, false);
				}
			}
			mission.IsTeleportingAgents = isTeleportingAgents;
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0007BCC4 File Offset: 0x00079EC4
		internal void OnEndDeploymentMode()
		{
			List<KeyValuePair<int, NavalTroopAssignment>> list = new List<KeyValuePair<int, NavalTroopAssignment>>();
			foreach (NavalTroopAssignment navalTroopAssignment in this._reservedOrderedTroops)
			{
				if (navalTroopAssignment.HasAgent)
				{
					KeyValuePair<int, NavalTroopAssignment> item = new KeyValuePair<int, NavalTroopAssignment>(navalTroopAssignment.Priority, NavalTroopAssignment.Create(navalTroopAssignment.Origin, null));
					list.Add(item);
				}
			}
			this._reservedOrderedTroops.RemoveAll((KeyValuePair<int, NavalTroopAssignment> tuple) => tuple.Value.HasAgent);
			this._reservedOrderedTroops.AddRange(list);
			foreach (KeyValuePair<int, NavalTroopAssignment> keyValuePair in list)
			{
				IAgentOriginBase origin = keyValuePair.Value.Origin;
				this._reservedTroops[origin] = NavalTroopAssignment.Create(origin, null);
			}
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0007BDCC File Offset: 0x00079FCC
		private Agent SpawnAgentAux(IAgentOriginBase agentOrigin, bool isReinforcement)
		{
			MatrixFrame nextOuterInnerSpawnGlobalFrame;
			if (isReinforcement)
			{
				this.Ship.GetNextCrewSpawnGlobalFrame(out nextOuterInnerSpawnGlobalFrame);
			}
			else
			{
				nextOuterInnerSpawnGlobalFrame = this.Ship.GetNextOuterInnerSpawnGlobalFrame();
			}
			Vec2 value = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2.Normalized();
			bool isPlayerSide = this.Ship.BattleSide == Mission.Current.PlayerTeam.Side;
			Agent agent = Mission.Current.SpawnTroop(agentOrigin, isPlayerSide, true, false, false, 0, 0, true, true, new Vec3?(nextOuterInnerSpawnGlobalFrame.origin), new Vec2?(value), null, null, this.Ship.FormationIndex, false);
			bool flag = false;
			if (!Mission.Current.IsNavalRaidBattle)
			{
				foreach (ShipVisualSlotInfo shipVisualSlotInfo in this.Ship.ShipOrigin.GetShipVisualSlotInfos())
				{
					if (shipVisualSlotInfo.VisualSlotTag == "side" && shipVisualSlotInfo.VisualPieceId == "brazier")
					{
						flag = true;
					}
				}
			}
			if (agent != null && flag)
			{
				for (EquipmentIndex equipmentIndex = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex < EquipmentIndex.ExtraWeaponSlot; equipmentIndex++)
				{
					EquipmentElement equipmentElement = agent.SpawnEquipment[equipmentIndex];
					ItemObject item = equipmentElement.Item;
					if (item != null && item.ItemType == ItemObject.ItemTypeEnum.Arrows)
					{
						ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>("burning_arrows");
						EquipmentElement value2 = new EquipmentElement(@object, null, null, false);
						agent.SpawnEquipment[equipmentIndex] = value2;
						MissionWeapon missionWeapon = new MissionWeapon(value2.Item, value2.ItemModifier, agentOrigin.Banner);
						agent.RemoveEquippedWeapon(equipmentIndex);
						agent.EquipWeaponWithNewEntity(equipmentIndex, ref missionWeapon);
					}
					else
					{
						ItemObject item2 = equipmentElement.Item;
						if (item2 != null && item2.ItemType == ItemObject.ItemTypeEnum.Bolts)
						{
							ItemObject object2 = Game.Current.ObjectManager.GetObject<ItemObject>("burning_bolts");
							EquipmentElement value3 = new EquipmentElement(object2, null, null, false);
							agent.SpawnEquipment[equipmentIndex] = value3;
							MissionWeapon missionWeapon2 = new MissionWeapon(value3.Item, value3.ItemModifier, agentOrigin.Banner);
							agent.RemoveEquippedWeapon(equipmentIndex);
							agent.EquipWeaponWithNewEntity(equipmentIndex, ref missionWeapon2);
						}
					}
				}
			}
			HumanAIComponent component = agent.GetComponent<HumanAIComponent>();
			if (component != null)
			{
				component.ForceDisablePickUpForAgent();
			}
			this.AddAgent(agent);
			return agent;
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0007C020 File Offset: 0x0007A220
		private Agent ReassignFromUnassignedReserves(NavalTroopAssignment suppliedTroop)
		{
			this._teamAgents.ReassignAgentAux(this, suppliedTroop.Agent);
			return suppliedTroop.Agent;
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0007C03C File Offset: 0x0007A23C
		internal Agent GetMinimumPriorityActiveAgent(MBList<Agent> agentsToIgnore = null)
		{
			Agent result = null;
			float num = float.MaxValue;
			bool flag = agentsToIgnore != null && agentsToIgnore.Count > 0;
			foreach (Agent agent in this.ActiveAgents)
			{
				if (!flag || !agentsToIgnore.Contains(agent))
				{
					float agentPriority = NavalAgentsLogic.GetAgentPriority(agent);
					if (agentPriority <= num)
					{
						result = agent;
						num = agentPriority;
					}
				}
			}
			return result;
		}

		// Token: 0x040009D5 RID: 2517
		private readonly MBList<Agent> _activeAgents = new MBList<Agent>();

		// Token: 0x040009D6 RID: 2518
		private readonly MBList<Agent> _activeHeroAgents = new MBList<Agent>();

		// Token: 0x040009D7 RID: 2519
		private readonly MBList<Agent> _activeNonHeroAgents = new MBList<Agent>();

		// Token: 0x040009D8 RID: 2520
		private readonly MBSortedMultiList<int, NavalTroopAssignment> _reservedOrderedTroops = new MBSortedMultiList<int, NavalTroopAssignment>(true);

		// Token: 0x040009D9 RID: 2521
		private readonly Dictionary<IAgentOriginBase, NavalTroopAssignment> _reservedTroops = new Dictionary<IAgentOriginBase, NavalTroopAssignment>();

		// Token: 0x040009DA RID: 2522
		private readonly MissionTimer _reinforcementTimer;

		// Token: 0x040009DB RID: 2523
		private readonly NavalTeamAgents _teamAgents;

		// Token: 0x040009DC RID: 2524
		private TroopTraitsMask _compatibilityTraitsFilter;
	}
}
