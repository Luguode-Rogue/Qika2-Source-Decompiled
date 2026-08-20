using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000343 RID: 835
	public class Ballista : RangedSiegeWeapon, ISpawnable
	{
		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002ED3 RID: 11987 RVA: 0x000B5609 File Offset: 0x000B3809
		// (set) Token: 0x06002ED4 RID: 11988 RVA: 0x000B5611 File Offset: 0x000B3811
		private protected SynchedMissionObject ballistaBody { protected get; private set; }

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06002ED5 RID: 11989 RVA: 0x000B561A File Offset: 0x000B381A
		// (set) Token: 0x06002ED6 RID: 11990 RVA: 0x000B5622 File Offset: 0x000B3822
		private protected SynchedMissionObject ballistaNavel { protected get; private set; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06002ED7 RID: 11991 RVA: 0x000B562B File Offset: 0x000B382B
		public override float DirectionRestriction
		{
			get
			{
				return this.HorizontalDirectionRestriction;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x000B5633 File Offset: 0x000B3833
		protected override float ShootingSpeed
		{
			get
			{
				return this.BallistaShootingSpeed;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x000B563B File Offset: 0x000B383B
		public override Vec3 CanShootAtPointCheckingOffset
		{
			get
			{
				return new Vec3(0f, 0f, 0.5f, -1f);
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06002EDA RID: 11994 RVA: 0x000B5656 File Offset: 0x000B3856
		protected override bool WeaponMovesDownToReload
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002EDB RID: 11995 RVA: 0x000B5659 File Offset: 0x000B3859
		public override string MultipleProjectileId
		{
			get
			{
				return "ballista_c_projectile_grape";
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002EDC RID: 11996 RVA: 0x000B5660 File Offset: 0x000B3860
		public override string MultipleProjectileFlyingId
		{
			get
			{
				return "ballista_c_projectile_grape_projectile";
			}
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x000B5668 File Offset: 0x000B3868
		protected override void RegisterAnimationParameters()
		{
			this.SkeletonOwnerObjects = new SynchedMissionObject[1];
			this.Skeletons = new Skeleton[1];
			List<SynchedMissionObject> list = this.ballistaBody.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.SkeletonTag);
			if (list.Count == 0)
			{
				this.SkeletonOwnerObjects[0] = this.ballistaBody;
			}
			else
			{
				this.SkeletonOwnerObjects[0] = list[0];
			}
			this.Skeletons[0] = this.SkeletonOwnerObjects[0].GameEntity.Skeleton;
			base.SkeletonName = "ballista_skeleton";
			base.FireAnimation = "ballista_fire";
			base.FireAnimationIndex = MBAnimation.GetAnimationIndexWithName("ballista_fire");
			base.SetUpAnimation = "ballista_set_up";
			base.SetUpAnimationIndex = MBAnimation.GetAnimationIndexWithName("ballista_set_up");
			this._idleAnimationActionIndex = ActionIndexCache.Create(this.IdleActionName);
			this._reloadAnimationActionIndex = ActionIndexCache.Create(this.ReloadActionName);
			this._placeAmmoStartAnimationActionIndex = ActionIndexCache.Create(this.PlaceAmmoStartActionName);
			this._placeAmmoEndAnimationActionIndex = ActionIndexCache.Create(this.PlaceAmmoEndActionName);
			this._pickUpAmmoStartAnimationActionIndex = ActionIndexCache.Create(this.PickUpAmmoStartActionName);
			this._pickUpAmmoEndAnimationActionIndex = ActionIndexCache.Create(this.PickUpAmmoEndActionName);
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x000B578F File Offset: 0x000B398F
		public override SiegeEngineType GetSiegeEngineType()
		{
			return DefaultSiegeEngineTypes.Ballista;
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x000B5798 File Offset: 0x000B3998
		protected internal override void OnInit()
		{
			this.ballistaBody = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.BodyTag)[0];
			this.ballistaNavel = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive(this.NavelTag)[0];
			this.RotationObject = this;
			base.OnInit();
			this.UsesMouseForAiming = true;
			this.GetSoundEventIndices();
			this._ballistaNavelInitialFrame = this.ballistaNavel.GameEntity.GetFrame();
			MatrixFrame globalFrame = this.ballistaBody.GameEntity.GetGlobalFrame();
			this._ballistaBodyInitialLocalFrame = this.ballistaBody.GameEntity.GetFrame();
			MatrixFrame globalFrame2 = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
			this._pilotInitialLocalFrame = base.PilotStandingPoint.GameEntity.GetFrame();
			this._pilotInitialLocalIKFrame = globalFrame2.TransformToLocal(globalFrame);
			this._missileInitialLocalFrame = base.Projectile.GameEntity.GetFrame();
			base.PilotStandingPoint.AddComponent(new ClearHandInverseKinematicsOnStopUsageComponent());
			this.MissileStartingPositionEntityForSimulation = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.Projectile.GameEntity.Parent.GetChildren().FirstOrDefault((WeakGameEntity x) => x.Name == "projectile_leaving_position"));
			this.EnemyRangeToStopUsing = 7f;
			this.AttackClickWillReload = true;
			this.WeaponNeedsClickToReload = true;
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.ApplyAimChange();
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x000B591C File Offset: 0x000B3B1C
		public override void OnPilotAssignedDuringSpawn()
		{
			base.PilotAgent.SetActionChannel(1, this._idleAnimationActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			MatrixFrame globalFrame = base.PilotStandingPoint.GameEntity.GetGlobalFrame();
			base.PilotAgent.TeleportToPosition(globalFrame.origin);
			base.PilotAgent.DisableScriptedMovement();
			Agent pilotAgent = base.PilotAgent;
			Vec2 vec = globalFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			pilotAgent.SetMovementDirection(vec);
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x000B59B7 File Offset: 0x000B3BB7
		protected override bool CanRotate()
		{
			return base.State != RangedSiegeWeapon.WeaponState.Shooting;
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x000B59C5 File Offset: 0x000B3BC5
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new BallistaAI(this);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000B59D0 File Offset: 0x000B3BD0
		protected override void OnRangedSiegeWeaponStateChange()
		{
			base.OnRangedSiegeWeaponStateChange();
			RangedSiegeWeapon.WeaponState state = base.State;
			if (state != RangedSiegeWeapon.WeaponState.Idle)
			{
				if (state == RangedSiegeWeapon.WeaponState.WaitingBeforeProjectileLeaving)
				{
					if (!GameNetwork.IsClientOrReplay)
					{
						base.Projectile.SetVisibleSynched(false, false);
						return;
					}
					base.Projectile.GameEntity.SetVisibilityExcludeParents(false);
					return;
				}
			}
			else if (base.AmmoCount > 0)
			{
				if (!GameNetwork.IsClientOrReplay)
				{
					this.ConsumeAmmo();
					return;
				}
				this.SetAmmo(base.AmmoCount - 1);
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x000B5A40 File Offset: 0x000B3C40
		protected override float MaximumBallisticError
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06002EE5 RID: 12005 RVA: 0x000B5A47 File Offset: 0x000B3C47
		protected override float HorizontalAimSensitivity
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x000B5A4E File Offset: 0x000B3C4E
		protected override float VerticalAimSensitivity
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000B5A55 File Offset: 0x000B3C55
		protected override void HandleUserAiming(float dt)
		{
			if (base.PilotAgent == null)
			{
				this.TargetReleaseAngle = 0f;
			}
			base.HandleUserAiming(dt);
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x000B5A74 File Offset: 0x000B3C74
		protected override void ApplyAimChange()
		{
			MatrixFrame ballistaNavelInitialFrame = this._ballistaNavelInitialFrame;
			ballistaNavelInitialFrame.rotation.RotateAboutAnArbitraryVector(this._ballistaNavelInitialFrame.rotation.u, this.CurrentDirection);
			this.ballistaNavel.GameEntity.SetLocalFrame(ref ballistaNavelInitialFrame, false);
			MatrixFrame matrixFrame = this._ballistaNavelInitialFrame.TransformToLocal(this._pilotInitialLocalFrame);
			MatrixFrame matrixFrame2 = ballistaNavelInitialFrame.TransformToParent(matrixFrame);
			base.PilotStandingPoint.GameEntity.SetLocalFrame(ref matrixFrame2, false);
			MatrixFrame ballistaBodyInitialLocalFrame = this._ballistaBodyInitialLocalFrame;
			ballistaBodyInitialLocalFrame.rotation.RotateAboutAnArbitraryVector(ballistaBodyInitialLocalFrame.rotation.s, -this.CurrentReleaseAngle);
			this.ballistaBody.GameEntity.SetLocalFrame(ref ballistaBodyInitialLocalFrame, false);
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000B5B31 File Offset: 0x000B3D31
		protected override void ApplyCurrentDirectionToEntity()
		{
			this.ApplyAimChange();
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000B5B39 File Offset: 0x000B3D39
		protected override void GetSoundEventIndices()
		{
			this.MoveSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/siege/ballista/move");
			this.ReloadSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/siege/ballista/reload");
			this.FireSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/siege/ballista/fire");
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000B5B6B File Offset: 0x000B3D6B
		protected internal override bool IsTargetValid(ITargetable target)
		{
			return !(target is ICastleKeyPosition);
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000B5B7C File Offset: 0x000B3D7C
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick | ScriptComponentBehavior.TickRequirement.TickParallel;
			}
			return base.GetTickRequirement();
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x000B5BAA File Offset: 0x000B3DAA
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (this._changeToState != RangedSiegeWeapon.WeaponState.Invalid)
			{
				base.State = this._changeToState;
				this._changeToState = RangedSiegeWeapon.WeaponState.Invalid;
			}
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x000B5BD0 File Offset: 0x000B3DD0
		protected internal override void OnTickParallel(float dt)
		{
			base.OnTickParallel(dt);
			if (!base.GameEntity.IsVisibleIncludeParents())
			{
				return;
			}
			if (base.PilotAgent != null)
			{
				Agent pilotAgent = base.PilotAgent;
				MatrixFrame globalFrame = this.ballistaBody.GameEntity.GetGlobalFrame();
				pilotAgent.SetHandInverseKinematicsFrameForMissionObjectUsage(this._pilotInitialLocalIKFrame, globalFrame, this.AnimationHeightDifference);
				ActionIndexCache currentAction = base.PilotAgent.GetCurrentAction(1);
				if (currentAction == this._pickUpAmmoEndAnimationActionIndex || currentAction == this._placeAmmoStartAnimationActionIndex)
				{
					MatrixFrame frame = base.PilotAgent.Frame;
					MatrixFrame matrixFrame = base.PilotAgent.GetBoneEntitialFrame(base.PilotAgent.Monster.MainHandItemBoneIndex, false);
					matrixFrame = frame.TransformToParent(matrixFrame);
					base.Projectile.GameEntity.SetGlobalFrame(matrixFrame, true);
				}
				else
				{
					base.Projectile.GameEntity.SetFrame(ref this._missileInitialLocalFrame, true);
				}
			}
			if (GameNetwork.IsClientOrReplay)
			{
				return;
			}
			switch (base.State)
			{
			case RangedSiegeWeapon.WeaponState.LoadingAmmo:
			{
				bool value = false;
				if (base.PilotAgent != null)
				{
					if (!this.HasAmmo)
					{
						if (base.PilotAgent.Controller == AgentControllerType.AI)
						{
							base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
							return;
						}
						break;
					}
					else
					{
						ActionIndexCache currentAction2 = base.PilotAgent.GetCurrentAction(1);
						this.FinalReloadSpeed = MissionGameModels.Current.MissionSiegeEngineCalculationModel.CalculateReloadSpeed(base.PilotAgent, this.BaseReloadSpeed);
						base.PilotAgent.SetCurrentActionSpeed(1, this.FinalReloadSpeed);
						if (currentAction2 != this._pickUpAmmoStartAnimationActionIndex && currentAction2 != this._pickUpAmmoEndAnimationActionIndex && currentAction2 != this._placeAmmoStartAnimationActionIndex && currentAction2 != this._placeAmmoEndAnimationActionIndex && !base.PilotAgent.SetActionChannel(1, this._pickUpAmmoStartAnimationActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && base.PilotAgent.Controller != AgentControllerType.AI)
						{
							base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
						else if (currentAction2 == this._pickUpAmmoEndAnimationActionIndex || currentAction2 == this._placeAmmoStartAnimationActionIndex)
						{
							value = true;
						}
						else if (currentAction2 == this._placeAmmoEndAnimationActionIndex)
						{
							value = true;
							this._changeToState = RangedSiegeWeapon.WeaponState.WaitingBeforeIdle;
						}
					}
				}
				base.Projectile.SetVisibleSynched(value, false);
				return;
			}
			case RangedSiegeWeapon.WeaponState.WaitingBeforeIdle:
				if (base.PilotAgent == null)
				{
					this._changeToState = RangedSiegeWeapon.WeaponState.Idle;
					return;
				}
				if (base.PilotAgent.GetCurrentAction(1) != this._placeAmmoEndAnimationActionIndex)
				{
					if (base.PilotAgent.Controller != AgentControllerType.AI)
					{
						base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					this._changeToState = RangedSiegeWeapon.WeaponState.Idle;
					return;
				}
				if (base.PilotAgent.GetCurrentActionProgress(1) > 0.9999f)
				{
					this._changeToState = RangedSiegeWeapon.WeaponState.Idle;
					if (base.PilotAgent != null && !base.PilotAgent.SetActionChannel(1, this._idleAnimationActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && base.PilotAgent.Controller != AgentControllerType.AI)
					{
						base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						return;
					}
				}
				break;
			case RangedSiegeWeapon.WeaponState.Reloading:
				this.FinalReloadSpeed = MissionGameModels.Current.MissionSiegeEngineCalculationModel.CalculateReloadSpeed(base.PilotAgent, this.BaseReloadSpeed);
				if (base.PilotAgent != null && !base.PilotAgent.SetActionChannel(1, this._reloadAnimationActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && base.PilotAgent.Controller != AgentControllerType.AI)
				{
					base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					return;
				}
				break;
			default:
				if (base.PilotAgent != null)
				{
					if (base.PilotAgent.IsInBeingStruckAction)
					{
						if (base.PilotAgent.GetCurrentAction(1) != ActionIndexCache.act_strike_bent_over)
						{
							base.PilotAgent.SetActionChannel(1, ActionIndexCache.act_strike_bent_over, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
							return;
						}
					}
					else if (!base.PilotAgent.SetActionChannel(1, this._idleAnimationActionIndex, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true) && base.PilotAgent.Controller != AgentControllerType.AI)
					{
						base.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
				}
				break;
			}
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x000B604D File Offset: 0x000B424D
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			TextObject textObject = new TextObject("{=fEQAPJ2e}{KEY} Use", null);
			textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
			return textObject;
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x000B607C File Offset: 0x000B427C
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			return new TextObject("{=abbALYlp}Ballista", null);
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x000B608C File Offset: 0x000B428C
		protected override void UpdateAmmoMesh()
		{
			int num = 8 - base.AmmoCount;
			base.GameEntity.SetVectorArgument(0f, (float)num, 0f, 0f);
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x000B60C4 File Offset: 0x000B42C4
		public override float ProcessTargetValue(float baseValue, TargetFlags flags)
		{
			if (flags.HasAnyFlag(TargetFlags.NotAThreat))
			{
				return -1000f;
			}
			if (flags.HasAnyFlag(TargetFlags.IsSiegeEngine))
			{
				baseValue *= 0.2f;
			}
			if (flags.HasAnyFlag(TargetFlags.IsStructure))
			{
				baseValue *= 0.05f;
			}
			if (flags.HasAnyFlag(TargetFlags.DebugThreat))
			{
				baseValue *= 10000f;
			}
			return baseValue;
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x000B611C File Offset: 0x000B431C
		public override TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = TargetFlags.None;
			targetFlags |= TargetFlags.IsFlammable;
			targetFlags |= TargetFlags.IsSiegeEngine;
			if (this.Side == BattleSideEnum.Attacker)
			{
				targetFlags |= TargetFlags.IsAttacker;
			}
			targetFlags |= TargetFlags.IsSmall;
			if (base.IsDestroyed || this.IsDeactivated)
			{
				targetFlags |= TargetFlags.NotAThreat;
			}
			if (this.Side == BattleSideEnum.Attacker && DebugSiegeBehavior.DebugDefendState == DebugSiegeBehavior.DebugStateDefender.DebugDefendersToBallistae)
			{
				targetFlags |= TargetFlags.DebugThreat;
			}
			if (this.Side == BattleSideEnum.Defender && DebugSiegeBehavior.DebugAttackState == DebugSiegeBehavior.DebugStateAttacker.DebugAttackersToBallistae)
			{
				targetFlags |= TargetFlags.DebugThreat;
			}
			return targetFlags;
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x000B618D File Offset: 0x000B438D
		public override float GetTargetValue(List<Vec3> weaponPos)
		{
			return 30f * base.GetUserMultiplierOfWeapon() * this.GetDistanceMultiplierOfWeapon(weaponPos[0]) * base.GetHitPointMultiplierOfWeapon();
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x000B61B0 File Offset: 0x000B43B0
		public void SetSpawnedFromSpawner()
		{
			this._spawnedFromSpawner = true;
		}

		// Token: 0x040012AF RID: 4783
		public string NavelTag = "BallistaNavel";

		// Token: 0x040012B0 RID: 4784
		public string BodyTag = "BallistaBody";

		// Token: 0x040012B1 RID: 4785
		public string SkeletonTag = "SkeletonEntity";

		// Token: 0x040012B2 RID: 4786
		public float AnimationHeightDifference;

		// Token: 0x040012B5 RID: 4789
		private MatrixFrame _ballistaBodyInitialLocalFrame;

		// Token: 0x040012B6 RID: 4790
		private MatrixFrame _ballistaNavelInitialFrame;

		// Token: 0x040012B7 RID: 4791
		private MatrixFrame _pilotInitialLocalFrame;

		// Token: 0x040012B8 RID: 4792
		private MatrixFrame _pilotInitialLocalIKFrame;

		// Token: 0x040012B9 RID: 4793
		private MatrixFrame _missileInitialLocalFrame;

		// Token: 0x040012BA RID: 4794
		[EditableScriptComponentVariable(true, "")]
		protected string IdleActionName = "act_usage_ballista_idle_attacker";

		// Token: 0x040012BB RID: 4795
		[EditableScriptComponentVariable(true, "")]
		protected string ReloadActionName = "act_usage_ballista_reload_attacker";

		// Token: 0x040012BC RID: 4796
		[EditableScriptComponentVariable(true, "")]
		protected string PlaceAmmoStartActionName = "act_usage_ballista_ammo_place_start_attacker";

		// Token: 0x040012BD RID: 4797
		[EditableScriptComponentVariable(true, "")]
		protected string PlaceAmmoEndActionName = "act_usage_ballista_ammo_place_end_attacker";

		// Token: 0x040012BE RID: 4798
		[EditableScriptComponentVariable(true, "")]
		protected string PickUpAmmoStartActionName = "act_usage_ballista_ammo_pick_up_start_attacker";

		// Token: 0x040012BF RID: 4799
		[EditableScriptComponentVariable(true, "")]
		protected string PickUpAmmoEndActionName = "act_usage_ballista_ammo_pick_up_end_attacker";

		// Token: 0x040012C0 RID: 4800
		private ActionIndexCache _idleAnimationActionIndex;

		// Token: 0x040012C1 RID: 4801
		private ActionIndexCache _reloadAnimationActionIndex;

		// Token: 0x040012C2 RID: 4802
		private ActionIndexCache _placeAmmoStartAnimationActionIndex;

		// Token: 0x040012C3 RID: 4803
		private ActionIndexCache _placeAmmoEndAnimationActionIndex;

		// Token: 0x040012C4 RID: 4804
		private ActionIndexCache _pickUpAmmoStartAnimationActionIndex;

		// Token: 0x040012C5 RID: 4805
		private ActionIndexCache _pickUpAmmoEndAnimationActionIndex;

		// Token: 0x040012C6 RID: 4806
		[EditableScriptComponentVariable(true, "")]
		public float HorizontalDirectionRestriction = 1.5707964f;

		// Token: 0x040012C7 RID: 4807
		public float BallistaShootingSpeed = 120f;

		// Token: 0x040012C8 RID: 4808
		private RangedSiegeWeapon.WeaponState _changeToState = RangedSiegeWeapon.WeaponState.Invalid;
	}
}
