using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000347 RID: 839
	public class DestructableComponent : SynchedMissionObject, IFocusable
	{
		// Token: 0x1400009D RID: 157
		// (add) Token: 0x06002F88 RID: 12168 RVA: 0x000B9E6C File Offset: 0x000B806C
		// (remove) Token: 0x06002F89 RID: 12169 RVA: 0x000B9EA4 File Offset: 0x000B80A4
		public event Action OnNextDestructionState;

		// Token: 0x1400009E RID: 158
		// (add) Token: 0x06002F8A RID: 12170 RVA: 0x000B9EDC File Offset: 0x000B80DC
		// (remove) Token: 0x06002F8B RID: 12171 RVA: 0x000B9F14 File Offset: 0x000B8114
		public event DestructableComponent.OnHitTakenAndDestroyedDelegate OnDestroyed;

		// Token: 0x1400009F RID: 159
		// (add) Token: 0x06002F8C RID: 12172 RVA: 0x000B9F4C File Offset: 0x000B814C
		// (remove) Token: 0x06002F8D RID: 12173 RVA: 0x000B9F84 File Offset: 0x000B8184
		public event DestructableComponent.OnHitTakenAndDestroyedDelegate OnHitTaken;

		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x06002F8E RID: 12174 RVA: 0x000B9FBC File Offset: 0x000B81BC
		// (remove) Token: 0x06002F8F RID: 12175 RVA: 0x000B9FF4 File Offset: 0x000B81F4
		public event DestructableComponent.OnHitTakenWithImpactDelegate OnHitTakenWithImpact;

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06002F90 RID: 12176 RVA: 0x000BA029 File Offset: 0x000B8229
		// (set) Token: 0x06002F91 RID: 12177 RVA: 0x000BA034 File Offset: 0x000B8234
		public float HitPoint
		{
			get
			{
				return this._hitPoint;
			}
			set
			{
				if (!this._hitPoint.Equals(value))
				{
					this._hitPoint = MathF.Max(value, 0f);
					if (GameNetwork.IsServerOrRecorder)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SyncObjectHitpoints(base.Id, value));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
					}
				}
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06002F92 RID: 12178 RVA: 0x000BA085 File Offset: 0x000B8285
		public FocusableObjectType FocusableObjectType
		{
			get
			{
				return FocusableObjectType.None;
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06002F93 RID: 12179 RVA: 0x000BA088 File Offset: 0x000B8288
		public virtual bool IsFocusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06002F94 RID: 12180 RVA: 0x000BA08B File Offset: 0x000B828B
		public bool IsDestroyed
		{
			get
			{
				return this.HitPoint <= 0f;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06002F95 RID: 12181 RVA: 0x000BA09D File Offset: 0x000B829D
		// (set) Token: 0x06002F96 RID: 12182 RVA: 0x000BA0A5 File Offset: 0x000B82A5
		public GameEntity CurrentState { get; private set; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x000BA0AE File Offset: 0x000B82AE
		private bool HasDestructionState
		{
			get
			{
				return this._destructionStates != null && !this._destructionStates.IsEmpty<string>();
			}
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x000BA0C8 File Offset: 0x000B82C8
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			this._referenceEntity = null;
			this._previousState = null;
			this._originalState = null;
			this.CurrentState = null;
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x000BA0F0 File Offset: 0x000B82F0
		protected DestructableComponent()
		{
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x000BA148 File Offset: 0x000B8348
		protected internal override void OnInit()
		{
			base.OnInit();
			this._hitPoint = this.MaxHitPoint;
			this._referenceEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(string.IsNullOrEmpty(this.ReferenceEntityTag) ? base.GameEntity : base.GameEntity.GetFirstChildEntityWithTag(this.ReferenceEntityTag));
			if (!string.IsNullOrEmpty(this.DestructionStates))
			{
				this._destructionStates = this.DestructionStates.Replace(" ", string.Empty).Split(new char[]
				{
					','
				});
				bool flag = false;
				string[] destructionStates = this._destructionStates;
				for (int i = 0; i < destructionStates.Length; i++)
				{
					string item = destructionStates[i];
					if (!string.IsNullOrEmpty(item))
					{
						WeakGameEntity gameEntity = base.GameEntity.GetChildren().FirstOrDefault((WeakGameEntity x) => x.Name == item);
						if (gameEntity.IsValid)
						{
							gameEntity.AddBodyFlags(BodyFlags.Moveable, true);
							PhysicsShape bodyShape = gameEntity.GetBodyShape();
							if (bodyShape != null)
							{
								PhysicsShape.AddPreloadQueueWithName(bodyShape.GetName(), gameEntity.GetGlobalScale());
								flag = true;
							}
						}
						else
						{
							GameEntity gameEntity2 = TaleWorlds.Engine.GameEntity.Instantiate(null, item, false, true, "");
							List<GameEntity> list = new List<GameEntity>();
							gameEntity2.GetChildrenRecursive(ref list);
							list.Add(gameEntity2);
							foreach (GameEntity gameEntity3 in list)
							{
								PhysicsShape bodyShape2 = gameEntity3.GetBodyShape();
								if (bodyShape2 != null)
								{
									Vec3 globalScale = gameEntity3.GetGlobalScale();
									Vec3 globalScale2 = this._referenceEntity.GetGlobalScale();
									Vec3 scale = new Vec3(globalScale.x * globalScale2.x, globalScale.y * globalScale2.y, globalScale.z * globalScale2.z, -1f);
									PhysicsShape.AddPreloadQueueWithName(bodyShape2.GetName(), scale);
									flag = true;
								}
							}
						}
					}
				}
				if (flag)
				{
					PhysicsShape.ProcessPreloadQueue();
				}
			}
			WeakGameEntity originalState = this.GetOriginalState(base.GameEntity);
			this._originalState = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(originalState.IsValid ? originalState : base.GameEntity);
			this.CurrentState = this._originalState;
			this._originalState.AddBodyFlags(BodyFlags.Moveable, true);
			List<WeakGameEntity> source = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref source);
			foreach (WeakGameEntity gameEntity4 in from child in source
			where child.BodyFlag.HasAnyFlag(BodyFlags.Dynamic)
			select child)
			{
				gameEntity4.SetPhysicsState(false, true);
				gameEntity4.SetFrameChanged();
			}
			this._heavyHitParticles = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity).CollectChildrenEntitiesWithTag(this.HeavyHitParticlesTag);
			base.GameEntity.SetAnimationSoundActivation(true);
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x000BA460 File Offset: 0x000B8660
		public WeakGameEntity GetOriginalState(WeakGameEntity parent)
		{
			int childCount = parent.ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				WeakGameEntity child = parent.GetChild(i);
				if (!child.HasScriptOfType<DestructableComponent>())
				{
					if (child.HasTag(this.OriginalStateTag))
					{
						return child;
					}
					WeakGameEntity originalState = this.GetOriginalState(child);
					if (originalState.IsValid)
					{
						return originalState;
					}
				}
			}
			return WeakGameEntity.Invalid;
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x000BA4BC File Offset: 0x000B86BC
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this._referenceEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(string.IsNullOrEmpty(this.ReferenceEntityTag) ? base.GameEntity : base.GameEntity.GetFirstChildEntityWithTag(this.ReferenceEntityTag));
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x000BA504 File Offset: 0x000B8704
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName.Equals(this.ReferenceEntityTag))
			{
				this._referenceEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(string.IsNullOrEmpty(this.ReferenceEntityTag) ? base.GameEntity : base.GameEntity.GetFirstChildEntityWithTag(this.ReferenceEntityTag));
			}
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x000BA55A File Offset: 0x000B875A
		protected internal override void OnMissionReset()
		{
			base.OnMissionReset();
			this.Reset();
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x000BA568 File Offset: 0x000B8768
		public void Reset()
		{
			this.RestoreEntity();
			this._hitPoint = this.MaxHitPoint;
			this._currentStateIndex = 0;
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x000BA584 File Offset: 0x000B8784
		private void RestoreEntity()
		{
			if (this._destructionStates != null)
			{
				int j;
				int i;
				for (i = 0; i < this._destructionStates.Length; i = j + 1)
				{
					WeakGameEntity weakGameEntity = base.GameEntity.GetChildren().FirstOrDefault((WeakGameEntity x) => x.Name == this._destructionStates[i].ToString());
					if (weakGameEntity.IsValid)
					{
						Skeleton skeleton = weakGameEntity.Skeleton;
						if (skeleton != null)
						{
							skeleton.SetAnimationAtChannel(-1, 0, 1f, -1f, 0f);
						}
					}
					j = i;
				}
			}
			if (this.CurrentState != this._originalState)
			{
				this.CurrentState.SetVisibilityExcludeParents(false);
				this.CurrentState.SetPhysicsState(false, true);
				this.CurrentState = this._originalState;
			}
			this.CurrentState.SetVisibilityExcludeParents(true);
			this.CurrentState.SetPhysicsState(true, true);
			this.CurrentState.SetFrameChanged();
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x000BA67C File Offset: 0x000B887C
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			if (this._referenceEntity != null && this._referenceEntity != base.GameEntity && MBEditor.IsEntitySelected(this._referenceEntity))
			{
				new Vec3(-2f, -0.5f, -1f, -1f);
				new Vec3(2f, 0.5f, 1f, -1f);
				MatrixFrame identity = MatrixFrame.Identity;
				this._referenceEntity.Root.GetMeshBendedFrame(this._referenceEntity.GetGlobalFrame(), ref identity);
			}
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x000BA718 File Offset: 0x000B8918
		public void TriggerOnHit(Agent attackerAgent, int inflictedDamage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex, ScriptComponentBehavior attackerScriptComponentBehavior)
		{
			bool flag;
			float num;
			float num2;
			float num3;
			this.OnHit(attackerAgent, inflictedDamage, impactPosition, impactDirection, weapon, affectorWeaponSlotOrMissileIndex, attackerScriptComponentBehavior, out flag, out num, out num2, out num3);
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x000BA740 File Offset: 0x000B8940
		protected internal override bool OnHit(Agent attackerAgent, int inflictedDamage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex, ScriptComponentBehavior attackerScriptComponentBehavior, out bool reportDamage, out float modifiedDamage, out float fireDamage, out float modifiedFireDamage)
		{
			reportDamage = false;
			modifiedDamage = (float)inflictedDamage;
			fireDamage = -1f;
			modifiedFireDamage = -1f;
			if (base.IsDisabled)
			{
				return true;
			}
			MissionWeapon missionWeapon = weapon;
			if (missionWeapon.IsEmpty && !(attackerScriptComponentBehavior is BatteringRam))
			{
				inflictedDamage = 0;
			}
			else if (this.DestroyedByStoneOnly)
			{
				missionWeapon = weapon;
				WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
				if ((currentUsageItem.WeaponClass != WeaponClass.Sling && currentUsageItem.WeaponClass != WeaponClass.Stone && currentUsageItem.WeaponClass != WeaponClass.Boulder && currentUsageItem.WeaponClass != WeaponClass.BallistaBoulder && currentUsageItem.WeaponClass != WeaponClass.BallistaStone) || !currentUsageItem.WeaponFlags.HasAnyFlag(WeaponFlags.NotUsableWithOneHand))
				{
					inflictedDamage = 0;
				}
			}
			bool isDestroyed = this.IsDestroyed;
			if (this.DestroyOnAnyHit)
			{
				inflictedDamage = (int)(this.MaxHitPoint + 1f);
			}
			if (inflictedDamage > 0 && !isDestroyed)
			{
				this.HitPoint -= (float)inflictedDamage;
				if ((float)inflictedDamage > this.HeavyHitParticlesThreshold)
				{
					this.BurstHeavyHitParticles();
				}
				int state = this.CalculateNextDestructionLevel(inflictedDamage);
				if (!this.IsDestroyed)
				{
					DestructableComponent.OnHitTakenAndDestroyedDelegate onHitTaken = this.OnHitTaken;
					if (onHitTaken != null)
					{
						onHitTaken(this, attackerAgent, weapon, attackerScriptComponentBehavior, inflictedDamage);
					}
					DestructableComponent.OnHitTakenWithImpactDelegate onHitTakenWithImpact = this.OnHitTakenWithImpact;
					if (onHitTakenWithImpact != null)
					{
						onHitTakenWithImpact(this, attackerAgent, impactPosition, impactDirection, inflictedDamage);
					}
				}
				else if (this.IsDestroyed && !isDestroyed)
				{
					Mission.Current.OnObjectDisabled(this);
					DestructableComponent.OnHitTakenAndDestroyedDelegate onHitTaken2 = this.OnHitTaken;
					if (onHitTaken2 != null)
					{
						onHitTaken2(this, attackerAgent, weapon, attackerScriptComponentBehavior, inflictedDamage);
					}
					DestructableComponent.OnHitTakenWithImpactDelegate onHitTakenWithImpact2 = this.OnHitTakenWithImpact;
					if (onHitTakenWithImpact2 != null)
					{
						onHitTakenWithImpact2(this, attackerAgent, impactPosition, impactDirection, inflictedDamage);
					}
					DestructableComponent.OnHitTakenAndDestroyedDelegate onDestroyed = this.OnDestroyed;
					if (onDestroyed != null)
					{
						onDestroyed(this, attackerAgent, weapon, attackerScriptComponentBehavior, inflictedDamage);
					}
					MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
					globalFrame.origin += globalFrame.rotation.u * this.SoundAndParticleEffectHeightOffset + globalFrame.rotation.f * this.SoundAndParticleEffectForwardOffset;
					globalFrame.rotation.Orthonormalize();
					if (this.ParticleEffectOnDestroy != "")
					{
						Mission.Current.Scene.CreateBurstParticle(ParticleSystemManager.GetRuntimeIdByName(this.ParticleEffectOnDestroy), globalFrame);
					}
					if (this.SoundEffectOnDestroy != "")
					{
						Mission.Current.MakeSound(SoundEvent.GetEventIdFromString(this.SoundEffectOnDestroy), globalFrame.origin, false, true, (attackerAgent != null) ? attackerAgent.Index : -1, -1);
					}
				}
				this.SetDestructionLevel(state, -1, (float)inflictedDamage, impactPosition, impactDirection, false);
				reportDamage = true;
			}
			return !this.PassHitOnToParent;
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x000BA9D0 File Offset: 0x000B8BD0
		public void BurstHeavyHitParticles()
		{
			foreach (GameEntity gameEntity in this._heavyHitParticles)
			{
				gameEntity.BurstEntityParticle(false);
			}
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new BurstAllHeavyHitParticles(base.Id));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
			}
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x000BAA48 File Offset: 0x000B8C48
		private int CalculateNextDestructionLevel(int inflictedDamage)
		{
			if (this.HasDestructionState)
			{
				int num = this._destructionStates.Length;
				float num2 = this.MaxHitPoint / (float)num;
				float num3 = this.MaxHitPoint;
				int num4 = 0;
				while (num3 - num2 >= this.HitPoint)
				{
					num3 -= num2;
					num4++;
				}
				Func<int, int, int, int> onCalculateDestructionStateIndex = this.OnCalculateDestructionStateIndex;
				return (onCalculateDestructionStateIndex != null) ? onCalculateDestructionStateIndex(num4, inflictedDamage, this.DestructionStates.Length) : num4;
			}
			if (this.IsDestroyed)
			{
				return this._currentStateIndex + 1;
			}
			return this._currentStateIndex;
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x000BAAC8 File Offset: 0x000B8CC8
		public void SetDestructionLevel(int state, int forcedId, float blowMagnitude, Vec3 blowPosition, Vec3 blowDirection, bool noEffects = false)
		{
			if (this._currentStateIndex != state)
			{
				float blowMagnitude2 = MBMath.ClampFloat(blowMagnitude, 1f, DestructableComponent.MaxBlowMagnitude);
				this._currentStateIndex = state;
				this.ReplaceEntityWithBrokenEntity(forcedId);
				if (this.CurrentState != null)
				{
					List<GameEntity> list = new List<GameEntity>();
					if (this.CurrentState.Parent != null)
					{
						list.Add(this.CurrentState);
					}
					this.CurrentState.GetChildrenRecursive(ref list);
					foreach (GameEntity gameEntity in list)
					{
						if (gameEntity.BodyFlag.HasAnyFlag(BodyFlags.Dynamic))
						{
							gameEntity.Parent.RemoveChild(gameEntity, true, true, false, 178);
							gameEntity.SetPhysicsState(true, true);
							gameEntity.SetFrameChanged();
						}
					}
					if (!GameNetwork.IsDedicatedServer && !noEffects)
					{
						this.CurrentState.BurstEntityParticle(true);
						this.ApplyPhysics(blowMagnitude2, blowPosition, blowDirection);
					}
					Action onNextDestructionState = this.OnNextDestructionState;
					if (onNextDestructionState != null)
					{
						onNextDestructionState();
					}
				}
				if (GameNetwork.IsServerOrRecorder)
				{
					if (this.CurrentState != null)
					{
						MissionObject firstScriptOfType = this.CurrentState.GetFirstScriptOfType<MissionObject>();
						if (firstScriptOfType != null)
						{
							forcedId = firstScriptOfType.Id.Id;
						}
					}
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new SyncObjectDestructionLevel(base.Id, state, forcedId, blowMagnitude2, blowPosition, blowDirection));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
			}
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x000BAC38 File Offset: 0x000B8E38
		private void ApplyPhysics(float blowMagnitude, Vec3 blowPosition, Vec3 blowDirection)
		{
			if (this.CurrentState != null)
			{
				IEnumerable<GameEntity> enumerable = from child in this.CurrentState.GetChildren()
				where child.HasBody() && child.BodyFlag.HasAnyFlag(BodyFlags.Dynamic) && !child.HasScriptOfType<SpawnedItemEntity>()
				select child;
				int num = enumerable.Count<GameEntity>();
				float f = (num > 1) ? (blowMagnitude / (float)num) : blowMagnitude;
				foreach (GameEntity gameEntity in enumerable)
				{
					gameEntity.ApplyLocalImpulseToDynamicBody(Vec3.Zero, blowDirection * f);
					Mission.Current.AddTimerToDynamicEntity(gameEntity, 10f + MBRandom.RandomFloat * 2f);
				}
			}
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x000BACFC File Offset: 0x000B8EFC
		private void ReplaceEntityWithBrokenEntity(int forcedId)
		{
			this._previousState = this.CurrentState;
			this._previousState.SetVisibilityExcludeParents(false);
			this._previousState.SetPhysicsState(false, true);
			if (this.HasDestructionState)
			{
				bool flag;
				this.CurrentState = this.AddBrokenEntity(this._destructionStates[this._currentStateIndex - 1], out flag);
				if (flag)
				{
					if (this._originalState != base.GameEntity)
					{
						base.GameEntity.AddChild(this.CurrentState.WeakEntity, true);
					}
					if (forcedId != -1)
					{
						MissionObject firstScriptOfType = this.CurrentState.GetFirstScriptOfType<MissionObject>();
						if (firstScriptOfType != null)
						{
							firstScriptOfType.Id = new MissionObjectId(forcedId, true);
							using (IEnumerator<GameEntity> enumerator = this.CurrentState.GetChildren().GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									GameEntity gameEntity = enumerator.Current;
									MissionObject firstScriptOfType2 = gameEntity.GetFirstScriptOfType<MissionObject>();
									if (firstScriptOfType2 != null && firstScriptOfType2.Id.CreatedAtRuntime)
									{
										firstScriptOfType2.Id = new MissionObjectId(++forcedId, true);
									}
								}
								return;
							}
						}
						MBDebug.ShowWarning("Current destruction state doesn't have mission object script component.");
					}
				}
			}
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x000BAE1C File Offset: 0x000B901C
		protected internal override bool MovesEntity()
		{
			return true;
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x000BAE1F File Offset: 0x000B901F
		public void PreDestroy()
		{
			DestructableComponent.OnHitTakenAndDestroyedDelegate onDestroyed = this.OnDestroyed;
			if (onDestroyed != null)
			{
				onDestroyed(this, null, MissionWeapon.Invalid, null, 0);
			}
			this.SetVisibleSynched(false, true);
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x000BAE44 File Offset: 0x000B9044
		private GameEntity AddBrokenEntity(string prefab, out bool newCreated)
		{
			if (!string.IsNullOrEmpty(prefab))
			{
				int childCount = base.GameEntity.ChildCount;
				int num = 0;
				WeakGameEntity weakGameEntity = WeakGameEntity.Invalid;
				for (int i = 0; i < childCount; i++)
				{
					WeakGameEntity child = base.GameEntity.GetChild(i);
					if (child.Name == prefab)
					{
						num++;
						if (MBRandom.RandomInt(num) == 0)
						{
							weakGameEntity = child;
						}
					}
				}
				GameEntity gameEntity;
				if (weakGameEntity.IsValid)
				{
					gameEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakGameEntity);
					weakGameEntity.SetVisibilityExcludeParents(true);
					weakGameEntity.SetPhysicsState(true, true);
					if (!GameNetwork.IsClientOrReplay)
					{
						MissionObject firstScriptOfType = weakGameEntity.GetFirstScriptOfType<MissionObject>();
						if (firstScriptOfType != null)
						{
							firstScriptOfType.SetAbilityOfFaces(true);
						}
					}
					newCreated = false;
				}
				else
				{
					gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(Mission.Current.Scene, prefab, this._referenceEntity.GetGlobalFrame(), true);
					if (gameEntity != null)
					{
						gameEntity.SetMobility(TaleWorlds.Engine.GameEntity.Mobility.Stationary);
					}
					if (base.GameEntity.Parent.IsValid)
					{
						base.GameEntity.Parent.AddChild(gameEntity.WeakEntity, true);
					}
					newCreated = true;
				}
				if (this._referenceEntity.Skeleton != null && gameEntity.Skeleton != null)
				{
					Skeleton skeleton = ((this.CurrentState != this._originalState) ? this.CurrentState : this._referenceEntity).Skeleton;
					int animationIndexAtChannel = skeleton.GetAnimationIndexAtChannel(0);
					float animationParameterAtChannel = skeleton.GetAnimationParameterAtChannel(0);
					if (animationIndexAtChannel != -1)
					{
						gameEntity.Skeleton.SetAnimationAtChannel(animationIndexAtChannel, 0, 1f, -1f, animationParameterAtChannel);
						gameEntity.ResumeSkeletonAnimation();
					}
				}
				WeakGameEntity weakGameEntity2 = base.GameEntity;
				while (weakGameEntity2 != null)
				{
					ColorAssigner firstScriptOfType2 = weakGameEntity2.GetFirstScriptOfType<ColorAssigner>();
					if (firstScriptOfType2 != null)
					{
						firstScriptOfType2.SetColor(gameEntity.WeakEntity);
						break;
					}
					weakGameEntity2 = weakGameEntity2.Parent;
				}
				return gameEntity;
			}
			newCreated = false;
			return null;
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x000BB01C File Offset: 0x000B921C
		public override void WriteToNetwork()
		{
			base.WriteToNetwork();
			GameNetworkMessage.WriteFloatToPacket(MathF.Max(this.HitPoint, 0f), CompressionMission.UsableGameObjectHealthCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this._currentStateIndex, CompressionMission.UsableGameObjectDestructionStateCompressionInfo);
			if (this._currentStateIndex != 0)
			{
				MissionObject firstScriptOfType = this.CurrentState.GetFirstScriptOfType<MissionObject>();
				GameNetworkMessage.WriteBoolToPacket(firstScriptOfType != null);
				if (firstScriptOfType != null)
				{
					GameNetworkMessage.WriteMissionObjectIdToPacket(firstScriptOfType.Id);
				}
			}
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x000BB084 File Offset: 0x000B9284
		public override void AddStuckMissile(GameEntity missileEntity)
		{
			if (this.CurrentState != null)
			{
				this.CurrentState.AddChild(missileEntity, false);
				return;
			}
			base.GameEntity.AddChild(missileEntity.WeakEntity, false);
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x000BB0C4 File Offset: 0x000B92C4
		protected internal override bool OnCheckForProblems()
		{
			bool result = base.OnCheckForProblems();
			if (!(string.IsNullOrEmpty(this.ReferenceEntityTag) ? base.GameEntity : base.GameEntity.GetFirstChildEntityWithTag(this.ReferenceEntityTag)).IsValid)
			{
				MBEditor.AddEntityWarning(base.GameEntity, "Reference entity must be assigned. Root entity is " + base.GameEntity.Root.Name + ", child is " + base.GameEntity.Name);
				result = true;
			}
			string[] array = this.DestructionStates.Replace(" ", string.Empty).Split(new char[]
			{
				','
			});
			for (int i = 0; i < array.Length; i++)
			{
				string destructionState = array[i];
				if (!string.IsNullOrEmpty(destructionState) && !base.GameEntity.GetChildren().FirstOrDefault((WeakGameEntity x) => x.Name == destructionState).IsValid && TaleWorlds.Engine.GameEntity.Instantiate(null, destructionState, false, true, "") == null)
				{
					MBEditor.AddEntityWarning(base.GameEntity, "Destruction state '" + destructionState + "' is not valid.");
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x000BB213 File Offset: 0x000B9413
		public void OnFocusGain(Agent userAgent)
		{
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x000BB215 File Offset: 0x000B9415
		public void OnFocusLose(Agent userAgent)
		{
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x000BB217 File Offset: 0x000B9417
		public TextObject GetInfoTextForBeingNotInteractable(Agent userAgent)
		{
			return null;
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x000BB21C File Offset: 0x000B941C
		public override void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			base.OnAfterReadFromNetwork(synchedMissionObjectReadableRecord, allowVisibilityUpdate);
			DestructableComponent.DestructableComponentRecord destructableComponentRecord = (DestructableComponent.DestructableComponentRecord)synchedMissionObjectReadableRecord.Item2;
			this.HitPoint = destructableComponentRecord.HitPoint;
			if (destructableComponentRecord.DestructionState != 0)
			{
				if (this.IsDestroyed)
				{
					DestructableComponent.OnHitTakenAndDestroyedDelegate onDestroyed = this.OnDestroyed;
					if (onDestroyed != null)
					{
						onDestroyed(this, null, MissionWeapon.Invalid, null, 0);
					}
				}
				this.SetDestructionLevel(destructableComponentRecord.DestructionState, destructableComponentRecord.ForceIndex, 0f, Vec3.Zero, Vec3.Zero, true);
			}
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x000BB29C File Offset: 0x000B949C
		public TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			int num;
			TextObject result;
			if (int.TryParse(gameEntity.Name.Split(new char[]
			{
				'_'
			}).Last<string>(), out num))
			{
				string text = gameEntity.Name;
				text = text.Remove(text.Length - num.ToString().Length);
				text += "x";
				if (GameTexts.TryGetText("str_destructible_component", out result, text))
				{
					return result;
				}
			}
			if (GameTexts.TryGetText("str_destructible_component", out result, gameEntity.Name))
			{
				return result;
			}
			return null;
		}

		// Token: 0x0400133B RID: 4923
		public const string CleanStateTag = "operational";

		// Token: 0x0400133C RID: 4924
		public static float MaxBlowMagnitude = 20f;

		// Token: 0x0400133D RID: 4925
		public string DestructionStates;

		// Token: 0x0400133E RID: 4926
		public bool DestroyedByStoneOnly;

		// Token: 0x0400133F RID: 4927
		public bool CanBeDestroyedInitially = true;

		// Token: 0x04001340 RID: 4928
		public float MaxHitPoint = 100f;

		// Token: 0x04001341 RID: 4929
		public bool DestroyOnAnyHit;

		// Token: 0x04001342 RID: 4930
		public bool PassHitOnToParent;

		// Token: 0x04001343 RID: 4931
		public string ReferenceEntityTag;

		// Token: 0x04001344 RID: 4932
		public string HeavyHitParticlesTag;

		// Token: 0x04001345 RID: 4933
		public float HeavyHitParticlesThreshold = 5f;

		// Token: 0x04001346 RID: 4934
		public string ParticleEffectOnDestroy = "";

		// Token: 0x04001347 RID: 4935
		public string SoundEffectOnDestroy = "";

		// Token: 0x04001348 RID: 4936
		public float SoundAndParticleEffectHeightOffset;

		// Token: 0x04001349 RID: 4937
		public float SoundAndParticleEffectForwardOffset;

		// Token: 0x0400134E RID: 4942
		public BattleSideEnum BattleSide = BattleSideEnum.None;

		// Token: 0x0400134F RID: 4943
		[EditableScriptComponentVariable(false, "")]
		public Func<int, int, int, int> OnCalculateDestructionStateIndex;

		// Token: 0x04001350 RID: 4944
		private float _hitPoint;

		// Token: 0x04001351 RID: 4945
		private string OriginalStateTag = "operational";

		// Token: 0x04001352 RID: 4946
		private GameEntity _referenceEntity;

		// Token: 0x04001353 RID: 4947
		private GameEntity _previousState;

		// Token: 0x04001354 RID: 4948
		private GameEntity _originalState;

		// Token: 0x04001356 RID: 4950
		private string[] _destructionStates;

		// Token: 0x04001357 RID: 4951
		private int _currentStateIndex;

		// Token: 0x04001358 RID: 4952
		private List<GameEntity> _heavyHitParticles;

		// Token: 0x02000621 RID: 1569
		[DefineSynchedMissionObjectType(typeof(DestructableComponent))]
		public struct DestructableComponentRecord : ISynchedMissionObjectReadableRecord
		{
			// Token: 0x17000AC1 RID: 2753
			// (get) Token: 0x06004042 RID: 16450 RVA: 0x000FA63A File Offset: 0x000F883A
			// (set) Token: 0x06004043 RID: 16451 RVA: 0x000FA642 File Offset: 0x000F8842
			public float HitPoint { get; private set; }

			// Token: 0x17000AC2 RID: 2754
			// (get) Token: 0x06004044 RID: 16452 RVA: 0x000FA64B File Offset: 0x000F884B
			// (set) Token: 0x06004045 RID: 16453 RVA: 0x000FA653 File Offset: 0x000F8853
			public int DestructionState { get; private set; }

			// Token: 0x17000AC3 RID: 2755
			// (get) Token: 0x06004046 RID: 16454 RVA: 0x000FA65C File Offset: 0x000F885C
			// (set) Token: 0x06004047 RID: 16455 RVA: 0x000FA664 File Offset: 0x000F8864
			public int ForceIndex { get; private set; }

			// Token: 0x17000AC4 RID: 2756
			// (get) Token: 0x06004048 RID: 16456 RVA: 0x000FA66D File Offset: 0x000F886D
			// (set) Token: 0x06004049 RID: 16457 RVA: 0x000FA675 File Offset: 0x000F8875
			public bool IsMissionObject { get; private set; }

			// Token: 0x0600404A RID: 16458 RVA: 0x000FA67E File Offset: 0x000F887E
			public DestructableComponentRecord(float hitPoint, int destructionState, int forceIndex, bool isMissionObject)
			{
				this.HitPoint = hitPoint;
				this.DestructionState = destructionState;
				this.ForceIndex = forceIndex;
				this.IsMissionObject = isMissionObject;
			}

			// Token: 0x0600404B RID: 16459 RVA: 0x000FA6A0 File Offset: 0x000F88A0
			public bool ReadFromNetwork(ref bool bufferReadValid)
			{
				this.HitPoint = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.UsableGameObjectHealthCompressionInfo, ref bufferReadValid);
				this.DestructionState = GameNetworkMessage.ReadIntFromPacket(CompressionMission.UsableGameObjectDestructionStateCompressionInfo, ref bufferReadValid);
				this.ForceIndex = -1;
				if (this.DestructionState != 0)
				{
					this.IsMissionObject = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
					if (this.IsMissionObject)
					{
						this.ForceIndex = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref bufferReadValid).Id;
					}
				}
				return bufferReadValid;
			}
		}

		// Token: 0x02000622 RID: 1570
		// (Invoke) Token: 0x0600404D RID: 16461
		public delegate void OnHitTakenAndDestroyedDelegate(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage);

		// Token: 0x02000623 RID: 1571
		// (Invoke) Token: 0x06004051 RID: 16465
		public delegate void OnHitTakenWithImpactDelegate(DestructableComponent target, Agent attackerAgent, Vec3 impactPosition, Vec3 impactDirection, int inflictedDamage);
	}
}
