using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200028D RID: 653
	public class MissionBattleSideSpawnContext
	{
		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x0008464D File Offset: 0x0008284D
		// (set) Token: 0x06002472 RID: 9330 RVA: 0x00084655 File Offset: 0x00082855
		public bool TroopSpawnActive { get; private set; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06002473 RID: 9331 RVA: 0x0008465E File Offset: 0x0008285E
		public bool IsPlayerSide { get; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06002474 RID: 9332 RVA: 0x00084666 File Offset: 0x00082866
		// (set) Token: 0x06002475 RID: 9333 RVA: 0x0008466E File Offset: 0x0008286E
		public bool ReinforcementSpawnActive { get; private set; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x00084677 File Offset: 0x00082877
		public bool SpawnWithHorses
		{
			get
			{
				return this._spawnWithHorses;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06002477 RID: 9335 RVA: 0x0008467F File Offset: 0x0008287F
		// (set) Token: 0x06002478 RID: 9336 RVA: 0x00084687 File Offset: 0x00082887
		public bool ReinforcementsNotifiedOnLastBatch { get; private set; }

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06002479 RID: 9337 RVA: 0x00084690 File Offset: 0x00082890
		public int NumberOfActiveTroops
		{
			get
			{
				return this._numSpawnedTroops - this._troopSupplier.NumRemovedTroops;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600247A RID: 9338 RVA: 0x000846A4 File Offset: 0x000828A4
		public int ReinforcementQuotaRequirement
		{
			get
			{
				return this._reinforcementQuotaRequirement;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x0600247B RID: 9339 RVA: 0x000846AC File Offset: 0x000828AC
		public int ReinforcementsSpawnedInLastBatch
		{
			get
			{
				return this._reinforcementsSpawnedInLastBatch;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x0600247C RID: 9340 RVA: 0x000846B4 File Offset: 0x000828B4
		public float ReinforcementBatchSize
		{
			get
			{
				return (float)this._reinforcementBatchSize;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x0600247D RID: 9341 RVA: 0x000846BD File Offset: 0x000828BD
		public bool HasReservedTroops
		{
			get
			{
				return this._reservedTroops.Count > 0;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x0600247E RID: 9342 RVA: 0x000846CD File Offset: 0x000828CD
		public bool HasSpawnableReinforcements
		{
			get
			{
				return this.ReinforcementSpawnActive && this.HasReservedTroops && this.ReinforcementBatchSize > 0f;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x0600247F RID: 9343 RVA: 0x000846EE File Offset: 0x000828EE
		// (set) Token: 0x06002480 RID: 9344 RVA: 0x000846F6 File Offset: 0x000828F6
		public bool ForceSpawnPlayerMounted { get; private set; }

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06002481 RID: 9345 RVA: 0x000846FF File Offset: 0x000828FF
		public float ReinforcementBatchPriority
		{
			get
			{
				return this._reinforcementBatchPriority;
			}
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x00084707 File Offset: 0x00082907
		public int GetNumberOfPlayerControllableTroops()
		{
			return this._troopSupplier.GetNumberOfPlayerControllableTroops();
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06002483 RID: 9347 RVA: 0x00084714 File Offset: 0x00082914
		public int ReservedTroopsCount
		{
			get
			{
				return this._reservedTroops.Count;
			}
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x00084724 File Offset: 0x00082924
		public MissionBattleSideSpawnContext(IBattleMissionAgentSpawnLogic spawnLogic, BattleSideEnum side, IMissionTroopSupplier troopSupplier, bool isPlayerSide, bool forceSpawnPlayerMounted = true)
		{
			this._spawnLogic = spawnLogic;
			this._side = side;
			this._spawnWithHorses = true;
			this._spawnedFormations = new MBArrayList<Formation>();
			this._troopSupplier = troopSupplier;
			this._reinforcementQuotaRequirement = 0;
			this._reinforcementBatchSize = 0;
			this._reinforcementSpawnedUnitCountPerFormation = new ValueTuple<int, int>[8];
			this._reinforcementTroopFormationAssignments = new Dictionary<IAgentOriginBase, int>();
			this.IsPlayerSide = isPlayerSide;
			this.ReinforcementsNotifiedOnLastBatch = false;
			this.ForceSpawnPlayerMounted = forceSpawnPlayerMounted;
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x000847A8 File Offset: 0x000829A8
		public int TryReinforcementSpawn()
		{
			int num = 0;
			if (this.ReinforcementSpawnActive && this.TroopSpawnActive && this._reservedTroops.Count > 0)
			{
				int num2 = DefaultBattleMissionAgentSpawnLogic.MaxNumberOfAgentsForMission - this._spawnLogic.NumberOfAgents;
				int reservedTroopQuota = this.GetReservedTroopQuota(0);
				if (num2 >= reservedTroopQuota)
				{
					num = this.SpawnTroops(1, true);
					if (num > 0)
					{
						this._reinforcementQuotaRequirement -= reservedTroopQuota;
						if (this._reservedTroops.Count >= this._reinforcementBatchSize)
						{
							this._reinforcementQuotaRequirement += this.GetReservedTroopQuota(this._reinforcementBatchSize - 1);
						}
						this._reinforcementBatchPriority /= 2f;
					}
				}
			}
			this._reinforcementsSpawnedInLastBatch += num;
			return num;
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x00084864 File Offset: 0x00082A64
		public void GetTeamFormationsSpawnData([TupleElementNames(new string[]
		{
			"team",
			"formationSpawnData"
		})] out MBList<ValueTuple<Team, MissionFormationSpawnData[]>> teamFormationsSpawnData)
		{
			Mission mission = Mission.Current;
			teamFormationsSpawnData = new MBList<ValueTuple<Team, MissionFormationSpawnData[]>>();
			foreach (Team team in (from t in mission.Teams
			where t.Side == this._side && t == mission.PlayerTeam
			select t).Concat(from t in mission.Teams
			where t.Side == this._side && t != mission.PlayerTeam
			select t))
			{
				if (team.Side == this._side)
				{
					MissionFormationSpawnData[] array = new MissionFormationSpawnData[11];
					for (int i = 0; i < array.Length; i++)
					{
						array[i].FootTroopCount = 0;
						array[i].MountedTroopCount = 0;
					}
					teamFormationsSpawnData.Add(new ValueTuple<Team, MissionFormationSpawnData[]>(team, array));
				}
			}
			bool isPlayerSide = this._side == mission.PlayerTeam.Side;
			Dictionary<Team, List<IAgentOriginBase>> dictionary = new Dictionary<Team, List<IAgentOriginBase>>();
			foreach (IAgentOriginBase agentOriginBase in this._reservedTroops)
			{
				Team agentTeam = Mission.GetAgentTeam(agentOriginBase, isPlayerSide);
				List<IAgentOriginBase> list;
				if (!dictionary.TryGetValue(agentTeam, out list))
				{
					list = new List<IAgentOriginBase>();
					dictionary[agentTeam] = list;
				}
				list.Add(agentOriginBase);
			}
			foreach (KeyValuePair<Team, List<IAgentOriginBase>> keyValuePair in dictionary)
			{
				Team troopTeam = keyValuePair.Key;
				List<IAgentOriginBase> value = keyValuePair.Value;
				MissionFormationSpawnData[] item = teamFormationsSpawnData.FirstOrDefault(([TupleElementNames(new string[]
				{
					"team",
					"formationSpawnData"
				})] ValueTuple<Team, MissionFormationSpawnData[]> tf) => tf.Item1 == troopTeam).Item2;
				foreach (ValueTuple<IAgentOriginBase, int> valueTuple in MissionGameModels.Current.BattleSpawnModel.GetInitialSpawnAssignments(this._side, value))
				{
					IAgentOriginBase item2 = valueTuple.Item1;
					int item3 = valueTuple.Item2;
					if (item2.Troop.HasMount() && this.SpawnWithHorses)
					{
						MissionFormationSpawnData[] array2 = item;
						int num = item3;
						array2[num].MountedTroopCount = array2[num].MountedTroopCount + 1;
					}
					else
					{
						MissionFormationSpawnData[] array3 = item;
						int num2 = item3;
						array3[num2].FootTroopCount = array3[num2].FootTroopCount + 1;
					}
				}
			}
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x00084AF8 File Offset: 0x00082CF8
		public void ReserveTroops(int number)
		{
			if (number > 0 && this._troopSupplier.AnyTroopRemainsToBeSupplied)
			{
				this._reservedTroops.AddRange(this._troopSupplier.SupplyTroops(number));
			}
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x00084B22 File Offset: 0x00082D22
		public BasicCharacterObject GetGeneralCharacter()
		{
			return this._troopSupplier.GetGeneralCharacter();
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x00084B30 File Offset: 0x00082D30
		public unsafe bool CheckReinforcementBatch()
		{
			MissionSpawnPhase missionSpawnPhase;
			if (this._side == BattleSideEnum.Defender)
			{
				missionSpawnPhase = this._spawnLogic.DefenderActivePhase;
			}
			else
			{
				missionSpawnPhase = this._spawnLogic.AttackerActivePhase;
			}
			this._reinforcementsSpawnedInLastBatch = 0;
			this.ReinforcementsNotifiedOnLastBatch = false;
			int num = 0;
			MissionSpawnSettings missionSpawnSettings = *this._spawnLogic.SpawnSettings;
			switch (missionSpawnSettings.ReinforcementTroopsSpawnMethod)
			{
			case MissionSpawnSettings.ReinforcementSpawnMethod.Balanced:
				num = this.ComputeBalancedBatch(missionSpawnPhase);
				break;
			case MissionSpawnSettings.ReinforcementSpawnMethod.Wave:
				num = this.ComputeWaveBatch(missionSpawnPhase);
				break;
			case MissionSpawnSettings.ReinforcementSpawnMethod.Fixed:
				num = this.ComputeFixedBatch(missionSpawnPhase);
				break;
			}
			num = Math.Min(num, missionSpawnPhase.RemainingSpawnNumber);
			num -= this._reservedTroops.Count;
			if (num > 0)
			{
				int count = this._reservedTroops.Count;
				this.ReserveTroops(num);
				if (count < this._reinforcementBatchSize)
				{
					int num2 = Math.Min(this._reservedTroops.Count, this._reinforcementBatchSize);
					for (int i = count; i < num2; i++)
					{
						this._reinforcementQuotaRequirement += this.GetReservedTroopQuota(i);
					}
				}
			}
			this._reinforcementBatchPriority = (float)this._reservedTroops.Count;
			bool reinforcementSpawnActive;
			if (missionSpawnSettings.ReinforcementTroopsSpawnMethod == MissionSpawnSettings.ReinforcementSpawnMethod.Wave)
			{
				reinforcementSpawnActive = (this._reservedTroops.Count > 0);
			}
			else
			{
				reinforcementSpawnActive = (this._reservedTroops.Count > 0 && (this._reservedTroops.Count >= this._reinforcementBatchSize || missionSpawnPhase.RemainingSpawnNumber <= this._reinforcementBatchSize));
			}
			this.ReinforcementSpawnActive = reinforcementSpawnActive;
			if (this.ReinforcementSpawnActive)
			{
				this.ResetReinforcementSpawnedUnitCountsPerFormation();
				foreach (Team team in Mission.Current.Teams)
				{
					if (team.Side == this._side)
					{
						this._spawnLogic.DeploymentPlan.UpdateReinforcementPlan(team);
					}
				}
			}
			return this.ReinforcementSpawnActive;
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x00084D24 File Offset: 0x00082F24
		public IEnumerable<IAgentOriginBase> GetAllTroops()
		{
			return this._troopSupplier.GetAllTroops();
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x00084D34 File Offset: 0x00082F34
		public int SpawnTroops(int number, bool isReinforcement)
		{
			if (number <= 0)
			{
				return 0;
			}
			List<IAgentOriginBase> list = new List<IAgentOriginBase>();
			int num = MathF.Min(this._reservedTroops.Count, number);
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					IAgentOriginBase item = this._reservedTroops[i];
					list.Add(item);
				}
				this._reservedTroops.RemoveRange(0, num);
			}
			int numberToAllocate = number - num;
			list.AddRange(this._troopSupplier.SupplyTroops(numberToAllocate));
			Mission mission = Mission.Current;
			if (this._troopOriginsToSpawnPerTeam == null)
			{
				this._troopOriginsToSpawnPerTeam = new List<ValueTuple<Team, List<IAgentOriginBase>>>();
				using (List<Team>.Enumerator enumerator = mission.Teams.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Team team = enumerator.Current;
						bool flag = team.Side == mission.PlayerTeam.Side;
						if ((this.IsPlayerSide && flag) || (!this.IsPlayerSide && !flag))
						{
							this._troopOriginsToSpawnPerTeam.Add(new ValueTuple<Team, List<IAgentOriginBase>>(team, new List<IAgentOriginBase>()));
						}
					}
					goto IL_136;
				}
			}
			foreach (ValueTuple<Team, List<IAgentOriginBase>> valueTuple in this._troopOriginsToSpawnPerTeam)
			{
				valueTuple.Item2.Clear();
			}
			IL_136:
			int num2 = 0;
			foreach (IAgentOriginBase agentOriginBase in list)
			{
				Team agentTeam = Mission.GetAgentTeam(agentOriginBase, this.IsPlayerSide);
				foreach (ValueTuple<Team, List<IAgentOriginBase>> valueTuple2 in this._troopOriginsToSpawnPerTeam)
				{
					if (agentTeam == valueTuple2.Item1)
					{
						num2++;
						valueTuple2.Item2.Add(agentOriginBase);
					}
				}
			}
			int num3 = 0;
			List<IAgentOriginBase> list2 = new List<IAgentOriginBase>();
			foreach (ValueTuple<Team, List<IAgentOriginBase>> valueTuple3 in this._troopOriginsToSpawnPerTeam)
			{
				if (!valueTuple3.Item2.IsEmpty<IAgentOriginBase>())
				{
					int num4 = 0;
					List<ValueTuple<IAgentOriginBase, int>> list3 = null;
					if (isReinforcement)
					{
						list3 = new List<ValueTuple<IAgentOriginBase, int>>();
						using (List<IAgentOriginBase>.Enumerator enumerator3 = valueTuple3.Item2.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								IAgentOriginBase agentOriginBase2 = enumerator3.Current;
								int item2;
								this._reinforcementTroopFormationAssignments.TryGetValue(agentOriginBase2, out item2);
								list3.Add(new ValueTuple<IAgentOriginBase, int>(agentOriginBase2, item2));
							}
							goto IL_27A;
						}
						goto IL_25C;
					}
					goto IL_25C;
					IL_27A:
					for (int j = 7; j >= 0; j--)
					{
						int num5 = 0;
						int num6 = 0;
						list2.Clear();
						IAgentOriginBase agentOriginBase3 = null;
						foreach (ValueTuple<IAgentOriginBase, int> valueTuple4 in list3)
						{
							IAgentOriginBase item3 = valueTuple4.Item1;
							int item4 = valueTuple4.Item2;
							if (j == item4)
							{
								if (item3.Troop == Game.Current.PlayerTroop)
								{
									agentOriginBase3 = item3;
								}
								else
								{
									if (item3.Troop.HasMount())
									{
										num5++;
									}
									else
									{
										num6++;
									}
									list2.Add(item3);
								}
							}
						}
						if (agentOriginBase3 != null)
						{
							if (agentOriginBase3.Troop.HasMount())
							{
								num5++;
							}
							else
							{
								num6++;
							}
							list2.Add(agentOriginBase3);
						}
						int count = list2.Count;
						if (count > 0)
						{
							bool isMounted = this._spawnWithHorses && DefaultMissionDeploymentPlan.HasSignificantMountedTroops(num6, num5);
							int num7 = 0;
							int num8 = count;
							if (this.ReinforcementSpawnActive)
							{
								num7 = this._reinforcementSpawnedUnitCountPerFormation[j].Item1;
								num8 = this._reinforcementSpawnedUnitCountPerFormation[j].Item2;
							}
							Formation formation = valueTuple3.Item1.GetFormation((FormationClass)j);
							if (!formation.HasBeenPositioned)
							{
								formation.BeginSpawn(num8, isMounted);
								mission.SetFormationPositioningFromDeploymentPlan(formation, isReinforcement);
								this._spawnedFormations.Add(formation);
							}
							foreach (IAgentOriginBase agentOriginBase4 in list2)
							{
								if (!agentOriginBase4.Troop.IsHero && this._bannerBearerLogic != null && mission.Mode != MissionMode.Deployment && this._bannerBearerLogic.GetMissingBannerCount(formation) > 0)
								{
									this._bannerBearerLogic.SpawnBannerBearer(agentOriginBase4, this.IsPlayerSide, formation, this._spawnWithHorses, isReinforcement, num8, num7, true, true, null, null, null, mission.IsSallyOutBattle);
								}
								else
								{
									bool spawnWithHorse = (agentOriginBase4.Troop.IsPlayerCharacter && this.ForceSpawnPlayerMounted) || this._spawnWithHorses;
									mission.SpawnTroop(agentOriginBase4, this.IsPlayerSide, true, spawnWithHorse, isReinforcement, num8, num7, true, true, null, null, null, null, formation.FormationIndex, mission.IsSallyOutBattle);
								}
								this._numSpawnedTroops++;
								num7++;
								num4++;
							}
							if (this.ReinforcementSpawnActive)
							{
								this._reinforcementSpawnedUnitCountPerFormation[j].Item1 = num7;
							}
						}
					}
					if (num4 > 0)
					{
						valueTuple3.Item1.QuerySystem.Expire();
					}
					num3 += num4;
					foreach (Formation formation2 in valueTuple3.Item1.FormationsIncludingEmpty)
					{
						if (formation2.CountOfUnits > 0 && formation2.IsSpawning)
						{
							formation2.EndSpawn();
						}
					}
					continue;
					IL_25C:
					list3 = MissionGameModels.Current.BattleSpawnModel.GetInitialSpawnAssignments(this._side, valueTuple3.Item2);
					goto IL_27A;
				}
			}
			return num3;
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x000853C0 File Offset: 0x000835C0
		public void SetSpawnWithHorses(bool spawnWithHorses)
		{
			this._spawnWithHorses = spawnWithHorses;
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x000853CC File Offset: 0x000835CC
		private unsafe int ComputeBalancedBatch(MissionSpawnPhase activePhase)
		{
			int num = 0;
			if (activePhase != null && activePhase.RemainingSpawnNumber > 0)
			{
				MissionSpawnSettings missionSpawnSettings = *this._spawnLogic.SpawnSettings;
				int reinforcementBatchSize = this._reinforcementBatchSize;
				this._reinforcementBatchSize = (int)((float)this._spawnLogic.BattleSize * missionSpawnSettings.ReinforcementBatchPercentage);
				if (reinforcementBatchSize != this._reinforcementBatchSize)
				{
					this.UpdateReinforcementQuotaRequirement(reinforcementBatchSize);
				}
				int num2 = activePhase.TotalSpawnNumber - activePhase.InitialSpawnedNumber;
				num = MathF.Max(1, this._reservedTroops.Count + (int)((float)num2 * missionSpawnSettings.DesiredReinforcementPercentage));
				num = MathF.Min(num, activePhase.InitialSpawnedNumber - this.NumberOfActiveTroops);
			}
			return num;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x00085474 File Offset: 0x00083674
		private unsafe int ComputeFixedBatch(MissionSpawnPhase activePhase)
		{
			int result = 0;
			if (activePhase != null && activePhase.RemainingSpawnNumber > 0)
			{
				MissionSpawnSettings missionSpawnSettings = *this._spawnLogic.SpawnSettings;
				float num = (this._side == BattleSideEnum.Defender) ? missionSpawnSettings.DefenderReinforcementBatchPercentage : missionSpawnSettings.AttackerReinforcementBatchPercentage;
				int reinforcementBatchSize = this._reinforcementBatchSize;
				this._reinforcementBatchSize = (int)((float)this._spawnLogic.TotalSpawnNumber * num);
				if (reinforcementBatchSize != this._reinforcementBatchSize)
				{
					this.UpdateReinforcementQuotaRequirement(reinforcementBatchSize);
				}
				result = MathF.Max(1, this._reinforcementBatchSize);
			}
			return result;
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000854F4 File Offset: 0x000836F4
		private unsafe int ComputeWaveBatch(MissionSpawnPhase activePhase)
		{
			int result = 0;
			if (activePhase != null && activePhase.RemainingSpawnNumber > 0 && this._reservedTroops.IsEmpty<IAgentOriginBase>())
			{
				MissionSpawnSettings missionSpawnSettings = *this._spawnLogic.SpawnSettings;
				int reinforcementBatchSize = this._reinforcementBatchSize;
				int num = (int)Math.Max(1f, (float)activePhase.InitialSpawnedNumber * missionSpawnSettings.ReinforcementWavePercentage);
				this._reinforcementBatchSize = num;
				if (reinforcementBatchSize != this._reinforcementBatchSize)
				{
					this.UpdateReinforcementQuotaRequirement(reinforcementBatchSize);
				}
				if (activePhase.InitialSpawnedNumber - activePhase.NumberActiveTroops >= num)
				{
					result = num;
				}
			}
			return result;
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x00085579 File Offset: 0x00083779
		public void SetBannerBearerLogic(BannerBearerLogic bannerBearerLogic)
		{
			this._bannerBearerLogic = bannerBearerLogic;
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x00085584 File Offset: 0x00083784
		private void UpdateReinforcementQuotaRequirement(int previousBatchSize)
		{
			if (this._reinforcementBatchSize < previousBatchSize)
			{
				for (int i = MathF.Min(this._reservedTroops.Count - 1, previousBatchSize - 1); i >= this._reinforcementBatchSize; i--)
				{
					this._reinforcementQuotaRequirement -= this.GetReservedTroopQuota(i);
				}
				return;
			}
			if (this._reinforcementBatchSize > previousBatchSize)
			{
				int num = MathF.Min(this._reservedTroops.Count - 1, this._reinforcementBatchSize - 1);
				for (int j = previousBatchSize; j <= num; j++)
				{
					this._reinforcementQuotaRequirement += this.GetReservedTroopQuota(j);
				}
			}
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x00085618 File Offset: 0x00083818
		public void SetReinforcementsNotifiedOnLastBatch(bool value)
		{
			this.ReinforcementsNotifiedOnLastBatch = value;
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x00085624 File Offset: 0x00083824
		private void ResetReinforcementSpawnedUnitCountsPerFormation()
		{
			for (int i = 0; i < 8; i++)
			{
				this._reinforcementSpawnedUnitCountPerFormation[i].Item1 = 0;
				this._reinforcementSpawnedUnitCountPerFormation[i].Item2 = 0;
			}
			this._reinforcementTroopFormationAssignments.Clear();
			foreach (ValueTuple<IAgentOriginBase, int> valueTuple in MissionGameModels.Current.BattleSpawnModel.GetReinforcementAssignments(this._side, this._reservedTroops))
			{
				int item = valueTuple.Item2;
				this._reinforcementTroopFormationAssignments.Add(valueTuple.Item1, valueTuple.Item2);
				ValueTuple<int, int>[] reinforcementSpawnedUnitCountPerFormation = this._reinforcementSpawnedUnitCountPerFormation;
				int num = item;
				reinforcementSpawnedUnitCountPerFormation[num].Item2 = reinforcementSpawnedUnitCountPerFormation[num].Item2 + 1;
			}
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000856F4 File Offset: 0x000838F4
		public void SetSpawnTroops(bool spawnTroops)
		{
			this.TroopSpawnActive = spawnTroops;
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000856FD File Offset: 0x000838FD
		private int GetReservedTroopQuota(int index)
		{
			if (!this._spawnWithHorses || !this._reservedTroops[index].Troop.IsMounted)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x00085724 File Offset: 0x00083924
		public void OnInitialSpawnOver()
		{
			foreach (Formation formation in this._spawnedFormations)
			{
				formation.EndSpawn();
			}
		}

		// Token: 0x04000E13 RID: 3603
		private readonly IBattleMissionAgentSpawnLogic _spawnLogic;

		// Token: 0x04000E14 RID: 3604
		private readonly BattleSideEnum _side;

		// Token: 0x04000E15 RID: 3605
		private readonly IMissionTroopSupplier _troopSupplier;

		// Token: 0x04000E16 RID: 3606
		private BannerBearerLogic _bannerBearerLogic;

		// Token: 0x04000E17 RID: 3607
		private readonly MBArrayList<Formation> _spawnedFormations;

		// Token: 0x04000E18 RID: 3608
		private bool _spawnWithHorses;

		// Token: 0x04000E19 RID: 3609
		private float _reinforcementBatchPriority;

		// Token: 0x04000E1A RID: 3610
		private int _reinforcementQuotaRequirement;

		// Token: 0x04000E1B RID: 3611
		private int _reinforcementBatchSize;

		// Token: 0x04000E1C RID: 3612
		private int _reinforcementsSpawnedInLastBatch;

		// Token: 0x04000E1D RID: 3613
		private int _numSpawnedTroops;

		// Token: 0x04000E1E RID: 3614
		private readonly List<IAgentOriginBase> _reservedTroops = new List<IAgentOriginBase>();

		// Token: 0x04000E1F RID: 3615
		[TupleElementNames(new string[]
		{
			"team",
			"origins"
		})]
		private List<ValueTuple<Team, List<IAgentOriginBase>>> _troopOriginsToSpawnPerTeam;

		// Token: 0x04000E25 RID: 3621
		[TupleElementNames(new string[]
		{
			"currentTroopIndex",
			"troopCount"
		})]
		private readonly ValueTuple<int, int>[] _reinforcementSpawnedUnitCountPerFormation;

		// Token: 0x04000E26 RID: 3622
		private readonly Dictionary<IAgentOriginBase, int> _reinforcementTroopFormationAssignments;
	}
}
