using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000380 RID: 896
	public abstract class UsableMachine : SynchedMissionObject, IFocusable, IOrderable, IDetachment
	{
		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06003331 RID: 13105 RVA: 0x000D3138 File Offset: 0x000D1338
		// (set) Token: 0x06003332 RID: 13106 RVA: 0x000D3140 File Offset: 0x000D1340
		public MBList<StandingPoint> StandingPoints { get; private set; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06003333 RID: 13107 RVA: 0x000D3149 File Offset: 0x000D1349
		// (set) Token: 0x06003334 RID: 13108 RVA: 0x000D3151 File Offset: 0x000D1351
		public StandingPoint PilotStandingPoint { get; private set; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x000D315A File Offset: 0x000D135A
		// (set) Token: 0x06003336 RID: 13110 RVA: 0x000D3162 File Offset: 0x000D1362
		public int PilotStandingPointSlotIndex { get; private set; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06003337 RID: 13111 RVA: 0x000D316B File Offset: 0x000D136B
		// (set) Token: 0x06003338 RID: 13112 RVA: 0x000D3173 File Offset: 0x000D1373
		protected internal List<StandingPoint> AmmoPickUpPoints { get; private set; }

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06003339 RID: 13113 RVA: 0x000D317C File Offset: 0x000D137C
		// (set) Token: 0x0600333A RID: 13114 RVA: 0x000D3184 File Offset: 0x000D1384
		private protected List<GameEntity> WaitStandingPoints { protected get; private set; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x0600333B RID: 13115 RVA: 0x000D318D File Offset: 0x000D138D
		// (set) Token: 0x0600333C RID: 13116 RVA: 0x000D3195 File Offset: 0x000D1395
		public DestructableComponent DestructionComponent { get; private set; }

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x0600333D RID: 13117 RVA: 0x000D319E File Offset: 0x000D139E
		public bool IsDestructible
		{
			get
			{
				return this.DestructionComponent != null;
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x0600333E RID: 13118 RVA: 0x000D31A9 File Offset: 0x000D13A9
		public bool IsDestroyed
		{
			get
			{
				return this.DestructionComponent != null && this.DestructionComponent.IsDestroyed;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600333F RID: 13119 RVA: 0x000D31C0 File Offset: 0x000D13C0
		// (set) Token: 0x06003340 RID: 13120 RVA: 0x000D31C8 File Offset: 0x000D13C8
		private protected bool IsDetachmentRecentlyEvaluated { protected get; private set; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06003341 RID: 13121 RVA: 0x000D31D1 File Offset: 0x000D13D1
		public Agent PilotAgent
		{
			get
			{
				StandingPoint pilotStandingPoint = this.PilotStandingPoint;
				if (pilotStandingPoint == null)
				{
					return null;
				}
				return pilotStandingPoint.UserAgent;
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06003342 RID: 13122 RVA: 0x000D31E4 File Offset: 0x000D13E4
		public bool IsLoose
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06003343 RID: 13123 RVA: 0x000D31E8 File Offset: 0x000D13E8
		public virtual float SinkingReferenceOffset
		{
			get
			{
				return base.GameEntity.GetGlobalScale().z * 0.5f;
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06003344 RID: 13124 RVA: 0x000D320E File Offset: 0x000D140E
		public UsableMachineAIBase Ai
		{
			get
			{
				if (this._ai == null)
				{
					this._ai = this.CreateAIBehaviorObject();
				}
				return this._ai;
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06003345 RID: 13125 RVA: 0x000D322A File Offset: 0x000D142A
		public virtual FocusableObjectType FocusableObjectType
		{
			get
			{
				return FocusableObjectType.Item;
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06003346 RID: 13126 RVA: 0x000D322D File Offset: 0x000D142D
		public virtual bool IsFocusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06003347 RID: 13127 RVA: 0x000D3230 File Offset: 0x000D1430
		// (set) Token: 0x06003348 RID: 13128 RVA: 0x000D3238 File Offset: 0x000D1438
		public StandingPoint CurrentlyUsedAmmoPickUpPoint
		{
			get
			{
				return this._currentlyUsedAmmoPickUpPoint;
			}
			set
			{
				this._currentlyUsedAmmoPickUpPoint = value;
				base.SetScriptComponentToTick(this.GetTickRequirement());
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x000D324D File Offset: 0x000D144D
		public bool HasAIPickingUpAmmo
		{
			get
			{
				return this.CurrentlyUsedAmmoPickUpPoint != null;
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x0600334A RID: 13130 RVA: 0x000D3258 File Offset: 0x000D1458
		// (set) Token: 0x0600334B RID: 13131 RVA: 0x000D3260 File Offset: 0x000D1460
		public bool IsDisabledForAI { get; protected set; }

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x0600334C RID: 13132 RVA: 0x000D3269 File Offset: 0x000D1469
		public MBReadOnlyList<Formation> UserFormations
		{
			get
			{
				return this._userFormations;
			}
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x000D3274 File Offset: 0x000D1474
		protected UsableMachine()
		{
			this._components = new List<UsableMissionObjectComponent>();
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x000D32CC File Offset: 0x000D14CC
		public void AddComponent(UsableMissionObjectComponent component)
		{
			this._components.Add(component);
			component.OnAdded(base.Scene);
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x000D32F2 File Offset: 0x000D14F2
		public void RemoveComponent(UsableMissionObjectComponent component)
		{
			component.OnRemoved();
			this._components.Remove(component);
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x000D3314 File Offset: 0x000D1514
		public T GetComponent<T>() where T : UsableMissionObjectComponent
		{
			using (List<UsableMissionObjectComponent>.Enumerator enumerator = this._components.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					T result;
					if ((result = (enumerator.Current as T)) != null)
					{
						return result;
					}
				}
			}
			return default(T);
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x000D3384 File Offset: 0x000D1584
		public virtual OrderType GetOrder(BattleSideEnum side)
		{
			return OrderType.Use;
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x000D3388 File Offset: 0x000D1588
		public virtual UsableMachineAIBase CreateAIBehaviorObject()
		{
			return null;
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x000D338C File Offset: 0x000D158C
		public WeakGameEntity GetValidVacantReachableStandingPointForAgent(Agent agent)
		{
			float num = float.MaxValue;
			StandingPoint standingPoint = null;
			foreach (StandingPoint standingPoint2 in this.StandingPoints)
			{
				if (!standingPoint2.IsDisabledForAgent(agent) && (!standingPoint2.HasUser || standingPoint2.HasAIUser))
				{
					WorldFrame userFrameForAgent = standingPoint2.GetUserFrameForAgent(agent);
					float num2 = userFrameForAgent.Origin.AsVec2.DistanceSquared(agent.Position.AsVec2);
					float z;
					if (standingPoint2.UseOwnPositionInsteadOfWorldPosition)
					{
						z = standingPoint2.GameEntity.GlobalPosition.z;
					}
					else
					{
						userFrameForAgent = standingPoint2.GetUserFrameForAgent(agent);
						z = userFrameForAgent.Origin.GetGroundVec3().z;
					}
					float num3 = z;
					if (agent.CanReachAndUseObject(standingPoint2, num2) && num2 < num && MathF.Abs(num3 - agent.Position.z) < 1.5f)
					{
						num = num2;
						standingPoint = standingPoint2;
					}
				}
			}
			if (standingPoint == null)
			{
				return WeakGameEntity.Invalid;
			}
			return standingPoint.GameEntity;
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x000D34AC File Offset: 0x000D16AC
		public void SetAI(UsableMachineAIBase ai)
		{
			this._ai = ai;
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x000D34B8 File Offset: 0x000D16B8
		public WeakGameEntity GetValidStandingPointForAgentWithoutDistanceCheck(Agent agent)
		{
			float num = float.MaxValue;
			StandingPoint standingPoint = null;
			foreach (StandingPoint standingPoint2 in this.StandingPoints)
			{
				if (!standingPoint2.IsDisabledForAgent(agent) && (!standingPoint2.HasUser || standingPoint2.HasAIUser))
				{
					WorldFrame userFrameForAgent = standingPoint2.GetUserFrameForAgent(agent);
					float num2 = userFrameForAgent.Origin.AsVec2.DistanceSquared(agent.Position.AsVec2);
					if (num2 < num)
					{
						userFrameForAgent = standingPoint2.GetUserFrameForAgent(agent);
						if (MathF.Abs(userFrameForAgent.Origin.GetGroundVec3().z - agent.Position.z) < 1.5f)
						{
							num = num2;
							standingPoint = standingPoint2;
						}
					}
				}
			}
			if (standingPoint == null)
			{
				return WeakGameEntity.Invalid;
			}
			return standingPoint.GameEntity;
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x000D35A8 File Offset: 0x000D17A8
		public StandingPoint GetVacantStandingPointForAI(Agent agent)
		{
			if (this.PilotStandingPoint != null && !this.PilotStandingPoint.IsDisabledForAgent(agent) && !this.AmmoPickUpPoints.Contains(this.PilotStandingPoint))
			{
				return this.PilotStandingPoint;
			}
			float num = 100000000f;
			StandingPoint result = null;
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				bool flag = true;
				if (this.AmmoPickUpPoints.Contains(standingPoint))
				{
					foreach (StandingPoint standingPoint2 in this.StandingPoints)
					{
						if (standingPoint2 is StandingPointWithWeaponRequirement && !this.AmmoPickUpPoints.Contains(standingPoint2) && (standingPoint2.IsDeactivated || standingPoint2.HasUser || standingPoint2.HasAIMovingTo))
						{
							flag = false;
							break;
						}
					}
				}
				if (flag && !standingPoint.IsDisabledForAgent(agent))
				{
					float num2 = (agent.Position - standingPoint.GetUserFrameForAgent(agent).Origin.GetGroundVec3()).LengthSquared;
					if (!standingPoint.IsDisabledForPlayers)
					{
						num2 -= 100000f;
					}
					if (num2 < num)
					{
						num = num2;
						result = standingPoint;
					}
				}
			}
			return result;
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x000D3710 File Offset: 0x000D1910
		public StandingPoint GetTargetStandingPointOfAIAgent(Agent agent)
		{
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				if (standingPoint.IsAIMovingTo(agent))
				{
					return standingPoint;
				}
			}
			return null;
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x000D376C File Offset: 0x000D196C
		public override void OnMissionEnded()
		{
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				Agent userAgent = standingPoint.UserAgent;
				if (userAgent != null)
				{
					userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				standingPoint.IsDeactivated = true;
			}
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x000D37D0 File Offset: 0x000D19D0
		public override void SetVisibleSynched(bool value, bool forceChildrenVisible = false)
		{
			base.SetVisibleSynched(value, forceChildrenVisible);
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x000D37DC File Offset: 0x000D19DC
		public override void SetPhysicsStateSynched(bool value, bool setChildren = true)
		{
			base.SetPhysicsStateSynched(value, setChildren);
			this.SetAbilityOfFaces(value);
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				standingPoint.OnParentMachinePhysicsStateChanged();
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x0600335B RID: 13147 RVA: 0x000D383C File Offset: 0x000D1A3C
		public int UserCountNotInStruckAction
		{
			get
			{
				int num = 0;
				foreach (StandingPoint standingPoint in this.StandingPoints)
				{
					if (standingPoint.HasUser && !standingPoint.UserAgent.IsInBeingStruckAction)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x000D38A4 File Offset: 0x000D1AA4
		public int UserCountIncludingInStruckAction
		{
			get
			{
				int num = 0;
				using (List<StandingPoint>.Enumerator enumerator = this.StandingPoints.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasUser)
						{
							num++;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600335D RID: 13149 RVA: 0x000D3900 File Offset: 0x000D1B00
		public virtual int MaxUserCount
		{
			get
			{
				return this.StandingPoints.Count;
			}
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x000D390D File Offset: 0x000D1B0D
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this.CollectAndSetStandingPoints();
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x000D391C File Offset: 0x000D1B1C
		protected internal override void OnInit()
		{
			base.OnInit();
			this.IsDisabledForAttackerAIDueToEnemyInRange = new QueryData<bool>(delegate()
			{
				bool result = false;
				if (this.EnemyRangeToStopUsing > 0f && base.GameEntity != null)
				{
					ref MatrixFrame ptr = ref base.GameEntity.GetGlobalFrame();
					Vec3 vec = new Vec3(this.MachinePositionOffsetToStopUsingLocal, 0f, -1f);
					Vec3 v = ptr.rotation.TransformToParent(vec);
					Vec3 vec2 = base.GameEntity.GlobalPosition + v;
					Agent closestEnemyAgent = Mission.Current.GetClosestEnemyAgent(Mission.Current.Teams.Attacker, vec2, this.EnemyRangeToStopUsing);
					result = (closestEnemyAgent != null && closestEnemyAgent.Position.z > vec2.z - 2f && closestEnemyAgent.Position.z < vec2.z + 4f);
				}
				return result;
			}, 1f);
			this.IsDisabledForDefenderAIDueToEnemyInRange = new QueryData<bool>(delegate()
			{
				bool result = false;
				if (this.EnemyRangeToStopUsing > 0f && base.GameEntity != null)
				{
					ref MatrixFrame ptr = ref base.GameEntity.GetGlobalFrame();
					Vec3 vec = new Vec3(this.MachinePositionOffsetToStopUsingLocal, 0f, -1f);
					Vec3 v = ptr.rotation.TransformToParent(vec);
					Vec3 vec2 = base.GameEntity.GlobalPosition + v;
					Agent closestEnemyAgent = Mission.Current.GetClosestEnemyAgent(Mission.Current.Teams.Defender, vec2, this.EnemyRangeToStopUsing);
					result = (closestEnemyAgent != null && closestEnemyAgent.Position.z > vec2.z - 2f && closestEnemyAgent.Position.z < vec2.z + 4f);
				}
				return result;
			}, 1f);
			this.CollectAndSetStandingPoints();
			this.AmmoPickUpPoints = new List<StandingPoint>();
			this.DestructionComponent = base.GameEntity.GetFirstScriptOfType<DestructableComponent>();
			this.PilotStandingPoint = null;
			for (int i = 0; i < this.StandingPoints.Count; i++)
			{
				StandingPoint standingPoint = this.StandingPoints[i];
				if (standingPoint.GameEntity.HasTag(this.PilotStandingPointTag))
				{
					this.PilotStandingPoint = standingPoint;
					this.PilotStandingPointSlotIndex = i;
				}
				if (standingPoint.GameEntity.HasTag(this.AmmoPickUpTag))
				{
					this.AmmoPickUpPoints.Add(standingPoint);
				}
				standingPoint.InitializeDefendingAgents();
			}
			this.WaitStandingPoints = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity).CollectChildrenEntitiesWithTag(this.WaitStandingPointTag);
			if (this.WaitStandingPoints.Count > 0)
			{
				this.ActiveWaitStandingPoint = this.WaitStandingPoints[0];
			}
			this._userFormations = new MBList<Formation>();
			this.UsableStandingPoints = new List<ValueTuple<int, StandingPoint>>();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x000D3A60 File Offset: 0x000D1C60
		private void CollectAndSetStandingPoints()
		{
			if (base.GameEntity.Parent.IsValid && base.GameEntity.Parent.HasTag("machine_parent"))
			{
				this.StandingPoints = base.GameEntity.Parent.CollectScriptComponentsIncludingChildrenRecursive<StandingPoint>();
				return;
			}
			this.StandingPoints = base.GameEntity.CollectScriptComponentsIncludingChildrenRecursive<StandingPoint>();
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x000D3AD0 File Offset: 0x000D1CD0
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			bool flag = false;
			using (List<UsableMissionObjectComponent>.Enumerator enumerator = this._components.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsOnTickRequired())
					{
						flag = true;
						break;
					}
				}
			}
			if (base.GameEntity.IsVisibleIncludeParents() && (flag || (!GameNetwork.IsClientOrReplay && this.HasAIPickingUpAmmo) || base.GameEntity.BodyFlag.HasAnyFlag(BodyFlags.Sinking)))
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick;
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x000D3B74 File Offset: 0x000D1D74
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this.MakeVisibilityCheck && !base.GameEntity.IsVisibleIncludeParents())
			{
				return;
			}
			if (base.GameEntity.BodyFlag.HasAnyFlag(BodyFlags.Sinking) && base.GameEntity.GetGlobalFrame().origin.z + this.SinkingReferenceOffset < base.Scene.GetWaterLevelAtPosition(base.GameEntity.GetFrame().origin.AsVec2, !GameNetwork.IsMultiplayer, false))
			{
				this.Disable();
			}
			if (!GameNetwork.IsClientOrReplay && this.HasAIPickingUpAmmo && !this.CurrentlyUsedAmmoPickUpPoint.HasAIMovingTo && !this.CurrentlyUsedAmmoPickUpPoint.HasAIUser)
			{
				this.CurrentlyUsedAmmoPickUpPoint = null;
			}
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnTick(dt);
			}
			bool isClientOrReplay = GameNetwork.IsClientOrReplay;
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x000D3C8C File Offset: 0x000D1E8C
		private static string DebugGetMemberNameOf<T>(object instance, T sp) where T : class
		{
			Type type = instance.GetType();
			foreach (PropertyInfo propertyInfo in type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (!(propertyInfo.GetMethod == null))
				{
					if (propertyInfo.GetValue(instance) == sp)
					{
						return propertyInfo.Name;
					}
					IReadOnlyList<StandingPoint> readOnlyList;
					if (propertyInfo.GetType().IsGenericType && (propertyInfo.GetType().GetGenericTypeDefinition() == typeof(List<>) || propertyInfo.GetType().GetGenericTypeDefinition() == typeof(MBList<>) || propertyInfo.GetType().GetGenericTypeDefinition() == typeof(MBReadOnlyList<>)) && (readOnlyList = (propertyInfo.GetValue(instance) as IReadOnlyList<StandingPoint>)) != null)
					{
						for (int j = 0; j < readOnlyList.Count; j++)
						{
							StandingPoint standingPoint = readOnlyList[j];
							if (sp == standingPoint)
							{
								return string.Concat(new object[]
								{
									propertyInfo.Name,
									"[",
									j,
									"]"
								});
							}
						}
					}
				}
			}
			foreach (FieldInfo fieldInfo in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (fieldInfo.GetValue(instance) == sp)
				{
					return fieldInfo.Name;
				}
				IReadOnlyList<StandingPoint> readOnlyList2;
				if (fieldInfo.FieldType.IsGenericType && (fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(List<>) || fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(MBList<>) || fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(MBReadOnlyList<>)) && (readOnlyList2 = (fieldInfo.GetValue(instance) as IReadOnlyList<StandingPoint>)) != null)
				{
					for (int k = 0; k < readOnlyList2.Count; k++)
					{
						StandingPoint standingPoint2 = readOnlyList2[k];
						if (sp == standingPoint2)
						{
							return string.Concat(new object[]
							{
								fieldInfo.Name,
								"[",
								k,
								"]"
							});
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x000D3ECC File Offset: 0x000D20CC
		[Conditional("_RGL_KEEP_ASSERTS")]
		protected virtual void DebugTick(float dt)
		{
			if (MBDebug.IsDisplayingHighLevelAI)
			{
				foreach (StandingPoint standingPoint in this.StandingPoints)
				{
					Vec3 globalPosition = standingPoint.GameEntity.GlobalPosition;
					Vec3.One / 3f;
					bool isDeactivated = standingPoint.IsDeactivated;
				}
			}
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x000D3F44 File Offset: 0x000D2144
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnEditorTick(dt);
			}
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x000D3F9C File Offset: 0x000D219C
		protected internal override void OnEditorValidate()
		{
			base.OnEditorValidate();
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnEditorValidate();
			}
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x000D3FF4 File Offset: 0x000D21F4
		public virtual void OnFocusGain(Agent userAgent)
		{
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnFocusGain(userAgent);
			}
		}

		// Token: 0x06003368 RID: 13160 RVA: 0x000D4048 File Offset: 0x000D2248
		public virtual void OnFocusLose(Agent userAgent)
		{
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnFocusLose(userAgent);
			}
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x000D409C File Offset: 0x000D229C
		public virtual void OnPilotAssignedDuringSpawn()
		{
			Debug.FailedAssert("This method must have been overridden", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Usables\\UsableMachine.cs", "OnPilotAssignedDuringSpawn", 615);
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x000D40B7 File Offset: 0x000D22B7
		public virtual TextObject GetInfoTextForBeingNotInteractable(Agent userAgent)
		{
			return null;
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x000D40BA File Offset: 0x000D22BA
		public virtual bool HasWaitFrame
		{
			get
			{
				return this.ActiveWaitStandingPoint != null;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x0600336C RID: 13164 RVA: 0x000D40C8 File Offset: 0x000D22C8
		public MatrixFrame WaitFrame
		{
			get
			{
				if (this.ActiveWaitStandingPoint != null)
				{
					return this.ActiveWaitStandingPoint.GetGlobalFrame();
				}
				return MatrixFrame.Identity;
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x0600336D RID: 13165 RVA: 0x000D40E9 File Offset: 0x000D22E9
		public GameEntity WaitEntity
		{
			get
			{
				return this.ActiveWaitStandingPoint;
			}
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x000D40F4 File Offset: 0x000D22F4
		protected internal override void OnMissionReset()
		{
			base.OnMissionReset();
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnMissionReset();
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x000D414C File Offset: 0x000D234C
		public virtual bool IsDeactivated
		{
			get
			{
				return this._isMachineDeactivated || this.IsDestroyed;
			}
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x000D4160 File Offset: 0x000D2360
		public void Deactivate()
		{
			this._isMachineDeactivated = true;
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				standingPoint.IsDeactivated = true;
			}
		}

		// Token: 0x06003371 RID: 13169 RVA: 0x000D41B8 File Offset: 0x000D23B8
		public void Activate()
		{
			this._isMachineDeactivated = false;
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				standingPoint.IsDeactivated = false;
			}
		}

		// Token: 0x06003372 RID: 13170 RVA: 0x000D4210 File Offset: 0x000D2410
		public virtual bool IsDisabledForBattleSide(BattleSideEnum sideEnum)
		{
			return this.IsDeactivated;
		}

		// Token: 0x06003373 RID: 13171 RVA: 0x000D4218 File Offset: 0x000D2418
		public virtual bool IsDisabledForBattleSideAI(BattleSideEnum sideEnum)
		{
			return base.IsDisabled || this.IsDisabledForAI || this.IsDeactivated || (this.EnemyRangeToStopUsing > 0f && sideEnum != BattleSideEnum.None && this.IsDisabledDueToEnemyInRange(sideEnum));
		}

		// Token: 0x06003374 RID: 13172 RVA: 0x000D4250 File Offset: 0x000D2450
		public virtual bool ShouldAutoLeaveDetachmentWhenDisabled(BattleSideEnum sideEnum)
		{
			return true;
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x000D4253 File Offset: 0x000D2453
		protected bool IsDisabledDueToEnemyInRange(BattleSideEnum sideEnum)
		{
			if (sideEnum == BattleSideEnum.Attacker)
			{
				return this.IsDisabledForAttackerAIDueToEnemyInRange.Value;
			}
			return this.IsDisabledForDefenderAIDueToEnemyInRange.Value;
		}

		// Token: 0x06003376 RID: 13174 RVA: 0x000D4270 File Offset: 0x000D2470
		public virtual bool AutoAttachUserToFormation(BattleSideEnum sideEnum)
		{
			return true;
		}

		// Token: 0x06003377 RID: 13175 RVA: 0x000D4273 File Offset: 0x000D2473
		public virtual bool HasToBeDefendedByUser(BattleSideEnum sideEnum)
		{
			return false;
		}

		// Token: 0x06003378 RID: 13176 RVA: 0x000D4278 File Offset: 0x000D2478
		public virtual void Disable()
		{
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				if (standingPoint.HasUser)
				{
					standingPoint.UserAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				if (standingPoint.HasAIMovingTo)
				{
					standingPoint.MovingAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
			}
			foreach (Team team in from t in Mission.Current.Teams
			where t.DetachmentManager.ContainsDetachment(this)
			select t)
			{
				team.DetachmentManager.DestroyDetachment(this);
			}
			foreach (StandingPoint standingPoint2 in this.StandingPoints)
			{
				if (!standingPoint2.GameEntity.HasTag(this.AmmoPickUpTag))
				{
					if (standingPoint2.HasUser)
					{
						standingPoint2.UserAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					standingPoint2.SetIsDeactivatedSynched(true);
				}
			}
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnMissionObjectDisabled();
			}
			if (this.ShouldDisableTickIfMachineDisabled())
			{
				base.SetScriptComponentToTick(ScriptComponentBehavior.TickRequirement.None);
			}
			base.SetDisabled(false);
		}

		// Token: 0x06003379 RID: 13177 RVA: 0x000D4408 File Offset: 0x000D2608
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				usableMissionObjectComponent.OnRemoved();
			}
		}

		// Token: 0x0600337A RID: 13178 RVA: 0x000D4460 File Offset: 0x000D2660
		public override string ToString()
		{
			string text = base.GetType() + " with Components:";
			foreach (UsableMissionObjectComponent usableMissionObjectComponent in this._components)
			{
				text = string.Concat(new object[]
				{
					text,
					"[",
					usableMissionObjectComponent,
					"]"
				});
			}
			return text;
		}

		// Token: 0x0600337B RID: 13179
		public abstract TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject);

		// Token: 0x0600337C RID: 13180 RVA: 0x000D44E4 File Offset: 0x000D26E4
		public virtual StandingPoint GetBestPointAlternativeTo(StandingPoint standingPoint, Agent agent)
		{
			return standingPoint;
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x000D44E8 File Offset: 0x000D26E8
		public virtual bool IsInRangeToCheckAlternativePoints(Agent agent)
		{
			float num = (this.StandingPoints.Count > 0) ? (agent.GetInteractionDistanceToUsable(this.StandingPoints[0]) + 1f) : 2f;
			return base.GameEntity.GlobalPosition.DistanceSquared(agent.Position) < num * num;
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x000D4544 File Offset: 0x000D2744
		void IDetachment.OnFormationLeave(Formation formation)
		{
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				Agent userAgent = standingPoint.UserAgent;
				if (userAgent != null && userAgent.Formation == formation && userAgent.IsAIControlled)
				{
					this.OnFormationLeaveHelper(formation, userAgent);
				}
				Agent movingAgent = standingPoint.MovingAgent;
				if (movingAgent != null && movingAgent.Formation == formation)
				{
					this.OnFormationLeaveHelper(formation, movingAgent);
				}
				for (int i = standingPoint.GetDefendingAgentCount() - 1; i >= 0; i--)
				{
					Agent agent = standingPoint.DefendingAgents[i];
					if (agent.Formation == formation)
					{
						this.OnFormationLeaveHelper(formation, agent);
					}
				}
			}
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x000D460C File Offset: 0x000D280C
		private void OnFormationLeaveHelper(Formation formation, Agent agent)
		{
			((IDetachment)this).RemoveAgent(agent);
			formation.AttachUnit(agent);
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x000D461C File Offset: 0x000D281C
		bool IDetachment.IsAgentUsingOrInterested(Agent agent)
		{
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				if (agent.CurrentlyUsedGameObject == standingPoint || (agent.IsAIControlled && agent.AIInterestedInGameObject(standingPoint)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x000D468C File Offset: 0x000D288C
		protected virtual float GetWeightOfStandingPoint(StandingPoint sp)
		{
			if (!sp.HasAIMovingTo)
			{
				return 0.6f;
			}
			return 0.2f;
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x000D46A1 File Offset: 0x000D28A1
		float IDetachment.GetDetachmentWeight(BattleSideEnum side)
		{
			return this.GetDetachmentWeightAux(side);
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x000D46AC File Offset: 0x000D28AC
		protected virtual float GetDetachmentWeightAux(BattleSideEnum side)
		{
			if (this.IsDisabledForBattleSideAI(side))
			{
				return float.MinValue;
			}
			this.UsableStandingPoints.Clear();
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < this.StandingPoints.Count; i++)
			{
				StandingPoint standingPoint = this.StandingPoints[i];
				if (standingPoint.IsUsableBySide(side))
				{
					if (!standingPoint.HasAIMovingTo)
					{
						if (!flag2)
						{
							this.UsableStandingPoints.Clear();
						}
						flag2 = true;
					}
					else if (flag2 || standingPoint.MovingAgent.Formation.Team.Side != side)
					{
						goto IL_81;
					}
					flag = true;
					this.UsableStandingPoints.Add(new ValueTuple<int, StandingPoint>(i, standingPoint));
				}
				IL_81:;
			}
			this.AreUsableStandingPointsVacant = flag2;
			if (!flag)
			{
				return float.MinValue;
			}
			if (flag2)
			{
				return 1f;
			}
			if (!this.IsDetachmentRecentlyEvaluated)
			{
				return 0.1f;
			}
			return 0.01f;
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x000D4778 File Offset: 0x000D2978
		void IDetachment.GetSlotIndexWeightTuples(List<ValueTuple<int, float>> slotIndexWeightTuples)
		{
			foreach (ValueTuple<int, StandingPoint> valueTuple in this.UsableStandingPoints)
			{
				StandingPoint item = valueTuple.Item2;
				slotIndexWeightTuples.Add(new ValueTuple<int, float>(valueTuple.Item1, this.GetWeightOfStandingPoint(item) * ((!this.AreUsableStandingPointsVacant && item.HasRecentlyBeenRechecked) ? 0.1f : 1f)));
			}
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x000D4800 File Offset: 0x000D2A00
		bool IDetachment.IsSlotAtIndexAvailableForAgent(int slotIndex, Agent agent)
		{
			return agent.CanBeAssignedForScriptedMovement() && !this.StandingPoints[slotIndex].IsDisabledForAgent(agent) && !this.IsAgentOnInconvenientNavmesh(agent, this.StandingPoints[slotIndex]);
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x000D4838 File Offset: 0x000D2A38
		protected virtual bool IsAgentOnInconvenientNavmesh(Agent agent, StandingPoint standingPoint)
		{
			if (Mission.Current.MissionTeamAIType != Mission.MissionTeamAITypeEnum.Siege)
			{
				return false;
			}
			int currentNavigationFaceId = agent.GetCurrentNavigationFaceId();
			TeamAISiegeComponent teamAISiegeComponent;
			if ((teamAISiegeComponent = (agent.Team.TeamAI as TeamAISiegeComponent)) != null)
			{
				if (teamAISiegeComponent is TeamAISiegeAttacker && currentNavigationFaceId % 10 == 1)
				{
					return true;
				}
				if (teamAISiegeComponent is TeamAISiegeDefender && currentNavigationFaceId % 10 != 1)
				{
					return true;
				}
				foreach (int num in teamAISiegeComponent.DifficultNavmeshIDs)
				{
					if (currentNavigationFaceId == num)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x000D48E0 File Offset: 0x000D2AE0
		bool IDetachment.IsAgentEligible(Agent agent)
		{
			return true;
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x000D48E4 File Offset: 0x000D2AE4
		public void AddAgentAtSlotIndex(Agent agent, int slotIndex)
		{
			StandingPoint standingPoint = this.StandingPoints[slotIndex];
			if (standingPoint.HasAIMovingTo)
			{
				Agent movingAgent = standingPoint.MovingAgent;
				if (movingAgent != null)
				{
					((IDetachment)this).RemoveAgent(movingAgent);
					Formation formation = movingAgent.Formation;
					if (formation != null)
					{
						formation.AttachUnit(movingAgent);
					}
				}
			}
			if (standingPoint.HasDefendingAgent)
			{
				for (int i = standingPoint.DefendingAgents.Count - 1; i >= 0; i--)
				{
					Agent agent2 = standingPoint.DefendingAgents[i];
					if (agent2 != null)
					{
						((IDetachment)this).RemoveAgent(agent2);
						Formation formation2 = agent2.Formation;
						if (formation2 != null)
						{
							formation2.AttachUnit(agent2);
						}
					}
				}
			}
			((IDetachment)this).AddAgent(agent, slotIndex, Agent.AIScriptedFrameFlags.None);
			Formation formation3 = agent.Formation;
			if (formation3 != null)
			{
				formation3.DetachUnit(agent, false);
			}
			agent.Detachment = this;
			agent.SetDetachmentWeight(1f);
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x000D49A0 File Offset: 0x000D2BA0
		public void SetIsDisabledForAI(bool isDisabledForAI)
		{
			if (this.IsDisabledForAI != isDisabledForAI)
			{
				this.IsDisabledForAI = isDisabledForAI;
			}
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x000D49B2 File Offset: 0x000D2BB2
		Agent IDetachment.GetMovingAgentAtSlotIndex(int slotIndex)
		{
			return this.StandingPoints[slotIndex].MovingAgent;
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x000D49C5 File Offset: 0x000D2BC5
		bool IDetachment.IsDetachmentRecentlyEvaluated()
		{
			return this.IsDetachmentRecentlyEvaluated;
		}

		// Token: 0x0600338C RID: 13196 RVA: 0x000D49CD File Offset: 0x000D2BCD
		void IDetachment.UnmarkDetachment()
		{
			this.IsDetachmentRecentlyEvaluated = false;
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x000D49D8 File Offset: 0x000D2BD8
		void IDetachment.MarkSlotAtIndex(int slotIndex)
		{
			int count = this.UsableStandingPoints.Count;
			int num = this._reevaluatedCount + 1;
			this._reevaluatedCount = num;
			if (num >= count)
			{
				foreach (ValueTuple<int, StandingPoint> valueTuple in this.UsableStandingPoints)
				{
					valueTuple.Item2.HasRecentlyBeenRechecked = false;
				}
				this.IsDetachmentRecentlyEvaluated = true;
				this._reevaluatedCount = 0;
				return;
			}
			this.StandingPoints[slotIndex].HasRecentlyBeenRechecked = true;
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x000D4A70 File Offset: 0x000D2C70
		float? IDetachment.GetWeightOfNextSlot(BattleSideEnum side)
		{
			if (this.IsDisabledForBattleSideAI(side))
			{
				return null;
			}
			StandingPoint suitableStandingPointFor = this.GetSuitableStandingPointFor(side, null, null, null);
			if (suitableStandingPointFor != null)
			{
				return new float?(this.GetWeightOfStandingPoint(suitableStandingPointFor));
			}
			return null;
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x000D4AB4 File Offset: 0x000D2CB4
		float IDetachment.GetExactCostOfAgentAtSlot(Agent candidate, int slotIndex)
		{
			StandingPoint standingPoint = this.StandingPoints[slotIndex];
			Vec3 globalPosition = standingPoint.GameEntity.GlobalPosition;
			WorldPosition worldPosition = new WorldPosition(candidate.Mission.Scene, globalPosition);
			WorldPosition worldPosition2 = candidate.GetWorldPosition();
			float maxValue;
			if (!standingPoint.Scene.GetPathDistanceBetweenPositions(ref worldPosition, ref worldPosition2, candidate.Monster.BodyCapsuleRadius, out maxValue))
			{
				maxValue = float.MaxValue;
			}
			return maxValue;
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x000D4B1C File Offset: 0x000D2D1C
		List<float> IDetachment.GetTemplateCostsOfAgent(Agent candidate, List<float> oldValue)
		{
			List<float> list = oldValue ?? new List<float>(this.StandingPoints.Count);
			list.Clear();
			for (int i = 0; i < this.StandingPoints.Count; i++)
			{
				list.Add(float.MaxValue);
			}
			foreach (ValueTuple<int, StandingPoint> valueTuple in this.UsableStandingPoints)
			{
				float num = valueTuple.Item2.GameEntity.GlobalPosition.Distance(candidate.Position);
				list[valueTuple.Item1] = num * MissionGameModels.Current.AgentStatCalculateModel.GetDetachmentCostMultiplierOfAgent(candidate, this);
			}
			return list;
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x000D4BEC File Offset: 0x000D2DEC
		float IDetachment.GetTemplateWeightOfAgent(Agent candidate)
		{
			Scene scene = Mission.Current.Scene;
			Vec3 globalPosition = base.GameEntity.GlobalPosition;
			WorldPosition worldPosition = candidate.GetWorldPosition();
			WorldPosition worldPosition2 = new WorldPosition(scene, UIntPtr.Zero, globalPosition, true);
			float maxValue;
			if (!scene.GetPathDistanceBetweenPositions(ref worldPosition2, ref worldPosition, candidate.Monster.BodyCapsuleRadius, out maxValue))
			{
				maxValue = float.MaxValue;
			}
			return maxValue;
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x000D4C4C File Offset: 0x000D2E4C
		float IDetachment.GetWeightOfOccupiedSlot(Agent agent)
		{
			return this.GetWeightOfStandingPoint(this.StandingPoints.FirstOrDefault((StandingPoint sp) => sp.UserAgent == agent || sp.IsAIMovingTo(agent)));
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x000D4C84 File Offset: 0x000D2E84
		WorldFrame? IDetachment.GetAgentFrame(Agent agent)
		{
			return null;
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x000D4C9A File Offset: 0x000D2E9A
		void IDetachment.RemoveAgent(Agent agent)
		{
			agent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.None);
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x000D4CA4 File Offset: 0x000D2EA4
		public int GetNumberOfUsableSlots()
		{
			return this.UsableStandingPoints.Count;
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x000D4CB4 File Offset: 0x000D2EB4
		public bool IsStandingPointAvailableForAgent(Agent agent)
		{
			bool result = false;
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				if (!standingPoint.IsDeactivated && (standingPoint.IsInstantUse || ((!standingPoint.HasUser || standingPoint.UserAgent == agent) && (!standingPoint.HasAIMovingTo || standingPoint.IsAIMovingTo(agent)))) && !standingPoint.IsDisabledForAgent(agent) && !this.IsStandingPointNotUsedOnAccountOfBeingAmmoLoad(standingPoint))
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x000D4D4C File Offset: 0x000D2F4C
		float? IDetachment.GetWeightOfAgentAtNextSlot(List<Agent> candidates, out Agent match)
		{
			BattleSideEnum side = candidates[0].Team.Side;
			StandingPoint suitableStandingPointFor = this.GetSuitableStandingPointFor(side, null, candidates, null);
			if (suitableStandingPointFor == null)
			{
				match = null;
				return null;
			}
			match = UsableMachineAIBase.GetSuitableAgentForStandingPoint(this, suitableStandingPointFor, candidates, new List<Agent>());
			if (match == null)
			{
				return null;
			}
			float? weightOfNextSlot = ((IDetachment)this).GetWeightOfNextSlot(side);
			float num = 1f;
			float? num2 = weightOfNextSlot;
			float num3 = num;
			if (num2 == null)
			{
				return null;
			}
			return new float?(num2.GetValueOrDefault() * num3);
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x000D4DD8 File Offset: 0x000D2FD8
		float? IDetachment.GetWeightOfAgentAtNextSlot(List<ValueTuple<Agent, float>> candidates, out Agent match)
		{
			BattleSideEnum side = candidates[0].Item1.Team.Side;
			StandingPoint suitableStandingPointFor = this.GetSuitableStandingPointFor(side, null, null, candidates);
			if (suitableStandingPointFor == null)
			{
				match = null;
				return null;
			}
			float? weightOfNextSlot = ((IDetachment)this).GetWeightOfNextSlot(side);
			match = UsableMachineAIBase.GetSuitableAgentForStandingPoint(this, suitableStandingPointFor, candidates, new List<Agent>(), weightOfNextSlot.Value);
			if (match == null)
			{
				return null;
			}
			float num = 1f;
			float? num2 = weightOfNextSlot;
			float num3 = num;
			if (num2 == null)
			{
				return null;
			}
			return new float?(num2.GetValueOrDefault() * num3);
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x000D4E70 File Offset: 0x000D3070
		float? IDetachment.GetWeightOfAgentAtOccupiedSlot(Agent detachedAgent, List<Agent> candidates, out Agent match)
		{
			BattleSideEnum side = candidates[0].Team.Side;
			match = null;
			foreach (StandingPoint standingPoint in this.StandingPoints)
			{
				if (standingPoint.IsAIMovingTo(detachedAgent) || standingPoint.UserAgent == detachedAgent)
				{
					match = UsableMachineAIBase.GetSuitableAgentForStandingPoint(this, standingPoint, candidates, new List<Agent>());
					break;
				}
			}
			if (match == null)
			{
				return null;
			}
			float? weightOfNextSlot = ((IDetachment)this).GetWeightOfNextSlot(side);
			float num = 1f;
			if (weightOfNextSlot == null)
			{
				return null;
			}
			return new float?(weightOfNextSlot.GetValueOrDefault() * num * 0.5f);
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x000D4F3C File Offset: 0x000D313C
		void IDetachment.AddAgent(Agent agent, int slotIndex, Agent.AIScriptedFrameFlags customFlags)
		{
			StandingPoint standingPoint = (slotIndex == -1) ? this.GetSuitableStandingPointFor(agent.Team.Side, agent, null, null) : this.StandingPoints[slotIndex];
			if (standingPoint != null)
			{
				if (standingPoint.HasAIMovingTo && !standingPoint.IsInstantUse)
				{
					standingPoint.MovingAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				while (standingPoint.HasDefendingAgent)
				{
					standingPoint.DefendingAgents[0].StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				if (customFlags == Agent.AIScriptedFrameFlags.None)
				{
					customFlags = this.Ai.GetScriptedFrameFlags(agent);
				}
				agent.AIMoveToGameObjectEnable(standingPoint, this, customFlags);
				if (standingPoint.GameEntity.HasTag(this.AmmoPickUpTag))
				{
					this.CurrentlyUsedAmmoPickUpPoint = standingPoint;
					return;
				}
			}
			else
			{
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Usables\\UsableMachine.cs", "AddAgent", 1449);
			}
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x000D4FFE File Offset: 0x000D31FE
		void IDetachment.FormationStartUsing(Formation formation)
		{
			this._userFormations.Add(formation);
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x000D500C File Offset: 0x000D320C
		void IDetachment.FormationStopUsing(Formation formation)
		{
			this._userFormations.Remove(formation);
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x000D501B File Offset: 0x000D321B
		public bool IsUsedByFormation(Formation formation)
		{
			return this._userFormations.Contains(formation);
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x000D5029 File Offset: 0x000D3229
		void IDetachment.ResetEvaluation()
		{
			this._isEvaluated = false;
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x000D5032 File Offset: 0x000D3232
		bool IDetachment.IsEvaluated()
		{
			return this._isEvaluated;
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x000D503A File Offset: 0x000D323A
		void IDetachment.SetAsEvaluated()
		{
			this._isEvaluated = true;
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x000D5043 File Offset: 0x000D3243
		float IDetachment.GetDetachmentWeightFromCache()
		{
			return this._cachedDetachmentWeight;
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x000D504B File Offset: 0x000D324B
		float IDetachment.ComputeAndCacheDetachmentWeight(BattleSideEnum side)
		{
			this._cachedDetachmentWeight = this.GetDetachmentWeightAux(side);
			return this._cachedDetachmentWeight;
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x000D5060 File Offset: 0x000D3260
		protected internal virtual bool IsStandingPointNotUsedOnAccountOfBeingAmmoLoad(StandingPoint standingPoint)
		{
			return this.AmmoPickUpPoints.Contains(standingPoint) && (this.StandingPoints.Any((StandingPoint standingPoint2) => (standingPoint2.IsDeactivated || standingPoint2.HasUser || standingPoint2.HasAIMovingTo) && !standingPoint2.GameEntity.HasTag(this.AmmoPickUpTag) && standingPoint2 is StandingPointWithWeaponRequirement) || this.HasAIPickingUpAmmo);
		}

		// Token: 0x060033A4 RID: 13220 RVA: 0x000D5098 File Offset: 0x000D3298
		protected virtual StandingPoint GetSuitableStandingPointFor(BattleSideEnum side, Agent agent = null, List<Agent> agents = null, List<ValueTuple<Agent, float>> agentValuePairs = null)
		{
			return this.StandingPoints.FirstOrDefault((StandingPoint sp) => !sp.IsDeactivated && (sp.IsInstantUse || (!sp.HasUser && !sp.HasAIMovingTo)) && (agent == null || !sp.IsDisabledForAgent(agent)) && (agents == null || agents.Any((Agent a) => !sp.IsDisabledForAgent(a))) && (agentValuePairs == null || agentValuePairs.Any((ValueTuple<Agent, float> avp) => !sp.IsDisabledForAgent(avp.Item1))) && !this.IsStandingPointNotUsedOnAccountOfBeingAmmoLoad(sp));
		}

		// Token: 0x060033A5 RID: 13221
		public abstract TextObject GetDescriptionText(WeakGameEntity gameEntity);

		// Token: 0x060033A6 RID: 13222 RVA: 0x000D50DF File Offset: 0x000D32DF
		protected virtual bool ShouldDisableTickIfMachineDisabled()
		{
			return true;
		}

		// Token: 0x060033A7 RID: 13223 RVA: 0x000D50E2 File Offset: 0x000D32E2
		public void SetEnemyRangeToStopUsing(float value)
		{
			this.EnemyRangeToStopUsing = value;
		}

		// Token: 0x040015B8 RID: 5560
		public const string UsableMachineParentTag = "machine_parent";

		// Token: 0x040015B9 RID: 5561
		public string PilotStandingPointTag = "Pilot";

		// Token: 0x040015BA RID: 5562
		public string AmmoPickUpTag = "ammopickup";

		// Token: 0x040015BB RID: 5563
		public string WaitStandingPointTag = "Wait";

		// Token: 0x040015C1 RID: 5569
		protected GameEntity ActiveWaitStandingPoint;

		// Token: 0x040015C2 RID: 5570
		private readonly List<UsableMissionObjectComponent> _components;

		// Token: 0x040015C4 RID: 5572
		protected bool AreUsableStandingPointsVacant = true;

		// Token: 0x040015C6 RID: 5574
		protected List<ValueTuple<int, StandingPoint>> UsableStandingPoints;

		// Token: 0x040015C7 RID: 5575
		private int _reevaluatedCount;

		// Token: 0x040015C8 RID: 5576
		private bool _isEvaluated;

		// Token: 0x040015C9 RID: 5577
		private float _cachedDetachmentWeight;

		// Token: 0x040015CA RID: 5578
		protected float EnemyRangeToStopUsing;

		// Token: 0x040015CB RID: 5579
		protected Vec2 MachinePositionOffsetToStopUsingLocal = Vec2.Zero;

		// Token: 0x040015CC RID: 5580
		protected bool MakeVisibilityCheck = true;

		// Token: 0x040015CD RID: 5581
		private UsableMachineAIBase _ai;

		// Token: 0x040015CE RID: 5582
		private StandingPoint _currentlyUsedAmmoPickUpPoint;

		// Token: 0x040015CF RID: 5583
		protected QueryData<bool> IsDisabledForAttackerAIDueToEnemyInRange;

		// Token: 0x040015D0 RID: 5584
		protected QueryData<bool> IsDisabledForDefenderAIDueToEnemyInRange;

		// Token: 0x040015D2 RID: 5586
		private MBList<Formation> _userFormations;

		// Token: 0x040015D3 RID: 5587
		private bool _isMachineDeactivated;
	}
}
