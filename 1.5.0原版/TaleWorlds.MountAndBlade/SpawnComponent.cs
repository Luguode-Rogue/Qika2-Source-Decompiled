using System;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002C7 RID: 711
	public class SpawnComponent : MissionLogic
	{
		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06002912 RID: 10514 RVA: 0x0009C5A2 File Offset: 0x0009A7A2
		// (set) Token: 0x06002913 RID: 10515 RVA: 0x0009C5AA File Offset: 0x0009A7AA
		public SpawnFrameBehaviorBase SpawnFrameBehavior { get; private set; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06002914 RID: 10516 RVA: 0x0009C5B3 File Offset: 0x0009A7B3
		// (set) Token: 0x06002915 RID: 10517 RVA: 0x0009C5BB File Offset: 0x0009A7BB
		public SpawningBehaviorBase SpawningBehavior { get; private set; }

		// Token: 0x06002916 RID: 10518 RVA: 0x0009C5C4 File Offset: 0x0009A7C4
		public SpawnComponent(SpawnFrameBehaviorBase spawnFrameBehavior, SpawningBehaviorBase spawningBehavior)
		{
			this.SpawnFrameBehavior = spawnFrameBehavior;
			this.SpawningBehavior = spawningBehavior;
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x0009C5DA File Offset: 0x0009A7DA
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._missionMultiplayerGameModeBase = base.Mission.GetMissionBehavior<MissionMultiplayerGameModeBase>();
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x0009C5F3 File Offset: 0x0009A7F3
		public bool AreAgentsSpawning()
		{
			return this.SpawningBehavior.AreAgentsSpawning();
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x0009C600 File Offset: 0x0009A800
		public void SetNewSpawnFrameBehavior(SpawnFrameBehaviorBase spawnFrameBehavior)
		{
			this.SpawnFrameBehavior = spawnFrameBehavior;
			if (this.SpawnFrameBehavior != null)
			{
				this.SpawnFrameBehavior.Initialize();
			}
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x0009C61C File Offset: 0x0009A81C
		public void SetNewSpawningBehavior(SpawningBehaviorBase spawningBehavior)
		{
			this.SpawningBehavior = spawningBehavior;
			if (this.SpawningBehavior != null)
			{
				this.SpawningBehavior.Initialize(this);
			}
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x0009C639 File Offset: 0x0009A839
		protected override void OnEndMission()
		{
			base.OnEndMission();
			this.SpawningBehavior.Clear();
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x0009C64C File Offset: 0x0009A84C
		public static void SetSiegeSpawningBehavior()
		{
			Mission.Current.GetMissionBehavior<SpawnComponent>().SetNewSpawnFrameBehavior(new SiegeSpawnFrameBehavior());
			Mission.Current.GetMissionBehavior<SpawnComponent>().SetNewSpawningBehavior(new SiegeSpawningBehavior());
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x0009C676 File Offset: 0x0009A876
		public static void SetFlagDominationSpawningBehavior()
		{
			Mission.Current.GetMissionBehavior<SpawnComponent>().SetNewSpawnFrameBehavior(new FlagDominationSpawnFrameBehavior());
			Mission.Current.GetMissionBehavior<SpawnComponent>().SetNewSpawningBehavior(new FlagDominationSpawningBehavior());
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x0009C6A0 File Offset: 0x0009A8A0
		public static void SetWarmupSpawningBehavior()
		{
			Mission.Current.GetMissionBehavior<SpawnComponent>().SetNewSpawnFrameBehavior(new FFASpawnFrameBehavior());
			Mission.Current.GetMissionBehavior<SpawnComponent>().SetNewSpawningBehavior(new WarmupSpawningBehavior());
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x0009C6CA File Offset: 0x0009A8CA
		public static void SetSpawningBehaviorForCurrentGameType(MultiplayerGameType currentGameType)
		{
			if (currentGameType == MultiplayerGameType.Siege)
			{
				SpawnComponent.SetSiegeSpawningBehavior();
				return;
			}
			if (currentGameType - MultiplayerGameType.Battle > 2)
			{
				return;
			}
			SpawnComponent.SetFlagDominationSpawningBehavior();
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x0009C6E2 File Offset: 0x0009A8E2
		public override void AfterStart()
		{
			base.AfterStart();
			this.SetNewSpawnFrameBehavior(this.SpawnFrameBehavior);
			this.SetNewSpawningBehavior(this.SpawningBehavior);
			base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x0009C70E File Offset: 0x0009A90E
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			this.SpawningBehavior.OnTick(dt);
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x0009C723 File Offset: 0x0009A923
		protected void StartSpawnSession()
		{
			this.SpawningBehavior.RequestStartSpawnSession();
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x0009C730 File Offset: 0x0009A930
		public MatrixFrame GetSpawnFrame(Team team, bool hasMount, bool isInitialSpawn = false)
		{
			SpawnFrameBehaviorBase spawnFrameBehavior = this.SpawnFrameBehavior;
			if (spawnFrameBehavior == null)
			{
				return MatrixFrame.Identity;
			}
			return spawnFrameBehavior.GetSpawnFrame(team, hasMount, isInitialSpawn);
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x0009C74A File Offset: 0x0009A94A
		protected void SpawnEquipmentUpdated(MissionPeer lobbyPeer, Equipment equipment)
		{
			if (GameNetwork.IsServer && lobbyPeer != null && this.SpawningBehavior.CanUpdateSpawnEquipment(lobbyPeer) && lobbyPeer.HasSpawnedAgentVisuals)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new EquipEquipmentToPeer(lobbyPeer.GetNetworkPeer(), equipment));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			}
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x0009C789 File Offset: 0x0009A989
		public void SetEarlyAgentVisualsDespawning(MissionPeer missionPeer, bool canDespawnEarly = true)
		{
			if (missionPeer != null && this.AllowEarlyAgentVisualsDespawning(missionPeer))
			{
				missionPeer.EquipmentUpdatingExpired = canDespawnEarly;
			}
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x0009C79E File Offset: 0x0009A99E
		public void ToggleUpdatingSpawnEquipment(bool canUpdate)
		{
			this.SpawningBehavior.ToggleUpdatingSpawnEquipment(canUpdate);
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x0009C7AC File Offset: 0x0009A9AC
		public bool AllowEarlyAgentVisualsDespawning(MissionPeer lobbyPeer)
		{
			MultiplayerClassDivisions.MPHeroClass mpheroClassForPeer = MultiplayerClassDivisions.GetMPHeroClassForPeer(lobbyPeer, false);
			return this._missionMultiplayerGameModeBase.IsClassAvailable(mpheroClassForPeer) && this.SpawningBehavior.AllowEarlyAgentVisualsDespawning(lobbyPeer);
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x0009C7DD File Offset: 0x0009A9DD
		public int GetMaximumReSpawnPeriodForPeer(MissionPeer lobbyPeer)
		{
			return this.SpawningBehavior.GetMaximumReSpawnPeriodForPeer(lobbyPeer);
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x0009C7EB File Offset: 0x0009A9EB
		public override void OnClearScene()
		{
			base.OnClearScene();
			this.SpawningBehavior.OnClearScene();
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x0009C7FE File Offset: 0x0009A9FE
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			this.SpawningBehavior.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
			this.SpawnFrameBehavior.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
		}

		// Token: 0x04000FC6 RID: 4038
		private MissionMultiplayerGameModeBase _missionMultiplayerGameModeBase;
	}
}
