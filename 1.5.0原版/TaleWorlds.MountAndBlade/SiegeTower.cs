using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000354 RID: 852
	public class SiegeTower : SiegeWeapon, IPathHolder, IPrimarySiegeWeapon, IMoveableSiegeWeapon, ISpawnable
	{
		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060030CB RID: 12491 RVA: 0x000C46BD File Offset: 0x000C28BD
		public MissionObject TargetCastlePosition
		{
			get
			{
				return this._targetWallSegment;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060030CC RID: 12492 RVA: 0x000C46C5 File Offset: 0x000C28C5
		private WeakGameEntity CleanState
		{
			get
			{
				if (!(this._cleanState == null))
				{
					return this._cleanState.WeakEntity;
				}
				return base.GameEntity;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060030CD RID: 12493 RVA: 0x000C46E7 File Offset: 0x000C28E7
		// (set) Token: 0x060030CE RID: 12494 RVA: 0x000C46EF File Offset: 0x000C28EF
		public FormationAI.BehaviorSide WeaponSide { get; private set; }

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060030CF RID: 12495 RVA: 0x000C46F8 File Offset: 0x000C28F8
		// (set) Token: 0x060030D0 RID: 12496 RVA: 0x000C4700 File Offset: 0x000C2900
		public string PathEntity { get; private set; }

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060030D1 RID: 12497 RVA: 0x000C4709 File Offset: 0x000C2909
		public bool EditorGhostEntityMove
		{
			get
			{
				return this.GhostEntityMove;
			}
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x000C4711 File Offset: 0x000C2911
		public bool HasCompletedAction()
		{
			return !base.IsDisabled && this.IsDeactivated && this._hasArrivedAtTarget && !base.IsDestroyed;
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060030D3 RID: 12499 RVA: 0x000C4736 File Offset: 0x000C2936
		public float SiegeWeaponPriority
		{
			get
			{
				return 20f;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060030D4 RID: 12500 RVA: 0x000C473D File Offset: 0x000C293D
		public int OverTheWallNavMeshID
		{
			get
			{
				return this.GetGateNavMeshId();
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060030D5 RID: 12501 RVA: 0x000C4745 File Offset: 0x000C2945
		// (set) Token: 0x060030D6 RID: 12502 RVA: 0x000C474D File Offset: 0x000C294D
		public SiegeWeaponMovementComponent MovementComponent { get; private set; }

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060030D7 RID: 12503 RVA: 0x000C4756 File Offset: 0x000C2956
		public bool HoldLadders
		{
			get
			{
				return !this.MovementComponent.HasArrivedAtTarget;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060030D8 RID: 12504 RVA: 0x000C4766 File Offset: 0x000C2966
		public bool SendLadders
		{
			get
			{
				return this.MovementComponent.HasArrivedAtTarget;
			}
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x000C4773 File Offset: 0x000C2973
		public int GetGateNavMeshId()
		{
			if (this.GateNavMeshId != 0)
			{
				return this.GateNavMeshId;
			}
			if (this.DynamicNavmeshIdStart == 0)
			{
				return 0;
			}
			return this.DynamicNavmeshIdStart + 3;
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x000C4798 File Offset: 0x000C2998
		public List<int> CollectGetDifficultNavmeshIDs()
		{
			List<int> list = new List<int>();
			if (!this._hasLadders)
			{
				return list;
			}
			list.Add(this.DynamicNavmeshIdStart + 1);
			list.Add(this.DynamicNavmeshIdStart + 5);
			list.Add(this.DynamicNavmeshIdStart + 6);
			list.Add(this.DynamicNavmeshIdStart + 7);
			return list;
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x000C47F0 File Offset: 0x000C29F0
		public List<int> CollectGetDifficultNavmeshIDsForAttackers()
		{
			List<int> list = new List<int>();
			if (!this._hasLadders)
			{
				return list;
			}
			list = this.CollectGetDifficultNavmeshIDs();
			list.Add(this.DynamicNavmeshIdStart + 3);
			return list;
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x000C4824 File Offset: 0x000C2A24
		public List<int> CollectGetDifficultNavmeshIDsForDefenders()
		{
			List<int> list = new List<int>();
			if (!this._hasLadders)
			{
				return list;
			}
			list = this.CollectGetDifficultNavmeshIDs();
			list.Add(this.DynamicNavmeshIdStart + 2);
			return list;
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060030DD RID: 12509 RVA: 0x000C4857 File Offset: 0x000C2A57
		// (set) Token: 0x060030DE RID: 12510 RVA: 0x000C4860 File Offset: 0x000C2A60
		public bool HasArrivedAtTarget
		{
			get
			{
				return this._hasArrivedAtTarget;
			}
			set
			{
				if (!GameNetwork.IsClientOrReplay)
				{
					this.MovementComponent.SetDestinationNavMeshIdState(!this.HasArrivedAtTarget);
				}
				if (this._hasArrivedAtTarget != value)
				{
					this._hasArrivedAtTarget = value;
					if (this._hasArrivedAtTarget)
					{
						this.ActiveWaitStandingPoint = base.WaitStandingPoints[1];
						if (GameNetwork.IsClientOrReplay)
						{
							goto IL_CA;
						}
						using (List<LadderQueueManager>.Enumerator enumerator = this._queueManagers.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								LadderQueueManager ladderQueueManager = enumerator.Current;
								this.CleanState.Scene.SetAbilityOfFacesWithId(ladderQueueManager.ManagedNavigationFaceId, true);
								ladderQueueManager.Activate();
							}
							goto IL_CA;
						}
					}
					if (!GameNetwork.IsClientOrReplay && this.GetGateNavMeshId() > 0)
					{
						this.CleanState.Scene.SetAbilityOfFacesWithId(this.GetGateNavMeshId(), false);
					}
					IL_CA:
					if (GameNetwork.IsServerOrRecorder)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SetSiegeTowerHasArrivedAtTarget(base.Id));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
						return;
					}
					if (GameNetwork.IsClientOrReplay)
					{
						this.MovementComponent.MoveToTargetAsClient();
					}
				}
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060030DF RID: 12511 RVA: 0x000C4980 File Offset: 0x000C2B80
		// (set) Token: 0x060030E0 RID: 12512 RVA: 0x000C4988 File Offset: 0x000C2B88
		public SiegeTower.GateState State
		{
			get
			{
				return this._state;
			}
			set
			{
				if (this._state != value)
				{
					if (GameNetwork.IsServerOrRecorder)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SetSiegeTowerGateState(base.Id, value));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
					}
					this._state = value;
					this.OnSiegeTowerGateStateChange();
				}
			}
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x000C49C5 File Offset: 0x000C2BC5
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (!gameEntity.IsValid || !gameEntity.HasScriptOfType<UsableMissionObject>() || gameEntity.HasTag("move"))
			{
				return new TextObject("{=aXjlMBiE}Siege Tower", null);
			}
			return new TextObject("{=6wZUG0ev}Gate", null);
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x000C4A00 File Offset: 0x000C2C00
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = usableGameObject.GameEntity.HasTag("move") ? new TextObject("{=rwZAZSvX}{KEY} Move", null) : new TextObject("{=5oozsaIb}{KEY} Open", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x000C4A5C File Offset: 0x000C2C5C
		public override void WriteToNetwork()
		{
			base.WriteToNetwork();
			GameNetworkMessage.WriteBoolToPacket(this.HasArrivedAtTarget);
			GameNetworkMessage.WriteIntToPacket((int)this.State, CompressionMission.SiegeTowerGateStateCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this._fallAngularSpeed, CompressionMission.SiegeMachineComponentAngularSpeedCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.MovementComponent.GetTotalDistanceTraveledForPathTracker(), CompressionBasic.PositionCompressionInfo);
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x000C4AAF File Offset: 0x000C2CAF
		public override OrderType GetOrder(BattleSideEnum side)
		{
			if (base.IsDestroyed)
			{
				return OrderType.None;
			}
			if (side != BattleSideEnum.Attacker)
			{
				return OrderType.AttackEntity;
			}
			if (this.HasCompletedAction())
			{
				return OrderType.Use;
			}
			return OrderType.FollowEntity;
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x000C4AD0 File Offset: 0x000C2CD0
		public override TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = TargetFlags.None;
			if (base.UserCountNotInStruckAction > 0)
			{
				targetFlags |= TargetFlags.IsMoving;
			}
			targetFlags |= TargetFlags.IsSiegeEngine;
			targetFlags |= TargetFlags.IsAttacker;
			if (this.HasCompletedAction() || base.IsDestroyed || this.IsDeactivated)
			{
				targetFlags |= TargetFlags.NotAThreat;
			}
			if (this.Side == BattleSideEnum.Attacker && DebugSiegeBehavior.DebugDefendState == DebugSiegeBehavior.DebugStateDefender.DebugDefendersToTower)
			{
				targetFlags |= TargetFlags.DebugThreat;
			}
			return targetFlags | TargetFlags.IsSiegeTower;
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x000C4B34 File Offset: 0x000C2D34
		public override float GetTargetValue(List<Vec3> weaponPos)
		{
			return 90f * base.GetUserMultiplierOfWeapon() * this.GetDistanceMultiplierOfWeapon(weaponPos[0]) * base.GetHitPointMultiplierOfWeapon();
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x000C4B58 File Offset: 0x000C2D58
		public override void Disable()
		{
			base.Disable();
			this.SetAbilityOfFaces(false);
			if (this._queueManagers != null)
			{
				foreach (LadderQueueManager ladderQueueManager in this._queueManagers)
				{
					this.CleanState.Scene.SetAbilityOfFacesWithId(ladderQueueManager.ManagedNavigationFaceId, false);
					ladderQueueManager.DeactivateImmediate();
				}
			}
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x000C4BDC File Offset: 0x000C2DDC
		public override SiegeEngineType GetSiegeEngineType()
		{
			return DefaultSiegeEngineTypes.SiegeTower;
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x000C4BE3 File Offset: 0x000C2DE3
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new SiegeTowerAI(this);
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060030EA RID: 12522 RVA: 0x000C4BEB File Offset: 0x000C2DEB
		public override bool IsDeactivated
		{
			get
			{
				return (this.MovementComponent.HasArrivedAtTarget && this.State == SiegeTower.GateState.Open) || base.IsDeactivated;
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000C4C0C File Offset: 0x000C2E0C
		protected internal override void OnDeploymentStateChanged(bool isDeployed)
		{
			base.OnDeploymentStateChanged(isDeployed);
			if (this._ditchFillDebris != null)
			{
				if (!GameNetwork.IsClientOrReplay)
				{
					this._ditchFillDebris.SetVisibleSynched(isDeployed, false);
				}
				if (!GameNetwork.IsClientOrReplay)
				{
					if (isDeployed)
					{
						if (this._soilGenericNavMeshID > 0)
						{
							Mission.Current.Scene.SetAbilityOfFacesWithId(this._soilGenericNavMeshID, true);
						}
						if (this._soilNavMeshID1 > 0 && this._groundToSoilNavMeshID1 > 0 && this._ditchNavMeshID1 > 0)
						{
							Mission.Current.Scene.SetAbilityOfFacesWithId(this._soilNavMeshID1, true);
							Mission.Current.Scene.SwapFaceConnectionsWithID(this._groundToSoilNavMeshID1, this._ditchNavMeshID1, this._soilNavMeshID1, false);
						}
						if (this._soilNavMeshID2 > 0 && this._groundToSoilNavMeshID2 > 0 && this._ditchNavMeshID2 > 0)
						{
							Mission.Current.Scene.SetAbilityOfFacesWithId(this._soilNavMeshID2, true);
							Mission.Current.Scene.SwapFaceConnectionsWithID(this._groundToSoilNavMeshID2, this._ditchNavMeshID2, this._soilNavMeshID2, false);
						}
						if (this._groundGenericNavMeshID > 0)
						{
							Mission.Current.Scene.SetAbilityOfFacesWithId(this._groundGenericNavMeshID, false);
						}
					}
					else
					{
						if (this._groundGenericNavMeshID > 0)
						{
							Mission.Current.Scene.SetAbilityOfFacesWithId(this._groundGenericNavMeshID, true);
						}
						if (this._soilNavMeshID1 > 0 && this._groundToSoilNavMeshID1 > 0 && this._ditchNavMeshID1 > 0)
						{
							Mission.Current.Scene.SwapFaceConnectionsWithID(this._groundToSoilNavMeshID1, this._soilNavMeshID1, this._ditchNavMeshID1, false);
							Mission.Current.Scene.SetAbilityOfFacesWithId(this._soilNavMeshID1, false);
						}
						if (this._soilNavMeshID2 > 0 && this._groundToSoilNavMeshID2 > 0 && this._ditchNavMeshID2 > 0)
						{
							Mission.Current.Scene.SwapFaceConnectionsWithID(this._groundToSoilNavMeshID2, this._soilNavMeshID2, this._ditchNavMeshID2, false);
							Mission.Current.Scene.SetAbilityOfFacesWithId(this._soilNavMeshID2, false);
						}
						if (this._soilGenericNavMeshID > 0)
						{
							Mission.Current.Scene.SetAbilityOfFacesWithId(this._soilGenericNavMeshID, false);
						}
					}
				}
			}
			if (this._sameSideSiegeLadders == null)
			{
				this._sameSideSiegeLadders = (from sl in Mission.Current.ActiveMissionObjects.FindAllWithType<SiegeLadder>()
				where sl.WeaponSide == this.WeaponSide
				select sl).ToList<SiegeLadder>();
			}
			foreach (SiegeLadder siegeLadder in this._sameSideSiegeLadders)
			{
				siegeLadder.GameEntity.SetVisibilityExcludeParents(!isDeployed);
			}
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x000C4EB0 File Offset: 0x000C30B0
		protected override void AttachDynamicNavmeshToEntity()
		{
			if (this.NavMeshPrefabName.Length > 0)
			{
				this.DynamicNavmeshIdStart = Mission.Current.GetNextDynamicNavMeshIdStart();
				this.CleanState.Scene.ImportNavigationMeshPrefab(this.NavMeshPrefabName, this.DynamicNavmeshIdStart);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 1, false, false, false, false, true);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 2, true, false, false, false, true);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 4, false, true, false, true, true);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 5, false, false, false, false, true);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 6, false, false, false, false, true);
				this.GetEntityToAttachNavMeshFaces().AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 7, false, false, false, false, true);
			}
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x000C4F9F File Offset: 0x000C319F
		protected override WeakGameEntity GetEntityToAttachNavMeshFaces()
		{
			return this.CleanState;
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x000C4FA7 File Offset: 0x000C31A7
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			SiegeWeaponMovementComponent movementComponent = this.MovementComponent;
			if (movementComponent == null)
			{
				return;
			}
			movementComponent.OnRemoved();
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x000C4FC0 File Offset: 0x000C31C0
		public override void SetAbilityOfFaces(bool enabled)
		{
			base.SetAbilityOfFaces(enabled);
			if (this._queueManagers != null)
			{
				foreach (LadderQueueManager ladderQueueManager in this._queueManagers)
				{
					this.CleanState.Scene.SetAbilityOfFacesWithId(ladderQueueManager.ManagedNavigationFaceId, enabled);
					if (ladderQueueManager.IsDeactivated != !enabled)
					{
						if (enabled)
						{
							ladderQueueManager.Activate();
						}
						else
						{
							ladderQueueManager.DeactivateImmediate();
						}
					}
				}
			}
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x000C5054 File Offset: 0x000C3254
		protected override float GetDistanceMultiplierOfWeapon(Vec3 weaponPos)
		{
			float minimumDistanceBetweenPositions = this.GetMinimumDistanceBetweenPositions(weaponPos);
			if (minimumDistanceBetweenPositions < 10f)
			{
				return 1f;
			}
			if (minimumDistanceBetweenPositions < 25f)
			{
				return 0.8f;
			}
			return 0.6f;
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x000C508C File Offset: 0x000C328C
		private bool IsNavmeshOnThisTowerAttackerDifficultNavmeshIDs(int testedNavmeshID)
		{
			return this._hasLadders && (testedNavmeshID == this.DynamicNavmeshIdStart + 1 || testedNavmeshID == this.DynamicNavmeshIdStart + 5 || testedNavmeshID == this.DynamicNavmeshIdStart + 6 || testedNavmeshID == this.DynamicNavmeshIdStart + 7 || testedNavmeshID == this.DynamicNavmeshIdStart + 3);
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x000C50DC File Offset: 0x000C32DC
		protected override bool IsAgentOnInconvenientNavmesh(Agent agent, StandingPoint standingPoint)
		{
			if (Mission.Current.MissionTeamAIType != Mission.MissionTeamAITypeEnum.Siege)
			{
				return false;
			}
			int currentNavigationFaceId = agent.GetCurrentNavigationFaceId();
			TeamAISiegeComponent teamAISiegeComponent;
			if ((teamAISiegeComponent = (agent.Team.TeamAI as TeamAISiegeComponent)) != null)
			{
				if (teamAISiegeComponent is TeamAISiegeDefender && currentNavigationFaceId % 10 != 1)
				{
					return true;
				}
				foreach (int num in teamAISiegeComponent.DifficultNavmeshIDs)
				{
					if (currentNavigationFaceId == num)
					{
						return standingPoint != this._gateStandingPoint || !this.IsNavmeshOnThisTowerAttackerDifficultNavmeshIDs(currentNavigationFaceId);
					}
				}
				if (teamAISiegeComponent is TeamAISiegeAttacker && currentNavigationFaceId % 10 == 1)
				{
					return true;
				}
				return false;
			}
			return false;
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x000C5198 File Offset: 0x000C3398
		protected internal override void OnInit()
		{
			this._cleanState = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.GetFirstChildEntityWithTag("body"));
			base.OnInit();
			base.DestructionComponent.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnDestroyed);
			base.DestructionComponent.BattleSide = BattleSideEnum.Attacker;
			this._aiBarriers = base.Scene.FindEntitiesWithTag(this.BarrierTagToRemove).ToList<GameEntity>();
			if (!GameNetwork.IsClientOrReplay && this._soilGenericNavMeshID > 0)
			{
				this.CleanState.Scene.SetAbilityOfFacesWithId(this._soilGenericNavMeshID, false);
			}
			List<SynchedMissionObject> list = this.CleanState.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.GateTag);
			if (list.Count > 0)
			{
				this._gateObject = list[0];
			}
			this.AddRegularMovementComponent();
			List<GameEntity> list2 = base.Scene.FindEntitiesWithTag("breakable_wall").ToList<GameEntity>();
			if (!list2.IsEmpty<GameEntity>())
			{
				float num = 10000000f;
				GameEntity entity2 = null;
				MatrixFrame targetFrame = this.MovementComponent.GetTargetFrame();
				foreach (GameEntity gameEntity in list2)
				{
					float lengthSquared = (gameEntity.GlobalPosition - targetFrame.origin).LengthSquared;
					if (lengthSquared < num)
					{
						num = lengthSquared;
						entity2 = gameEntity;
					}
				}
				list2 = entity2.CollectChildrenEntitiesWithTag("destroyed");
				if (list2.Count > 0)
				{
					this._destroyedWallEntity = list2[0];
				}
				list2 = entity2.CollectChildrenEntitiesWithTag("non_destroyed");
				if (list2.Count > 0)
				{
					this._nonDestroyedWallEntity = list2[0];
				}
				list2 = entity2.CollectChildrenEntitiesWithTag("particle_spawnpoint");
				if (list2.Count > 0)
				{
					this._battlementDestroyedParticle = list2[0];
				}
			}
			list = this.CleanState.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.HandleTag);
			this._handleObject = ((list.Count < 1) ? null : list[0]);
			this._gateHandleIdleAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.GateHandleIdleAnimation);
			this._gateTrembleAnimationIndex = MBAnimation.GetAnimationIndexWithName(this.GateTrembleAnimation);
			this._queueManagers = new List<LadderQueueManager>();
			if (!GameNetwork.IsClientOrReplay)
			{
				List<WeakGameEntity> list3 = this.CleanState.CollectChildrenEntitiesWithTag("ladder");
				if (list3.Count > 0)
				{
					this._hasLadders = true;
					WeakGameEntity weakGameEntity = list3.ElementAt(list3.Count / 2);
					foreach (WeakGameEntity weakGameEntity2 in list3)
					{
						if (weakGameEntity2.Name.Contains("middle"))
						{
							weakGameEntity = weakGameEntity2;
						}
						else
						{
							LadderQueueManager firstScriptOfType = weakGameEntity2.GetFirstScriptOfType<LadderQueueManager>();
							firstScriptOfType.Initialize(-1, MatrixFrame.Identity, Vec3.Zero, BattleSideEnum.None, int.MaxValue, 1f, 5f, 5f, 5f, 0f, false, 1f, 0f, 0f, false, -1, -1, int.MaxValue, int.MaxValue);
							firstScriptOfType.DeactivateImmediate();
						}
					}
					int num2 = 0;
					int num3 = 1;
					for (int i = base.GameEntity.Name.Length - 1; i >= 0; i--)
					{
						if (char.IsDigit(base.GameEntity.Name[i]))
						{
							num2 += (int)(base.GameEntity.Name[i] - '0') * num3;
							num3 *= 10;
						}
						else if (num2 > 0)
						{
							break;
						}
					}
					LadderQueueManager firstScriptOfType2 = weakGameEntity.GetFirstScriptOfType<LadderQueueManager>();
					if (firstScriptOfType2 != null)
					{
						MatrixFrame identity = MatrixFrame.Identity;
						identity.rotation.RotateAboutSide(1.5707964f);
						identity.rotation.RotateAboutForward(0.3926991f);
						firstScriptOfType2.Initialize(this.DynamicNavmeshIdStart + 5, identity, new Vec3(0f, 0f, 1f, -1f), BattleSideEnum.Attacker, list3.Count * 2, 0.7853982f, 2f, 1f, 4f, 3f, false, 0.8f, (float)num2 * 2f / 5f, 5f, list3.Count > 1, this.DynamicNavmeshIdStart + 6, this.DynamicNavmeshIdStart + 7, num2 * MathF.Round((float)list3.Count * 0.666f), list3.Count + 1);
						this._queueManagers.Add(firstScriptOfType2);
					}
					base.GameEntity.Scene.MarkFacesWithIdAsLadder(5, true);
					base.GameEntity.Scene.MarkFacesWithIdAsLadder(6, true);
					base.GameEntity.Scene.MarkFacesWithIdAsLadder(7, true);
				}
				else
				{
					this._hasLadders = false;
					LadderQueueManager firstScriptOfType3 = this.CleanState.GetFirstScriptOfType<LadderQueueManager>();
					if (firstScriptOfType3 != null)
					{
						MatrixFrame identity2 = MatrixFrame.Identity;
						identity2.origin.y = identity2.origin.y + 4f;
						identity2.rotation.RotateAboutSide(-1.5707964f);
						identity2.rotation.RotateAboutUp(3.1415927f);
						firstScriptOfType3.Initialize(this.DynamicNavmeshIdStart + 2, identity2, new Vec3(0f, -1f, 0f, -1f), BattleSideEnum.Attacker, 15, 0.7853982f, 2f, 1f, 3f, 1f, false, 0.8f, 4f, 5f, false, -2, -2, int.MaxValue, 15);
						this._queueManagers.Add(firstScriptOfType3);
					}
				}
			}
			this._state = SiegeTower.GateState.Closed;
			this._gateOpenSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/siege/siegetower/dooropen");
			this._closedStateRotation = this._gateObject.GameEntity.GetFrame().rotation;
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				standingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
				if (!standingPoint.GameEntity.HasTag("move"))
				{
					this._gateStandingPoint = standingPoint;
					standingPoint.IsDeactivated = true;
					MatrixFrame globalFrame = standingPoint.GameEntity.GetGlobalFrame();
					MatrixFrame globalFrame2 = this.CleanState.GetGlobalFrame();
					this._gateStandingPointLocalIKFrame = globalFrame.TransformToLocal(globalFrame2);
					standingPoint.AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
				}
			}
			if (base.WaitStandingPoints[0].GlobalPosition.z > base.WaitStandingPoints[1].GlobalPosition.z)
			{
				List<GameEntity> waitStandingPoints = base.WaitStandingPoints;
				List<GameEntity> waitStandingPoints2 = base.WaitStandingPoints;
				GameEntity value = base.WaitStandingPoints[1];
				GameEntity value2 = base.WaitStandingPoints[0];
				waitStandingPoints[0] = value;
				waitStandingPoints2[1] = value2;
				this.ActiveWaitStandingPoint = base.WaitStandingPoints[0];
			}
			IEnumerable<WeakGameEntity> source = from entity in base.Scene.FindWeakEntitiesWithTag(this._targetWallSegmentTag).ToList<WeakGameEntity>()
			where entity.HasScriptOfType<WallSegment>()
			select entity;
			if (!source.IsEmpty<WeakGameEntity>())
			{
				this._targetWallSegment = source.First<WeakGameEntity>().GetFirstScriptOfType<WallSegment>();
				this._targetWallSegment.AttackerSiegeWeapon = this;
			}
			string sideTag = this._sideTag;
			if (!(sideTag == "left"))
			{
				if (!(sideTag == "middle"))
				{
					if (!(sideTag == "right"))
					{
						this.WeaponSide = FormationAI.BehaviorSide.Middle;
					}
					else
					{
						this.WeaponSide = FormationAI.BehaviorSide.Right;
					}
				}
				else
				{
					this.WeaponSide = FormationAI.BehaviorSide.Middle;
				}
			}
			else
			{
				this.WeaponSide = FormationAI.BehaviorSide.Left;
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				if (this.GetGateNavMeshId() != 0)
				{
					this.CleanState.Scene.SetAbilityOfFacesWithId(this.GetGateNavMeshId(), false);
				}
				foreach (LadderQueueManager ladderQueueManager in this._queueManagers)
				{
					this.CleanState.Scene.SetAbilityOfFacesWithId(ladderQueueManager.ManagedNavigationFaceId, false);
					ladderQueueManager.DeactivateImmediate();
				}
			}
			WeakGameEntity weakGameEntity3 = base.Scene.FindWeakEntitiesWithTag("ditch_filler").FirstOrDefault((WeakGameEntity df) => df.HasTag(this._sideTag));
			if (weakGameEntity3 != null)
			{
				this._ditchFillDebris = weakGameEntity3.GetFirstScriptOfType<SynchedMissionObject>();
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				this._gateObject.GameEntity.AttachNavigationMeshFaces(this.DynamicNavmeshIdStart + 3, true, false, false, false, true);
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
			Mission.Current.AddToWeaponListForFriendlyFirePreventing(this);
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x000C5A58 File Offset: 0x000C3C58
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel;
			}
			return base.GetTickRequirement();
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x000C5A88 File Offset: 0x000C3C88
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (!this.CleanState.IsVisibleIncludeParents())
			{
				return;
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					if (standingPoint.GameEntity.HasTag("move"))
					{
						standingPoint.SetIsDeactivatedSynched(this.MovementComponent.HasArrivedAtTarget);
					}
					else
					{
						UsableMissionObject usableMissionObject = standingPoint;
						bool isDeactivatedSynched;
						if (this.MovementComponent.HasArrivedAtTarget && this.State != SiegeTower.GateState.Open)
						{
							if (this.State == SiegeTower.GateState.GateFalling || this.State == SiegeTower.GateState.GateFallingWallDestroyed)
							{
								Agent userAgent = standingPoint.UserAgent;
								isDeactivatedSynched = (userAgent != null && userAgent.IsPlayerControlled);
							}
							else
							{
								isDeactivatedSynched = false;
							}
						}
						else
						{
							isDeactivatedSynched = true;
						}
						usableMissionObject.SetIsDeactivatedSynched(isDeactivatedSynched);
					}
				}
			}
			if (!GameNetwork.IsClientOrReplay && this.MovementComponent.HasArrivedAtTarget && !this.HasArrivedAtTarget)
			{
				this.HasArrivedAtTarget = true;
				this.ActiveWaitStandingPoint = base.WaitStandingPoints[1];
			}
			if (this.HasArrivedAtTarget)
			{
				switch (this.State)
				{
				case SiegeTower.GateState.Closed:
					if (!GameNetwork.IsClientOrReplay && base.UserCountNotInStruckAction > 0)
					{
						this.State = SiegeTower.GateState.GateFalling;
						return;
					}
					break;
				case SiegeTower.GateState.Open:
					break;
				case SiegeTower.GateState.GateFalling:
				{
					MatrixFrame frame = this._gateObject.GameEntity.GetFrame();
					frame.rotation.RotateAboutSide(this._fallAngularSpeed * dt);
					this._gateObject.GameEntity.SetFrame(ref frame, true);
					if (Vec3.DotProduct(frame.rotation.u, this._openStateRotation.f) < 0.025f)
					{
						this.State = SiegeTower.GateState.GateFallingWallDestroyed;
					}
					this._fallAngularSpeed += dt * 2f * MathF.Max(0.3f, 1f - frame.rotation.u.z);
					return;
				}
				case SiegeTower.GateState.GateFallingWallDestroyed:
				{
					MatrixFrame frame2 = this._gateObject.GameEntity.GetFrame();
					frame2.rotation.RotateAboutSide(this._fallAngularSpeed * dt);
					this._gateObject.GameEntity.SetFrame(ref frame2, true);
					float num = Vec3.DotProduct(frame2.rotation.u, this._openStateRotation.f);
					if (this._fallAngularSpeed > 0f && num < 0.05f)
					{
						frame2.rotation = this._openStateRotation;
						this._gateObject.GameEntity.SetFrame(ref frame2, true);
						this._gateObject.GameEntity.Skeleton.SetAnimationAtChannel(this._gateTrembleAnimationIndex, 0, 1f, -1f, 0f);
						SoundEvent gateOpenSound = this._gateOpenSound;
						if (gateOpenSound != null)
						{
							gateOpenSound.Stop();
						}
						if (!GameNetwork.IsClientOrReplay)
						{
							this.State = SiegeTower.GateState.Open;
						}
					}
					this._fallAngularSpeed += dt * 3f * MathF.Max(0.3f, 1f - frame2.rotation.u.z);
					return;
				}
				default:
					Debug.FailedAssert("Invalid gate state.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\SiegeTower.cs", "OnTick", 960);
					break;
				}
			}
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x000C5DB4 File Offset: 0x000C3FB4
		protected internal override void OnTickParallel(float dt)
		{
			base.OnTickParallel(dt);
			if (!this.CleanState.IsVisibleIncludeParents())
			{
				return;
			}
			this.MovementComponent.TickParallelManually(dt);
			if (this._gateStandingPoint.HasUser)
			{
				Agent userAgent = this._gateStandingPoint.UserAgent;
				if (userAgent.IsInBeingStruckAction)
				{
					userAgent.ClearHandInverseKinematics();
					return;
				}
				Agent userAgent2 = this._gateStandingPoint.UserAgent;
				MatrixFrame globalFrame = this.CleanState.GetGlobalFrame();
				userAgent2.SetHandInverseKinematicsFrameForMissionObjectUsage(this._gateStandingPointLocalIKFrame, globalFrame, 0f);
			}
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x000C5E3C File Offset: 0x000C403C
		protected internal override void OnMissionReset()
		{
			base.OnMissionReset();
			if (!GameNetwork.IsClientOrReplay && this.GetGateNavMeshId() > 0)
			{
				this.CleanState.Scene.SetAbilityOfFacesWithId(this.GetGateNavMeshId(), false);
			}
			this._state = SiegeTower.GateState.Closed;
			this._hasArrivedAtTarget = false;
			MatrixFrame frame = this._gateObject.GameEntity.GetFrame();
			frame.rotation = this._closedStateRotation;
			SynchedMissionObject handleObject = this._handleObject;
			if (handleObject != null)
			{
				handleObject.GameEntity.Skeleton.SetAnimationAtChannel(-1, 0, 1f, -1f, 0f);
			}
			this._gateObject.GameEntity.Skeleton.SetAnimationAtChannel(-1, 0, 1f, -1f, 0f);
			this._gateObject.GameEntity.SetFrame(ref frame, true);
			if (this._destroyedWallEntity != null && this._nonDestroyedWallEntity != null)
			{
				this._nonDestroyedWallEntity.SetVisibilityExcludeParents(false);
				this._destroyedWallEntity.SetVisibilityExcludeParents(true);
			}
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				standingPoint.IsDeactivated = !standingPoint.GameEntity.HasTag("move");
			}
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x000C5FA4 File Offset: 0x000C41A4
		public void OnDestroyed(DestructableComponent destroyedComponent, Agent destroyerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			bool burnAgents = false;
			MissionWeapon missionWeapon = weapon;
			if (missionWeapon.CurrentUsageItem != null)
			{
				missionWeapon = weapon;
				bool flag;
				if (missionWeapon.CurrentUsageItem.WeaponFlags.HasAnyFlag(WeaponFlags.Burning))
				{
					missionWeapon = weapon;
					flag = missionWeapon.CurrentUsageItem.WeaponFlags.HasAnyFlag(WeaponFlags.AffectsArea | WeaponFlags.AffectsAreaBig);
				}
				else
				{
					flag = false;
				}
				burnAgents = flag;
			}
			Mission.Current.KillAgentsOnEntity(destroyedComponent.CurrentState, destroyerAgent, burnAgents);
			foreach (GameEntity gameEntity in this._aiBarriers)
			{
				gameEntity.SetVisibilityExcludeParents(true);
			}
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x000C605C File Offset: 0x000C425C
		public void HighlightPath()
		{
			this.MovementComponent.HighlightPath();
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x000C606C File Offset: 0x000C426C
		public void SwitchGhostEntityMovementMode(bool isGhostEnabled)
		{
			if (isGhostEnabled)
			{
				if (!this._isGhostMovementOn)
				{
					base.RemoveComponent(this.MovementComponent);
					this.GhostEntityMove = true;
					this.MovementComponent.GhostEntitySpeedMultiplier *= 3f;
					this.MovementComponent.SetGhostVisibility(true);
				}
				this._isGhostMovementOn = true;
				return;
			}
			if (this._isGhostMovementOn)
			{
				base.RemoveComponent(this.MovementComponent);
				PathLastNodeFixer component = base.GetComponent<PathLastNodeFixer>();
				base.RemoveComponent(component);
				this.AddRegularMovementComponent();
				this.MovementComponent.SetGhostVisibility(false);
			}
			this._isGhostMovementOn = false;
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x000C6100 File Offset: 0x000C4300
		public MatrixFrame GetInitialFrame()
		{
			SiegeWeaponMovementComponent movementComponent = this.MovementComponent;
			if (movementComponent == null)
			{
				return this.CleanState.GetGlobalFrame();
			}
			return movementComponent.GetInitialFrame();
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x000C612C File Offset: 0x000C432C
		private void OnSiegeTowerGateStateChange()
		{
			switch (this.State)
			{
			case SiegeTower.GateState.Closed:
			{
				SynchedMissionObject handleObject = this._handleObject;
				if (handleObject != null)
				{
					handleObject.GameEntity.Skeleton.SetAnimationAtChannel(this._gateHandleIdleAnimationIndex, 0, 1f, -1f, 0f);
				}
				if (!GameNetwork.IsClientOrReplay && this.GetGateNavMeshId() != 0)
				{
					this.CleanState.Scene.SetAbilityOfFacesWithId(this.GetGateNavMeshId(), false);
					return;
				}
				break;
			}
			case SiegeTower.GateState.Open:
				if (this._gateObject.GameEntity.Skeleton.GetAnimationIndexAtChannel(0) != this._gateHandleIdleAnimationIndex)
				{
					MatrixFrame frame = this._gateObject.GameEntity.GetFrame();
					frame.rotation = this._openStateRotation;
					this._gateObject.GameEntity.SetFrame(ref frame, true);
					this._gateObject.GameEntity.Skeleton.SetAnimationAtChannel(this._gateTrembleAnimationIndex, 0, 1f, -1f, 0f);
					SoundEvent gateOpenSound = this._gateOpenSound;
					if (gateOpenSound != null)
					{
						gateOpenSound.Stop();
					}
					if (!GameNetwork.IsClientOrReplay && this.GetGateNavMeshId() != 0)
					{
						this.CleanState.Scene.SetAbilityOfFacesWithId(this.GetGateNavMeshId(), true);
					}
				}
				if (!GameNetwork.IsClientOrReplay)
				{
					this.CleanState.Scene.SetAbilityOfFacesWithId(this.GetGateNavMeshId(), true);
				}
				foreach (GameEntity gameEntity in this._aiBarriers)
				{
					gameEntity.SetVisibilityExcludeParents(false);
				}
				break;
			case SiegeTower.GateState.GateFalling:
				this._fallAngularSpeed = 0f;
				this._gateOpenSound = SoundEvent.CreateEvent(this._gateOpenSoundIndex, base.Scene);
				this._gateOpenSound.PlayInPosition(this._gateObject.GameEntity.GlobalPosition);
				return;
			case SiegeTower.GateState.GateFallingWallDestroyed:
				if (this._destroyedWallEntity != null && this._nonDestroyedWallEntity != null)
				{
					this._fallAngularSpeed *= 0.1f;
					this._nonDestroyedWallEntity.SetVisibilityExcludeParents(false);
					this._destroyedWallEntity.SetVisibilityExcludeParents(true);
					if (this._battlementDestroyedParticle != null)
					{
						Mission.Current.AddParticleSystemBurstByName(this.BattlementDestroyedParticle, this._battlementDestroyedParticle.GetGlobalFrame(), false);
						return;
					}
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x000C63A4 File Offset: 0x000C45A4
		private void AddRegularMovementComponent()
		{
			this.MovementComponent = new SiegeWeaponMovementComponent
			{
				PathEntityName = this.PathEntity,
				MinSpeed = this.MinSpeed,
				MaxSpeed = this.MaxSpeed,
				MainObject = this,
				WheelDiameter = this.WheelDiameter,
				NavMeshIdToDisableOnDestination = this.NavMeshIdToDisableOnDestination,
				MovementSoundCodeID = SoundEvent.GetEventIdFromString("event:/mission/siege/siegetower/move"),
				GhostEntitySpeedMultiplier = this.GhostEntitySpeedMultiplier
			};
			base.AddComponent(this.MovementComponent);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x000C6428 File Offset: 0x000C4628
		private void SetUpGhostEntity()
		{
			PathLastNodeFixer component = new PathLastNodeFixer
			{
				PathHolder = this
			};
			base.AddComponent(component);
			this.MovementComponent = new SiegeWeaponMovementComponent
			{
				PathEntityName = this.PathEntity,
				MainObject = this,
				GhostEntitySpeedMultiplier = this.GhostEntitySpeedMultiplier
			};
			base.AddComponent(this.MovementComponent);
			this.MovementComponent.SetupGhostEntity();
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x000C648C File Offset: 0x000C468C
		private void UpdateGhostEntity()
		{
			WeakGameEntity firstChildEntityWithTag = this.CleanState.GetFirstChildEntityWithTag("ghost_object");
			if (firstChildEntityWithTag.IsValid && firstChildEntityWithTag.ChildCount > 0)
			{
				this.MovementComponent.GhostEntitySpeedMultiplier = this.GhostEntitySpeedMultiplier;
				WeakGameEntity child = firstChildEntityWithTag.GetChild(0);
				MatrixFrame frame = child.GetFrame();
				child.SetFrame(ref frame, true);
			}
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x000C64EC File Offset: 0x000C46EC
		public void SetSpawnedFromSpawner()
		{
			this._spawnedFromSpawner = true;
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x000C64F8 File Offset: 0x000C46F8
		public override void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			base.OnAfterReadFromNetwork(synchedMissionObjectReadableRecord, allowVisibilityUpdate);
			SiegeTower.SiegeTowerRecord siegeTowerRecord = (SiegeTower.SiegeTowerRecord)synchedMissionObjectReadableRecord.Item2;
			this.HasArrivedAtTarget = siegeTowerRecord.HasArrivedAtTarget;
			this._state = (SiegeTower.GateState)siegeTowerRecord.State;
			this._fallAngularSpeed = siegeTowerRecord.FallAngularSpeed;
			if (this._state == SiegeTower.GateState.Open)
			{
				if (this._destroyedWallEntity != null && this._nonDestroyedWallEntity != null)
				{
					this._nonDestroyedWallEntity.SetVisibilityExcludeParents(false);
					this._destroyedWallEntity.SetVisibilityExcludeParents(true);
				}
				MatrixFrame frame = this._gateObject.GameEntity.GetFrame();
				frame.rotation = this._openStateRotation;
				this._gateObject.GameEntity.SetFrame(ref frame, true);
			}
			float num = siegeTowerRecord.TotalDistanceTraveled;
			num += 0.05f;
			this.MovementComponent.SetTotalDistanceTraveledForPathTracker(num);
			this.MovementComponent.SetTargetFrameForPathTracker();
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x000C65DC File Offset: 0x000C47DC
		public void AssignParametersFromSpawner(string pathEntityName, string targetWallSegment, string sideTag, int soilNavMeshID1, int soilNavMeshID2, int ditchNavMeshID1, int ditchNavMeshID2, int groundToSoilNavMeshID1, int groundToSoilNavMeshID2, int soilGenericNavMeshID, int groundGenericNavMeshID, Mat3 openStateRotation, string barrierTagToRemove)
		{
			this.PathEntity = pathEntityName;
			this._targetWallSegmentTag = targetWallSegment;
			this._sideTag = sideTag;
			this._soilNavMeshID1 = soilNavMeshID1;
			this._soilNavMeshID2 = soilNavMeshID2;
			this._ditchNavMeshID1 = ditchNavMeshID1;
			this._ditchNavMeshID2 = ditchNavMeshID2;
			this._groundToSoilNavMeshID1 = groundToSoilNavMeshID1;
			this._groundToSoilNavMeshID2 = groundToSoilNavMeshID2;
			this._soilGenericNavMeshID = soilGenericNavMeshID;
			this._groundGenericNavMeshID = groundGenericNavMeshID;
			this._openStateRotation = openStateRotation;
			this.BarrierTagToRemove = barrierTagToRemove;
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x000C6650 File Offset: 0x000C4850
		public bool GetNavmeshFaceIds(out List<int> navmeshFaceIds)
		{
			navmeshFaceIds = new List<int>
			{
				this.DynamicNavmeshIdStart + 1,
				this.DynamicNavmeshIdStart + 3,
				this.DynamicNavmeshIdStart + 5,
				this.DynamicNavmeshIdStart + 6,
				this.DynamicNavmeshIdStart + 7
			};
			return true;
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x000C66AC File Offset: 0x000C48AC
		public void OnFormationFrameChanged(Agent agent, bool hasFrame, WorldPosition frame)
		{
			foreach (LadderQueueManager ladderQueueManager in this._queueManagers)
			{
				ladderQueueManager.OnFormationFrameChanged(agent, hasFrame, frame);
			}
		}

		// Token: 0x04001452 RID: 5202
		private const int LeftLadderNavMeshIdLocal = 5;

		// Token: 0x04001453 RID: 5203
		private const int MiddleLadderNavMeshIdLocal = 6;

		// Token: 0x04001454 RID: 5204
		private const int RightLadderNavMeshIdLocal = 7;

		// Token: 0x04001455 RID: 5205
		private const string BreakableWallTag = "breakable_wall";

		// Token: 0x04001456 RID: 5206
		private const string DestroyedWallTag = "destroyed";

		// Token: 0x04001457 RID: 5207
		private const string NonDestroyedWallTag = "non_destroyed";

		// Token: 0x04001458 RID: 5208
		private const string LadderTag = "ladder";

		// Token: 0x04001459 RID: 5209
		private const string BattlementDestroyedParticleTag = "particle_spawnpoint";

		// Token: 0x0400145A RID: 5210
		public string GateTag = "gate";

		// Token: 0x0400145B RID: 5211
		public string GateOpenTag = "gateOpen";

		// Token: 0x0400145C RID: 5212
		public string HandleTag = "handle";

		// Token: 0x0400145D RID: 5213
		public string GateHandleIdleAnimation = "siegetower_handle_idle";

		// Token: 0x0400145E RID: 5214
		private int _gateHandleIdleAnimationIndex = -1;

		// Token: 0x0400145F RID: 5215
		public string GateTrembleAnimation = "siegetower_door_stop";

		// Token: 0x04001460 RID: 5216
		private int _gateTrembleAnimationIndex = -1;

		// Token: 0x04001461 RID: 5217
		public string BattlementDestroyedParticle = "psys_adobe_battlement_destroyed";

		// Token: 0x04001462 RID: 5218
		private string _targetWallSegmentTag;

		// Token: 0x04001463 RID: 5219
		public bool GhostEntityMove = true;

		// Token: 0x04001464 RID: 5220
		public float GhostEntitySpeedMultiplier = 1f;

		// Token: 0x04001465 RID: 5221
		private string _sideTag;

		// Token: 0x04001466 RID: 5222
		private bool _hasLadders;

		// Token: 0x04001467 RID: 5223
		public float WheelDiameter = 1.3f;

		// Token: 0x04001468 RID: 5224
		public float MinSpeed = 0.5f;

		// Token: 0x04001469 RID: 5225
		public float MaxSpeed = 1f;

		// Token: 0x0400146A RID: 5226
		public int GateNavMeshId;

		// Token: 0x0400146B RID: 5227
		public int NavMeshIdToDisableOnDestination = -1;

		// Token: 0x0400146C RID: 5228
		private int _soilNavMeshID1;

		// Token: 0x0400146D RID: 5229
		private int _soilNavMeshID2;

		// Token: 0x0400146E RID: 5230
		private int _ditchNavMeshID1;

		// Token: 0x0400146F RID: 5231
		private int _ditchNavMeshID2;

		// Token: 0x04001470 RID: 5232
		private int _groundToSoilNavMeshID1;

		// Token: 0x04001471 RID: 5233
		private int _groundToSoilNavMeshID2;

		// Token: 0x04001472 RID: 5234
		private int _soilGenericNavMeshID;

		// Token: 0x04001473 RID: 5235
		private int _groundGenericNavMeshID;

		// Token: 0x04001474 RID: 5236
		public string BarrierTagToRemove = "barrier";

		// Token: 0x04001475 RID: 5237
		private List<GameEntity> _aiBarriers;

		// Token: 0x04001476 RID: 5238
		private bool _isGhostMovementOn;

		// Token: 0x04001477 RID: 5239
		private bool _hasArrivedAtTarget;

		// Token: 0x04001478 RID: 5240
		private SiegeTower.GateState _state;

		// Token: 0x04001479 RID: 5241
		private SynchedMissionObject _gateObject;

		// Token: 0x0400147A RID: 5242
		private SynchedMissionObject _handleObject;

		// Token: 0x0400147B RID: 5243
		private SoundEvent _gateOpenSound;

		// Token: 0x0400147C RID: 5244
		private int _gateOpenSoundIndex = -1;

		// Token: 0x0400147D RID: 5245
		private Mat3 _openStateRotation;

		// Token: 0x0400147E RID: 5246
		private Mat3 _closedStateRotation;

		// Token: 0x0400147F RID: 5247
		private float _fallAngularSpeed;

		// Token: 0x04001480 RID: 5248
		private GameEntity _cleanState;

		// Token: 0x04001481 RID: 5249
		private GameEntity _destroyedWallEntity;

		// Token: 0x04001482 RID: 5250
		private GameEntity _nonDestroyedWallEntity;

		// Token: 0x04001483 RID: 5251
		private GameEntity _battlementDestroyedParticle;

		// Token: 0x04001484 RID: 5252
		private StandingPoint _gateStandingPoint;

		// Token: 0x04001485 RID: 5253
		private MatrixFrame _gateStandingPointLocalIKFrame;

		// Token: 0x04001486 RID: 5254
		private SynchedMissionObject _ditchFillDebris;

		// Token: 0x04001487 RID: 5255
		private List<LadderQueueManager> _queueManagers;

		// Token: 0x04001488 RID: 5256
		private WallSegment _targetWallSegment;

		// Token: 0x04001489 RID: 5257
		private List<SiegeLadder> _sameSideSiegeLadders;

		// Token: 0x02000635 RID: 1589
		[DefineSynchedMissionObjectType(typeof(SiegeTower))]
		public struct SiegeTowerRecord : ISynchedMissionObjectReadableRecord
		{
			// Token: 0x17000AD2 RID: 2770
			// (get) Token: 0x0600408A RID: 16522 RVA: 0x000FAC13 File Offset: 0x000F8E13
			// (set) Token: 0x0600408B RID: 16523 RVA: 0x000FAC1B File Offset: 0x000F8E1B
			public bool HasArrivedAtTarget { get; private set; }

			// Token: 0x17000AD3 RID: 2771
			// (get) Token: 0x0600408C RID: 16524 RVA: 0x000FAC24 File Offset: 0x000F8E24
			// (set) Token: 0x0600408D RID: 16525 RVA: 0x000FAC2C File Offset: 0x000F8E2C
			public int State { get; private set; }

			// Token: 0x17000AD4 RID: 2772
			// (get) Token: 0x0600408E RID: 16526 RVA: 0x000FAC35 File Offset: 0x000F8E35
			// (set) Token: 0x0600408F RID: 16527 RVA: 0x000FAC3D File Offset: 0x000F8E3D
			public float FallAngularSpeed { get; private set; }

			// Token: 0x17000AD5 RID: 2773
			// (get) Token: 0x06004090 RID: 16528 RVA: 0x000FAC46 File Offset: 0x000F8E46
			// (set) Token: 0x06004091 RID: 16529 RVA: 0x000FAC4E File Offset: 0x000F8E4E
			public float TotalDistanceTraveled { get; private set; }

			// Token: 0x06004092 RID: 16530 RVA: 0x000FAC58 File Offset: 0x000F8E58
			public bool ReadFromNetwork(ref bool bufferReadValid)
			{
				this.HasArrivedAtTarget = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				this.State = GameNetworkMessage.ReadIntFromPacket(CompressionMission.SiegeTowerGateStateCompressionInfo, ref bufferReadValid);
				this.FallAngularSpeed = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.SiegeMachineComponentAngularSpeedCompressionInfo, ref bufferReadValid);
				this.TotalDistanceTraveled = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.PositionCompressionInfo, ref bufferReadValid);
				return bufferReadValid;
			}
		}

		// Token: 0x02000636 RID: 1590
		public enum GateState
		{
			// Token: 0x04002110 RID: 8464
			Closed,
			// Token: 0x04002111 RID: 8465
			Open,
			// Token: 0x04002112 RID: 8466
			GateFalling,
			// Token: 0x04002113 RID: 8467
			GateFallingWallDestroyed,
			// Token: 0x04002114 RID: 8468
			NumberOfStates
		}
	}
}
