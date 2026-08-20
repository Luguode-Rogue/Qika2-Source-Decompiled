using System;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200037D RID: 893
	public class SpawnedItemEntity : UsableMissionObject
	{
		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x060032DE RID: 13022 RVA: 0x000CFB1E File Offset: 0x000CDD1E
		public MissionWeapon WeaponCopy
		{
			get
			{
				return this._weapon;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060032DF RID: 13023 RVA: 0x000CFB26 File Offset: 0x000CDD26
		// (set) Token: 0x060032E0 RID: 13024 RVA: 0x000CFB2E File Offset: 0x000CDD2E
		public bool HasLifeTime
		{
			get
			{
				return this._hasLifeTime;
			}
			set
			{
				if (this._hasLifeTime != value)
				{
					this._hasLifeTime = value;
					base.SetScriptComponentToTickMT(this.GetTickRequirement());
				}
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060032E1 RID: 13025 RVA: 0x000CFB4C File Offset: 0x000CDD4C
		// (set) Token: 0x060032E2 RID: 13026 RVA: 0x000CFB54 File Offset: 0x000CDD54
		private bool PhysicsStopped
		{
			get
			{
				return this._physicsStopped;
			}
			set
			{
				if (this._physicsStopped != value)
				{
					this._physicsStopped = value;
					base.SetScriptComponentToTickMT(this.GetTickRequirement());
				}
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060032E3 RID: 13027 RVA: 0x000CFB72 File Offset: 0x000CDD72
		public bool IsRemoved
		{
			get
			{
				return this._ownerGameEntity == null;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060032E5 RID: 13029 RVA: 0x000CFB89 File Offset: 0x000CDD89
		// (set) Token: 0x060032E4 RID: 13028 RVA: 0x000CFB80 File Offset: 0x000CDD80
		public bool SpawnedOnACorpse { get; private set; }

		// Token: 0x060032E6 RID: 13030 RVA: 0x000CFB91 File Offset: 0x000CDD91
		public TextObject GetActionMessage(ItemObject weaponToReplaceWith, bool fillUp)
		{
			if (weaponToReplaceWith != null)
			{
				MBTextManager.SetTextVariable("ITEM_NAME", weaponToReplaceWith.Name, false);
				return GameTexts.FindText("str_ui_swap", null);
			}
			if (!fillUp)
			{
				return GameTexts.FindText("str_ui_equip", null);
			}
			return GameTexts.FindText("str_ui_fill", null);
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x000CFBD0 File Offset: 0x000CDDD0
		public TextObject GetDescriptionMessage(bool fillUp)
		{
			if (!fillUp)
			{
				return this._weapon.GetModifiedItemName();
			}
			return GameTexts.FindText("str_inventory_weapon", this._weapon.CurrentUsageItem.WeaponClass.ToString());
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060032E8 RID: 13032 RVA: 0x000CFC14 File Offset: 0x000CDE14
		public override bool LockUserFrames
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060032E9 RID: 13033 RVA: 0x000CFC17 File Offset: 0x000CDE17
		// (set) Token: 0x060032EA RID: 13034 RVA: 0x000CFC1F File Offset: 0x000CDE1F
		public Mission.WeaponSpawnFlags SpawnFlags { get; private set; }

		// Token: 0x060032EB RID: 13035 RVA: 0x000CFC28 File Offset: 0x000CDE28
		public void Initialize(MissionWeapon weapon, bool hasLifeTime, Mission.WeaponSpawnFlags spawnFlags, in Vec3 fakeSimulationVelocity, bool spawnedOnACorpse = false)
		{
			this._weapon = weapon;
			this.HasLifeTime = hasLifeTime;
			this.SpawnFlags = spawnFlags;
			this._fakeSimulationVelocity = fakeSimulationVelocity;
			this.SpawnedOnACorpse = spawnedOnACorpse;
			if (this.SpawnFlags.HasAnyFlag(Mission.WeaponSpawnFlags.WithPhysics))
			{
				this._disablePhysicsTimer = new Timer(0f, 10f, true);
			}
			if (Mission.Current.IsLoadingFinished)
			{
				this.InitializeTimers();
			}
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x000CFC95 File Offset: 0x000CDE95
		public override void AfterMissionStart()
		{
			this.InitializeTimers();
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x000CFCA0 File Offset: 0x000CDEA0
		private void InitializeTimers()
		{
			if (this.HasLifeTime)
			{
				float duration = 0f;
				if (!this._weapon.IsEmpty)
				{
					duration = (this._weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.QuickFadeOut) ? 5f : 180f);
					base.IsDeactivated = this._weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.CannotBePickedUp);
					if (this._weapon.CurrentUsageItem.WeaponFlags.HasAllFlags(WeaponFlags.RangedWeapon | WeaponFlags.NotUsableWithOneHand | WeaponFlags.Consumable))
					{
						this._lastSoundPlayTime = 0.333f;
					}
					else
					{
						this._lastSoundPlayTime = -0.333f;
					}
				}
				else
				{
					base.IsDeactivated = true;
				}
				this._deletionTimer = new Timer(Mission.Current.CurrentTime, duration, true);
			}
			else
			{
				this._deletionTimer = new Timer(Mission.Current.CurrentTime, float.MaxValue, true);
			}
			if (this._disablePhysicsTimer != null)
			{
				this._disablePhysicsTimer.Reset(Mission.Current.CurrentTime, 10f);
			}
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x000CFDAC File Offset: 0x000CDFAC
		protected internal override void OnInit()
		{
			base.OnInit();
			this._ownerGameEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity);
			if (!string.IsNullOrEmpty(this.WeaponName))
			{
				ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>(this.WeaponName);
				this._weapon = new MissionWeapon(@object, null, null);
			}
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x000CFE10 File Offset: 0x000CE010
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (GameNetwork.IsClientOrReplay || base.HasUser || !this.PhysicsStopped)
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel2;
			}
			if (this.HasLifeTime)
			{
				ScriptComponentBehavior.TickRequirement tickRequirement = base.GetTickRequirement();
				if (tickRequirement.HasAnyFlag(ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel2))
				{
					tickRequirement |= (ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel2);
				}
				else
				{
					tickRequirement |= ScriptComponentBehavior.TickRequirement.TickOccasionally;
				}
				return tickRequirement;
			}
			return base.GetTickRequirement();
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x000CFE6C File Offset: 0x000CE06C
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._disableDynamicPhysicsNextFrame)
			{
				this.DisableDynamicBody();
				this._disableDynamicPhysicsNextFrame = false;
				return;
			}
			if (GameNetwork.IsClientOrReplay && this._clientSyncData != null)
			{
				if (this._clientSyncData.Timer.Check(Mission.Current.CurrentTime))
				{
					this._ownerGameEntity.SetAlpha(1f);
					this._clientSyncData = null;
					return;
				}
				float duration = this._clientSyncData.Timer.Duration;
				float num = MBMath.ClampFloat(this._clientSyncData.Timer.ElapsedTime() / duration, 0f, 1f);
				if (num < (1f - 0.1f / duration) * 0.5f)
				{
					this._ownerGameEntity.SetAlpha(1f - num * 2f);
					return;
				}
				if (num < (1f + 0.1f / duration) * 0.5f)
				{
					this._ownerGameEntity.SetAlpha(0f);
					this._ownerGameEntity.SetGlobalFrame(this._clientSyncData.Frame, true);
					GameEntity parent = this._clientSyncData.Parent;
					if (parent != null)
					{
						parent.AddChild(this._ownerGameEntity, true);
					}
					this._clientSyncData.Timer.Reset(Mission.Current.CurrentTime - duration * (1f + 0.1f / duration) * 0.5f);
					return;
				}
				this._ownerGameEntity.SetAlpha(num * 2f - 1f);
			}
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x000CFFE4 File Offset: 0x000CE1E4
		protected internal override void OnTickParallel2(float dt)
		{
			base.OnTickParallel2(dt);
			if (!GameNetwork.IsClientOrReplay)
			{
				if (base.HasUser)
				{
					ActionIndexCache currentAction = base.UserAgent.GetCurrentAction(this._usedChannelIndex);
					if (currentAction == this._successActionIndex)
					{
						base.UserAgent.StopUsingGameObjectMT(base.UserAgent.CanUseObject(this) && !base.UserAgent.IsInWater(), Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					else if (currentAction != this._progressActionIndex)
					{
						base.UserAgent.StopUsingGameObjectMT(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
				else if (this.HasLifeTime && this._deletionTimer.Check(Mission.Current.CurrentTime))
				{
					this._readyToBeDeleted = true;
				}
				if (!this.PhysicsStopped)
				{
					if (this._ownerGameEntity != null)
					{
						if (this._weapon.IsBanner())
						{
							MatrixFrame globalFrame = this._ownerGameEntity.GetGlobalFrame();
							this._fakeSimulationVelocity.z = this._fakeSimulationVelocity.z - dt * 9.8f;
							globalFrame.origin += this._fakeSimulationVelocity * dt;
							this._ownerGameEntity.SetGlobalFrame(globalFrame, true);
							if (this._ownerGameEntity.Scene.GetGroundHeightAtPosition(globalFrame.origin, BodyFlags.CommonCollisionExcludeFlags) > globalFrame.origin.z + 0.3f)
							{
								this.PhysicsStopped = true;
								return;
							}
						}
						else
						{
							Vec3 globalPosition = this._ownerGameEntity.GlobalPosition;
							if (globalPosition.z <= CompressionBasic.PositionCompressionInfo.GetMinimumValue() + 5f)
							{
								this._readyToBeDeleted = true;
							}
							if (!this._ownerGameEntity.BodyFlag.HasAnyFlag(BodyFlags.Dynamic))
							{
								this.PhysicsStopped = true;
								return;
							}
							MatrixFrame globalFrame2 = this._ownerGameEntity.GetGlobalFrame();
							if (!globalFrame2.rotation.IsUnit())
							{
								globalFrame2.rotation.Orthonormalize();
								this._ownerGameEntity.SetGlobalFrame(globalFrame2, true);
							}
							bool flag = this._disablePhysicsTimer.Check(Mission.Current.CurrentTime);
							if ((flag || this._disablePhysicsTimer.ElapsedTime() > 1f) && (flag || this._ownerGameEntity.IsDynamicBodyStationaryMT()))
							{
								this._groundEntityWhenDisabled = this.TryFindProperGroundEntityForSpawnedEntity();
								this._disableDynamicPhysicsNextFrame = true;
							}
							if (!this.PhysicsStopped && this._disablePhysicsTimer.ElapsedTime() > 0.2f)
							{
								Vec3 vec;
								Vec3 vec2;
								this._ownerGameEntity.GetPhysicsMinMax(true, out vec, out vec2, true);
								MatrixFrame globalFrame3 = this._ownerGameEntity.GetGlobalFrame();
								MatrixFrame previousGlobalFrame = this._ownerGameEntity.GetPreviousGlobalFrame();
								Vec3 v = globalFrame3.TransformToParent(vec);
								Vec3 v2 = previousGlobalFrame.TransformToParent(vec);
								Vec3 v3 = globalFrame3.TransformToParent(vec2);
								Vec3 v4 = previousGlobalFrame.TransformToParent(vec2);
								Vec3 vec3 = Vec3.Vec3Min(v, v3);
								Vec3 vec4 = Vec3.Vec3Min(v2, v4);
								Vec3 vec5 = Vec3.Vec3Max(v, v3);
								float waterLevelAtPositionMT = Mission.Current.GetWaterLevelAtPositionMT(vec3.AsVec2, !GameNetwork.IsMultiplayer);
								bool flag2 = vec3.z < waterLevelAtPositionMT;
								bool flag3 = vec4.z < waterLevelAtPositionMT;
								if (flag2)
								{
									this._disablePhysicsTimer.AdjustStartTime(dt * 0.8f);
									float num = waterLevelAtPositionMT - 3.5f;
									if (vec5.z < num)
									{
										this._readyToBeDeleted = true;
									}
									if (!flag3)
									{
										BodyFlags p;
										base.GameEntity.Scene.GetGroundHeightAndBodyFlagsAtPosition(globalFrame3.origin, out p, BodyFlags.CommonCollisionExcludeFlagsForCombat);
										if (!p.HasAnyFlag(BodyFlags.Moveable))
										{
											Vec3 linearVelocityMT = this._ownerGameEntity.GetLinearVelocityMT();
											float num2 = this._ownerGameEntity.Mass * linearVelocityMT.Length;
											if (!this._alreadyMadeWaterDropSound && num2 > 0f)
											{
												num2 *= 0.0625f;
												num2 = MathF.Min(num2, 1f);
												Vec3 position = globalPosition;
												position.z = waterLevelAtPositionMT;
												SoundEventParameter soundEventParameter = new SoundEventParameter("Size", num2);
												Mission.Current.MakeSound(ItemPhysicsSoundContainer.SoundCodePhysicsWater, position, false, true, -1, -1, ref soundEventParameter);
												this._alreadyMadeWaterDropSound = true;
											}
										}
									}
								}
								if (flag2 != flag3)
								{
									float num3 = flag2 ? 100f : 1f;
									PhysicsMaterial physicsMaterial = base.GameEntity.GetPhysicsMaterial();
									float num4 = physicsMaterial.GetLinearDamping() * num3;
									float num5 = physicsMaterial.GetAngularDamping() * num3;
									if (num4 > 15f)
									{
										num4 = 15f;
									}
									if (num5 > 15f)
									{
										num5 = 15f;
									}
									base.GameEntity.SetDampingMT(num4, num5);
									return;
								}
							}
						}
					}
					else
					{
						this.PhysicsStopped = true;
					}
				}
			}
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x000D0454 File Offset: 0x000CE654
		private void DisableDynamicBody()
		{
			using (new TWSharedMutexWriteLock(Scene.PhysicsAndRayCastLock))
			{
				if (this._groundEntityWhenDisabled != null)
				{
					this._groundEntityWhenDisabled.AddChild(TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity), true);
				}
				if (!this._weapon.IsEmpty && !this._ownerGameEntity.BodyFlag.HasAnyFlag(BodyFlags.Disabled))
				{
					this._ownerGameEntity.SetPhysicsMoveToBatched(true);
					this._ownerGameEntity.ConvertDynamicBodyToRayCast();
				}
				else
				{
					this._ownerGameEntity.RemovePhysics(false);
				}
				this.ClampEntityPositionForStoppingIfNeeded();
				this.PhysicsStopped = true;
				if ((!base.IsDeactivated || this._groundEntityWhenDisabled != null) && !this._weapon.IsEmpty && GameNetwork.IsServerOrRecorder)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					MissionObjectId id = base.Id;
					GameEntity groundEntityWhenDisabled = this._groundEntityWhenDisabled;
					GameNetwork.WriteMessage(new StopPhysicsAndSetFrameOfMissionObject(id, (groundEntityWhenDisabled != null) ? groundEntityWhenDisabled.GetFirstScriptOfType<MissionObject>().Id : MissionObjectId.Invalid, this._ownerGameEntity.GetLocalFrame()));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
			}
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x000D0574 File Offset: 0x000CE774
		private GameEntity TryFindProperGroundEntityForSpawnedEntity()
		{
			Vec3 vec;
			Vec3 vec2;
			this._ownerGameEntity.GetPhysicsMinMax(true, out vec, out vec2, false);
			float num = vec2.z - vec.z;
			vec.z = vec2.z - 0.001f;
			Vec3 vec3 = (vec2 + vec) * 0.5f;
			float f;
			Vec3 vec4;
			WeakGameEntity weakGameEntity;
			this._ownerGameEntity.Scene.RayCastForClosestEntityOrTerrain(vec3, vec3 - new Vec3(0f, 0f, num + 0.5f, -1f), out f, out vec4, out weakGameEntity, 0.01f, BodyFlags.CommonCollisionExcludeFlagsForCombat);
			GameEntity groundEntityWhenDisabled;
			if (!weakGameEntity.IsValid)
			{
				groundEntityWhenDisabled = null;
			}
			else
			{
				MissionObject firstScriptOfTypeInFamily = weakGameEntity.GetFirstScriptOfTypeInFamily<MissionObject>();
				groundEntityWhenDisabled = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity((firstScriptOfTypeInFamily != null) ? firstScriptOfTypeInFamily.GameEntity : WeakGameEntity.Invalid);
			}
			this._groundEntityWhenDisabled = groundEntityWhenDisabled;
			if (MathF.Abs(vec4.z - vec3.z) <= num + 0.5f)
			{
				return this._groundEntityWhenDisabled;
			}
			vec2.z = vec3.z;
			vec.z = vec3.z - 0.001f;
			this._ownerGameEntity.Scene.BoxCast(vec, vec2, false, Vec3.Zero, -Vec3.Up, num + 0.5f, out f, out vec4, out weakGameEntity, BodyFlags.CommonCollisionExcludeFlagsForCombat);
			if (!MathF.IsValidValue(f))
			{
				this._readyToBeDeleted = true;
				return null;
			}
			GameEntity groundEntityWhenDisabled2;
			if (!weakGameEntity.IsValid)
			{
				groundEntityWhenDisabled2 = null;
			}
			else
			{
				MissionObject firstScriptOfTypeInFamily2 = weakGameEntity.GetFirstScriptOfTypeInFamily<MissionObject>();
				groundEntityWhenDisabled2 = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity((firstScriptOfTypeInFamily2 != null) ? firstScriptOfTypeInFamily2.GameEntity : WeakGameEntity.Invalid);
			}
			this._groundEntityWhenDisabled = groundEntityWhenDisabled2;
			if (this._groundEntityWhenDisabled != null && MathF.Abs(vec4.z - vec3.z) <= num + 0.5f)
			{
				return this._groundEntityWhenDisabled;
			}
			return null;
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x000D0720 File Offset: 0x000CE920
		protected internal override void OnTickOccasionally(float currentFrameDeltaTime)
		{
			this.OnTickParallel2(currentFrameDeltaTime);
		}

		// Token: 0x060032F5 RID: 13045 RVA: 0x000D072C File Offset: 0x000CE92C
		private void ClampEntityPositionForStoppingIfNeeded()
		{
			float minimumValue = CompressionBasic.PositionCompressionInfo.GetMinimumValue();
			float maximumValue = CompressionBasic.PositionCompressionInfo.GetMaximumValue();
			Vec3 localPosition = base.GameEntity.GetFrame().origin;
			bool flag;
			localPosition = localPosition.ClampedCopy(minimumValue, maximumValue, out flag);
			if (flag)
			{
				base.GameEntity.SetLocalPosition(localPosition);
			}
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x000D0783 File Offset: 0x000CE983
		protected internal override void OnPreInit()
		{
			base.OnPreInit();
			if (base.CreatedAtRuntime)
			{
				Mission.Current.AddSpawnedItemEntityCreatedAtRuntime(this);
			}
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x000D07A0 File Offset: 0x000CE9A0
		protected override void OnRemoved(int removeReason)
		{
			if (base.HasUser && !GameNetwork.IsClientOrReplay)
			{
				base.UserAgent.StopUsingGameObjectMT(false, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			base.OnRemoved(removeReason);
			base.InvalidateWeakPointersIfValid();
			this._ownerGameEntity = null;
			Agent userAgent = base.UserAgent;
			if (userAgent != null)
			{
				userAgent.OnItemRemovedFromScene();
			}
			Agent movingAgent = this.MovingAgent;
			if (movingAgent == null)
			{
				return;
			}
			movingAgent.OnItemRemovedFromScene();
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x000D07FE File Offset: 0x000CE9FE
		public void AttachWeaponToWeapon(MissionWeapon attachedWeapon, ref MatrixFrame attachLocalFrame)
		{
			this._weapon.AttachWeapon(attachedWeapon, ref attachLocalFrame);
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x000D0810 File Offset: 0x000CEA10
		public bool IsReadyToBeDeleted()
		{
			return (!base.HasUser && this._readyToBeDeleted) || (this._groundEntityWhenDisabled != null && !this._groundEntityWhenDisabled.HasScene()) || (this._groundEntityWhenDisabled != null && !this._groundEntityWhenDisabled.IsVisibleIncludeParents() && (!this._groundEntityWhenDisabled.HasBody() || this._groundEntityWhenDisabled.BodyFlag.HasAnyFlag(BodyFlags.Disabled)));
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x000D0888 File Offset: 0x000CEA88
		public override void OnUseStopped(Agent userAgent, bool isSuccessful, int preferenceIndex)
		{
			base.GameEntity.SetPhysicsMoveToBatched(false);
			base.OnUseStopped(userAgent, isSuccessful, preferenceIndex);
			if (isSuccessful)
			{
				if (this._clientSyncData != null)
				{
					this._clientSyncData = null;
					base.GameEntity.SetAlpha(1f);
				}
				bool flag;
				userAgent.OnItemPickup(this, (EquipmentIndex)preferenceIndex, out flag);
				if (flag)
				{
					this._readyToBeDeleted = true;
					this.PhysicsStopped = true;
					base.IsDeactivated = true;
				}
			}
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x000D08F4 File Offset: 0x000CEAF4
		public override void OnUse(Agent userAgent, sbyte agentBoneIndex)
		{
			base.GameEntity.SetPhysicsMoveToBatched(false);
			base.OnUse(userAgent, agentBoneIndex);
			if (!GameNetwork.IsClientOrReplay)
			{
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				float num = globalFrame.origin.z;
				num = Math.Max(num, globalFrame.origin.z + globalFrame.rotation.u.z * (float)this._weapon.CurrentUsageItem.WeaponLength * 0.0075f);
				float eyeGlobalHeight = userAgent.GetEyeGlobalHeight();
				bool isLeftStance = userAgent.GetIsLeftStance();
				ItemObject.ItemTypeEnum itemType = this._weapon.Item.ItemType;
				if (userAgent.HasMount)
				{
					this._usedChannelIndex = 1;
					MatrixFrame frame = userAgent.Frame;
					bool flag = Vec2.DotProduct(frame.rotation.f.AsVec2.LeftVec(), (base.GameEntity.GetGlobalFrame().origin - frame.origin).AsVec2) > 0f;
					if (num < eyeGlobalHeight * 0.7f + userAgent.Position.z)
					{
						if (this._weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.AttachmentMask) || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Shield)
						{
							this._progressActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_down_horseback_left_begin : ActionIndexCache.act_pickup_from_right_down_horseback_left_begin);
							this._successActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_down_horseback_left_end : ActionIndexCache.act_pickup_from_right_down_horseback_left_end);
						}
						else
						{
							this._progressActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_down_horseback_begin : ActionIndexCache.act_pickup_from_right_down_horseback_begin);
							this._successActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_down_horseback_end : ActionIndexCache.act_pickup_from_right_down_horseback_end);
						}
					}
					else if (num < eyeGlobalHeight * 1.1f + userAgent.Position.z)
					{
						if (this._weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.AttachmentMask) || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Shield)
						{
							this._progressActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_middle_horseback_left_begin : ActionIndexCache.act_pickup_from_right_middle_horseback_left_begin);
							this._successActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_middle_horseback_left_end : ActionIndexCache.act_pickup_from_right_middle_horseback_left_end);
						}
						else
						{
							this._progressActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_middle_horseback_begin : ActionIndexCache.act_pickup_from_right_middle_horseback_begin);
							this._successActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_middle_horseback_end : ActionIndexCache.act_pickup_from_right_middle_horseback_end);
						}
					}
					else if (this._weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.AttachmentMask) || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Shield)
					{
						this._progressActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_up_horseback_left_begin : ActionIndexCache.act_pickup_from_right_up_horseback_left_begin);
						this._successActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_up_horseback_left_end : ActionIndexCache.act_pickup_from_right_up_horseback_left_end);
					}
					else
					{
						this._progressActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_up_horseback_begin : ActionIndexCache.act_pickup_from_right_up_horseback_begin);
						this._successActionIndex = (flag ? ActionIndexCache.act_pickup_from_left_up_horseback_end : ActionIndexCache.act_pickup_from_right_up_horseback_end);
					}
				}
				else if (this._weapon.CurrentUsageItem.WeaponFlags.HasAllFlags(WeaponFlags.RangedWeapon | WeaponFlags.NotUsableWithOneHand | WeaponFlags.Consumable))
				{
					this._usedChannelIndex = 0;
					this._progressActionIndex = ActionIndexCache.act_pickup_boulder_begin;
					this._successActionIndex = ActionIndexCache.act_pickup_boulder_end;
				}
				else if (num < eyeGlobalHeight * 0.4f + userAgent.Position.z)
				{
					this._usedChannelIndex = 0;
					if (this._weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.AttachmentMask) || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Shield)
					{
						this._progressActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_down_left_begin_left_stance : ActionIndexCache.act_pickup_down_left_begin);
						this._successActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_down_left_end_left_stance : ActionIndexCache.act_pickup_down_left_end);
					}
					else
					{
						this._progressActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_down_begin_left_stance : ActionIndexCache.act_pickup_down_begin);
						this._successActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_down_end_left_stance : ActionIndexCache.act_pickup_down_end);
					}
				}
				else if (num < eyeGlobalHeight * 1.1f + userAgent.Position.z)
				{
					this._usedChannelIndex = 1;
					if (this._weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.AttachmentMask) || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Shield)
					{
						this._progressActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_middle_left_begin_left_stance : ActionIndexCache.act_pickup_middle_left_begin);
						this._successActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_middle_left_end_left_stance : ActionIndexCache.act_pickup_middle_left_end);
					}
					else
					{
						this._progressActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_middle_begin_left_stance : ActionIndexCache.act_pickup_middle_begin);
						this._successActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_middle_end_left_stance : ActionIndexCache.act_pickup_middle_end);
					}
				}
				else
				{
					this._usedChannelIndex = 1;
					if (this._weapon.Item.ItemFlags.HasAnyFlag(ItemFlags.AttachmentMask) || itemType == ItemObject.ItemTypeEnum.Bow || itemType == ItemObject.ItemTypeEnum.Shield)
					{
						this._progressActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_up_left_begin_left_stance : ActionIndexCache.act_pickup_up_left_begin);
						this._successActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_up_left_end_left_stance : ActionIndexCache.act_pickup_up_left_end);
					}
					else
					{
						this._progressActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_up_begin_left_stance : ActionIndexCache.act_pickup_up_begin);
						this._successActionIndex = (isLeftStance ? ActionIndexCache.act_pickup_up_end_left_stance : ActionIndexCache.act_pickup_up_end);
					}
				}
				this.SetVisibleSynched(true, false);
				userAgent.SetActionChannel(this._usedChannelIndex, this._progressActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			}
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x000D0E1C File Offset: 0x000CF01C
		public override bool IsDisabledForAgent(Agent agent)
		{
			return (this._weapon.IsAnyConsumable() && this._weapon.Amount == 0) || (this._weapon.IsBanner() && !MissionGameModels.Current.BattleBannerBearersModel.IsInteractableFormationBanner(this, agent));
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x000D0E68 File Offset: 0x000CF068
		protected internal override void OnPhysicsCollision(ref PhysicsContact contact, WeakGameEntity entity0, WeakGameEntity entity1)
		{
			if (!GameNetwork.IsDedicatedServer && contact.NumberOfContactPairs > 0)
			{
				PhysicsContactInfo physicsContactInfo = default(PhysicsContactInfo);
				bool flag = false;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				for (int i = 0; i < contact.NumberOfContactPairs; i++)
				{
					for (int j = 0; j < contact[i].NumberOfContacts; j++)
					{
						if (!flag || contact[i][j].Impulse.LengthSquared > physicsContactInfo.Impulse.LengthSquared)
						{
							physicsContactInfo = contact[i][j];
							flag = true;
						}
					}
					switch (contact[i].ContactEventType)
					{
					case PhysicsEventType.CollisionStart:
						num++;
						break;
					case PhysicsEventType.CollisionStay:
						num2++;
						break;
					case PhysicsEventType.CollisionEnd:
						num3++;
						break;
					default:
						Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Usables\\SpawnedItemEntity.cs", "OnPhysicsCollision", 823);
						break;
					}
				}
				if (num2 > 0)
				{
					this.PlayPhysicsRollSound(physicsContactInfo.Impulse, physicsContactInfo.Position, physicsContactInfo.PhysicsMaterial1);
					return;
				}
				if (num > 0)
				{
					this.PlayPhysicsCollisionSound(physicsContactInfo.Impulse, physicsContactInfo.PhysicsMaterial1, physicsContactInfo.Position);
				}
			}
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x000D0FA8 File Offset: 0x000CF1A8
		private void PlayPhysicsCollisionSound(Vec3 impulse, PhysicsMaterial collidedMat, Vec3 collisionPoint)
		{
			float num = this._deletionTimer.ElapsedTime();
			if (impulse.LengthSquared > 0.0025000002f && this._lastSoundPlayTime + 0.333f < num)
			{
				this._lastSoundPlayTime = num;
				WeaponClass weaponClass = this._weapon.CurrentUsageItem.WeaponClass;
				float num2 = impulse.Length;
				bool flag = false;
				int num3;
				int num4;
				int num5;
				switch (weaponClass)
				{
				case WeaponClass.Dagger:
				case WeaponClass.ThrowingAxe:
				case WeaponClass.ThrowingKnife:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsDaggerlikeDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsDaggerlikeWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsDaggerlikeStone;
					goto IL_1AA;
				case WeaponClass.OneHandedSword:
				case WeaponClass.OneHandedAxe:
				case WeaponClass.Mace:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsSwordlikeDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsSwordlikeWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsSwordlikeStone;
					goto IL_1AA;
				case WeaponClass.TwoHandedSword:
				case WeaponClass.TwoHandedAxe:
				case WeaponClass.TwoHandedMace:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsGreatswordlikeDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsGreatswordlikeWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsGreatswordlikeStone;
					goto IL_1AA;
				case WeaponClass.OneHandedPolearm:
				case WeaponClass.TwoHandedPolearm:
				case WeaponClass.LowGripPolearm:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeStone;
					goto IL_1AA;
				case WeaponClass.Arrow:
				case WeaponClass.Bolt:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsArrowlikeDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsArrowlikeWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsArrowlikeStone;
					goto IL_1AA;
				case WeaponClass.SlingStone:
				case WeaponClass.Sling:
				case WeaponClass.Stone:
				case WeaponClass.BallistaStone:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeStone;
					goto IL_1AA;
				case WeaponClass.Bow:
				case WeaponClass.Crossbow:
				case WeaponClass.Javelin:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsBowlikeDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsBowlikeWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsBowlikeStone;
					goto IL_1AA;
				case WeaponClass.Boulder:
				case WeaponClass.BallistaBoulder:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsBoulderDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsBoulderWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsBoulderStone;
					flag = true;
					goto IL_1AA;
				case WeaponClass.SmallShield:
				case WeaponClass.LargeShield:
					num3 = ItemPhysicsSoundContainer.SoundCodePhysicsShieldlikeDefault;
					num4 = ItemPhysicsSoundContainer.SoundCodePhysicsShieldlikeWood;
					num5 = ItemPhysicsSoundContainer.SoundCodePhysicsShieldlikeStone;
					goto IL_1AA;
				}
				num3 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeDefault;
				num4 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeWood;
				num5 = ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeStone;
				IL_1AA:
				if (!flag)
				{
					num2 *= 0.16666667f;
					num2 = MBMath.ClampFloat(num2, 0f, 1f);
				}
				else
				{
					num2 = (num2 - 7f) * 0.030303031f * 0.1f + 0.9f;
					num2 = MBMath.ClampFloat(num2, 0.9f, 1f);
				}
				int soundIndex = num3;
				if (collidedMat.IsValid)
				{
					string name = collidedMat.Name;
					if (name.Contains("wood"))
					{
						soundIndex = num4;
					}
					else if (name.Contains("stone"))
					{
						soundIndex = num5;
					}
				}
				SoundEventParameter soundEventParameter = new SoundEventParameter("Force", num2);
				Mission.Current.MakeSound(soundIndex, collisionPoint, true, false, -1, -1, ref soundEventParameter);
			}
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x000D120C File Offset: 0x000CF40C
		private void PlayPhysicsRollSound(Vec3 impulse, Vec3 collisionPoint, PhysicsMaterial collidedMat)
		{
			WeaponComponentData currentUsageItem = this._weapon.CurrentUsageItem;
			if (currentUsageItem.WeaponClass == WeaponClass.Boulder && currentUsageItem.WeaponFlags.HasAllFlags(WeaponFlags.RangedWeapon | WeaponFlags.NotUsableWithOneHand | WeaponFlags.Consumable))
			{
				float num = this._deletionTimer.ElapsedTime();
				if (impulse.LengthSquared > 0.0001f && this._lastSoundPlayTime + 0.333f < num)
				{
					if (this._rollingSoundEvent == null || !this._rollingSoundEvent.IsValid)
					{
						this._lastSoundPlayTime = num;
						int soundCodeId = ItemPhysicsSoundContainer.SoundCodePhysicsBoulderDefault;
						string name = collidedMat.Name;
						if (name.Contains("stone"))
						{
							soundCodeId = ItemPhysicsSoundContainer.SoundCodePhysicsBoulderStone;
						}
						else if (name.Contains("wood"))
						{
							soundCodeId = ItemPhysicsSoundContainer.SoundCodePhysicsBoulderWood;
						}
						this._rollingSoundEvent = SoundEvent.CreateEvent(soundCodeId, Mission.Current.Scene);
						this._rollingSoundEvent.PlayInPosition(collisionPoint);
					}
					float value = impulse.Length * 0.033333335f;
					value = MBMath.ClampFloat(value, 0f, 1f);
					this._rollingSoundEvent.SetParameter("Force", value);
					this._rollingSoundEvent.SetPosition(collisionPoint);
				}
			}
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x000D132D File Offset: 0x000CF52D
		public bool IsStuckMissile()
		{
			return this.SpawnFlags.HasAnyFlag(Mission.WeaponSpawnFlags.AsMissile);
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x000D133B File Offset: 0x000CF53B
		public bool IsQuiverAndNotEmpty()
		{
			return this._weapon.Item.PrimaryWeapon.IsConsumable && this._weapon.Amount > 0;
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x000D1364 File Offset: 0x000CF564
		public bool IsBanner()
		{
			return this._weapon.IsBanner();
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x000D1371 File Offset: 0x000CF571
		public override TextObject GetInfoTextForBeingNotInteractable(Agent userAgent)
		{
			if (!base.IsDeactivated && this._weapon.IsAnyConsumable() && this._weapon.Amount == 0)
			{
				return GameTexts.FindText("str_ui_empty_quiver", null);
			}
			return base.GetInfoTextForBeingNotInteractable(userAgent);
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x000D13A8 File Offset: 0x000CF5A8
		public void StopPhysicsAndSetFrameForClient(MatrixFrame frame, GameEntity parent)
		{
			if (parent != null)
			{
				frame = parent.GetGlobalFrame().TransformToParent(frame);
			}
			frame.rotation.Orthonormalize();
			this._clientSyncData = new SpawnedItemEntity.ClientSyncData();
			this._clientSyncData.Frame = frame;
			this._clientSyncData.Timer = new Timer(Mission.Current.CurrentTime, 0.5f, false);
			this._clientSyncData.Parent = parent;
			if (!this.PhysicsStopped)
			{
				this.PhysicsStopped = true;
				if (!this._weapon.IsEmpty && !base.GameEntity.BodyFlag.HasAnyFlag(BodyFlags.Disabled))
				{
					base.GameEntity.DisableDynamicBodySimulation();
					return;
				}
				base.GameEntity.RemovePhysics(false);
			}
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x000D1469 File Offset: 0x000CF669
		public void ConsumeWeaponAmount(short consumedAmount)
		{
			this._weapon.Consume(consumedAmount);
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x000D1478 File Offset: 0x000CF678
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return null;
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x000D147B File Offset: 0x000CF67B
		public void RequestDeletionOnNextTick()
		{
			this._deletionTimer = new Timer(Mission.Current.CurrentTime, -1f, true);
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x000D1498 File Offset: 0x000CF698
		public override void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			base.OnAfterReadFromNetwork(synchedMissionObjectReadableRecord, false);
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x000D14A2 File Offset: 0x000CF6A2
		public SpawnedItemEntity() : base(false)
		{
		}

		// Token: 0x0400158F RID: 5519
		private MissionWeapon _weapon;

		// Token: 0x04001590 RID: 5520
		private bool _hasLifeTime;

		// Token: 0x04001591 RID: 5521
		public string WeaponName = "";

		// Token: 0x04001592 RID: 5522
		private const float LongLifeTime = 180f;

		// Token: 0x04001593 RID: 5523
		private const float DisablePhysicsTime = 10f;

		// Token: 0x04001594 RID: 5524
		private const float QuickFadeoutLifeTime = 5f;

		// Token: 0x04001595 RID: 5525
		private const float TotalFadeOutInDuration = 0.5f;

		// Token: 0x04001596 RID: 5526
		private const float PreventStationaryCheckTime = 1f;

		// Token: 0x04001597 RID: 5527
		private Timer _disablePhysicsTimer;

		// Token: 0x04001598 RID: 5528
		private bool _physicsStopped;

		// Token: 0x04001599 RID: 5529
		private bool _readyToBeDeleted;

		// Token: 0x0400159A RID: 5530
		private Timer _deletionTimer;

		// Token: 0x0400159B RID: 5531
		private int _usedChannelIndex;

		// Token: 0x0400159C RID: 5532
		private ActionIndexCache _progressActionIndex;

		// Token: 0x0400159D RID: 5533
		private ActionIndexCache _successActionIndex;

		// Token: 0x0400159E RID: 5534
		private float _lastSoundPlayTime;

		// Token: 0x0400159F RID: 5535
		private const float MinSoundDelay = 0.333f;

		// Token: 0x040015A0 RID: 5536
		private SoundEvent _rollingSoundEvent;

		// Token: 0x040015A1 RID: 5537
		private SpawnedItemEntity.ClientSyncData _clientSyncData;

		// Token: 0x040015A2 RID: 5538
		private GameEntity _ownerGameEntity;

		// Token: 0x040015A3 RID: 5539
		private Vec3 _fakeSimulationVelocity;

		// Token: 0x040015A4 RID: 5540
		private bool _alreadyMadeWaterDropSound;

		// Token: 0x040015A6 RID: 5542
		private bool _disableDynamicPhysicsNextFrame;

		// Token: 0x040015A7 RID: 5543
		private GameEntity _groundEntityWhenDisabled;

		// Token: 0x02000652 RID: 1618
		private class ClientSyncData
		{
			// Token: 0x04002181 RID: 8577
			public MatrixFrame Frame;

			// Token: 0x04002182 RID: 8578
			public GameEntity Parent;

			// Token: 0x04002183 RID: 8579
			public Timer Timer;
		}
	}
}
