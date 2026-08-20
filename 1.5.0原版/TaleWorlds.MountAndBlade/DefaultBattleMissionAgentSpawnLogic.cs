using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000283 RID: 643
	public class DefaultBattleMissionAgentSpawnLogic : MissionLogic, IBattleMissionAgentSpawnLogic, IMissionAgentSpawnLogic, IMissionBehavior
	{
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060023DC RID: 9180 RVA: 0x0008068E File Offset: 0x0007E88E
		public static int MaxNumberOfAgentsForMission
		{
			get
			{
				if (DefaultBattleMissionAgentSpawnLogic._maxNumberOfAgentsForMissionCache == 0)
				{
					DefaultBattleMissionAgentSpawnLogic._maxNumberOfAgentsForMissionCache = MBAPI.IMBAgent.GetMaximumNumberOfAgents();
				}
				return DefaultBattleMissionAgentSpawnLogic._maxNumberOfAgentsForMissionCache;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x000806AB File Offset: 0x0007E8AB
		public static int MaxNumberOfTroopsForMission
		{
			get
			{
				return DefaultBattleMissionAgentSpawnLogic.MaxNumberOfAgentsForMission / 2;
			}
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060023DE RID: 9182 RVA: 0x000806B4 File Offset: 0x0007E8B4
		// (remove) Token: 0x060023DF RID: 9183 RVA: 0x000806EC File Offset: 0x0007E8EC
		public event Action<BattleSideEnum, int> OnReinforcementsSpawned;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060023E0 RID: 9184 RVA: 0x00080724 File Offset: 0x0007E924
		// (remove) Token: 0x060023E1 RID: 9185 RVA: 0x0008075C File Offset: 0x0007E95C
		public event Action<BattleSideEnum, int> OnInitialTroopsSpawned;

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060023E2 RID: 9186 RVA: 0x00080791 File Offset: 0x0007E991
		public int NumberOfRemainingTroops
		{
			get
			{
				MissionSpawnPhase defenderActivePhase = this.DefenderActivePhase;
				int num = (defenderActivePhase != null) ? defenderActivePhase.RemainingSpawnNumber : 0;
				MissionSpawnPhase attackerActivePhase = this.AttackerActivePhase;
				return num + ((attackerActivePhase != null) ? attackerActivePhase.RemainingSpawnNumber : 0);
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x000807B8 File Offset: 0x0007E9B8
		public int NumberOfActiveDefenderTroops
		{
			get
			{
				MissionSpawnPhase defenderActivePhase = this.DefenderActivePhase;
				if (defenderActivePhase == null)
				{
					return 0;
				}
				return defenderActivePhase.NumberActiveTroops;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060023E4 RID: 9188 RVA: 0x000807CB File Offset: 0x0007E9CB
		public int NumberOfActiveAttackerTroops
		{
			get
			{
				MissionSpawnPhase attackerActivePhase = this.AttackerActivePhase;
				if (attackerActivePhase == null)
				{
					return 0;
				}
				return attackerActivePhase.NumberActiveTroops;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060023E5 RID: 9189 RVA: 0x000807DE File Offset: 0x0007E9DE
		public int NumberOfRemainingDefenderTroops
		{
			get
			{
				MissionSpawnPhase defenderActivePhase = this.DefenderActivePhase;
				if (defenderActivePhase == null)
				{
					return 0;
				}
				return defenderActivePhase.RemainingSpawnNumber;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060023E6 RID: 9190 RVA: 0x000807F1 File Offset: 0x0007E9F1
		public int NumberOfRemainingAttackerTroops
		{
			get
			{
				MissionSpawnPhase attackerActivePhase = this.AttackerActivePhase;
				if (attackerActivePhase == null)
				{
					return 0;
				}
				return attackerActivePhase.RemainingSpawnNumber;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060023E7 RID: 9191 RVA: 0x00080804 File Offset: 0x0007EA04
		// (set) Token: 0x060023E8 RID: 9192 RVA: 0x0008080C File Offset: 0x0007EA0C
		public BattleSideEnum PlayerSide { get; private set; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060023E9 RID: 9193 RVA: 0x00080815 File Offset: 0x0007EA15
		public int BattleSize
		{
			get
			{
				return this._battleSize;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060023EA RID: 9194 RVA: 0x0008081D File Offset: 0x0007EA1D
		public int TotalSpawnNumber
		{
			get
			{
				MissionSpawnPhase defenderActivePhase = this.DefenderActivePhase;
				int num = (defenderActivePhase != null) ? defenderActivePhase.TotalSpawnNumber : 0;
				MissionSpawnPhase attackerActivePhase = this.AttackerActivePhase;
				return num + ((attackerActivePhase != null) ? attackerActivePhase.TotalSpawnNumber : 0);
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x00080844 File Offset: 0x0007EA44
		public int NumberOfAgents
		{
			get
			{
				return base.Mission.AllAgents.Count;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x00080856 File Offset: 0x0007EA56
		public ref readonly MissionSpawnSettings SpawnSettings
		{
			get
			{
				return ref this._spawnSettings;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x0008085E File Offset: 0x0007EA5E
		public IMissionDeploymentPlan DeploymentPlan
		{
			get
			{
				return this._deploymentPlan;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060023EE RID: 9198 RVA: 0x00080866 File Offset: 0x0007EA66
		public MissionSpawnPhase DefenderActivePhase
		{
			get
			{
				return this._phases[0].FirstOrDefault<MissionSpawnPhase>();
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060023EF RID: 9199 RVA: 0x00080875 File Offset: 0x0007EA75
		public MissionSpawnPhase AttackerActivePhase
		{
			get
			{
				return this._phases[1].FirstOrDefault<MissionSpawnPhase>();
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060023F0 RID: 9200 RVA: 0x00080884 File Offset: 0x0007EA84
		public bool IsInitialSpawnOver
		{
			get
			{
				return this.DefenderActivePhase.InitialSpawnNumber + this.AttackerActivePhase.InitialSpawnNumber == 0;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060023F1 RID: 9201 RVA: 0x000808A0 File Offset: 0x0007EAA0
		public bool IsDeploymentOver
		{
			get
			{
				return base.Mission.Mode != MissionMode.Deployment && this.IsInitialSpawnOver;
			}
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x000808B8 File Offset: 0x0007EAB8
		public DefaultBattleMissionAgentSpawnLogic(IMissionTroopSupplier[] suppliers, BattleSideEnum playerSide, Mission.BattleSizeType battleSizeType)
		{
			this.PlayerSide = playerSide;
			switch (battleSizeType)
			{
			case Mission.BattleSizeType.Battle:
				this._battleSize = BannerlordConfig.GetRealBattleSize();
				break;
			case Mission.BattleSizeType.Siege:
				this._battleSize = BannerlordConfig.GetRealBattleSizeForSiege();
				break;
			case Mission.BattleSizeType.SallyOut:
				this._battleSize = BannerlordConfig.GetRealBattleSizeForSallyOut();
				break;
			}
			this._battleSize = MathF.Min(this._battleSize, DefaultBattleMissionAgentSpawnLogic.MaxNumberOfTroopsForMission);
			this._spawnSettings = MissionSpawnSettings.CreateDefaultSpawnSettings();
			this._globalReinforcementInterval = this._spawnSettings.GlobalReinforcementInterval;
			this._battleSideSpawnContexts = new MissionBattleSideSpawnContext[2];
			for (int i = 0; i < 2; i++)
			{
				IMissionTroopSupplier troopSupplier = suppliers[i];
				bool flag = i == (int)playerSide;
				MissionBattleSideSpawnContext missionBattleSideSpawnContext = new MissionBattleSideSpawnContext(this, (BattleSideEnum)i, troopSupplier, flag, true);
				if (flag)
				{
					this._playerBattleSideSpawnContext = missionBattleSideSpawnContext;
				}
				this._battleSideSpawnContexts[i] = missionBattleSideSpawnContext;
			}
			this._numberOfTroopsInTotal = new int[2];
			this._phases = new List<MissionSpawnPhase>[2];
			for (int j = 0; j < 2; j++)
			{
				this._phases[j] = new List<MissionSpawnPhase>();
			}
			this._reinforcementSpawnEnabled = false;
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x000809D7 File Offset: 0x0007EBD7
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._globalReinforcementSpawnTimer = new BasicMissionTimer();
			MissionGameModels.Current.BattleInitializationModel.InitializeModel();
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x000809FC File Offset: 0x0007EBFC
		public override void AfterStart()
		{
			this._bannerBearerLogic = base.Mission.GetMissionBehavior<BannerBearerLogic>();
			if (this._bannerBearerLogic != null)
			{
				for (int i = 0; i < 2; i++)
				{
					this._battleSideSpawnContexts[i].SetBannerBearerLogic(this._bannerBearerLogic);
				}
			}
			MissionGameModels.Current.BattleSpawnModel.OnMissionStart();
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x00080A50 File Offset: 0x0007EC50
		public override void OnMissionTick(float dt)
		{
			if (!GameNetwork.IsClient && !this.CheckDeployment())
			{
				return;
			}
			this.PhaseTick();
			if (this._reinforcementSpawnEnabled)
			{
				if (this._spawnSettings.ReinforcementTroopsTimingMethod == MissionSpawnSettings.ReinforcementTimingMethod.GlobalTimer)
				{
					this.CheckGlobalReinforcementBatch();
				}
				else if (this._spawnSettings.ReinforcementTroopsTimingMethod == MissionSpawnSettings.ReinforcementTimingMethod.CustomTimer)
				{
					this.CheckCustomReinforcementBatch();
				}
			}
			if (this._spawningReinforcements)
			{
				this.CheckReinforcementSpawn();
			}
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x00080AB2 File Offset: 0x0007ECB2
		protected override void OnEndMission()
		{
			MissionGameModels.Current.BattleSpawnModel.OnMissionEnd();
			MissionGameModels.Current.BattleInitializationModel.FinalizeModel();
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x00080AD2 File Offset: 0x0007ECD2
		public void InitWithSinglePhase(int defenderTotalSpawn, int attackerTotalSpawn, int defenderInitialSpawn, int attackerInitialSpawn, bool spawnDefenders, bool spawnAttackers, in MissionSpawnSettings spawnSettings)
		{
			this.AddPhase(BattleSideEnum.Defender, defenderTotalSpawn, defenderInitialSpawn);
			this.AddPhase(BattleSideEnum.Attacker, attackerTotalSpawn, attackerInitialSpawn);
			this.Init(spawnDefenders, spawnAttackers, spawnSettings);
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x00080AF4 File Offset: 0x0007ECF4
		public IEnumerable<IAgentOriginBase> GetAllTroopsForSide(BattleSideEnum side)
		{
			return this._battleSideSpawnContexts[(int)side].GetAllTroops();
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x00080B10 File Offset: 0x0007ED10
		public void SetCustomReinforcementSpawnTimer(ICustomReinforcementSpawnTimer timer)
		{
			this._customReinforcementSpawnTimer = timer;
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x00080B19 File Offset: 0x0007ED19
		public void SetSpawnTroops(BattleSideEnum side, bool spawnTroops, bool enforceSpawning = false)
		{
			this._battleSideSpawnContexts[(int)side].SetSpawnTroops(spawnTroops);
			if (spawnTroops && enforceSpawning)
			{
				this.CheckDeployment();
			}
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x00080B35 File Offset: 0x0007ED35
		public void SetSpawnHorses(BattleSideEnum side, bool spawnHorses)
		{
			this._battleSideSpawnContexts[(int)side].SetSpawnWithHorses(spawnHorses);
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x00080B45 File Offset: 0x0007ED45
		public void StartSpawner(BattleSideEnum side)
		{
			this._battleSideSpawnContexts[(int)side].SetSpawnTroops(true);
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x00080B55 File Offset: 0x0007ED55
		public void StopSpawner(BattleSideEnum side)
		{
			this._battleSideSpawnContexts[(int)side].SetSpawnTroops(false);
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x00080B65 File Offset: 0x0007ED65
		public bool IsSideSpawnEnabled(BattleSideEnum side)
		{
			return this._battleSideSpawnContexts[(int)side].TroopSpawnActive;
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x00080B74 File Offset: 0x0007ED74
		public void OnSideDeploymentOver(BattleSideEnum battleSide)
		{
			base.Mission.OnInitialSpawnCompleted(battleSide);
			foreach (Team team in base.Mission.Teams)
			{
				if (team.Side == battleSide)
				{
					foreach (Formation formation in team.FormationsIncludingEmpty)
					{
						if (formation.CountOfUnits > 0)
						{
							formation.QuerySystem.EvaluateAllPreliminaryQueryData();
						}
					}
				}
			}
		}

		// Token: 0x06002400 RID: 9216 RVA: 0x00080C2C File Offset: 0x0007EE2C
		public int GetNumberOfPlayerControllableTroops()
		{
			MissionBattleSideSpawnContext playerBattleSideSpawnContext = this._playerBattleSideSpawnContext;
			if (playerBattleSideSpawnContext == null)
			{
				return 0;
			}
			return playerBattleSideSpawnContext.GetNumberOfPlayerControllableTroops();
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x00080C3F File Offset: 0x0007EE3F
		public float GetReinforcementInterval(BattleSideEnum side = BattleSideEnum.None)
		{
			return this._globalReinforcementInterval;
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x00080C48 File Offset: 0x0007EE48
		public void SetReinforcementsSpawnEnabled(bool value, bool resetTimers = true)
		{
			if (this._reinforcementSpawnEnabled != value)
			{
				this._reinforcementSpawnEnabled = value;
				if (resetTimers)
				{
					if (this._spawnSettings.ReinforcementTroopsTimingMethod == MissionSpawnSettings.ReinforcementTimingMethod.GlobalTimer)
					{
						this._globalReinforcementSpawnTimer.Reset();
						return;
					}
					if (this._spawnSettings.ReinforcementTroopsTimingMethod == MissionSpawnSettings.ReinforcementTimingMethod.CustomTimer)
					{
						for (int i = 0; i < 2; i++)
						{
							this._customReinforcementSpawnTimer.ResetTimer((BattleSideEnum)i);
						}
					}
				}
			}
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x00080CA7 File Offset: 0x0007EEA7
		public int GetTotalNumberOfTroopsForSide(BattleSideEnum side)
		{
			return this._numberOfTroopsInTotal[(int)side];
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x00080CB4 File Offset: 0x0007EEB4
		public BasicCharacterObject GetGeneralCharacterOfSide(BattleSideEnum side)
		{
			if (side >= BattleSideEnum.Defender && side < BattleSideEnum.NumSides)
			{
				this._battleSideSpawnContexts[(int)side].GetGeneralCharacter();
			}
			return null;
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x00080CDA File Offset: 0x0007EEDA
		public bool GetSpawnHorses(BattleSideEnum side)
		{
			return this._battleSideSpawnContexts[(int)side].SpawnWithHorses;
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x00080CEC File Offset: 0x0007EEEC
		private bool CheckMinimumBatchQuotaRequirement()
		{
			int num = DefaultBattleMissionAgentSpawnLogic.MaxNumberOfAgentsForMission - this.NumberOfAgents;
			int num2 = 0;
			for (int i = 0; i < 2; i++)
			{
				num2 += this._battleSideSpawnContexts[i].ReinforcementQuotaRequirement;
			}
			return num >= num2;
		}

		// Token: 0x06002407 RID: 9223 RVA: 0x00080D2B File Offset: 0x0007EF2B
		public bool IsSideDepleted(BattleSideEnum side)
		{
			return this._phases[(int)side].Count == 1 && this._battleSideSpawnContexts[(int)side].NumberOfActiveTroops == 0 && this.GetActivePhaseForSide(side).RemainingSpawnNumber == 0;
		}

		// Token: 0x06002408 RID: 9224 RVA: 0x00080D5D File Offset: 0x0007EF5D
		public void AddPhaseChangeAction(BattleSideEnum side, DefaultBattleMissionAgentSpawnLogic.OnPhaseChangedDelegate onPhaseChanged)
		{
			DefaultBattleMissionAgentSpawnLogic.OnPhaseChangedDelegate[] onPhaseChanged2 = this._onPhaseChanged;
			onPhaseChanged2[(int)side] = (DefaultBattleMissionAgentSpawnLogic.OnPhaseChangedDelegate)Delegate.Combine(onPhaseChanged2[(int)side], onPhaseChanged);
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x00080D7C File Offset: 0x0007EF7C
		private void CheckGlobalReinforcementBatch()
		{
			if (this._globalReinforcementSpawnTimer.ElapsedTime >= this._globalReinforcementInterval)
			{
				bool flag = false;
				for (int i = 0; i < 2; i++)
				{
					BattleSideEnum battleSide = (BattleSideEnum)i;
					this.NotifyReinforcementTroopsSpawned(battleSide, false);
					bool flag2 = this._battleSideSpawnContexts[i].CheckReinforcementBatch();
					flag = (flag || flag2);
				}
				this._spawningReinforcements = (flag && this.CheckMinimumBatchQuotaRequirement());
				this._globalReinforcementSpawnTimer.Reset();
			}
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x00080DE4 File Offset: 0x0007EFE4
		private void CheckCustomReinforcementBatch()
		{
			bool flag = false;
			for (int i = 0; i < 2; i++)
			{
				BattleSideEnum battleSideEnum = (BattleSideEnum)i;
				if (this._customReinforcementSpawnTimer.Check(battleSideEnum))
				{
					flag = true;
					this.NotifyReinforcementTroopsSpawned(battleSideEnum, false);
					this._battleSideSpawnContexts[i].CheckReinforcementBatch();
				}
			}
			if (flag)
			{
				bool flag2 = false;
				for (int j = 0; j < 2; j++)
				{
					flag2 = (flag2 || this._battleSideSpawnContexts[j].ReinforcementSpawnActive);
				}
				this._spawningReinforcements = (flag2 && this.CheckMinimumBatchQuotaRequirement());
			}
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x00080E64 File Offset: 0x0007F064
		private void Init(bool spawnDefenders, bool spawnAttackers, in MissionSpawnSettings reinforcementSpawnSettings)
		{
			base.Mission.GetDeploymentPlan<DefaultMissionDeploymentPlan>(out this._deploymentPlan);
			List<MissionSpawnPhase>[] phases = this._phases;
			for (int i = 0; i < phases.Length; i++)
			{
				if (phases[i].Count <= 0)
				{
					return;
				}
			}
			foreach (Team team in base.Mission.Teams)
			{
				BattleSideEnum side = team.Side;
				bool spawnWithHorses = this._battleSideSpawnContexts[(int)side].SpawnWithHorses;
				this._deploymentPlan.SetSpawnWithHorses(team, spawnWithHorses);
			}
			this._spawnSettings = reinforcementSpawnSettings;
			int num = 0;
			int num2 = 1;
			this._globalReinforcementInterval = this._spawnSettings.GlobalReinforcementInterval;
			int[] array = new int[2];
			array[0] = this._phases[num].Sum((MissionSpawnPhase p) => p.TotalSpawnNumber);
			array[1] = this._phases[num2].Sum((MissionSpawnPhase p) => p.TotalSpawnNumber);
			int[] array2 = array;
			int num3 = array2.Sum();
			if (this._spawnSettings.InitialTroopsSpawnMethod == MissionSpawnSettings.InitialSpawnMethod.BattleSizeAllocating)
			{
				float[] array3 = new float[]
				{
					(float)array2[num] / (float)num3,
					(float)array2[num2] / (float)num3
				};
				array3[num] = MathF.Min(this._spawnSettings.MaximumBattleSideRatio, array3[num] * this._spawnSettings.DefenderAdvantageFactor);
				array3[num2] = 1f - array3[num];
				int num4 = (array3[num] < array3[num2]) ? 0 : 1;
				int oppositeSide = (int)((BattleSideEnum)num4).GetOppositeSide();
				int num5 = num4;
				if (array3[oppositeSide] > this._spawnSettings.MaximumBattleSideRatio)
				{
					array3[oppositeSide] = this._spawnSettings.MaximumBattleSideRatio;
					array3[num5] = 1f - this._spawnSettings.MaximumBattleSideRatio;
				}
				int[] array4 = new int[2];
				int val = MathF.Ceiling(array3[num5] * (float)this._battleSize);
				array4[num5] = Math.Min(val, array2[num5]);
				array4[oppositeSide] = this._battleSize - array4[num5];
				for (int j = 0; j < 2; j++)
				{
					foreach (MissionSpawnPhase missionSpawnPhase in this._phases[j])
					{
						if (missionSpawnPhase.InitialSpawnNumber > array4[j])
						{
							int num6 = array4[j];
							int num7 = missionSpawnPhase.InitialSpawnNumber - num6;
							missionSpawnPhase.InitialSpawnNumber = num6;
							missionSpawnPhase.RemainingSpawnNumber += num7;
						}
					}
				}
			}
			else if (this._spawnSettings.InitialTroopsSpawnMethod == MissionSpawnSettings.InitialSpawnMethod.FreeAllocation)
			{
				this._phases[num].Max((MissionSpawnPhase p) => p.InitialSpawnNumber);
				this._phases[num2].Max((MissionSpawnPhase p) => p.InitialSpawnNumber);
			}
			if (this._spawnSettings.ReinforcementTroopsSpawnMethod == MissionSpawnSettings.ReinforcementSpawnMethod.Wave)
			{
				for (int k = 0; k < 2; k++)
				{
					foreach (MissionSpawnPhase missionSpawnPhase2 in this._phases[k])
					{
						int num8 = (int)Math.Max(1f, (float)missionSpawnPhase2.InitialSpawnNumber * this._spawnSettings.ReinforcementWavePercentage);
						if (this._spawnSettings.MaximumReinforcementWaveCount > 0)
						{
							int num9 = Math.Min(missionSpawnPhase2.RemainingSpawnNumber, num8 * this._spawnSettings.MaximumReinforcementWaveCount);
							int num10 = Math.Max(0, missionSpawnPhase2.RemainingSpawnNumber - num9);
							this._numberOfTroopsInTotal[k] -= num10;
							array2[k] -= num10;
							missionSpawnPhase2.RemainingSpawnNumber = num9;
							missionSpawnPhase2.TotalSpawnNumber = missionSpawnPhase2.RemainingSpawnNumber + missionSpawnPhase2.InitialSpawnNumber;
						}
					}
				}
			}
			base.Mission.SetBattleAgentCount(MathF.Min(this.DefenderActivePhase.InitialSpawnNumber, this.AttackerActivePhase.InitialSpawnNumber));
			base.Mission.SetInitialAgentCountForSide(BattleSideEnum.Defender, array2[num]);
			base.Mission.SetInitialAgentCountForSide(BattleSideEnum.Attacker, array2[num2]);
			this._battleSideSpawnContexts[num].SetSpawnTroops(spawnDefenders);
			this._battleSideSpawnContexts[num2].SetSpawnTroops(spawnAttackers);
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x000812F4 File Offset: 0x0007F4F4
		private void AddPhase(BattleSideEnum side, int totalSpawn, int initialSpawn)
		{
			MissionSpawnPhase item = new MissionSpawnPhase
			{
				TotalSpawnNumber = totalSpawn,
				InitialSpawnNumber = initialSpawn,
				RemainingSpawnNumber = totalSpawn - initialSpawn
			};
			this._phases[(int)side].Add(item);
			this._numberOfTroopsInTotal[(int)side] += totalSpawn;
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x00081340 File Offset: 0x0007F540
		private void PhaseTick()
		{
			for (int i = 0; i < 2; i++)
			{
				MissionSpawnPhase activePhaseForSide = this.GetActivePhaseForSide((BattleSideEnum)i);
				activePhaseForSide.NumberActiveTroops = this._battleSideSpawnContexts[i].NumberOfActiveTroops;
				if (activePhaseForSide.NumberActiveTroops == 0 && activePhaseForSide.RemainingSpawnNumber == 0 && this._phases[i].Count > 1)
				{
					this._phases[i].Remove(activePhaseForSide);
					BattleSideEnum battleSideEnum = (BattleSideEnum)i;
					if (this.GetActivePhaseForSide(battleSideEnum) != null)
					{
						if (this._onPhaseChanged[i] != null)
						{
							this._onPhaseChanged[i]();
						}
						foreach (Team team in base.Mission.Teams)
						{
							if (team.Side == battleSideEnum)
							{
								if (this._deploymentPlan.IsPlanMade(team))
								{
									this._deploymentPlan.ClearAddedTroops(team, false);
									this._deploymentPlan.ClearDeploymentPlan(team);
								}
								if (this._deploymentPlan.IsReinforcementPlanMade(team))
								{
									this._deploymentPlan.ClearAddedTroops(team, true);
									this._deploymentPlan.ClearReinforcementPlan(team);
								}
							}
						}
						Debug.Print("New spawn phase!", 0, Debug.DebugColor.Green, 64UL);
					}
				}
			}
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x0008148C File Offset: 0x0007F68C
		private bool CheckDeployment()
		{
			bool isDeploymentOver = this.IsDeploymentOver;
			if (!isDeploymentOver)
			{
				int troopCount = this.DefenderActivePhase.InitialSpawnNumber + this.AttackerActivePhase.InitialSpawnNumber;
				for (int i = 0; i < 2; i++)
				{
					BattleSideEnum battleSideEnum = (BattleSideEnum)i;
					MissionSpawnPhase activePhaseForSide = this.GetActivePhaseForSide(battleSideEnum);
					if (activePhaseForSide.InitialSpawnNumber > 0)
					{
						if (activePhaseForSide.InitialSpawnNumber > this._battleSideSpawnContexts[i].ReservedTroopsCount)
						{
							int number = activePhaseForSide.InitialSpawnNumber - this._battleSideSpawnContexts[i].ReservedTroopsCount;
							this._battleSideSpawnContexts[i].ReserveTroops(number);
						}
						if (this._battleSideSpawnContexts[i].ReservedTroopsCount >= activePhaseForSide.InitialSpawnNumber)
						{
							bool flag = true;
							int num = 0;
							foreach (Team team in base.Mission.Teams)
							{
								if (team.Side == battleSideEnum)
								{
									flag = (flag && this._deploymentPlan.IsPlanMade(team) && this._deploymentPlan.IsReinforcementPlanMade(team));
									num++;
								}
							}
							if (num > 0 && !flag)
							{
								MBList<ValueTuple<Team, MissionFormationSpawnData[]>> mblist;
								this._battleSideSpawnContexts[i].GetTeamFormationsSpawnData(out mblist);
								if (base.Mission.HasSpawnPath)
								{
									MBReadOnlyList<ValueTuple<Team, int, MissionFormationSpawnData[]>> mbreadOnlyList = this.CollectSortedBattleSideTeamsData(mblist);
									SpawnPathData initialSpawnPathData = Mission.Current.GetInitialSpawnPathData(battleSideEnum);
									Path path = initialSpawnPathData.Path;
									float[] array = new float[mbreadOnlyList.Count];
									for (int j = 0; j < mbreadOnlyList.Count; j++)
									{
										array[j] = this.GetTeamSpawnPathOffsetRange(initialSpawnPathData, battleSideEnum, mbreadOnlyList[j].Item3);
									}
									Path path2 = initialSpawnPathData.Path;
									float baseDeploymentOffset = Mission.ComputeSpawnPathDeploymentOffset(troopCount, path2);
									float deploymentBaseOffset;
									float targetOffset;
									DefaultBattleMissionAgentSpawnLogic.ComputeDeploymentBaseOffsets(initialSpawnPathData, baseDeploymentOffset, out deploymentBaseOffset, out targetOffset);
									float[] array2;
									DefaultBattleMissionAgentSpawnLogic.ComputeTeamDeploymentOffsets(initialSpawnPathData, deploymentBaseOffset, 20f, array, out array2);
									for (int k = 0; k < mbreadOnlyList.Count; k++)
									{
										ValueTuple<Team, int, MissionFormationSpawnData[]> valueTuple = mbreadOnlyList[k];
										this.MakeTeamPlans(valueTuple.Item1, valueTuple.Item3, array2[k], targetOffset);
									}
								}
								else
								{
									foreach (ValueTuple<Team, MissionFormationSpawnData[]> valueTuple2 in mblist)
									{
										this.MakeTeamPlans(valueTuple2.Item1, valueTuple2.Item2, 0f, 0f);
									}
								}
							}
						}
					}
				}
				for (int l = 0; l < 2; l++)
				{
					BattleSideEnum battleSideEnum2 = (BattleSideEnum)l;
					int initialSpawnNumber = this.GetActivePhaseForSide(battleSideEnum2).InitialSpawnNumber;
					if (this._battleSideSpawnContexts[l].TroopSpawnActive)
					{
						int reservedTroopsCount = this._battleSideSpawnContexts[l].ReservedTroopsCount;
						if (reservedTroopsCount > 0 && reservedTroopsCount >= initialSpawnNumber)
						{
							bool flag2 = true;
							int num2 = 0;
							foreach (Team team2 in base.Mission.Teams)
							{
								if (team2.Side == battleSideEnum2)
								{
									flag2 = (flag2 && this._deploymentPlan.IsPlanMade(team2));
									num2++;
								}
							}
							if (num2 > 0 && flag2)
							{
								this._battleSideSpawnContexts[l].SpawnTroops(initialSpawnNumber, false);
								this.GetActivePhaseForSide(battleSideEnum2).OnInitialTroopsSpawned();
								this._battleSideSpawnContexts[l].OnInitialSpawnOver();
								if (!this._sidesWhereSpawnOccured.Contains(battleSideEnum2))
								{
									this._sidesWhereSpawnOccured.Add(battleSideEnum2);
								}
								Action<BattleSideEnum, int> onInitialTroopsSpawned = this.OnInitialTroopsSpawned;
								if (onInitialTroopsSpawned != null)
								{
									onInitialTroopsSpawned(battleSideEnum2, initialSpawnNumber);
								}
							}
						}
					}
				}
				isDeploymentOver = this.IsDeploymentOver;
				if (isDeploymentOver)
				{
					foreach (BattleSideEnum battleSide in this._sidesWhereSpawnOccured)
					{
						this.OnSideDeploymentOver(battleSide);
					}
				}
			}
			return isDeploymentOver;
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x00081898 File Offset: 0x0007FA98
		private float GetTeamSpawnPathOffsetRange(SpawnPathData initialSpawnPath, BattleSideEnum battleSide, MissionFormationSpawnData[] teamFormationsSpawnData)
		{
			float num = 0f;
			float a = 0f;
			float b = 0f;
			float num2 = 3f;
			bool teamPlanHasAnyFootTroops = teamFormationsSpawnData.Sum((MissionFormationSpawnData data) => data.FootTroopCount) > 0;
			for (int i = 0; i < teamFormationsSpawnData.Count<MissionFormationSpawnData>(); i++)
			{
				MissionFormationSpawnData missionFormationSpawnData = teamFormationsSpawnData[i];
				FormationClass formationClass = (FormationClass)i;
				if (missionFormationSpawnData.NumTroops > 0)
				{
					bool flag = DefaultMissionDeploymentPlan.HasSignificantMountedTroops(missionFormationSpawnData.FootTroopCount, missionFormationSpawnData.MountedTroopCount);
					float item = DefaultDeploymentPlan.GetFormationSpawnWidthAndDepth(formationClass, missionFormationSpawnData.NumTroops, flag, !this.GetSpawnHorses(battleSide)).Item2;
					ref float flankDepthRef = ref DefaultBattleMissionAgentSpawnLogic.GetFlankDepthRef(DefaultFormationDeploymentPlan.GetFormationDefaultFlankAux(formationClass, missionFormationSpawnData.NumTroops, teamPlanHasAnyFootTroops, flag, this.GetSpawnHorses(battleSide)), ref num, ref a, ref b);
					if (flankDepthRef > 0.0001f)
					{
						flankDepthRef += num2;
					}
					flankDepthRef += item;
				}
				else if ((formationClass == FormationClass.NumberOfRegularFormations || formationClass == FormationClass.Bodyguard) && num > 0.0001f)
				{
					num += num2;
				}
			}
			return MathF.Max(num, MathF.Max(a, b));
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x000819B8 File Offset: 0x0007FBB8
		private void MakeTeamPlans(Team team, MissionFormationSpawnData[] formationsSpawnData, float spawnPathOffset = 0f, float targetOffset = 0f)
		{
			bool spawnHorses = this.GetSpawnHorses(team.Side);
			if (!this._deploymentPlan.IsPlanMade(team))
			{
				for (int i = 0; i < formationsSpawnData.Length; i++)
				{
					if (formationsSpawnData[i].NumTroops > 0)
					{
						this._deploymentPlan.AddTroops(team, (FormationClass)i, formationsSpawnData[i].FootTroopCount, formationsSpawnData[i].MountedTroopCount, false);
					}
				}
				this._deploymentPlan.MakeDeploymentPlan(team, spawnPathOffset, targetOffset);
			}
			if (!this._deploymentPlan.IsReinforcementPlanMade(team))
			{
				int num = 4;
				int num2 = Math.Max(this._battleSize / (2 * num), 1);
				for (int j = 0; j < num; j++)
				{
					if (((FormationClass)j).IsMounted() && spawnHorses)
					{
						this._deploymentPlan.AddTroops(team, (FormationClass)j, 0, num2, true);
					}
					else
					{
						this._deploymentPlan.AddTroops(team, (FormationClass)j, num2, 0, true);
					}
				}
				this._deploymentPlan.MakeReinforcementDeploymentPlan(team);
			}
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x00081AA0 File Offset: 0x0007FCA0
		private void CheckReinforcementSpawn()
		{
			int num = 0;
			int num2 = 1;
			MissionBattleSideSpawnContext missionBattleSideSpawnContext = this._battleSideSpawnContexts[num];
			MissionBattleSideSpawnContext missionBattleSideSpawnContext2 = this._battleSideSpawnContexts[num2];
			bool flag = missionBattleSideSpawnContext.HasSpawnableReinforcements && ((float)missionBattleSideSpawnContext.ReinforcementsSpawnedInLastBatch < missionBattleSideSpawnContext.ReinforcementBatchSize || missionBattleSideSpawnContext.ReinforcementBatchPriority >= missionBattleSideSpawnContext2.ReinforcementBatchPriority);
			bool flag2 = missionBattleSideSpawnContext2.HasSpawnableReinforcements && ((float)missionBattleSideSpawnContext2.ReinforcementsSpawnedInLastBatch < missionBattleSideSpawnContext2.ReinforcementBatchSize || missionBattleSideSpawnContext2.ReinforcementBatchPriority >= missionBattleSideSpawnContext.ReinforcementBatchPriority);
			int num3 = 0;
			if (flag && flag2)
			{
				if (missionBattleSideSpawnContext.ReinforcementBatchPriority >= missionBattleSideSpawnContext2.ReinforcementBatchPriority)
				{
					int num4 = missionBattleSideSpawnContext.TryReinforcementSpawn();
					this.DefenderActivePhase.RemainingSpawnNumber -= num4;
					num3 += num4;
					num4 = missionBattleSideSpawnContext2.TryReinforcementSpawn();
					this.AttackerActivePhase.RemainingSpawnNumber -= num4;
					num3 += num4;
				}
				else
				{
					int num4 = missionBattleSideSpawnContext2.TryReinforcementSpawn();
					this.AttackerActivePhase.RemainingSpawnNumber -= num4;
					num3 += num4;
					num4 = missionBattleSideSpawnContext.TryReinforcementSpawn();
					this.DefenderActivePhase.RemainingSpawnNumber -= num4;
					num3 += num4;
				}
			}
			else if (flag)
			{
				int num4 = missionBattleSideSpawnContext.TryReinforcementSpawn();
				this.DefenderActivePhase.RemainingSpawnNumber -= num4;
				num3 += num4;
			}
			else if (flag2)
			{
				int num4 = missionBattleSideSpawnContext2.TryReinforcementSpawn();
				this.AttackerActivePhase.RemainingSpawnNumber -= num4;
				num3 += num4;
			}
			if (num3 > 0)
			{
				for (int i = 0; i < 2; i++)
				{
					this.NotifyReinforcementTroopsSpawned((BattleSideEnum)i, true);
				}
			}
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x00081C44 File Offset: 0x0007FE44
		private void NotifyReinforcementTroopsSpawned(BattleSideEnum battleSide, bool checkEmptyReserves = false)
		{
			MissionBattleSideSpawnContext missionBattleSideSpawnContext = this._battleSideSpawnContexts[(int)battleSide];
			int reinforcementsSpawnedInLastBatch = missionBattleSideSpawnContext.ReinforcementsSpawnedInLastBatch;
			if (!missionBattleSideSpawnContext.ReinforcementsNotifiedOnLastBatch && reinforcementsSpawnedInLastBatch > 0 && (!checkEmptyReserves || (checkEmptyReserves && !missionBattleSideSpawnContext.HasReservedTroops)))
			{
				Action<BattleSideEnum, int> onReinforcementsSpawned = this.OnReinforcementsSpawned;
				if (onReinforcementsSpawned != null)
				{
					onReinforcementsSpawned(battleSide, reinforcementsSpawnedInLastBatch);
				}
				missionBattleSideSpawnContext.SetReinforcementsNotifiedOnLastBatch(true);
			}
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x00081C95 File Offset: 0x0007FE95
		private MissionSpawnPhase GetActivePhaseForSide(BattleSideEnum side)
		{
			if (side == BattleSideEnum.Defender)
			{
				return this.DefenderActivePhase;
			}
			if (side != BattleSideEnum.Attacker)
			{
				Debug.FailedAssert("Wrong Side", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\MissionLogics\\DefaultBattleMissionAgentSpawnLogic.cs", "GetActivePhaseForSide", 951);
				return null;
			}
			return this.AttackerActivePhase;
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x00081CC8 File Offset: 0x0007FEC8
		[return: TupleElementNames(new string[]
		{
			"team",
			"deployingTroopCount",
			"formationSpawnData"
		})]
		private MBReadOnlyList<ValueTuple<Team, int, MissionFormationSpawnData[]>> CollectSortedBattleSideTeamsData([TupleElementNames(new string[]
		{
			"team",
			"formationSpawnData"
		})] MBList<ValueTuple<Team, MissionFormationSpawnData[]>> teamFormationsSpawnData)
		{
			MBList<ValueTuple<Team, int, MissionFormationSpawnData[]>> mblist = new MBList<ValueTuple<Team, int, MissionFormationSpawnData[]>>();
			foreach (ValueTuple<Team, MissionFormationSpawnData[]> valueTuple in teamFormationsSpawnData)
			{
				int num = 0;
				foreach (MissionFormationSpawnData missionFormationSpawnData in valueTuple.Item2)
				{
					num += missionFormationSpawnData.NumTroops;
				}
				if (num > 0)
				{
					mblist.Add(new ValueTuple<Team, int, MissionFormationSpawnData[]>(valueTuple.Item1, num, valueTuple.Item2));
				}
			}
			mblist.Sort(delegate([TupleElementNames(new string[]
			{
				"team",
				"deployingTroopCount",
				"formationSpawnData"
			})] ValueTuple<Team, int, MissionFormationSpawnData[]> t1, [TupleElementNames(new string[]
			{
				"team",
				"deployingTroopCount",
				"formationSpawnData"
			})] ValueTuple<Team, int, MissionFormationSpawnData[]> t2)
			{
				bool flag = t1.Item1 == base.Mission.PlayerTeam || t1.Item1 == base.Mission.PlayerEnemyTeam;
				bool flag2 = t2.Item1 == base.Mission.PlayerTeam || t2.Item1 == base.Mission.PlayerEnemyTeam;
				if (flag && flag2)
				{
					Debug.FailedAssert("There can be only one main team in a battle side", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\MissionLogics\\DefaultBattleMissionAgentSpawnLogic.cs", "CollectSortedBattleSideTeamsData", 982);
					return 0;
				}
				if (!flag && !flag2)
				{
					if (t1.Item2 > t2.Item2)
					{
						return -1;
					}
					if (t1.Item2 < t2.Item2)
					{
						return 1;
					}
					return 0;
				}
				else
				{
					if (flag)
					{
						return 1;
					}
					return -1;
				}
			});
			return mblist;
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x00081D78 File Offset: 0x0007FF78
		public static void ComputeDeploymentBaseOffsets(SpawnPathData sideSpawnPathData, float baseDeploymentOffset, out float deployingSideBaseOffset, out float opposingSideBaseOffset)
		{
			float num = -sideSpawnPathData.PivotOffset;
			float num2 = sideSpawnPathData.PathLength - sideSpawnPathData.PivotOffset;
			if (2f * MathF.Abs(baseDeploymentOffset) <= sideSpawnPathData.PathLength)
			{
				float num3 = -baseDeploymentOffset;
				float num4 = num - MathF.Min(baseDeploymentOffset, num3);
				float num5 = num2 - MathF.Max(baseDeploymentOffset, num3);
				float num6 = 0f;
				if (num6 < num4)
				{
					num6 = num4;
				}
				else if (num6 > num5)
				{
					num6 = num5;
				}
				deployingSideBaseOffset = baseDeploymentOffset + num6;
				opposingSideBaseOffset = num3 + num6;
			}
			else if (baseDeploymentOffset <= 0f)
			{
				deployingSideBaseOffset = num;
				opposingSideBaseOffset = num2;
			}
			else
			{
				deployingSideBaseOffset = num2;
				opposingSideBaseOffset = num;
			}
			sideSpawnPathData.ClampPathOffset(ref deployingSideBaseOffset);
			sideSpawnPathData.ClampPathOffset(ref opposingSideBaseOffset);
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x00081E1C File Offset: 0x0008001C
		public static void ComputeTeamDeploymentOffsets(SpawnPathData spawnPathData, float deploymentBaseOffset, float interTeamGapOffset, float[] teamOffsetRanges, out float[] teamDeployOffsets)
		{
			int num = teamOffsetRanges.Length;
			teamDeployOffsets = new float[num];
			if (!DefaultBattleMissionAgentSpawnLogic.TryPlaceTeamsOneSide(spawnPathData, deploymentBaseOffset, teamOffsetRanges, interTeamGapOffset, true, ref teamDeployOffsets))
			{
				float deploymentBaseOffset2 = -spawnPathData.PathLength;
				spawnPathData.ClampPathOffset(ref deploymentBaseOffset2);
				DefaultBattleMissionAgentSpawnLogic.TryPlaceTeamsOneSide(spawnPathData, deploymentBaseOffset2, teamOffsetRanges, interTeamGapOffset, false, ref teamDeployOffsets);
			}
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x00081E64 File Offset: 0x00080064
		private static bool TryPlaceTeamsOneSide(SpawnPathData spawnPathData, float deploymentBaseOffset, float[] teamOffsetRanges, float interTeamGapOffset, bool searchBackwardFromBase, ref float[] teamDeployOffsets)
		{
			int num = teamOffsetRanges.Length;
			for (int i = 0; i < num; i++)
			{
			}
			if (teamDeployOffsets == null)
			{
				teamDeployOffsets = new float[num];
			}
			else
			{
				for (int j = 0; j < teamDeployOffsets.Length; j++)
				{
					teamDeployOffsets[j] = 0f;
				}
			}
			int freeSegmentCount = spawnPathData.FreeSegmentCount;
			if (searchBackwardFromBase)
			{
				float num2 = deploymentBaseOffset;
				for (int k = 0; k < num; k++)
				{
					float num3 = teamOffsetRanges[k];
					if (num3 == 0f)
					{
						teamDeployOffsets[k] = num2;
					}
					else
					{
						bool flag = false;
						for (int l = freeSegmentCount - 1; l >= 0; l--)
						{
							ValueTuple<float, float> freeSegment = spawnPathData.GetFreeSegment(l);
							float item = freeSegment.Item1;
							float item2 = freeSegment.Item2;
							if (item < num2)
							{
								float num4 = item;
								float num5 = item2;
								if (num5 > num2)
								{
									num5 = num2;
								}
								if (num5 - num4 >= num3)
								{
									float num6 = num5;
									float num7 = num6 - num3;
									teamDeployOffsets[k] = num6;
									num2 = num7 - interTeamGapOffset;
									flag = true;
									break;
								}
							}
						}
						if (!flag)
						{
							return false;
						}
					}
				}
				return true;
			}
			float num8 = deploymentBaseOffset;
			for (int m = num - 1; m >= 0; m--)
			{
				float num9 = teamOffsetRanges[m];
				if (num9 == 0f)
				{
					teamDeployOffsets[m] = num8;
				}
				else
				{
					bool flag2 = false;
					for (int n = 0; n < freeSegmentCount; n++)
					{
						ValueTuple<float, float> freeSegment2 = spawnPathData.GetFreeSegment(n);
						float item3 = freeSegment2.Item1;
						float item4 = freeSegment2.Item2;
						if (item4 > num8)
						{
							float num10 = item3;
							if (num10 < num8)
							{
								num10 = num8;
							}
							if (item4 - num10 >= num9)
							{
								float num11 = num10 + num9;
								teamDeployOffsets[m] = num11;
								num8 = num11 + interTeamGapOffset;
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x00081FF6 File Offset: 0x000801F6
		private static ref float GetFlankDepthRef(FormationDeploymentFlank flank, ref float centerFlanksDepth, ref float leftFlanksDepth, ref float rightFlanksDepth)
		{
			if (flank == FormationDeploymentFlank.Left)
			{
				return ref leftFlanksDepth;
			}
			if (flank == FormationDeploymentFlank.Right)
			{
				return ref rightFlanksDepth;
			}
			return ref centerFlanksDepth;
		}

		// Token: 0x04000DCC RID: 3532
		private const float InterTeamDeploymentGap = 20f;

		// Token: 0x04000DCD RID: 3533
		private static int _maxNumberOfAgentsForMissionCache;

		// Token: 0x04000DD0 RID: 3536
		private readonly DefaultBattleMissionAgentSpawnLogic.OnPhaseChangedDelegate[] _onPhaseChanged = new DefaultBattleMissionAgentSpawnLogic.OnPhaseChangedDelegate[2];

		// Token: 0x04000DD1 RID: 3537
		private readonly List<MissionSpawnPhase>[] _phases;

		// Token: 0x04000DD2 RID: 3538
		private readonly int[] _numberOfTroopsInTotal;

		// Token: 0x04000DD3 RID: 3539
		private readonly int _battleSize;

		// Token: 0x04000DD4 RID: 3540
		private readonly MissionBattleSideSpawnContext _playerBattleSideSpawnContext;

		// Token: 0x04000DD5 RID: 3541
		private BasicMissionTimer _globalReinforcementSpawnTimer;

		// Token: 0x04000DD6 RID: 3542
		private bool _reinforcementSpawnEnabled = true;

		// Token: 0x04000DD7 RID: 3543
		private bool _spawningReinforcements;

		// Token: 0x04000DD8 RID: 3544
		private ICustomReinforcementSpawnTimer _customReinforcementSpawnTimer;

		// Token: 0x04000DD9 RID: 3545
		private float _globalReinforcementInterval;

		// Token: 0x04000DDA RID: 3546
		private MissionSpawnSettings _spawnSettings;

		// Token: 0x04000DDB RID: 3547
		private readonly MissionBattleSideSpawnContext[] _battleSideSpawnContexts;

		// Token: 0x04000DDC RID: 3548
		private BannerBearerLogic _bannerBearerLogic;

		// Token: 0x04000DDD RID: 3549
		private DefaultMissionDeploymentPlan _deploymentPlan;

		// Token: 0x04000DDE RID: 3550
		private List<BattleSideEnum> _sidesWhereSpawnOccured = new List<BattleSideEnum>();

		// Token: 0x02000556 RID: 1366
		// (Invoke) Token: 0x06003D4C RID: 15692
		public delegate void OnPhaseChangedDelegate();
	}
}
