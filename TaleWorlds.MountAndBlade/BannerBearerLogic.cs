using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000276 RID: 630
	public class BannerBearerLogic : MissionLogic
	{
		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06002374 RID: 9076 RVA: 0x0007E620 File Offset: 0x0007C820
		// (remove) Token: 0x06002375 RID: 9077 RVA: 0x0007E658 File Offset: 0x0007C858
		public event Action<Formation> OnBannerBearersUpdated;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06002376 RID: 9078 RVA: 0x0007E690 File Offset: 0x0007C890
		// (remove) Token: 0x06002377 RID: 9079 RVA: 0x0007E6C8 File Offset: 0x0007C8C8
		public event Action<Agent, bool> OnBannerBearerAgentUpdated;

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x0007E731 File Offset: 0x0007C931
		// (set) Token: 0x0600237A RID: 9082 RVA: 0x0007E739 File Offset: 0x0007C939
		public IMissionAgentSpawnLogic AgentSpawnLogic { get; private set; }

		// Token: 0x0600237B RID: 9083 RVA: 0x0007E744 File Offset: 0x0007C944
		public bool IsFormationBanner(Formation formation, SpawnedItemEntity spawnedItem)
		{
			if (!BannerBearerLogic.IsBannerItem(spawnedItem.WeaponCopy.Item))
			{
				return false;
			}
			BannerBearerLogic.FormationBannerController formationControllerFromBannerEntity = this.GetFormationControllerFromBannerEntity(spawnedItem.GameEntity);
			return formationControllerFromBannerEntity != null && formationControllerFromBannerEntity.Formation == formation;
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x0007E784 File Offset: 0x0007C984
		public bool HasBannerOnGround(Formation formation)
		{
			BannerBearerLogic.FormationBannerController formationControllerFromFormation = this.GetFormationControllerFromFormation(formation);
			return formationControllerFromFormation != null && formationControllerFromFormation.HasBannerOnGround();
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x0007E7A4 File Offset: 0x0007C9A4
		public BannerComponent GetActiveBanner(Formation formation)
		{
			BannerBearerLogic.FormationBannerController formationControllerFromFormation = this.GetFormationControllerFromFormation(formation);
			if (formationControllerFromFormation == null)
			{
				return null;
			}
			if (!formationControllerFromFormation.HasActiveBannerBearers())
			{
				return null;
			}
			return formationControllerFromFormation.BannerItem.BannerComponent;
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x0007E7D4 File Offset: 0x0007C9D4
		public List<Agent> GetFormationBannerBearers(Formation formation)
		{
			BannerBearerLogic.FormationBannerController formationControllerFromFormation = this.GetFormationControllerFromFormation(formation);
			if (formationControllerFromFormation != null)
			{
				return formationControllerFromFormation.BannerBearers;
			}
			return new List<Agent>();
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x0007E7F8 File Offset: 0x0007C9F8
		public ItemObject GetFormationBanner(Formation formation)
		{
			ItemObject result = null;
			BannerBearerLogic.FormationBannerController formationControllerFromFormation = this.GetFormationControllerFromFormation(formation);
			if (formationControllerFromFormation != null)
			{
				result = formationControllerFromFormation.BannerItem;
			}
			return result;
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x0007E81C File Offset: 0x0007CA1C
		public bool IsBannerSearchingAgent(Agent agent)
		{
			if (agent.Formation != null)
			{
				BannerBearerLogic.FormationBannerController formationControllerFromFormation = this.GetFormationControllerFromFormation(agent.Formation);
				if (formationControllerFromFormation != null)
				{
					return formationControllerFromFormation.IsBannerSearchingAgent(agent);
				}
			}
			return false;
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x0007E84C File Offset: 0x0007CA4C
		public int GetMissingBannerCount(Formation formation)
		{
			BannerBearerLogic.FormationBannerController formationControllerFromFormation = this.GetFormationControllerFromFormation(formation);
			if (formationControllerFromFormation == null || formationControllerFromFormation.BannerItem == null)
			{
				return 0;
			}
			int num = MissionGameModels.Current.BattleBannerBearersModel.GetDesiredNumberOfBannerBearersForFormation(formation) - formationControllerFromFormation.NumberOfBanners;
			if (num <= 0)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x0007E890 File Offset: 0x0007CA90
		public Formation GetFormationFromBanner(SpawnedItemEntity spawnedItem)
		{
			WeakGameEntity weakGameEntity = spawnedItem.GameEntity;
			weakGameEntity = ((!weakGameEntity.IsValid) ? spawnedItem.GameEntityWithWorldPosition.GameEntity : weakGameEntity);
			BannerBearerLogic.FormationBannerController formationControllerFromBannerEntity = this.GetFormationControllerFromBannerEntity(weakGameEntity);
			if (formationControllerFromBannerEntity == null)
			{
				return null;
			}
			return formationControllerFromBannerEntity.Formation;
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x0007E8D0 File Offset: 0x0007CAD0
		public void SetFormationBanner(Formation formation, ItemObject newBanner)
		{
			if (newBanner != null)
			{
				BannerBearerLogic.IsBannerItem(newBanner);
			}
			BannerBearerLogic.FormationBannerController formationBannerController = this.GetFormationControllerFromFormation(formation);
			if (formationBannerController != null)
			{
				if (formationBannerController.BannerItem != newBanner)
				{
					formationBannerController.SetBannerItem(newBanner);
				}
			}
			else
			{
				formationBannerController = new BannerBearerLogic.FormationBannerController(formation, newBanner, this, base.Mission);
				this._formationBannerData.Add(formation, formationBannerController);
			}
			formationBannerController.UpdateBannerBearersForDeployment();
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x0007E92C File Offset: 0x0007CB2C
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			MissionGameModels.Current.BattleBannerBearersModel.InitializeModel(this);
			this.AgentSpawnLogic = base.Mission.GetMissionBehavior<DefaultBattleMissionAgentSpawnLogic>();
			base.Mission.OnItemPickUp += this.OnItemPickup;
			base.Mission.OnItemDrop += this.OnItemDrop;
			this._bannerSearcherUpdateTimer = new BasicMissionTimer();
			this._initialSpawnEquipments.Clear();
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x0007E9A4 File Offset: 0x0007CBA4
		protected override void OnEndMission()
		{
			base.OnEndMission();
			MissionGameModels.Current.BattleBannerBearersModel.FinalizeModel();
			base.Mission.OnItemPickUp -= this.OnItemPickup;
			base.Mission.OnItemDrop -= this.OnItemDrop;
			this.AgentSpawnLogic = null;
			this._isMissionEnded = true;
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x0007EA02 File Offset: 0x0007CC02
		public override void OnDeploymentFinished()
		{
			this._initialSpawnEquipments.Clear();
			this._isMissionEnded = false;
		}

		// Token: 0x06002387 RID: 9095 RVA: 0x0007EA18 File Offset: 0x0007CC18
		public override void OnMissionTick(float dt)
		{
			if (this._bannerSearcherUpdateTimer.ElapsedTime >= 3f)
			{
				foreach (BannerBearerLogic.FormationBannerController formationBannerController in this._formationBannerData.Values)
				{
					formationBannerController.UpdateBannerSearchers();
				}
				this._bannerSearcherUpdateTimer.Reset();
			}
			if (base.Mission.Mode == MissionMode.Deployment && !this._playerFormationsRequiringUpdate.IsEmpty<BannerBearerLogic.FormationBannerController>())
			{
				foreach (BannerBearerLogic.FormationBannerController formationBannerController2 in this._playerFormationsRequiringUpdate)
				{
					formationBannerController2.UpdateBannerBearersForDeployment();
				}
				this._playerFormationsRequiringUpdate.Clear();
			}
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x0007EAF0 File Offset: 0x0007CCF0
		public void OnItemPickup(Agent agent, SpawnedItemEntity spawnedItem)
		{
			if (!BannerBearerLogic.IsBannerItem(spawnedItem.WeaponCopy.Item))
			{
				return;
			}
			WeakGameEntity gameEntity = spawnedItem.GameEntity;
			BannerBearerLogic.FormationBannerController formationControllerFromBannerEntity = this.GetFormationControllerFromBannerEntity(gameEntity);
			if (formationControllerFromBannerEntity != null)
			{
				formationControllerFromBannerEntity.OnBannerEntityPickedUp(GameEntity.CreateFromWeakEntity(gameEntity), agent);
				formationControllerFromBannerEntity.UpdateAgentStats(false);
			}
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x0007EB3C File Offset: 0x0007CD3C
		public void OnItemDrop(Agent agent, SpawnedItemEntity spawnedItem)
		{
			if (!BannerBearerLogic.IsBannerItem(spawnedItem.WeaponCopy.Item))
			{
				return;
			}
			BannerBearerLogic.FormationBannerController formationControllerFromBannerEntity = this.GetFormationControllerFromBannerEntity(spawnedItem.GameEntity);
			if (formationControllerFromBannerEntity != null)
			{
				formationControllerFromBannerEntity.OnBannerEntityDropped(GameEntity.CreateFromWeakEntity(spawnedItem.GameEntity));
				formationControllerFromBannerEntity.UpdateAgentStats(false);
			}
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x0007EB87 File Offset: 0x0007CD87
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent.Banner != null && agentState == AgentState.Routed)
			{
				this.RemoveBannerOfAgent(affectedAgent);
			}
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x0007EB9C File Offset: 0x0007CD9C
		public override void OnAgentPanicked(Agent affectedAgent)
		{
			if (affectedAgent.Banner != null)
			{
				affectedAgent.Mission.AddTickAction(Mission.MissionTickAction.DropItem, affectedAgent, 4, 0);
			}
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x0007EBB8 File Offset: 0x0007CDB8
		public void UpdateAgent(Agent agent, bool willBecomeBannerBearer)
		{
			if (willBecomeBannerBearer)
			{
				Formation formation = agent.Formation;
				BannerBearerLogic.FormationBannerController formationControllerFromFormation = this.GetFormationControllerFromFormation(formation);
				ItemObject bannerItem = formationControllerFromFormation.BannerItem;
				if (agent.Banner != null)
				{
					this.RemoveBannerOfAgent(agent);
				}
				Equipment newSpawnEquipment = this.CreateBannerEquipmentForAgent(agent, bannerItem);
				agent.UpdateSpawnEquipmentAndRefreshVisuals(newSpawnEquipment);
				GameEntity gameEntity = GameEntity.CreateFromWeakEntity(agent.GetWeaponEntityFromEquipmentSlot(EquipmentIndex.ExtraWeaponSlot));
				this.AddBannerEntity(formationControllerFromFormation, gameEntity);
				formationControllerFromFormation.OnBannerEntityPickedUp(gameEntity, agent);
			}
			else if (agent.Banner != null)
			{
				this.RemoveBannerOfAgent(agent);
				agent.UpdateSpawnEquipmentAndRefreshVisuals(this._initialSpawnEquipments[agent]);
			}
			agent.ForceUpdateCachedAndFormationValues(false, false);
			agent.SetIsAIPaused(true);
			Action<Agent, bool> onBannerBearerAgentUpdated = this.OnBannerBearerAgentUpdated;
			if (onBannerBearerAgentUpdated == null)
			{
				return;
			}
			onBannerBearerAgentUpdated(agent, willBecomeBannerBearer);
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x0007EC64 File Offset: 0x0007CE64
		public Agent SpawnBannerBearer(IAgentOriginBase troopOrigin, bool isPlayerSide, Formation formation, bool spawnWithHorse, bool isReinforcement, int formationTroopCount, int formationTroopIndex, bool isAlarmed, bool wieldInitialWeapons, Vec3? initialPosition, Vec2? initialDirection, string specialActionSetSuffix = null, bool useTroopClassForSpawn = false)
		{
			BannerBearerLogic.FormationBannerController formationControllerFromFormation = this.GetFormationControllerFromFormation(formation);
			ItemObject bannerItem = formationControllerFromFormation.BannerItem;
			Agent agent = base.Mission.SpawnTroop(troopOrigin, isPlayerSide, true, spawnWithHorse, isReinforcement, formationTroopCount, formationTroopIndex, isAlarmed, wieldInitialWeapons, initialPosition, initialDirection, specialActionSetSuffix, bannerItem, formationControllerFromFormation.Formation.FormationIndex, useTroopClassForSpawn);
			agent.ForceUpdateCachedAndFormationValues(false, false);
			GameEntity gameEntity = GameEntity.CreateFromWeakEntity(agent.GetWeaponEntityFromEquipmentSlot(EquipmentIndex.ExtraWeaponSlot));
			this.AddBannerEntity(formationControllerFromFormation, gameEntity);
			formationControllerFromFormation.OnBannerEntityPickedUp(gameEntity, agent);
			return agent;
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x0007ECD5 File Offset: 0x0007CED5
		public static bool IsBannerItem(ItemObject item)
		{
			return item != null && item.IsBannerItem && item.BannerComponent != null;
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x0007ECED File Offset: 0x0007CEED
		private void AddBannerEntity(BannerBearerLogic.FormationBannerController formationBannerController, GameEntity bannerEntity)
		{
			this._bannerToFormationMap.Add(bannerEntity.Pointer, formationBannerController);
			formationBannerController.AddBannerEntity(bannerEntity);
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x0007ED08 File Offset: 0x0007CF08
		private void RemoveBannerEntity(BannerBearerLogic.FormationBannerController formationBannerController, WeakGameEntity bannerEntity)
		{
			this._bannerToFormationMap.Remove(bannerEntity.Pointer);
			formationBannerController.RemoveBannerEntity(bannerEntity);
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x0007ED24 File Offset: 0x0007CF24
		private BannerBearerLogic.FormationBannerController GetFormationControllerFromFormation(Formation formation)
		{
			BannerBearerLogic.FormationBannerController result;
			if (!this._formationBannerData.TryGetValue(formation, out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x0007ED44 File Offset: 0x0007CF44
		private BannerBearerLogic.FormationBannerController GetFormationControllerFromBannerEntity(WeakGameEntity bannerEntity)
		{
			BannerBearerLogic.FormationBannerController result;
			if (this._bannerToFormationMap.TryGetValue(bannerEntity.Pointer, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x0007ED6C File Offset: 0x0007CF6C
		private Equipment CreateBannerEquipmentForAgent(Agent agent, ItemObject bannerItem)
		{
			Equipment spawnEquipment = agent.SpawnEquipment;
			if (!this._initialSpawnEquipments.ContainsKey(agent))
			{
				this._initialSpawnEquipments[agent] = spawnEquipment;
			}
			Equipment equipment = new Equipment(spawnEquipment);
			ItemObject bannerBearerReplacementWeapon = MissionGameModels.Current.BattleBannerBearersModel.GetBannerBearerReplacementWeapon(agent.Character);
			equipment[EquipmentIndex.WeaponItemBeginSlot] = new EquipmentElement(bannerBearerReplacementWeapon, null, null, false);
			for (int i = 1; i < 4; i++)
			{
				equipment[i] = default(EquipmentElement);
			}
			equipment[EquipmentIndex.ExtraWeaponSlot] = new EquipmentElement(bannerItem, null, null, false);
			return equipment;
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x0007EDF8 File Offset: 0x0007CFF8
		private void RemoveBannerOfAgent(Agent agent)
		{
			WeakGameEntity weaponEntityFromEquipmentSlot = agent.GetWeaponEntityFromEquipmentSlot(EquipmentIndex.ExtraWeaponSlot);
			BannerBearerLogic.FormationBannerController formationControllerFromBannerEntity = this.GetFormationControllerFromBannerEntity(weaponEntityFromEquipmentSlot);
			if (formationControllerFromBannerEntity != null)
			{
				this.RemoveBannerEntity(formationControllerFromBannerEntity, weaponEntityFromEquipmentSlot);
				formationControllerFromBannerEntity.UpdateAgentStats(false);
			}
		}

		// Token: 0x04000D9D RID: 3485
		public const float DefaultBannerBearerAgentDefensiveness = 1f;

		// Token: 0x04000D9E RID: 3486
		public const float BannerSearcherUpdatePeriod = 3f;

		// Token: 0x04000DA2 RID: 3490
		private readonly Dictionary<UIntPtr, BannerBearerLogic.FormationBannerController> _bannerToFormationMap = new Dictionary<UIntPtr, BannerBearerLogic.FormationBannerController>();

		// Token: 0x04000DA3 RID: 3491
		private readonly Dictionary<Formation, BannerBearerLogic.FormationBannerController> _formationBannerData = new Dictionary<Formation, BannerBearerLogic.FormationBannerController>();

		// Token: 0x04000DA4 RID: 3492
		private readonly Dictionary<Agent, Equipment> _initialSpawnEquipments = new Dictionary<Agent, Equipment>();

		// Token: 0x04000DA5 RID: 3493
		private BasicMissionTimer _bannerSearcherUpdateTimer;

		// Token: 0x04000DA6 RID: 3494
		private readonly List<BannerBearerLogic.FormationBannerController> _playerFormationsRequiringUpdate = new List<BannerBearerLogic.FormationBannerController>();

		// Token: 0x04000DA7 RID: 3495
		private bool _isMissionEnded;

		// Token: 0x02000553 RID: 1363
		private class FormationBannerController
		{
			// Token: 0x17000A6D RID: 2669
			// (get) Token: 0x06003D23 RID: 15651 RVA: 0x000F4033 File Offset: 0x000F2233
			// (set) Token: 0x06003D24 RID: 15652 RVA: 0x000F403B File Offset: 0x000F223B
			public Formation Formation { get; private set; }

			// Token: 0x17000A6E RID: 2670
			// (get) Token: 0x06003D25 RID: 15653 RVA: 0x000F4044 File Offset: 0x000F2244
			// (set) Token: 0x06003D26 RID: 15654 RVA: 0x000F404C File Offset: 0x000F224C
			public ItemObject BannerItem { get; private set; }

			// Token: 0x17000A6F RID: 2671
			// (get) Token: 0x06003D27 RID: 15655 RVA: 0x000F4055 File Offset: 0x000F2255
			public bool HasBanner
			{
				get
				{
					return this.BannerItem != null;
				}
			}

			// Token: 0x17000A70 RID: 2672
			// (get) Token: 0x06003D28 RID: 15656 RVA: 0x000F4060 File Offset: 0x000F2260
			public List<Agent> BannerBearers
			{
				get
				{
					return (from instance in this._bannerInstances.Values
					where instance.IsOnAgent
					select instance.BannerBearer).ToList<Agent>();
				}
			}

			// Token: 0x17000A71 RID: 2673
			// (get) Token: 0x06003D29 RID: 15657 RVA: 0x000F40C8 File Offset: 0x000F22C8
			public List<GameEntity> BannersOnGround
			{
				get
				{
					return (from instance in this._bannerInstances.Values
					where instance.IsOnGround
					select instance.Entity).ToList<GameEntity>();
				}
			}

			// Token: 0x17000A72 RID: 2674
			// (get) Token: 0x06003D2A RID: 15658 RVA: 0x000F412D File Offset: 0x000F232D
			public int NumberOfBannerBearers
			{
				get
				{
					return this._bannerInstances.Values.Count((BannerBearerLogic.FormationBannerController.BannerInstance instance) => instance.IsOnAgent);
				}
			}

			// Token: 0x17000A73 RID: 2675
			// (get) Token: 0x06003D2B RID: 15659 RVA: 0x000F415E File Offset: 0x000F235E
			public int NumberOfBanners
			{
				get
				{
					return this._bannerInstances.Count;
				}
			}

			// Token: 0x17000A74 RID: 2676
			// (get) Token: 0x06003D2C RID: 15660 RVA: 0x000F416B File Offset: 0x000F236B
			public static float BannerSearchDistance
			{
				get
				{
					return 9f;
				}
			}

			// Token: 0x06003D2D RID: 15661 RVA: 0x000F4174 File Offset: 0x000F2374
			public FormationBannerController(Formation formation, ItemObject bannerItem, BannerBearerLogic bannerLogic, Mission mission)
			{
				this.Formation = formation;
				this.Formation.OnUnitAdded += this.OnAgentAdded;
				this.Formation.OnUnitRemoved += this.OnAgentRemoved;
				this.Formation.OnBeforeMovementOrderApplied += this.OnBeforeFormationMovementOrderApplied;
				this.Formation.OnAfterArrangementOrderApplied += this.OnAfterArrangementOrderApplied;
				this._bannerInstances = new Dictionary<UIntPtr, BannerBearerLogic.FormationBannerController.BannerInstance>();
				this._bannerSearchers = new Dictionary<Agent, ValueTuple<GameEntity, float>>();
				this._requiresAgentStatUpdate = false;
				this._lastActiveBannerBearerCount = 0;
				this._bannerLogic = bannerLogic;
				this._mission = mission;
				this.SetBannerItem(bannerItem);
			}

			// Token: 0x06003D2E RID: 15662 RVA: 0x000F422F File Offset: 0x000F242F
			public void SetBannerItem(ItemObject bannerItem)
			{
				if (bannerItem != null)
				{
					BannerBearerLogic.IsBannerItem(bannerItem);
				}
				this.BannerItem = bannerItem;
			}

			// Token: 0x06003D2F RID: 15663 RVA: 0x000F4245 File Offset: 0x000F2445
			public bool HasBannerEntity(GameEntity bannerEntity)
			{
				return bannerEntity != null && this._bannerInstances.Keys.Contains(bannerEntity.Pointer);
			}

			// Token: 0x06003D30 RID: 15664 RVA: 0x000F4268 File Offset: 0x000F2468
			public bool HasBannerOnGround()
			{
				if (this.HasBanner)
				{
					return this._bannerInstances.Any((KeyValuePair<UIntPtr, BannerBearerLogic.FormationBannerController.BannerInstance> instance) => instance.Value.IsOnGround);
				}
				return false;
			}

			// Token: 0x06003D31 RID: 15665 RVA: 0x000F429E File Offset: 0x000F249E
			public bool HasActiveBannerBearers()
			{
				return this.GetNumberOfActiveBannerBearers() > 0;
			}

			// Token: 0x06003D32 RID: 15666 RVA: 0x000F42A9 File Offset: 0x000F24A9
			public bool IsBannerSearchingAgent(Agent agent)
			{
				return this._bannerSearchers.Keys.Contains(agent);
			}

			// Token: 0x06003D33 RID: 15667 RVA: 0x000F42BC File Offset: 0x000F24BC
			public int GetNumberOfActiveBannerBearers()
			{
				int result = 0;
				if (this.HasBanner)
				{
					BattleBannerBearersModel bannerBearersModel = MissionGameModels.Current.BattleBannerBearersModel;
					result = this._bannerInstances.Values.Count((BannerBearerLogic.FormationBannerController.BannerInstance instance) => instance.IsOnAgent && bannerBearersModel.CanBannerBearerProvideEffectToFormation(instance.BannerBearer, this.Formation));
				}
				return result;
			}

			// Token: 0x06003D34 RID: 15668 RVA: 0x000F430E File Offset: 0x000F250E
			public void UpdateAgentStats(bool forceUpdate = false)
			{
				if (forceUpdate || this._requiresAgentStatUpdate)
				{
					this.Formation.ApplyActionOnEachUnit(delegate(Agent agent)
					{
						agent.UpdateAgentProperties();
						Agent mountAgent = agent.MountAgent;
						if (mountAgent != null)
						{
							mountAgent.UpdateAgentProperties();
						}
					}, null);
					this._requiresAgentStatUpdate = false;
				}
			}

			// Token: 0x06003D35 RID: 15669 RVA: 0x000F4350 File Offset: 0x000F2550
			private unsafe void RepositionFormation()
			{
				this.Formation.SetMovementOrder(*this.Formation.GetReadonlyMovementOrderReference());
				this.Formation.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					agent.ForceUpdateCachedAndFormationValues(true, false);
				}, null);
				this.Formation.SetHasPendingUnitPositions(false);
			}

			// Token: 0x06003D36 RID: 15670 RVA: 0x000F43B0 File Offset: 0x000F25B0
			public void UpdateBannerSearchers()
			{
				List<GameEntity> bannersOnGround = this.BannersOnGround;
				if (!this._bannerSearchers.IsEmpty<KeyValuePair<Agent, ValueTuple<GameEntity, float>>>())
				{
					List<Agent> list = new List<Agent>();
					using (Dictionary<Agent, ValueTuple<GameEntity, float>>.Enumerator enumerator = this._bannerSearchers.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<Agent, ValueTuple<GameEntity, float>> searcherTuple = enumerator.Current;
							Agent key = searcherTuple.Key;
							if (key.IsActive())
							{
								if (!bannersOnGround.Any((GameEntity bannerEntity) => bannerEntity.Pointer == searcherTuple.Value.Item1.Pointer))
								{
									list.Add(key);
								}
							}
							else
							{
								list.Add(key);
							}
						}
					}
					foreach (Agent searcher in list)
					{
						this.RemoveBannerSearcher(searcher);
					}
				}
				using (List<GameEntity>.Enumerator enumerator3 = bannersOnGround.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						GameEntity banner = enumerator3.Current;
						bool flag = false;
						if (this._bannerSearchers.IsEmpty<KeyValuePair<Agent, ValueTuple<GameEntity, float>>>())
						{
							flag = true;
						}
						else
						{
							KeyValuePair<Agent, ValueTuple<GameEntity, float>> keyValuePair = this._bannerSearchers.FirstOrDefault(([TupleElementNames(new string[]
							{
								"bannerEntity",
								"lastDistance"
							})] KeyValuePair<Agent, ValueTuple<GameEntity, float>> tuple) => tuple.Value.Item1.Pointer == banner.Pointer);
							if (keyValuePair.Key == null)
							{
								flag = true;
							}
							else
							{
								Agent key2 = keyValuePair.Key;
								if (key2.IsActive())
								{
									GameEntity item = keyValuePair.Value.Item1;
									float item2 = keyValuePair.Value.Item2;
									float num = key2.Position.AsVec2.Distance(item.GlobalPosition.AsVec2);
									if (num <= item2 && num < BannerBearerLogic.FormationBannerController.BannerSearchDistance)
									{
										this._bannerSearchers[key2] = new ValueTuple<GameEntity, float>(item, num);
									}
									else
									{
										this.RemoveBannerSearcher(key2);
										flag = true;
									}
								}
								else
								{
									this.RemoveBannerSearcher(key2);
									flag = true;
								}
							}
						}
						if (flag)
						{
							float distance;
							Agent agent = this.FindBestSearcherForBanner(banner, out distance);
							if (agent != null)
							{
								this.AddBannerSearcher(agent, banner, distance);
							}
						}
					}
				}
			}

			// Token: 0x06003D37 RID: 15671 RVA: 0x000F4614 File Offset: 0x000F2814
			public void UpdateBannerBearersForDeployment()
			{
				List<Agent> bannerBearers = this.BannerBearers;
				List<ValueTuple<Agent, bool>> list = new List<ValueTuple<Agent, bool>>();
				int num = 0;
				BattleBannerBearersModel battleBannerBearersModel = MissionGameModels.Current.BattleBannerBearersModel;
				if (battleBannerBearersModel.CanFormationDeployBannerBearers(this.Formation))
				{
					num = battleBannerBearersModel.GetDesiredNumberOfBannerBearersForFormation(this.Formation);
					using (List<Agent>.Enumerator enumerator = bannerBearers.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Agent agent = enumerator.Current;
							if (num > 0 && agent.Formation == this.Formation)
							{
								num--;
							}
							else
							{
								list.Add(new ValueTuple<Agent, bool>(agent, false));
							}
						}
						goto IL_C2;
					}
				}
				foreach (Agent item in bannerBearers)
				{
					list.Add(new ValueTuple<Agent, bool>(item, false));
				}
				IL_C2:
				if (num > 0)
				{
					List<Agent> list2 = this.FindBannerBearableAgents(num);
					int num2 = 0;
					while (num2 < list2.Count && num > 0)
					{
						Agent item2 = list2[num2];
						list.Add(new ValueTuple<Agent, bool>(item2, true));
						num--;
						num2++;
					}
				}
				if (!list.IsEmpty<ValueTuple<Agent, bool>>())
				{
					BattleSideEnum side = this.Formation.Team.Side;
					this._bannerLogic.AgentSpawnLogic.GetSpawnHorses(side);
					BattleSideEnum side2 = this._mission.PlayerTeam.Side;
					foreach (ValueTuple<Agent, bool> valueTuple in list)
					{
						this._bannerLogic.UpdateAgent(valueTuple.Item1, valueTuple.Item2);
					}
				}
				this.UpdateAgentStats(false);
				this.RepositionFormation();
				Action<Formation> onBannerBearersUpdated = this._bannerLogic.OnBannerBearersUpdated;
				if (onBannerBearersUpdated == null)
				{
					return;
				}
				onBannerBearersUpdated(this.Formation);
			}

			// Token: 0x06003D38 RID: 15672 RVA: 0x000F47FC File Offset: 0x000F29FC
			public void AddBannerEntity(GameEntity entity)
			{
				if (!this._bannerInstances.ContainsKey(entity.Pointer))
				{
					this._bannerInstances.Add(entity.Pointer, new BannerBearerLogic.FormationBannerController.BannerInstance(null, entity, BannerBearerLogic.FormationBannerController.BannerState.Initialized));
				}
			}

			// Token: 0x06003D39 RID: 15673 RVA: 0x000F482A File Offset: 0x000F2A2A
			public void RemoveBannerEntity(WeakGameEntity entity)
			{
				this._bannerInstances.Remove(entity.Pointer);
				this.UpdateBannerSearchers();
				this.CheckRequiresAgentStatUpdate();
			}

			// Token: 0x06003D3A RID: 15674 RVA: 0x000F484B File Offset: 0x000F2A4B
			public void OnBannerEntityPickedUp(GameEntity entity, Agent agent)
			{
				this._bannerInstances[entity.Pointer] = new BannerBearerLogic.FormationBannerController.BannerInstance(agent, entity, BannerBearerLogic.FormationBannerController.BannerState.OnAgent);
				if (agent.IsAIControlled)
				{
					agent.ResetEnemyCaches();
					agent.Defensiveness = 1f;
				}
				this.UpdateBannerSearchers();
				this.CheckRequiresAgentStatUpdate();
			}

			// Token: 0x06003D3B RID: 15675 RVA: 0x000F488B File Offset: 0x000F2A8B
			public void OnBannerEntityDropped(GameEntity entity)
			{
				this._bannerInstances[entity.Pointer] = new BannerBearerLogic.FormationBannerController.BannerInstance(null, entity, BannerBearerLogic.FormationBannerController.BannerState.OnGround);
				this.UpdateBannerSearchers();
				this.CheckRequiresAgentStatUpdate();
			}

			// Token: 0x06003D3C RID: 15676 RVA: 0x000F48B2 File Offset: 0x000F2AB2
			public void OnBeforeFormationMovementOrderApplied(Formation formation, MovementOrder.MovementOrderEnum orderType)
			{
				if (formation == this.Formation)
				{
					this.UpdateBannerBearerArrangementPositions();
				}
			}

			// Token: 0x06003D3D RID: 15677 RVA: 0x000F48C3 File Offset: 0x000F2AC3
			public void OnAfterArrangementOrderApplied(Formation formation, ArrangementOrder.ArrangementOrderEnum orderEnum)
			{
				if (formation == this.Formation)
				{
					this.UpdateBannerBearerArrangementPositions();
				}
			}

			// Token: 0x06003D3E RID: 15678 RVA: 0x000F48D4 File Offset: 0x000F2AD4
			private Agent FindBestSearcherForBanner(GameEntity banner, out float distance)
			{
				distance = float.MaxValue;
				Agent result = null;
				Vec2 asVec = banner.GlobalPosition.AsVec2;
				this._mission.GetNearbyAllyAgents(asVec, BannerBearerLogic.FormationBannerController.BannerSearchDistance, this.Formation.Team, this._nearbyAllyAgentsListCache);
				BattleBannerBearersModel battleBannerBearersModel = MissionGameModels.Current.BattleBannerBearersModel;
				foreach (Agent agent in this._nearbyAllyAgentsListCache)
				{
					if (agent.Formation == this.Formation && battleBannerBearersModel.CanAgentPickUpAnyBanner(agent))
					{
						float num = agent.Position.AsVec2.Distance(asVec);
						if (num < distance && !this._bannerSearchers.ContainsKey(agent))
						{
							result = agent;
							distance = num;
						}
					}
				}
				return result;
			}

			// Token: 0x06003D3F RID: 15679 RVA: 0x000F49BC File Offset: 0x000F2BBC
			private List<Agent> FindBannerBearableAgents(int count)
			{
				List<Agent> list = new List<Agent>();
				if (count > 0)
				{
					BattleBannerBearersModel bannerBearerModel = MissionGameModels.Current.BattleBannerBearersModel;
					using (List<IFormationUnit>.Enumerator enumerator = this.Formation.UnitsWithoutLooseDetachedOnes.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Agent agent2;
							if ((agent2 = (enumerator.Current as Agent)) != null && (agent2.Banner == null || agent2.Banner != this.BannerItem) && bannerBearerModel.CanAgentBecomeBannerBearer(agent2))
							{
								list.Add(agent2);
							}
						}
					}
					list = (from agent in list
					orderby bannerBearerModel.GetAgentBannerBearingPriority(agent) descending
					select agent).ToList<Agent>();
				}
				return list;
			}

			// Token: 0x06003D40 RID: 15680 RVA: 0x000F4A7C File Offset: 0x000F2C7C
			private void UpdateBannerBearerArrangementPositions()
			{
				List<Agent> list = (from instance in this._bannerInstances.Values
				where instance.IsOnAgent && instance.BannerBearer.Formation == this.Formation
				select instance.BannerBearer).ToList<Agent>();
				List<FormationArrangementModel.ArrangementPosition> bannerBearerPositions = MissionGameModels.Current.FormationArrangementsModel.GetBannerBearerPositions(this.Formation, list.Count);
				if (bannerBearerPositions == null || bannerBearerPositions.IsEmpty<FormationArrangementModel.ArrangementPosition>())
				{
					return;
				}
				int i = 0;
				foreach (Agent agent in list)
				{
					if (agent != null && agent.IsAIControlled && agent.Formation == this.Formation)
					{
						int num;
						int num2;
						agent.GetFormationFileAndRankInfo(out num, out num2);
						while (i < bannerBearerPositions.Count)
						{
							FormationArrangementModel.ArrangementPosition arrangementPosition = bannerBearerPositions[i];
							int fileIndex = arrangementPosition.FileIndex;
							int rankIndex = arrangementPosition.RankIndex;
							bool flag = num == fileIndex && num2 == rankIndex;
							if (!flag)
							{
								IFormationUnit unit = this.Formation.Arrangement.GetUnit(fileIndex, rankIndex);
								Agent agent2;
								if (unit != null && (agent2 = (unit as Agent)) != null)
								{
									if (agent2 == agent)
									{
										flag = true;
									}
									else if (agent2 != this.Formation.Captain)
									{
										this.Formation.SwitchUnitLocations(agent, agent2);
										flag = true;
									}
								}
							}
							if (flag)
							{
								i++;
								break;
							}
							i++;
						}
					}
				}
			}

			// Token: 0x06003D41 RID: 15681 RVA: 0x000F4C0C File Offset: 0x000F2E0C
			private void OnAgentAdded(Formation formation, Agent agent)
			{
				if (this.Formation == formation)
				{
					if (!this._bannerLogic._isMissionEnded && this._mission.Mode == MissionMode.Deployment && formation.Team.IsPlayerTeam && MissionGameModels.Current.BattleInitializationModel.CanPlayerSideDeployWithOrderOfBattle())
					{
						int minimumFormationTroopCountToBearBanners = MissionGameModels.Current.BattleBannerBearersModel.GetMinimumFormationTroopCountToBearBanners();
						if (formation.CountOfUnits == minimumFormationTroopCountToBearBanners && !this._bannerLogic._playerFormationsRequiringUpdate.Contains(this))
						{
							this._bannerLogic._playerFormationsRequiringUpdate.Add(this);
							return;
						}
					}
					else
					{
						this.UpdateBannerSearchers();
					}
				}
			}

			// Token: 0x06003D42 RID: 15682 RVA: 0x000F4CA0 File Offset: 0x000F2EA0
			private void OnAgentRemoved(Formation formation, Agent agent)
			{
				if (this.Formation == formation)
				{
					if (!this._bannerLogic._isMissionEnded && this._mission.Mode == MissionMode.Deployment && formation.Team.IsPlayerTeam && MissionGameModels.Current.BattleInitializationModel.CanPlayerSideDeployWithOrderOfBattle())
					{
						int minimumFormationTroopCountToBearBanners = MissionGameModels.Current.BattleBannerBearersModel.GetMinimumFormationTroopCountToBearBanners();
						if (formation.CountOfUnits == minimumFormationTroopCountToBearBanners - 1 && !this._bannerLogic._playerFormationsRequiringUpdate.Contains(this))
						{
							this._bannerLogic._playerFormationsRequiringUpdate.Add(this);
							return;
						}
					}
					else
					{
						this.UpdateBannerSearchers();
					}
				}
			}

			// Token: 0x06003D43 RID: 15683 RVA: 0x000F4D38 File Offset: 0x000F2F38
			private void CheckRequiresAgentStatUpdate()
			{
				if (!this._requiresAgentStatUpdate)
				{
					int numberOfActiveBannerBearers = this.GetNumberOfActiveBannerBearers();
					if ((numberOfActiveBannerBearers > 0 && this._lastActiveBannerBearerCount == 0) || (numberOfActiveBannerBearers == 0 && this._lastActiveBannerBearerCount > 0))
					{
						this._requiresAgentStatUpdate = true;
						this._lastActiveBannerBearerCount = numberOfActiveBannerBearers;
					}
				}
			}

			// Token: 0x06003D44 RID: 15684 RVA: 0x000F4D7A File Offset: 0x000F2F7A
			private void AddBannerSearcher(Agent searcher, GameEntity banner, float distance)
			{
				this._bannerSearchers.Add(searcher, new ValueTuple<GameEntity, float>(banner, distance));
				HumanAIComponent humanAIComponent = searcher.HumanAIComponent;
				if (humanAIComponent == null)
				{
					return;
				}
				humanAIComponent.DisablePickUpForAgentIfNeeded();
			}

			// Token: 0x06003D45 RID: 15685 RVA: 0x000F4D9F File Offset: 0x000F2F9F
			private void RemoveBannerSearcher(Agent searcher)
			{
				this._bannerSearchers.Remove(searcher);
				if (searcher.IsActive())
				{
					HumanAIComponent humanAIComponent = searcher.HumanAIComponent;
					if (humanAIComponent == null)
					{
						return;
					}
					humanAIComponent.DisablePickUpForAgentIfNeeded();
				}
			}

			// Token: 0x04001E0D RID: 7693
			private int _lastActiveBannerBearerCount;

			// Token: 0x04001E0E RID: 7694
			private bool _requiresAgentStatUpdate;

			// Token: 0x04001E0F RID: 7695
			private BannerBearerLogic _bannerLogic;

			// Token: 0x04001E10 RID: 7696
			private Mission _mission;

			// Token: 0x04001E11 RID: 7697
			[TupleElementNames(new string[]
			{
				"bannerEntity",
				"lastDistance"
			})]
			private Dictionary<Agent, ValueTuple<GameEntity, float>> _bannerSearchers;

			// Token: 0x04001E12 RID: 7698
			private readonly Dictionary<UIntPtr, BannerBearerLogic.FormationBannerController.BannerInstance> _bannerInstances;

			// Token: 0x04001E13 RID: 7699
			private MBList<Agent> _nearbyAllyAgentsListCache = new MBList<Agent>();

			// Token: 0x020006BD RID: 1725
			public enum BannerState
			{
				// Token: 0x0400235D RID: 9053
				Initialized,
				// Token: 0x0400235E RID: 9054
				OnAgent,
				// Token: 0x0400235F RID: 9055
				OnGround
			}

			// Token: 0x020006BE RID: 1726
			public struct BannerInstance
			{
				// Token: 0x17000B1A RID: 2842
				// (get) Token: 0x0600428E RID: 17038 RVA: 0x000FF555 File Offset: 0x000FD755
				public bool IsOnGround
				{
					get
					{
						return this.State == BannerBearerLogic.FormationBannerController.BannerState.OnGround;
					}
				}

				// Token: 0x17000B1B RID: 2843
				// (get) Token: 0x0600428F RID: 17039 RVA: 0x000FF560 File Offset: 0x000FD760
				public bool IsOnAgent
				{
					get
					{
						return this.State == BannerBearerLogic.FormationBannerController.BannerState.OnAgent;
					}
				}

				// Token: 0x06004290 RID: 17040 RVA: 0x000FF56B File Offset: 0x000FD76B
				public BannerInstance(Agent bannerBearer, GameEntity entity, BannerBearerLogic.FormationBannerController.BannerState state)
				{
					this.BannerBearer = bannerBearer;
					this.Entity = entity;
					this.State = state;
				}

				// Token: 0x04002360 RID: 9056
				public readonly Agent BannerBearer;

				// Token: 0x04002361 RID: 9057
				public readonly GameEntity Entity;

				// Token: 0x04002362 RID: 9058
				private readonly BannerBearerLogic.FormationBannerController.BannerState State;
			}
		}
	}
}
