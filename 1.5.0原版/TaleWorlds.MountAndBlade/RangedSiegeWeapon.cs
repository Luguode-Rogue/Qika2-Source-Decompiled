using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000352 RID: 850
	public abstract class RangedSiegeWeapon : SiegeWeapon
	{
		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x0600301D RID: 12317 RVA: 0x000BE221 File Offset: 0x000BC421
		public virtual string MultipleFireProjectileId
		{
			get
			{
				return "grapeshot_fire_stack";
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x000BE228 File Offset: 0x000BC428
		public virtual string MultipleFireProjectileFlyingId
		{
			get
			{
				return "grapeshot_fire_projectile";
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x0600301F RID: 12319 RVA: 0x000BE22F File Offset: 0x000BC42F
		public virtual string MultipleProjectileId
		{
			get
			{
				return "grapeshot_stack";
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06003020 RID: 12320 RVA: 0x000BE236 File Offset: 0x000BC436
		public virtual string MultipleProjectileFlyingId
		{
			get
			{
				return "grapeshot_projectile";
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06003021 RID: 12321 RVA: 0x000BE23D File Offset: 0x000BC43D
		public virtual string SingleFireProjectileId
		{
			get
			{
				return "pot";
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06003022 RID: 12322 RVA: 0x000BE244 File Offset: 0x000BC444
		public virtual string SingleFireProjectileFlyingId
		{
			get
			{
				return "pot_projectile";
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06003023 RID: 12323 RVA: 0x000BE24B File Offset: 0x000BC44B
		public virtual string SingleProjectileId
		{
			get
			{
				return "boulder";
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x000BE252 File Offset: 0x000BC452
		public virtual string SingleProjectileFlyingId
		{
			get
			{
				return "boulder_projectile";
			}
		}

		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x06003025 RID: 12325 RVA: 0x000BE25C File Offset: 0x000BC45C
		// (remove) Token: 0x06003026 RID: 12326 RVA: 0x000BE294 File Offset: 0x000BC494
		public event Action<RangedSiegeWeapon, Agent> OnAgentLoadsMachine;

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06003027 RID: 12327 RVA: 0x000BE2C9 File Offset: 0x000BC4C9
		// (set) Token: 0x06003028 RID: 12328 RVA: 0x000BE2D1 File Offset: 0x000BC4D1
		public RangedSiegeWeapon.WeaponState State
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
						GameNetwork.WriteMessage(new SetRangedSiegeWeaponState(base.Id, value));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
					}
					this._state = value;
					this.OnRangedSiegeWeaponStateChange();
				}
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06003029 RID: 12329 RVA: 0x000BE30E File Offset: 0x000BC50E
		protected virtual float MaximumBallisticError
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x0600302A RID: 12330
		protected abstract float ShootingSpeed { get; }

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600302B RID: 12331 RVA: 0x000BE315 File Offset: 0x000BC515
		public virtual Vec3 CanShootAtPointCheckingOffset
		{
			get
			{
				return Vec3.Zero;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600302C RID: 12332 RVA: 0x000BE31C File Offset: 0x000BC51C
		// (set) Token: 0x0600302D RID: 12333 RVA: 0x000BE324 File Offset: 0x000BC524
		public GameEntity CameraHolder { get; private set; }

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600302E RID: 12334 RVA: 0x000BE32D File Offset: 0x000BC52D
		// (set) Token: 0x0600302F RID: 12335 RVA: 0x000BE335 File Offset: 0x000BC535
		private protected SynchedMissionObject Projectile { protected get; private set; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x000BE340 File Offset: 0x000BC540
		protected Vec3 MissileStartingGlobalPositionForSimulation
		{
			get
			{
				if (this.MissileStartingPositionEntityForSimulation != null)
				{
					return this.MissileStartingPositionEntityForSimulation.GlobalPosition;
				}
				SynchedMissionObject projectile = this.Projectile;
				if (projectile == null)
				{
					return Vec3.Zero;
				}
				return projectile.GameEntity.GlobalPosition;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (set) Token: 0x06003031 RID: 12337 RVA: 0x000BE384 File Offset: 0x000BC584
		protected string SkeletonName
		{
			set
			{
				this.SkeletonNames = new string[]
				{
					value
				};
			}
		}

		// Token: 0x17000903 RID: 2307
		// (set) Token: 0x06003032 RID: 12338 RVA: 0x000BE396 File Offset: 0x000BC596
		protected string FireAnimation
		{
			set
			{
				this.FireAnimations = new string[]
				{
					value
				};
			}
		}

		// Token: 0x17000904 RID: 2308
		// (set) Token: 0x06003033 RID: 12339 RVA: 0x000BE3A8 File Offset: 0x000BC5A8
		protected string SetUpAnimation
		{
			set
			{
				this.SetUpAnimations = new string[]
				{
					value
				};
			}
		}

		// Token: 0x17000905 RID: 2309
		// (set) Token: 0x06003034 RID: 12340 RVA: 0x000BE3BA File Offset: 0x000BC5BA
		protected int FireAnimationIndex
		{
			set
			{
				this.FireAnimationIndices = new int[]
				{
					value
				};
			}
		}

		// Token: 0x17000906 RID: 2310
		// (set) Token: 0x06003035 RID: 12341 RVA: 0x000BE3CC File Offset: 0x000BC5CC
		protected int SetUpAnimationIndex
		{
			set
			{
				this.SetUpAnimationIndices = new int[]
				{
					value
				};
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06003036 RID: 12342 RVA: 0x000BE3DE File Offset: 0x000BC5DE
		// (set) Token: 0x06003037 RID: 12343 RVA: 0x000BE3E6 File Offset: 0x000BC5E6
		protected ItemObject LoadedMissileItem
		{
			get
			{
				return this._loadedMissileItem;
			}
			set
			{
				this._loadedMissileItem = value;
				this.OnLoadedMissileItemChanged();
			}
		}

		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x06003038 RID: 12344 RVA: 0x000BE3F8 File Offset: 0x000BC5F8
		// (remove) Token: 0x06003039 RID: 12345 RVA: 0x000BE430 File Offset: 0x000BC630
		public event RangedSiegeWeapon.OnSiegeWeaponReloadDone OnReloadDone;

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x000BE465 File Offset: 0x000BC665
		protected virtual bool WeaponMovesDownToReload
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x000BE468 File Offset: 0x000BC668
		// (set) Token: 0x0600303C RID: 12348 RVA: 0x000BE470 File Offset: 0x000BC670
		public int AmmoCount
		{
			get
			{
				return this.CurrentAmmo;
			}
			protected set
			{
				this.CurrentAmmo = value;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x000BE479 File Offset: 0x000BC679
		// (set) Token: 0x0600303E RID: 12350 RVA: 0x000BE481 File Offset: 0x000BC681
		protected virtual bool HasAmmo { get; set; } = true;

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x000BE48A File Offset: 0x000BC68A
		public virtual float DirectionRestriction
		{
			get
			{
				return 2.0943952f;
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06003040 RID: 12352 RVA: 0x000BE491 File Offset: 0x000BC691
		protected virtual float HorizontalAimSensitivity
		{
			get
			{
				return 0.2f;
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06003041 RID: 12353 RVA: 0x000BE498 File Offset: 0x000BC698
		protected virtual float VerticalAimSensitivity
		{
			get
			{
				return 0.2f;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06003042 RID: 12354 RVA: 0x000BE49F File Offset: 0x000BC69F
		protected virtual float ReloadSpeedMultiplier
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x000BE4A6 File Offset: 0x000BC6A6
		// (set) Token: 0x06003044 RID: 12356 RVA: 0x000BE4AE File Offset: 0x000BC6AE
		public bool PlayerForceUse { get; private set; }

		// Token: 0x06003045 RID: 12357
		protected abstract void RegisterAnimationParameters();

		// Token: 0x06003046 RID: 12358
		protected abstract void GetSoundEventIndices();

		// Token: 0x06003047 RID: 12359 RVA: 0x000BE4B8 File Offset: 0x000BC6B8
		protected virtual void ConsumeAmmo()
		{
			int ammoCount = this.AmmoCount;
			this.AmmoCount = ammoCount - 1;
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new SetRangedSiegeWeaponAmmo(base.Id, this.AmmoCount));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
			}
			this.UpdateAmmoMesh();
			this.CheckAmmo();
		}

		// Token: 0x06003048 RID: 12360 RVA: 0x000BE50B File Offset: 0x000BC70B
		public virtual void SetAmmo(int ammoLeft)
		{
			if (this.AmmoCount != ammoLeft)
			{
				this.AmmoCount = ammoLeft;
				this.UpdateAmmoMesh();
				this.CheckAmmo();
			}
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x000BE529 File Offset: 0x000BC729
		public virtual void SetStartAmmo(int ammoLeft)
		{
			if (this.AmmoCount != ammoLeft)
			{
				this.AmmoCount = ammoLeft;
				this.UpdateAmmoMesh();
				this.CheckAmmo();
			}
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x000BE548 File Offset: 0x000BC748
		protected virtual void CheckAmmo()
		{
			if (this.AmmoCount <= 0 && this.StartingAmmoCount > 0)
			{
				this.HasAmmo = false;
				base.SetForcedUse(false);
				foreach (StandingPoint standingPoint in base.AmmoPickUpPoints)
				{
					standingPoint.IsDeactivated = true;
				}
			}
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x000BE5BC File Offset: 0x000BC7BC
		protected void ChangeProjectileEntityServer(Agent loadingAgent, string missileItemID)
		{
			List<SynchedMissionObject> list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("projectile");
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].GameEntity.HasTag(missileItemID))
				{
					this.Projectile = list[i];
					this._projectileIndex = i;
					break;
				}
			}
			this.LoadedMissileItem = Game.Current.ObjectManager.GetObject<ItemObject>(missileItemID);
			if (GameNetwork.IsServerOrRecorder)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new RangedSiegeWeaponChangeProjectile(base.Id, this._projectileIndex));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
			}
			Action<RangedSiegeWeapon, Agent> onAgentLoadsMachine = this.OnAgentLoadsMachine;
			if (onAgentLoadsMachine == null)
			{
				return;
			}
			onAgentLoadsMachine(this, loadingAgent);
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x000BE66C File Offset: 0x000BC86C
		public void ChangeProjectileEntityClient(int index)
		{
			List<SynchedMissionObject> list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("projectile");
			this.Projectile = list[index];
			this._projectileIndex = index;
		}

		// Token: 0x0600304D RID: 12365 RVA: 0x000BE6A0 File Offset: 0x000BC8A0
		protected internal override void OnInit()
		{
			base.OnInit();
			this.DetermineDefaultBattleSide();
			this.ReleaseAngleRestrictionCenter = (this.TopReleaseAngleRestriction + this.BottomReleaseAngleRestriction) * 0.5f;
			this.ReleaseAngleRestrictionAngle = this.TopReleaseAngleRestriction - this.BottomReleaseAngleRestriction;
			this.CurrentReleaseAngle = (this._lastSyncedReleaseAngle = this.ReleaseAngleRestrictionCenter);
			this.OriginalMissileItem = Game.Current.ObjectManager.GetObject<ItemObject>(this.MissileItemID);
			this._projectileRadiusCached = -1f;
			this.LoadedMissileItem = this.OriginalMissileItem;
			this.OriginalMissileWeaponStatsDataForTargeting = new MissionWeapon(this.OriginalMissileItem, null, null).GetWeaponStatsDataForUsage(0);
			if (this.RotationObject == null)
			{
				this.RotationObject = this;
			}
			this._rotationObjectInitialFrame = this.RotationObject.GameEntity.GetFrame();
			this.CurrentDirection = (this._lastSyncedDirection = 0f);
			this._syncTimer = 0f;
			List<WeakGameEntity> list = base.GameEntity.CollectChildrenEntitiesWithTag("cameraHolder");
			if (list.Count > 0)
			{
				this.CameraHolder = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(list[0]);
				this._cameraHolderInitialFrame = this.CameraHolder.GetFrame();
				if (GameNetwork.IsClientOrReplay)
				{
					this.MakeVisibilityCheck = false;
				}
			}
			List<SynchedMissionObject> list2 = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("projectile");
			foreach (SynchedMissionObject synchedMissionObject in list2)
			{
				synchedMissionObject.GameEntity.SetVisibilityExcludeParents(false);
			}
			this.Projectile = list2.FirstOrDefault((SynchedMissionObject x) => x.GameEntity.HasTag(this.MissileItemID));
			this._projectileIndex = list2.IndexOf(this.Projectile);
			this.Projectile.GameEntity.SetVisibilityExcludeParents(true);
			WeakGameEntity weakEntity = base.GameEntity.GetChildren().FirstOrDefault((WeakGameEntity x) => x.Name == "clean");
			if (weakEntity.IsValid)
			{
				weakEntity = weakEntity.GetChildren().FirstOrDefault((WeakGameEntity x) => x.Name == "projectile_leaving_position");
			}
			this.MissileStartingPositionEntityForSimulation = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
			this.TargetDirection = this.CurrentDirection;
			this.TargetReleaseAngle = this.CurrentReleaseAngle;
			this.CanPickUpAmmoStandingPoints = new List<StandingPoint>();
			this.ReloadStandingPoints = new List<StandingPoint>();
			if (base.StandingPoints != null)
			{
				foreach (StandingPoint standingPoint in base.StandingPoints)
				{
					standingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, false));
					if (standingPoint.GameEntity.HasTag("reload"))
					{
						this.ReloadStandingPoints.Add(standingPoint);
					}
					if (standingPoint.GameEntity.HasTag("can_pick_up_ammo"))
					{
						this.CanPickUpAmmoStandingPoints.Add(standingPoint);
					}
				}
			}
			List<StandingPointWithWeaponRequirement> list3 = base.StandingPoints.OfType<StandingPointWithWeaponRequirement>().ToList<StandingPointWithWeaponRequirement>();
			List<StandingPointWithWeaponRequirement> list4 = new List<StandingPointWithWeaponRequirement>();
			foreach (StandingPointWithWeaponRequirement standingPointWithWeaponRequirement in list3)
			{
				if (standingPointWithWeaponRequirement.GameEntity.HasTag(this.AmmoPickUpTag))
				{
					standingPointWithWeaponRequirement.InitGivenWeapon(this.OriginalMissileItem);
					standingPointWithWeaponRequirement.SetupOnUsingStoppedBehavior(false, new Action<Agent, bool>(this.OnAmmoPickupUsingCancelled));
				}
				else
				{
					list4.Add(standingPointWithWeaponRequirement);
					standingPointWithWeaponRequirement.SetupOnUsingStoppedBehavior(false, new Action<Agent, bool>(this.OnLoadingAmmoPointUsingCancelled));
					standingPointWithWeaponRequirement.InitRequiredWeaponClasses(new WeaponClass[]
					{
						this.OriginalMissileItem.PrimaryWeapon.WeaponClass
					});
				}
			}
			if (base.AmmoPickUpPoints.Count > 1)
			{
				this._ammoPickupCenter = default(Vec3);
				foreach (StandingPoint standingPoint2 in base.AmmoPickUpPoints)
				{
					((StandingPointWithWeaponRequirement)standingPoint2).SetHasAlternative(true);
					this._ammoPickupCenter += standingPoint2.GameEntity.GlobalPosition;
				}
				this._ammoPickupCenter /= (float)base.AmmoPickUpPoints.Count;
			}
			else
			{
				this._ammoPickupCenter = base.GameEntity.GlobalPosition;
			}
			list4.Sort(delegate(StandingPointWithWeaponRequirement element1, StandingPointWithWeaponRequirement element2)
			{
				if (element1.GameEntity.GlobalPosition.DistanceSquared(this._ammoPickupCenter) > element2.GameEntity.GlobalPosition.DistanceSquared(this._ammoPickupCenter))
				{
					return 1;
				}
				if (element1.GameEntity.GlobalPosition.DistanceSquared(this._ammoPickupCenter) < element2.GameEntity.GlobalPosition.DistanceSquared(this._ammoPickupCenter))
				{
					return -1;
				}
				return 0;
			});
			this.LoadAmmoStandingPoint = list4.FirstOrDefault<StandingPointWithWeaponRequirement>();
			this.SortCanPickUpAmmoStandingPoints();
			Vec3 v = base.PilotStandingPoint.GameEntity.GlobalPosition - base.GameEntity.GlobalPosition;
			foreach (StandingPoint standingPoint3 in this.CanPickUpAmmoStandingPoints)
			{
				if (standingPoint3 != base.PilotStandingPoint)
				{
					float length = (standingPoint3.GameEntity.GlobalPosition - base.GameEntity.GlobalPosition + v).Length;
					this.PilotReservePriorityValues.Add(standingPoint3, length);
				}
			}
			this.AmmoCount = MathF.Max(0, this.StartingAmmoCount - 1);
			this.UpdateAmmoMesh();
			this.RegisterAnimationParameters();
			this.GetSoundEventIndices();
			this.InitAnimations();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x0600304E RID: 12366 RVA: 0x000BEC5C File Offset: 0x000BCE5C
		protected virtual void DetermineDefaultBattleSide()
		{
			DestructableComponent firstScriptOfType = base.GameEntity.GetFirstScriptOfType<DestructableComponent>();
			this.DefaultSide = firstScriptOfType.BattleSide;
		}

		// Token: 0x0600304F RID: 12367 RVA: 0x000BEC84 File Offset: 0x000BCE84
		private void SortCanPickUpAmmoStandingPoints()
		{
			if (MBMath.GetSmallestDifferenceBetweenTwoAngles(this._lastCanPickUpAmmoStandingPointsSortedAngle, this.CurrentDirection) > 0.18849556f)
			{
				this._lastCanPickUpAmmoStandingPointsSortedAngle = this.CurrentDirection;
				int signOfAmmoPile = Math.Sign(Vec3.DotProduct(base.GameEntity.GetGlobalFrame().rotation.s, this._ammoPickupCenter - base.GameEntity.GlobalPosition));
				this.CanPickUpAmmoStandingPoints.Sort(delegate(StandingPoint element1, StandingPoint element2)
				{
					Vec3 vec = this._ammoPickupCenter - element1.GameEntity.GlobalPosition;
					Vec3 vec2 = this._ammoPickupCenter - element2.GameEntity.GlobalPosition;
					float num = vec.LengthSquared;
					float num2 = vec2.LengthSquared;
					float num3 = Vec3.DotProduct(this.GameEntity.GetGlobalFrame().rotation.s, element1.GameEntity.GlobalPosition - this.GameEntity.GlobalPosition);
					float num4 = Vec3.DotProduct(this.GameEntity.GetGlobalFrame().rotation.s, element2.GameEntity.GlobalPosition - this.GameEntity.GlobalPosition);
					if (!element1.GameEntity.HasTag("no_ammo_pick_up_penalty") && signOfAmmoPile != Math.Sign(num3))
					{
						num += num3 * num3 * 64f;
					}
					if (!element2.GameEntity.HasTag("no_ammo_pick_up_penalty") && signOfAmmoPile != Math.Sign(num4))
					{
						num2 += num4 * num4 * 64f;
					}
					if (element1.GameEntity.HasTag(this.PilotStandingPointTag))
					{
						num += 25f;
					}
					else if (element2.GameEntity.HasTag(this.PilotStandingPointTag))
					{
						num2 += 25f;
					}
					if (num > num2)
					{
						return 1;
					}
					if (num < num2)
					{
						return -1;
					}
					return 0;
				});
			}
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x000BED1C File Offset: 0x000BCF1C
		protected internal override void OnEditorInit()
		{
			List<SynchedMissionObject> list = base.GameEntity.CollectScriptComponentsWithTagIncludingChildrenRecursive("projectile");
			if (list.Count > 0)
			{
				this.Projectile = list[0];
			}
		}

		// Token: 0x06003051 RID: 12369 RVA: 0x000BED50 File Offset: 0x000BCF50
		private void InitAnimations()
		{
			for (int i = 0; i < this.Skeletons.Length; i++)
			{
				this.Skeletons[i].SetAnimationAtChannel(this.SetUpAnimations[i], 0, 1f, 0f, 0f);
				this.Skeletons[i].SetAnimationParameterAtChannel(0, 1f);
				this.Skeletons[i].TickAnimations(0.0001f, MatrixFrame.Identity, true);
			}
		}

		// Token: 0x06003052 RID: 12370 RVA: 0x000BEDC0 File Offset: 0x000BCFC0
		protected internal override void OnMissionReset()
		{
			base.OnMissionReset();
			this.Projectile.GameEntity.SetVisibilityExcludeParents(true);
			foreach (StandingPoint standingPoint in base.StandingPoints)
			{
				Agent userAgent = standingPoint.UserAgent;
				if (userAgent != null)
				{
					userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				standingPoint.IsDeactivated = false;
			}
			this._state = RangedSiegeWeapon.WeaponState.Idle;
			this.CurrentDirection = (this._lastSyncedDirection = 0f);
			this._syncTimer = 0f;
			this.CurrentReleaseAngle = (this._lastSyncedReleaseAngle = this.ReleaseAngleRestrictionCenter);
			this.TargetDirection = this.CurrentDirection;
			this.TargetReleaseAngle = this.CurrentReleaseAngle;
			this.ApplyCurrentDirectionToEntity();
			this.AmmoCount = MathF.Max(0, this.StartingAmmoCount - 1);
			this.UpdateAmmoMesh();
			if (this.MoveSound != null)
			{
				this.MoveSound.Stop();
				this.MoveSound = null;
			}
			this._hasFrameChangedInPreviousFrame = false;
			Skeleton[] skeletons = this.Skeletons;
			for (int i = 0; i < skeletons.Length; i++)
			{
				skeletons[i].Freeze(false);
			}
			foreach (StandingPoint standingPoint2 in base.AmmoPickUpPoints)
			{
				standingPoint2.IsDeactivated = false;
			}
			this.InitAnimations();
			this.UpdateProjectilePosition();
			if (!GameNetwork.IsClientOrReplay)
			{
				this.SetActivationLoadAmmoPoint(false);
			}
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x000BEF50 File Offset: 0x000BD150
		public override void WriteToNetwork()
		{
			base.WriteToNetwork();
			GameNetworkMessage.WriteIntToPacket((int)this.State, CompressionMission.RangedSiegeWeaponStateCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.TargetDirection, CompressionBasic.RadianCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(this.TargetReleaseAngle, CompressionBasic.RadianCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this.AmmoCount, CompressionMission.RangedSiegeWeaponAmmoCompressionInfo);
			GameNetworkMessage.WriteIntToPacket(this._projectileIndex, CompressionMission.RangedSiegeWeaponAmmoIndexCompressionInfo);
		}

		// Token: 0x06003054 RID: 12372 RVA: 0x000BEFB3 File Offset: 0x000BD1B3
		protected virtual void UpdateProjectilePosition()
		{
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x000BEFB8 File Offset: 0x000BD1B8
		public override bool IsInRangeToCheckAlternativePoints(Agent agent)
		{
			float num = (base.AmmoPickUpPoints.Count > 0) ? (agent.GetInteractionDistanceToUsable(base.AmmoPickUpPoints[0]) + 2f) : 2f;
			return this._ammoPickupCenter.DistanceSquared(agent.Position) < num * num;
		}

		// Token: 0x06003056 RID: 12374 RVA: 0x000BF00C File Offset: 0x000BD20C
		public override StandingPoint GetBestPointAlternativeTo(StandingPoint standingPoint, Agent agent)
		{
			if (base.AmmoPickUpPoints.Contains(standingPoint))
			{
				IEnumerable<StandingPoint> enumerable = from sp in base.AmmoPickUpPoints
				where !sp.IsDeactivated && (sp.IsInstantUse || (!sp.HasUser && !sp.HasAIMovingTo)) && !sp.IsDisabledForAgent(agent)
				select sp;
				float num = standingPoint.GameEntity.GlobalPosition.DistanceSquared(agent.Position);
				StandingPoint result = standingPoint;
				foreach (StandingPoint standingPoint2 in enumerable)
				{
					float num2 = standingPoint2.GameEntity.GlobalPosition.DistanceSquared(agent.Position);
					if (num2 < num)
					{
						num = num2;
						result = standingPoint2;
					}
				}
				return result;
			}
			return standingPoint;
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x000BF0E0 File Offset: 0x000BD2E0
		protected virtual void OnRangedSiegeWeaponStateChange()
		{
			switch (this.State)
			{
			case RangedSiegeWeapon.WeaponState.Idle:
			case RangedSiegeWeapon.WeaponState.WaitingBeforeIdle:
				this._cameraState = ((this._cameraState == RangedSiegeWeapon.CameraState.FreeMove) ? RangedSiegeWeapon.CameraState.ApproachToCamera : RangedSiegeWeapon.CameraState.StickToWeapon);
				break;
			case RangedSiegeWeapon.WeaponState.WaitingBeforeProjectileLeaving:
				this.AttackClickWillReload = this.WeaponNeedsClickToReload;
				if (!GameNetwork.IsDedicatedServer)
				{
					SoundManager.StartOneShotEventWithIndex(this.FireSoundIndex, base.GameEntity.GetGlobalFrame().origin);
				}
				break;
			case RangedSiegeWeapon.WeaponState.Shooting:
				if (this.CameraHolder != null)
				{
					this._cameraState = RangedSiegeWeapon.CameraState.DoNotMove;
					this.DontMoveTimer = 0.35f;
				}
				break;
			case RangedSiegeWeapon.WeaponState.WaitingAfterShooting:
				this.AttackClickWillReload = this.WeaponNeedsClickToReload;
				this.CheckAmmo();
				break;
			case RangedSiegeWeapon.WeaponState.WaitingBeforeReloading:
				this.AttackClickWillReload = false;
				if (this.CameraHolder != null && this.WeaponMovesDownToReload)
				{
					this._cameraState = RangedSiegeWeapon.CameraState.MoveDownToReload;
				}
				this.CheckAmmo();
				break;
			case RangedSiegeWeapon.WeaponState.LoadingAmmo:
				if (this.ReloadSound != null && this.ReloadSound.IsValid)
				{
					this.ReloadSound.Stop();
				}
				this.ReloadSound = null;
				break;
			case RangedSiegeWeapon.WeaponState.Reloading:
				if (this.ReloadSound != null && this.ReloadSound.IsValid)
				{
					if (this.ReloadSound.IsPaused())
					{
						this.ReloadSound.Resume();
					}
					else
					{
						this.ReloadSound.PlayInPosition(base.GameEntity.GetGlobalFrame().origin);
					}
				}
				else
				{
					this.ReloadSound = SoundEvent.CreateEvent(this.ReloadSoundIndex, base.Scene);
					this.ReloadSound.PlayInPosition(base.GameEntity.GetGlobalFrame().origin);
				}
				break;
			case RangedSiegeWeapon.WeaponState.ReloadingPaused:
				if (this.ReloadSound != null && this.ReloadSound.IsValid)
				{
					this.ReloadSound.Pause();
				}
				break;
			default:
				Debug.FailedAssert("Invalid WeaponState.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\RangedSiegeWeapon.cs", "OnRangedSiegeWeaponStateChange", 894);
				break;
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				switch (this.State)
				{
				case RangedSiegeWeapon.WeaponState.Idle:
				case RangedSiegeWeapon.WeaponState.WaitingAfterShooting:
				case RangedSiegeWeapon.WeaponState.WaitingBeforeReloading:
					break;
				case RangedSiegeWeapon.WeaponState.WaitingBeforeProjectileLeaving:
					for (int i = 0; i < this.SkeletonOwnerObjects.Length; i++)
					{
						this.SkeletonOwnerObjects[i].SetAnimationAtChannelSynched(this.FireAnimations[i], 0, 1f);
					}
					return;
				case RangedSiegeWeapon.WeaponState.Shooting:
					this.ShootProjectile();
					return;
				case RangedSiegeWeapon.WeaponState.LoadingAmmo:
					this.SetActivationLoadAmmoPoint(true);
					this.ReloaderAgent = null;
					return;
				case RangedSiegeWeapon.WeaponState.WaitingBeforeIdle:
					this.SendReloaderAgentToOriginalPoint();
					this.SetActivationLoadAmmoPoint(false);
					return;
				case RangedSiegeWeapon.WeaponState.Reloading:
					for (int j = 0; j < this.SkeletonOwnerObjects.Length; j++)
					{
						if (this.SkeletonOwnerObjects[j].GameEntity.IsSkeletonAnimationPaused())
						{
							this.SkeletonOwnerObjects[j].ResumeSkeletonAnimationSynched();
						}
						else
						{
							this.SkeletonOwnerObjects[j].SetAnimationAtChannelSynched(this.SetUpAnimations[j], 0, 1f);
						}
					}
					this._currentReloaderCount = 1;
					return;
				case RangedSiegeWeapon.WeaponState.ReloadingPaused:
				{
					SynchedMissionObject[] skeletonOwnerObjects = this.SkeletonOwnerObjects;
					for (int k = 0; k < skeletonOwnerObjects.Length; k++)
					{
						skeletonOwnerObjects[k].PauseSkeletonAnimationSynched();
					}
					return;
				}
				default:
					Debug.FailedAssert("Invalid WeaponState.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\RangedSiegeWeapon.cs", "OnRangedSiegeWeaponStateChange", 970);
					break;
				}
			}
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x000BF40F File Offset: 0x000BD60F
		protected virtual void SetActivationLoadAmmoPoint(bool activate)
		{
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000BF411 File Offset: 0x000BD611
		protected override float GetDetachmentWeightAux(BattleSideEnum side)
		{
			if (this.HasAmmo)
			{
				return base.GetDetachmentWeightAux(side);
			}
			return float.MinValue;
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x000BF428 File Offset: 0x000BD628
		protected float GetDetachmentWeightAuxForExternalAmmoWeapons(BattleSideEnum side)
		{
			if (this.IsDisabledForBattleSideAI(side))
			{
				return float.MinValue;
			}
			this.UsableStandingPoints.Clear();
			bool flag = false;
			bool flag2 = false;
			bool flag3 = !base.PilotStandingPoint.HasUser && !base.PilotStandingPoint.HasAIMovingTo && (this.ReloaderAgent == null || this.ReloaderAgentOriginalPoint != base.PilotStandingPoint);
			int num = -1;
			StandingPoint standingPoint = null;
			bool flag4 = false;
			for (int i = 0; i < base.StandingPoints.Count; i++)
			{
				StandingPoint standingPoint2 = base.StandingPoints[i];
				if (standingPoint2.GameEntity.HasTag("can_pick_up_ammo"))
				{
					if (this.ReloaderAgent == null || standingPoint2 != this.ReloaderAgentOriginalPoint)
					{
						if (standingPoint2.IsUsableBySide(side))
						{
							if (!standingPoint2.HasAIMovingTo)
							{
								if (!flag2)
								{
									this.UsableStandingPoints.Clear();
									num = -1;
								}
								flag2 = true;
							}
							else if (flag2 || standingPoint2.MovingAgent.Formation.Team.Side != side)
							{
								goto IL_16A;
							}
							flag = true;
							this.UsableStandingPoints.Add(new ValueTuple<int, StandingPoint>(i, standingPoint2));
							if (flag3 && base.PilotStandingPoint == standingPoint2)
							{
								num = this.UsableStandingPoints.Count - 1;
							}
						}
						else if (flag3 && standingPoint2.HasAIUser && (standingPoint == null || this.PilotReservePriorityValues[standingPoint2] > this.PilotReservePriorityValues[standingPoint] || flag4))
						{
							standingPoint = standingPoint2;
							flag4 = false;
						}
					}
					else if (flag3 && standingPoint == null)
					{
						standingPoint = standingPoint2;
						flag4 = true;
					}
				}
				IL_16A:;
			}
			if (standingPoint != null)
			{
				if (flag4)
				{
					this.ReloaderAgentOriginalPoint = base.PilotStandingPoint;
				}
				else
				{
					Agent userAgent = standingPoint.UserAgent;
					userAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
					userAgent.AIMoveToGameObjectEnable(base.PilotStandingPoint, this, base.Ai.GetScriptedFrameFlags(userAgent));
				}
				if (num != -1)
				{
					this.UsableStandingPoints.RemoveAt(num);
				}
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
			if (base.IsDetachmentRecentlyEvaluated)
			{
				return 0.01f;
			}
			return 0.1f;
		}

		// Token: 0x0600305B RID: 12379 RVA: 0x000BF638 File Offset: 0x000BD838
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
			}
			return base.GetTickRequirement();
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x000BF664 File Offset: 0x000BD864
		protected internal override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (!base.GameEntity.IsVisibleIncludeParents())
			{
				return;
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				this.UpdateState(dt);
				if (base.PilotAgent != null && !base.PilotAgent.IsInBeingStruckAction)
				{
					if (base.PilotAgent.MovementFlags.HasAnyFlag(Agent.MovementControlFlag.AttackMask))
					{
						if (this.State == RangedSiegeWeapon.WeaponState.Idle)
						{
							this._aiRequestsShoot = false;
							this.Shoot();
						}
						else if (this.State == RangedSiegeWeapon.WeaponState.WaitingAfterShooting && this.AttackClickWillReload)
						{
							this._aiRequestsManualReload = false;
							this.ManualReload();
						}
					}
					if (this._aiRequestsManualReload)
					{
						this.ManualReload();
					}
					if (this._aiRequestsShoot)
					{
						this.Shoot();
					}
				}
				this._aiRequestsShoot = false;
				this._aiRequestsManualReload = false;
			}
			this.HandleUserAiming(dt);
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x000BF730 File Offset: 0x000BD930
		protected static bool ApproachToAngle(ref float angle, float angleToApproach, bool isMouse, float speed_limit, float dt, float sensitivity)
		{
			speed_limit = MathF.Abs(speed_limit);
			if (angle != angleToApproach)
			{
				float num = sensitivity * dt;
				float num2 = MathF.Abs(angle - angleToApproach);
				if (isMouse)
				{
					num *= MathF.Max(num2 * 8f, 0.15f);
				}
				if (speed_limit > 0f)
				{
					num = MathF.Min(num, speed_limit * dt);
				}
				if (num2 <= num)
				{
					angle = angleToApproach;
				}
				else
				{
					angle += num * (float)MathF.Sign(angleToApproach - angle);
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x000BF7A4 File Offset: 0x000BD9A4
		protected virtual void HandleUserAiming(float dt)
		{
			bool flag = false;
			float horizontalAimSensitivity = this.HorizontalAimSensitivity;
			float verticalAimSensitivity = this.VerticalAimSensitivity;
			bool flag2 = false;
			if (this._cameraState != RangedSiegeWeapon.CameraState.DoNotMove)
			{
				if (this._inputGiven)
				{
					flag2 = true;
					if (this.CanRotate())
					{
						if (this._inputX != 0f)
						{
							this.TargetDirection += horizontalAimSensitivity * dt * this._inputX;
							this.TargetDirection = MBMath.WrapAngle(this.TargetDirection);
							this.TargetDirection = MBMath.ClampAngle(this.TargetDirection, this.CurrentDirection, 0.7f);
							this.TargetDirection = MBMath.ClampAngle(this.TargetDirection, 0f, this.DirectionRestriction);
						}
						if (this._inputY != 0f)
						{
							this.TargetReleaseAngle += verticalAimSensitivity * dt * this._inputY;
							this.TargetReleaseAngle = MBMath.ClampAngle(this.TargetReleaseAngle, this.CurrentReleaseAngle + 0.049999997f, 0.6f);
							this.TargetReleaseAngle = MBMath.ClampAngle(this.TargetReleaseAngle, this.ReleaseAngleRestrictionCenter, this.ReleaseAngleRestrictionAngle);
						}
					}
					this._inputGiven = false;
					this._inputX = 0f;
					this._inputY = 0f;
				}
				else if (this._exactInputGiven)
				{
					bool flag3 = false;
					if (this.CanRotate())
					{
						if (this.TargetDirection != this._inputTargetX)
						{
							float num = horizontalAimSensitivity * dt;
							if (MathF.Abs(this.TargetDirection - this._inputTargetX) < num)
							{
								this.TargetDirection = this._inputTargetX;
							}
							else if (this.TargetDirection < this._inputTargetX)
							{
								this.TargetDirection += num;
								flag3 = true;
							}
							else
							{
								this.TargetDirection -= num;
								flag3 = true;
							}
							this.TargetDirection = MBMath.WrapAngle(this.TargetDirection);
							this.TargetDirection = MBMath.ClampAngle(this.TargetDirection, this.CurrentDirection, 0.7f);
							this.TargetDirection = MBMath.ClampAngle(this.TargetDirection, 0f, this.DirectionRestriction);
						}
						if (this.TargetReleaseAngle != this._inputTargetY)
						{
							float num2 = verticalAimSensitivity * dt;
							if (MathF.Abs(this.TargetReleaseAngle - this._inputTargetY) < num2)
							{
								this.TargetReleaseAngle = this._inputTargetY;
							}
							else if (this.TargetReleaseAngle < this._inputTargetY)
							{
								this.TargetReleaseAngle += num2;
								flag3 = true;
							}
							else
							{
								this.TargetReleaseAngle -= num2;
								flag3 = true;
							}
							this.TargetReleaseAngle = MBMath.ClampAngle(this.TargetReleaseAngle, this.CurrentReleaseAngle + 0.049999997f, 0.6f);
							this.TargetReleaseAngle = MBMath.ClampAngle(this.TargetReleaseAngle, this.ReleaseAngleRestrictionCenter, this.ReleaseAngleRestrictionAngle);
						}
					}
					else
					{
						flag3 = true;
					}
					if (!flag3)
					{
						this._exactInputGiven = false;
					}
				}
			}
			switch (this._cameraState)
			{
			case RangedSiegeWeapon.CameraState.StickToWeapon:
				flag = RangedSiegeWeapon.ApproachToAngle(ref this.CurrentDirection, this.TargetDirection, this.UsesMouseForAiming, -1f, dt, horizontalAimSensitivity);
				flag = (RangedSiegeWeapon.ApproachToAngle(ref this.CurrentReleaseAngle, this.TargetReleaseAngle, this.UsesMouseForAiming, -1f, dt, verticalAimSensitivity) || flag);
				this.CameraDirection = this.CurrentDirection;
				this.CameraReleaseAngle = this.CurrentReleaseAngle;
				break;
			case RangedSiegeWeapon.CameraState.DoNotMove:
				this.DontMoveTimer -= dt;
				if (this.DontMoveTimer < 0f)
				{
					if (!this.AttackClickWillReload && this.WeaponMovesDownToReload)
					{
						this._cameraState = RangedSiegeWeapon.CameraState.MoveDownToReload;
						this.MaxRotateSpeed = 0f;
						this.ReloadTargetReleaseAngle = MBMath.ClampAngle((MathF.Abs(this.CurrentReleaseAngle) > 0.17453292f) ? 0f : this.CurrentReleaseAngle, this.CurrentReleaseAngle - 0.049999997f, 0.6f);
						this.TargetDirection = this.CameraDirection;
						this.CameraReleaseAngle = this.TargetReleaseAngle;
					}
					else
					{
						this._cameraState = RangedSiegeWeapon.CameraState.StickToWeapon;
					}
				}
				break;
			case RangedSiegeWeapon.CameraState.MoveDownToReload:
				this.MaxRotateSpeed += dt * 1.2f;
				this.MaxRotateSpeed = MathF.Min(this.MaxRotateSpeed, 1f);
				flag = RangedSiegeWeapon.ApproachToAngle(ref this.CurrentReleaseAngle, this.ReloadTargetReleaseAngle, this.UsesMouseForAiming, 0.4f + this.MaxRotateSpeed, dt, verticalAimSensitivity);
				flag = (RangedSiegeWeapon.ApproachToAngle(ref this.CameraDirection, this.TargetDirection, this.UsesMouseForAiming, -1f, dt, horizontalAimSensitivity) || flag);
				flag = (RangedSiegeWeapon.ApproachToAngle(ref this.CameraReleaseAngle, this.ReloadTargetReleaseAngle, this.UsesMouseForAiming, 0.5f + this.MaxRotateSpeed, dt, verticalAimSensitivity) || flag);
				if (!flag)
				{
					this._cameraState = RangedSiegeWeapon.CameraState.RememberLastShotDirection;
				}
				break;
			case RangedSiegeWeapon.CameraState.RememberLastShotDirection:
				if (this.State == RangedSiegeWeapon.WeaponState.Idle || flag2)
				{
					this._cameraState = RangedSiegeWeapon.CameraState.FreeMove;
					RangedSiegeWeapon.OnSiegeWeaponReloadDone onReloadDone = this.OnReloadDone;
					if (onReloadDone != null)
					{
						onReloadDone();
					}
				}
				break;
			case RangedSiegeWeapon.CameraState.FreeMove:
				flag = RangedSiegeWeapon.ApproachToAngle(ref this.CameraDirection, this.TargetDirection, this.UsesMouseForAiming, -1f, dt, horizontalAimSensitivity);
				flag = (RangedSiegeWeapon.ApproachToAngle(ref this.CameraReleaseAngle, this.TargetReleaseAngle, this.UsesMouseForAiming, -1f, dt, verticalAimSensitivity) || flag);
				this.MaxRotateSpeed = 0f;
				break;
			case RangedSiegeWeapon.CameraState.ApproachToCamera:
				this.MaxRotateSpeed += 0.9f * dt + this.MaxRotateSpeed * 2f * dt;
				flag = RangedSiegeWeapon.ApproachToAngle(ref this.CameraDirection, this.TargetDirection, this.UsesMouseForAiming, -1f, dt, horizontalAimSensitivity);
				flag = (RangedSiegeWeapon.ApproachToAngle(ref this.CameraReleaseAngle, this.TargetReleaseAngle, this.UsesMouseForAiming, -1f, dt, verticalAimSensitivity) || flag);
				flag = (RangedSiegeWeapon.ApproachToAngle(ref this.CurrentDirection, this.TargetDirection, this.UsesMouseForAiming, this.MaxRotateSpeed, dt, horizontalAimSensitivity) || flag);
				flag = (RangedSiegeWeapon.ApproachToAngle(ref this.CurrentReleaseAngle, this.TargetReleaseAngle, this.UsesMouseForAiming, this.MaxRotateSpeed, dt, verticalAimSensitivity) || flag);
				if (!flag)
				{
					this._cameraState = RangedSiegeWeapon.CameraState.StickToWeapon;
				}
				break;
			}
			if (this.CameraHolder != null)
			{
				MatrixFrame matrixFrame = this._cameraHolderInitialFrame;
				matrixFrame.rotation.RotateAboutForward(this.CameraDirection - this.CurrentDirection);
				matrixFrame.rotation.RotateAboutSide(this.CameraReleaseAngle - this.CurrentReleaseAngle);
				this.CameraHolder.SetFrame(ref matrixFrame, true);
				matrixFrame = this.CameraHolder.GetGlobalFrame();
				matrixFrame.rotation.s.z = 0f;
				matrixFrame.rotation.s.Normalize();
				matrixFrame.rotation.u = Vec3.CrossProduct(matrixFrame.rotation.s, matrixFrame.rotation.f);
				matrixFrame.rotation.u.Normalize();
				matrixFrame.rotation.f = Vec3.CrossProduct(matrixFrame.rotation.u, matrixFrame.rotation.s);
				matrixFrame.rotation.f.Normalize();
				if (base.PilotAgent == null)
				{
					this._cameraMoveBackFactor = ((1f - this._cameraMoveBackFactor > 1E-05f) ? MBMath.LerpFPSIndependent(this._cameraMoveBackFactor, 1f, dt * 8f) : 1f);
				}
				else
				{
					this._cameraMoveBackFactor = ((this._cameraMoveBackFactor > 1E-05f) ? MBMath.LerpFPSIndependent(this._cameraMoveBackFactor, 0f, dt * 8f) : 0f);
				}
				if (this._cameraMoveBackFactor > 0f)
				{
					matrixFrame.origin += matrixFrame.rotation.u * this._cameraMoveBackFactor * 3f + matrixFrame.rotation.f * this._cameraMoveBackFactor * 0.3f;
				}
				this.CameraHolder.SetGlobalFrame(matrixFrame, true);
			}
			else
			{
				this._cameraMoveBackFactor = ((base.PilotAgent == null) ? 1f : 0f);
			}
			if (flag && !this._hasFrameChangedInPreviousFrame)
			{
				this.OnRotationStarted();
			}
			else if (!flag && this._hasFrameChangedInPreviousFrame)
			{
				this.OnRotationStopped();
			}
			this._hasFrameChangedInPreviousFrame = flag;
			if ((flag && GameNetwork.IsClient && base.PilotAgent == Agent.Main) || GameNetwork.IsServerOrRecorder)
			{
				float num3 = (GameNetwork.IsClient && base.PilotAgent == Agent.Main) ? 0.0001f : 0.02f;
				if (this._syncTimer > 0.2f && (MathF.Abs(this.CurrentDirection - this._lastSyncedDirection) > num3 || MathF.Abs(this.CurrentReleaseAngle - this._lastSyncedReleaseAngle) > num3))
				{
					this._lastSyncedDirection = this.CurrentDirection;
					this._lastSyncedReleaseAngle = this.CurrentReleaseAngle;
					MissionLobbyComponent missionBehavior = Mission.Current.GetMissionBehavior<MissionLobbyComponent>();
					if ((missionBehavior == null || missionBehavior.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.Ending) && GameNetwork.IsClient && base.PilotAgent == Agent.Main)
					{
						GameNetwork.BeginModuleEventAsClient();
						GameNetwork.WriteMessage(new SetMachineRotation(base.Id, this.CurrentDirection, this.CurrentReleaseAngle));
						GameNetwork.EndModuleEventAsClient();
					}
					if (GameNetwork.IsServerOrRecorder)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SetMachineTargetRotation(base.Id, this.CurrentDirection, this.CurrentReleaseAngle));
						GameNetwork.EventBroadcastFlags broadcastFlags = GameNetwork.EventBroadcastFlags.ExcludeTargetPlayer | GameNetwork.EventBroadcastFlags.AddToMissionRecord;
						Agent pilotAgent = base.PilotAgent;
						NetworkCommunicator targetPlayer;
						if (pilotAgent == null)
						{
							targetPlayer = null;
						}
						else
						{
							MissionPeer missionPeer = pilotAgent.MissionPeer;
							targetPlayer = ((missionPeer != null) ? missionPeer.GetNetworkPeer() : null);
						}
						GameNetwork.EndBroadcastModuleEvent(broadcastFlags, targetPlayer);
					}
				}
			}
			this._syncTimer += dt;
			if (this._syncTimer >= 1f)
			{
				this._syncTimer -= 1f;
			}
			if (flag)
			{
				this.ApplyAimChange();
			}
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x000C011C File Offset: 0x000BE31C
		public void GiveInput(float inputX, float inputY)
		{
			this._exactInputGiven = false;
			this._inputGiven = true;
			this._inputX = inputX;
			this._inputY = inputY;
			this._inputX = MBMath.ClampFloat(this._inputX, -1f, 1f);
			this._inputY = MBMath.ClampFloat(this._inputY, -1f, 1f);
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x000C017B File Offset: 0x000BE37B
		public void GiveExactInput(float targetX, float targetY)
		{
			this._exactInputGiven = true;
			this._inputGiven = false;
			this._inputTargetX = MBMath.ClampAngle(targetX, 0f, this.DirectionRestriction);
			this._inputTargetY = MBMath.ClampAngle(targetY, this.ReleaseAngleRestrictionCenter, this.ReleaseAngleRestrictionAngle);
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x000C01BA File Offset: 0x000BE3BA
		protected virtual bool CanRotate()
		{
			return this.State == RangedSiegeWeapon.WeaponState.Idle;
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x000C01C5 File Offset: 0x000BE3C5
		protected virtual void ApplyAimChange()
		{
			if (this.CanRotate())
			{
				this.ApplyCurrentDirectionToEntity();
				return;
			}
			this.TargetDirection = this.CurrentDirection;
			this.TargetReleaseAngle = this.CurrentReleaseAngle;
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x000C01F0 File Offset: 0x000BE3F0
		protected virtual void ApplyCurrentDirectionToEntity()
		{
			MatrixFrame rotationObjectInitialFrame = this._rotationObjectInitialFrame;
			rotationObjectInitialFrame.rotation.RotateAboutUp(this.CurrentDirection);
			this.RotationObject.GameEntity.SetFrame(ref rotationObjectInitialFrame, true);
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x000C022C File Offset: 0x000BE42C
		public virtual float GetTargetReleaseAngle(Vec3 target)
		{
			return Mission.GetMissileVerticalAimCorrection(target - this.MissileStartingGlobalPositionForSimulation, this.ShootingSpeed, ref this.OriginalMissileWeaponStatsDataForTargeting, ItemObject.GetAirFrictionConstant(this.OriginalMissileItem.PrimaryWeapon.WeaponClass, this.OriginalMissileItem.PrimaryWeapon.WeaponFlags));
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x000C027C File Offset: 0x000BE47C
		private void CalculateLocalAnglesFromGlobalDirection(Vec3 globalDirection, out float localTargetDirection, out float localTargetAngle)
		{
			globalDirection.Normalize();
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			if (!globalFrame.rotation.IsUnit())
			{
				globalFrame.rotation.Orthonormalize();
			}
			globalFrame.rotation.RotateAboutAnArbitraryVector(globalFrame.rotation.u, 3.1415927f);
			Vec3 vec = globalFrame.rotation.TransformToLocal(globalDirection);
			localTargetDirection = vec.AsVec2.RotationInRadians;
			localTargetAngle = MathF.Atan2(vec.z, MathF.Sqrt(vec.x * vec.x + vec.y * vec.y));
		}

		// Token: 0x06003066 RID: 12390 RVA: 0x000C0324 File Offset: 0x000BE524
		private void CalculateLocalDirectionAndLocalAngleToShootTarget(Vec3 target, out float localTargetDirection, out float localTargetAngle)
		{
			float targetReleaseAngle = this.GetTargetReleaseAngle(target);
			if (targetReleaseAngle > 1.5707964f)
			{
				localTargetDirection = 3.1415927f;
				localTargetAngle = 3.1415927f;
				return;
			}
			Vec3 vec = new Vec3((target - this.MissileStartingGlobalPositionForSimulation).AsVec2, 0f, -1f).NormalizedCopy();
			vec *= MathF.Cos(targetReleaseAngle);
			vec += new Vec3(0f, 0f, MathF.Sin(targetReleaseAngle), -1f);
			vec.Normalize();
			Vec3 globalVelocity = this.GetGlobalVelocity();
			vec *= this.ShootingSpeed;
			vec -= new Vec3(globalVelocity.AsVec2, 0f, -1f);
			vec.Normalize();
			this.CalculateLocalAnglesFromGlobalDirection(vec, out localTargetDirection, out localTargetAngle);
		}

		// Token: 0x06003067 RID: 12391 RVA: 0x000C03F4 File Offset: 0x000BE5F4
		public virtual bool AimAtThreat(Threat threat)
		{
			Vec3 estimatedTargetGlobalPoint = this.GetEstimatedTargetGlobalPoint(threat);
			return this.AimAtTarget(estimatedTargetGlobalPoint);
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x000C0410 File Offset: 0x000BE610
		public bool AimAtTarget(Vec3 target)
		{
			float num;
			float num2;
			this.CalculateLocalDirectionAndLocalAngleToShootTarget(target, out num, out num2);
			if (num >= 3.1415927f)
			{
				return false;
			}
			if (!this._exactInputGiven || num != this._inputTargetX || num2 != this._inputTargetY)
			{
				this.GiveExactInput(num, num2);
			}
			return this.CheckIsTargetReached(target);
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x000C045B File Offset: 0x000BE65B
		public virtual bool CheckIsTargetReached(Vec3 target)
		{
			return MathF.Abs(this.CurrentDirection - this._inputTargetX) < 0.001f && MathF.Abs(this.CurrentReleaseAngle - this._inputTargetY) < 0.001f;
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x000C0494 File Offset: 0x000BE694
		public Vec3 GetEstimatedTargetGlobalPoint(Threat threat)
		{
			Vec3 targetingPosition = threat.TargetingPosition;
			return targetingPosition + this.GetEstimatedTargetMovementVector(targetingPosition, threat.GetGlobalVelocity());
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x000C04BB File Offset: 0x000BE6BB
		public Vec3 GetEstimatedTargetGlobalPointForAgent(Agent agent)
		{
			return agent.CollisionCapsuleCenter + this.GetEstimatedTargetMovementVector(agent.CollisionCapsuleCenter, agent.GetAverageRealGlobalVelocity());
		}

		// Token: 0x0600306C RID: 12396 RVA: 0x000C04DC File Offset: 0x000BE6DC
		public virtual void AimAtRotation(float horizontalRotation, float verticalRotation)
		{
			horizontalRotation = MBMath.ClampFloat(horizontalRotation, -3.1415927f, 3.1415927f);
			verticalRotation = MBMath.ClampFloat(verticalRotation, -3.1415927f, 3.1415927f);
			horizontalRotation = MBMath.ClampAngle(horizontalRotation, 0f, this.DirectionRestriction);
			verticalRotation = MBMath.ClampAngle(verticalRotation, this.ReleaseAngleRestrictionCenter, this.ReleaseAngleRestrictionAngle);
			if (!this._exactInputGiven || horizontalRotation != this._inputTargetX || verticalRotation != this._inputTargetY)
			{
				this.GiveExactInput(horizontalRotation, verticalRotation);
			}
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x000C0556 File Offset: 0x000BE756
		protected void OnLoadingAmmoPointUsingCancelled(Agent agent, bool isCanceledBecauseOfAnimation)
		{
			if (agent.IsAIControlled)
			{
				if (isCanceledBecauseOfAnimation)
				{
					this.SendAgentToAmmoPickup(agent);
					return;
				}
				this.SendReloaderAgentToOriginalPoint();
			}
		}

		// Token: 0x0600306E RID: 12398 RVA: 0x000C0571 File Offset: 0x000BE771
		protected void OnAmmoPickupUsingCancelled(Agent agent, bool isCanceledBecauseOfAnimation)
		{
			if (agent.IsAIControlled)
			{
				this.SendAgentToAmmoPickup(agent);
			}
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x000C0584 File Offset: 0x000BE784
		protected void SendAgentToAmmoPickup(Agent agent)
		{
			this.ReloaderAgent = agent;
			EquipmentIndex primaryWieldedItemIndex = agent.GetPrimaryWieldedItemIndex();
			if (primaryWieldedItemIndex != EquipmentIndex.None && agent.Equipment[primaryWieldedItemIndex].CurrentUsageItem.WeaponClass == this.OriginalMissileItem.PrimaryWeapon.WeaponClass)
			{
				agent.AIMoveToGameObjectEnable(this.LoadAmmoStandingPoint, this, base.Ai.GetScriptedFrameFlags(agent));
				return;
			}
			StandingPoint standingPoint = base.AmmoPickUpPoints.FirstOrDefault((StandingPoint x) => !x.HasUser);
			if (standingPoint != null)
			{
				agent.AIMoveToGameObjectEnable(standingPoint, this, base.Ai.GetScriptedFrameFlags(agent));
				return;
			}
			this.SendReloaderAgentToOriginalPoint();
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x000C0634 File Offset: 0x000BE834
		protected void SendReloaderAgentToOriginalPoint()
		{
			if (this.ReloaderAgent != null)
			{
				if (this.ReloaderAgentOriginalPoint != null && !this.ReloaderAgentOriginalPoint.HasAIMovingTo && !this.ReloaderAgentOriginalPoint.HasUser)
				{
					if (this.ReloaderAgent.InteractingWithAnyGameObject())
					{
						this.ReloaderAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
					}
					this.ReloaderAgent.AIMoveToGameObjectEnable(this.ReloaderAgentOriginalPoint, this, base.Ai.GetScriptedFrameFlags(this.ReloaderAgent));
					return;
				}
				if (this.ReloaderAgentOriginalPoint == null || (this.ReloaderAgentOriginalPoint.MovingAgent != this.ReloaderAgent && this.ReloaderAgentOriginalPoint.UserAgent != this.ReloaderAgent))
				{
					if (this.ReloaderAgent.IsUsingGameObject)
					{
						this.ReloaderAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					this.ReloaderAgent = null;
				}
			}
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x000C06FC File Offset: 0x000BE8FC
		private void UpdateState(float dt)
		{
			if (this.LoadAmmoStandingPoint != null)
			{
				if (this.ReloaderAgent != null)
				{
					if (!this.ReloaderAgent.IsActive() || this.ReloaderAgent.Detachment != this)
					{
						this.ReloaderAgent = null;
					}
					else if (this.ReloaderAgentOriginalPoint.UserAgent == this.ReloaderAgent)
					{
						this.ReloaderAgent = null;
					}
				}
				if (this.State == RangedSiegeWeapon.WeaponState.LoadingAmmo && this.ReloaderAgent == null && !this.LoadAmmoStandingPoint.HasUser)
				{
					this.SortCanPickUpAmmoStandingPoints();
					StandingPoint standingPoint = null;
					StandingPoint standingPoint2 = null;
					foreach (StandingPoint standingPoint3 in this.CanPickUpAmmoStandingPoints)
					{
						if (standingPoint3.HasUser && standingPoint3.UserAgent.IsAIControlled)
						{
							if (standingPoint3 != base.PilotStandingPoint)
							{
								standingPoint = standingPoint3;
								break;
							}
							standingPoint2 = standingPoint3;
						}
					}
					if (standingPoint == null && standingPoint2 != null)
					{
						standingPoint = standingPoint2;
					}
					if (standingPoint != null)
					{
						if (this.HasAmmo)
						{
							Agent userAgent = standingPoint.UserAgent;
							userAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							this.ReloaderAgentOriginalPoint = standingPoint;
							this.SendAgentToAmmoPickup(userAgent);
						}
						else
						{
							base.IsDisabledForAI = true;
						}
					}
				}
			}
			switch (this.State)
			{
			case RangedSiegeWeapon.WeaponState.Idle:
			case RangedSiegeWeapon.WeaponState.WaitingAfterShooting:
			case RangedSiegeWeapon.WeaponState.LoadingAmmo:
			case RangedSiegeWeapon.WeaponState.WaitingBeforeIdle:
				return;
			case RangedSiegeWeapon.WeaponState.WaitingBeforeProjectileLeaving:
				goto IL_3D6;
			case RangedSiegeWeapon.WeaponState.Shooting:
				for (int i = 0; i < this.Skeletons.Length; i++)
				{
					int animationIndexAtChannel = this.Skeletons[i].GetAnimationIndexAtChannel(0);
					float animationParameterAtChannel = this.Skeletons[i].GetAnimationParameterAtChannel(0);
					if (animationIndexAtChannel == this.FireAnimationIndices[i] && animationParameterAtChannel >= 0.9999f)
					{
						this.State = ((!this.AttackClickWillReload) ? RangedSiegeWeapon.WeaponState.WaitingBeforeReloading : RangedSiegeWeapon.WeaponState.WaitingAfterShooting);
						this._animationTimeElapsed = 0f;
					}
				}
				return;
			case RangedSiegeWeapon.WeaponState.WaitingBeforeReloading:
				break;
			case RangedSiegeWeapon.WeaponState.Reloading:
			{
				int num = 0;
				if (this.ReloadStandingPoints.Count == 0)
				{
					if (base.PilotAgent != null && !base.PilotAgent.IsInBeingStruckAction)
					{
						num = 1;
					}
				}
				else
				{
					foreach (StandingPoint standingPoint4 in this.ReloadStandingPoints)
					{
						if (standingPoint4.HasUser && !standingPoint4.UserAgent.IsInBeingStruckAction)
						{
							num++;
						}
					}
				}
				if (num == 0)
				{
					this.State = RangedSiegeWeapon.WeaponState.ReloadingPaused;
					return;
				}
				if (this._currentReloaderCount != num)
				{
					this._currentReloaderCount = num;
				}
				float num2 = MathF.Sqrt((float)this._currentReloaderCount);
				for (int j = 0; j < this.SkeletonOwnerObjects.Length; j++)
				{
					this.SkeletonOwnerObjects[j].SetAnimationChannelSpeedSynched(0, this.FinalReloadSpeed * this.ReloadSpeedMultiplier * num2);
				}
				for (int k = 0; k < this.Skeletons.Length; k++)
				{
					int animationIndexAtChannel2 = this.Skeletons[k].GetAnimationIndexAtChannel(0);
					float animationParameterAtChannel2 = this.Skeletons[k].GetAnimationParameterAtChannel(0);
					if (animationIndexAtChannel2 == this.SetUpAnimationIndices[k] && animationParameterAtChannel2 >= 0.9999f)
					{
						this.State = RangedSiegeWeapon.WeaponState.LoadingAmmo;
						this._animationTimeElapsed = 0f;
					}
				}
				return;
			}
			case RangedSiegeWeapon.WeaponState.ReloadingPaused:
				if (this.ReloadStandingPoints.Count == 0)
				{
					if (base.PilotAgent != null && !base.PilotAgent.IsInBeingStruckAction)
					{
						this.State = RangedSiegeWeapon.WeaponState.Reloading;
						return;
					}
					return;
				}
				else
				{
					using (List<StandingPoint>.Enumerator enumerator = this.ReloadStandingPoints.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							StandingPoint standingPoint5 = enumerator.Current;
							if (standingPoint5.HasUser && !standingPoint5.UserAgent.IsInBeingStruckAction)
							{
								this.State = RangedSiegeWeapon.WeaponState.Reloading;
								break;
							}
						}
						return;
					}
				}
				break;
			default:
				Debug.FailedAssert("Invalid WeaponState.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\RangedSiegeWeapon.cs", "UpdateState", 1996);
				return;
			}
			this._animationTimeElapsed += dt;
			if (this._animationTimeElapsed < this.TimeGapBetweenShootingEndAndReloadingStart || (this._cameraState != RangedSiegeWeapon.CameraState.RememberLastShotDirection && this._cameraState != RangedSiegeWeapon.CameraState.FreeMove && this._cameraState != RangedSiegeWeapon.CameraState.StickToWeapon && !(this.CameraHolder == null)))
			{
				return;
			}
			if (this.ReloadStandingPoints.Count == 0)
			{
				if (base.PilotAgent != null && !base.PilotAgent.IsInBeingStruckAction)
				{
					this.State = RangedSiegeWeapon.WeaponState.Reloading;
					return;
				}
				return;
			}
			else
			{
				using (List<StandingPoint>.Enumerator enumerator = this.ReloadStandingPoints.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						StandingPoint standingPoint6 = enumerator.Current;
						if (standingPoint6.HasUser && !standingPoint6.UserAgent.IsInBeingStruckAction)
						{
							this.State = RangedSiegeWeapon.WeaponState.Reloading;
							break;
						}
					}
					return;
				}
			}
			IL_3D6:
			this._animationTimeElapsed += dt;
			if (this._animationTimeElapsed >= this.TimeGapBetweenShootActionAndProjectileLeaving)
			{
				this.State = RangedSiegeWeapon.WeaponState.Shooting;
				return;
			}
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x000C0BBC File Offset: 0x000BEDBC
		public bool Shoot()
		{
			this.LastShooterAgent = base.PilotAgent;
			if (this.State == RangedSiegeWeapon.WeaponState.Idle)
			{
				this.State = RangedSiegeWeapon.WeaponState.WaitingBeforeProjectileLeaving;
				if (!GameNetwork.IsClientOrReplay)
				{
					this._animationTimeElapsed = 0f;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x000C0BEE File Offset: 0x000BEDEE
		public void ManualReload()
		{
			if (this.AttackClickWillReload)
			{
				this.State = RangedSiegeWeapon.WeaponState.WaitingBeforeReloading;
			}
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x000C0BFF File Offset: 0x000BEDFF
		public void AiRequestsShoot()
		{
			this._aiRequestsShoot = true;
		}

		// Token: 0x06003075 RID: 12405 RVA: 0x000C0C08 File Offset: 0x000BEE08
		public void AiRequestsManualReload()
		{
			this._aiRequestsManualReload = true;
		}

		// Token: 0x06003076 RID: 12406 RVA: 0x000C0C14 File Offset: 0x000BEE14
		private Vec3 GetBallisticErrorAppliedDirection(float BallisticErrorAmount)
		{
			Mat3 mat = new Mat3
			{
				f = this.ShootingDirection,
				u = Vec3.Up
			};
			mat.Orthonormalize();
			float a = MBRandom.RandomFloat * 6.2831855f;
			mat.RotateAboutForward(a);
			float f = BallisticErrorAmount * MBRandom.RandomFloat;
			mat.RotateAboutSide(f.ToRadians());
			return mat.f;
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x000C0C7C File Offset: 0x000BEE7C
		protected void ShootProjectile()
		{
			if (this.LoadedMissileItem.StringId == this.MultipleProjectileId)
			{
				ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>(this.MultipleProjectileFlyingId);
				for (int i = 0; i < this.MultipleProjectileCount; i++)
				{
					this.ShootProjectileAux(@object, true);
				}
			}
			else if (this.LoadedMissileItem.StringId == this.MultipleFireProjectileId)
			{
				ItemObject object2 = Game.Current.ObjectManager.GetObject<ItemObject>(this.MultipleFireProjectileFlyingId);
				for (int j = 0; j < this.MultipleProjectileCount; j++)
				{
					this.ShootProjectileAux(object2, true);
				}
			}
			else if (this.LoadedMissileItem.StringId == this.SingleProjectileId)
			{
				this.ShootProjectileAux(Game.Current.ObjectManager.GetObject<ItemObject>(this.SingleProjectileFlyingId), false);
			}
			else if (this.LoadedMissileItem.StringId == this.SingleFireProjectileId)
			{
				this.ShootProjectileAux(Game.Current.ObjectManager.GetObject<ItemObject>(this.SingleFireProjectileFlyingId), false);
			}
			else
			{
				this.ShootProjectileAux(this.LoadedMissileItem, false);
			}
			this.LastShooterAgent = null;
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x000C0DA4 File Offset: 0x000BEFA4
		protected virtual Mission.Missile ShootProjectileAux(ItemObject missileItem, bool randomizeMissileSpeed)
		{
			Vec3 direction;
			Mat3 orientation;
			float speed;
			float baseSpeed;
			this.SetupProjectileToShoot(randomizeMissileSpeed, out direction, out orientation, out speed, out baseSpeed);
			MissionObject missionObjectToIgnore = base.GameEntity.Root.GetFirstScriptOfType<MissionObject>() ?? this;
			Mission mission = Mission.Current;
			Agent lastShooterAgent = this.LastShooterAgent;
			ItemModifier itemModifier = null;
			IAgentOriginBase origin = this.LastShooterAgent.Origin;
			return mission.AddCustomMissile(lastShooterAgent, new MissionWeapon(missileItem, itemModifier, (origin != null) ? origin.Banner : null, 1), this.ProjectileEntityCurrentGlobalPosition, direction, orientation, baseSpeed, speed, false, missionObjectToIgnore, -1);
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x000C0E1C File Offset: 0x000BF01C
		protected void SetupProjectileToShoot(bool randomizeMissileSpeed, out Vec3 direction, out Mat3 orientation, out float missileBaseSpeed, out float missileShootingSpeed)
		{
			orientation = Mat3.Identity;
			Vec3 globalVelocity = this.GetGlobalVelocity();
			if (randomizeMissileSpeed)
			{
				float num = this.ShootingSpeed * MBRandom.RandomFloatRanged(0.9f, 1.1f);
				orientation.f = this.GetBallisticErrorAppliedDirection(2.5f);
				orientation.Orthonormalize();
				direction = num * orientation.f + globalVelocity;
				missileShootingSpeed = direction.Normalize();
				missileBaseSpeed = num;
				return;
			}
			orientation.f = this.GetBallisticErrorAppliedDirection(this.MaximumBallisticError);
			orientation.Orthonormalize();
			direction = this.ShootingSpeed * orientation.f + globalVelocity;
			missileShootingSpeed = direction.Normalize();
			missileBaseSpeed = this.ShootingSpeed;
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x000C0EDC File Offset: 0x000BF0DC
		protected virtual Vec3 ShootingDirection
		{
			get
			{
				return this.Projectile.GameEntity.GetGlobalFrame().rotation.u.NormalizedCopy();
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x0600307B RID: 12411 RVA: 0x000C0F10 File Offset: 0x000BF110
		public virtual Vec3 ProjectileEntityCurrentGlobalPosition
		{
			get
			{
				return this.Projectile.GameEntity.GetGlobalFrame().origin;
			}
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x000C0F38 File Offset: 0x000BF138
		protected void OnRotationStarted()
		{
			if (this.MoveSound == null || !this.MoveSound.IsValid)
			{
				this.MoveSound = SoundEvent.CreateEvent(this.MoveSoundIndex, base.Scene);
				this.MoveSound.PlayInPosition(this.RotationObject.GameEntity.GlobalPosition);
			}
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x000C0F90 File Offset: 0x000BF190
		protected void OnRotationStopped()
		{
			this.MoveSound.Stop();
			this.MoveSound = null;
		}

		// Token: 0x0600307E RID: 12414
		public abstract override SiegeEngineType GetSiegeEngineType();

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x0600307F RID: 12415 RVA: 0x000C0FA4 File Offset: 0x000BF1A4
		public override BattleSideEnum Side
		{
			get
			{
				if (base.PilotAgent != null)
				{
					return base.PilotAgent.Team.Side;
				}
				return this.DefaultSide;
			}
		}

		// Token: 0x06003080 RID: 12416 RVA: 0x000C0FC8 File Offset: 0x000BF1C8
		public bool CanShootAtThreat(Threat threat, int attemptCount = 5)
		{
			WeakGameEntity weakGameEntity = WeakGameEntity.Invalid;
			if (threat.TargetableObject != null)
			{
				weakGameEntity = threat.TargetableObject.GetTargetEntity();
			}
			ValueTuple<Vec3, Vec3> valueTuple = threat.ComputeGlobalTargetingBoundingBoxMinMax();
			Vec3 item = valueTuple.Item1;
			Vec3 item2 = valueTuple.Item2;
			Vec3 vec = (item2 + item) / 2f;
			Vec3 v = new Vec3(vec.AsVec2, item.z, -1f);
			Vec3 v2 = new Vec3(vec.AsVec2, item2.z, -1f);
			for (int i = 0; i < attemptCount; i++)
			{
				Vec3 vec2 = Vec3.Lerp(v, v2, (float)i / (float)(attemptCount - 1));
				Scene scene = base.Scene;
				Vec3 missileStartingGlobalPositionForSimulation = this.MissileStartingGlobalPositionForSimulation;
				float num;
				GameEntity gameEntity;
				if (!scene.RayCastForClosestEntityOrTerrainIgnoreEntity(missileStartingGlobalPositionForSimulation, vec2, base.GameEntity.Root, out num, out gameEntity, this._projectileRadiusCached, BodyFlags.CommonCollisionExcludeFlagsForMissile) || (!(gameEntity == null) && !(gameEntity.Root != weakGameEntity.Root)))
				{
					Vec3 estimatedTargetMovementVector = this.GetEstimatedTargetMovementVector(vec2, threat.GetGlobalVelocity());
					vec2 += estimatedTargetMovementVector;
					Scene scene2 = base.Scene;
					missileStartingGlobalPositionForSimulation = this.MissileStartingGlobalPositionForSimulation;
					if ((!scene2.RayCastForClosestEntityOrTerrainIgnoreEntity(missileStartingGlobalPositionForSimulation, vec2, base.GameEntity.Root, out num, out gameEntity, this._projectileRadiusCached, BodyFlags.CommonCollisionExcludeFlagsForMissile) || (!(gameEntity == null) && !(gameEntity.Root != weakGameEntity.Root))) && this.CanShootAtPoint(vec2))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003081 RID: 12417 RVA: 0x000C1148 File Offset: 0x000BF348
		public bool CanShootAtAgent(Agent agent, int attemptCount = 5)
		{
			WeakGameEntity root = base.GameEntity.Root;
			ValueTuple<Vec3, Vec3> boxMinMax = agent.CollisionCapsule.GetBoxMinMax();
			Vec3 item = boxMinMax.Item1;
			Vec3 item2 = boxMinMax.Item2;
			Vec3 vec = (item2 + item) / 2f;
			Vec3 v = new Vec3(vec.AsVec2, item.z, -1f);
			Vec3 v2 = new Vec3(vec.AsVec2, item2.z, -1f);
			for (int i = 0; i < attemptCount; i++)
			{
				Vec3 vec2 = Vec3.Lerp(v, v2, (float)i / (float)(attemptCount - 1));
				Scene scene = base.Scene;
				Vec3 vec3 = this.MissileStartingGlobalPositionForSimulation;
				float num;
				GameEntity gameEntity;
				if (!scene.RayCastForClosestEntityOrTerrainIgnoreEntity(vec3, vec2, root, out num, out gameEntity, this._projectileRadiusCached, BodyFlags.CommonCollisionExcludeFlagsForMissile))
				{
					vec3 = agent.GetAverageRealGlobalVelocity();
					Vec3 targetVelocity = new Vec3(vec3.AsVec2, 0f, -1f);
					Vec3 estimatedTargetMovementVector = this.GetEstimatedTargetMovementVector(vec2, targetVelocity);
					vec2 += estimatedTargetMovementVector;
					Scene scene2 = base.Scene;
					vec3 = this.MissileStartingGlobalPositionForSimulation;
					if (!scene2.RayCastForClosestEntityOrTerrainIgnoreEntity(vec3, vec2, root, out num, out gameEntity, this._projectileRadiusCached, BodyFlags.CommonCollisionExcludeFlagsForMissile) && this.CanShootAtPoint(vec2))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x000C128C File Offset: 0x000BF48C
		public virtual Vec3 GetEstimatedTargetMovementVector(Vec3 targetCurrentPosition, Vec3 targetVelocity)
		{
			if (targetVelocity != Vec3.Zero)
			{
				return targetVelocity * ((base.GameEntity.GlobalPosition - targetCurrentPosition).Length / this.ShootingSpeed + this.TimeGapBetweenShootActionAndProjectileLeaving);
			}
			return Vec3.Zero;
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x000C12DC File Offset: 0x000BF4DC
		public bool CanShootAtPoint(Vec3 target)
		{
			float num;
			float num2;
			this.CalculateLocalDirectionAndLocalAngleToShootTarget(target, out num, out num2);
			if (num2 < this.BottomReleaseAngleRestriction || num2 > this.TopReleaseAngleRestriction)
			{
				return false;
			}
			if (this.DirectionRestriction / 2f - MathF.Abs(num) < 0f)
			{
				return false;
			}
			if (this.CheckFriendlyFireForObjects(target))
			{
				return false;
			}
			Vec3 missileStartingGlobalPositionForSimulation = this.MissileStartingGlobalPositionForSimulation;
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 u = globalFrame.rotation.u;
			if (!u.IsUnit)
			{
				u.Normalize();
			}
			globalFrame.rotation.RotateAboutAnArbitraryVector(u, 3.1415927f + num);
			Vec3 s = globalFrame.rotation.s;
			if (!s.IsUnit)
			{
				s.Normalize();
			}
			globalFrame.rotation.RotateAboutAnArbitraryVector(s, num2);
			float x = globalFrame.rotation.GetEulerAngles().x;
			Vec3 v = (this.MissileStartingPositionEntityForSimulation == null) ? this.CanShootAtPointCheckingOffset : Vec3.Zero;
			return this.CanShootPointBallistic(missileStartingGlobalPositionForSimulation + v, x, this.ShootingSpeed, target);
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x000C13F0 File Offset: 0x000BF5F0
		private bool CanShootPointBallistic(Vec3 startGlobalPos, float verticalAngle, float shootingSpeed, Vec3 targetGlobalPos)
		{
			float num = shootingSpeed * MathF.Sin(verticalAngle) / 9.806f;
			float z = 4.903f * num * num;
			Vec3 vec = (startGlobalPos + targetGlobalPos) / 2f + new Vec3(0f, 0f, z, -1f);
			float projectileRadiusCached = this._projectileRadiusCached;
			if (verticalAngle <= 0f)
			{
				float num2;
				Agent agent = Mission.Current.RayCastForClosestAgent(startGlobalPos, targetGlobalPos, -1, projectileRadiusCached, out num2);
				if (agent != null && !agent.IsEnemyOf(base.PilotAgent))
				{
					return false;
				}
			}
			else
			{
				float num2;
				GameEntity gameEntity;
				if (base.Scene.RayCastForClosestEntityOrTerrainIgnoreEntity(startGlobalPos, vec, base.GameEntity.Root, out num2, out gameEntity, projectileRadiusCached, BodyFlags.CommonCollisionExcludeFlagsForMissile))
				{
					return false;
				}
				Agent agent2 = Mission.Current.RayCastForClosestAgent(startGlobalPos, vec, -1, projectileRadiusCached, out num2);
				if (agent2 != null && !agent2.IsEnemyOf(base.PilotAgent))
				{
					return false;
				}
				agent2 = Mission.Current.RayCastForClosestAgent(vec, targetGlobalPos, -1, projectileRadiusCached * 2f, out num2);
				if (agent2 != null && !agent2.IsEnemyOf(base.PilotAgent))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x000C1504 File Offset: 0x000BF704
		protected unsafe virtual bool CheckFriendlyFireForObjects(Vec3 target)
		{
			if (this.Side == BattleSideEnum.Attacker)
			{
				foreach (SiegeWeapon siegeWeapon in *Mission.Current.GetAttackerWeaponsForFriendlyFirePreventing())
				{
					if (siegeWeapon.GameEntity != null && siegeWeapon.GameEntity.IsVisibleIncludeParents())
					{
						Vec3 v = siegeWeapon.GameEntity.ComputeGlobalPhysicsBoundingBoxCenter();
						Vec3 missileStartingGlobalPositionForSimulation = this.MissileStartingGlobalPositionForSimulation;
						if ((MBMath.GetClosestPointOnLineSegmentToPoint(missileStartingGlobalPositionForSimulation, target, v) - v).LengthSquared < 100f)
						{
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x000C15C0 File Offset: 0x000BF7C0
		protected internal virtual bool IsTargetValid(ITargetable target)
		{
			return true;
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x000C15C3 File Offset: 0x000BF7C3
		public override OrderType GetOrder(BattleSideEnum side)
		{
			if (base.IsDestroyed)
			{
				return OrderType.None;
			}
			if (this.Side != side)
			{
				return OrderType.AttackEntity;
			}
			return OrderType.Use;
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x000C15DD File Offset: 0x000BF7DD
		protected override WeakGameEntity GetEntityToAttachNavMeshFaces()
		{
			return this.RotationObject.GameEntity;
		}

		// Token: 0x06003089 RID: 12425
		public abstract float ProcessTargetValue(float baseValue, TargetFlags flags);

		// Token: 0x0600308A RID: 12426 RVA: 0x000C15EC File Offset: 0x000BF7EC
		public override void OnAfterReadFromNetwork(ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> synchedMissionObjectReadableRecord, bool allowVisibilityUpdate = true)
		{
			base.OnAfterReadFromNetwork(synchedMissionObjectReadableRecord, allowVisibilityUpdate);
			RangedSiegeWeapon.RangedSiegeWeaponRecord rangedSiegeWeaponRecord = (RangedSiegeWeapon.RangedSiegeWeaponRecord)synchedMissionObjectReadableRecord.Item2;
			this._state = (RangedSiegeWeapon.WeaponState)rangedSiegeWeaponRecord.State;
			this.TargetDirection = rangedSiegeWeaponRecord.TargetDirection;
			this.TargetReleaseAngle = MBMath.ClampFloat(rangedSiegeWeaponRecord.TargetReleaseAngle, this.BottomReleaseAngleRestriction, this.TopReleaseAngleRestriction);
			this.AmmoCount = rangedSiegeWeaponRecord.AmmoCount;
			this.CurrentDirection = this.TargetDirection;
			this.CurrentReleaseAngle = this.TargetReleaseAngle;
			this.CurrentDirection = this.TargetDirection;
			this.CurrentReleaseAngle = this.TargetReleaseAngle;
			this.ApplyCurrentDirectionToEntity();
			this.CheckAmmo();
			this.UpdateAmmoMesh();
			this.ChangeProjectileEntityClient(rangedSiegeWeaponRecord.ProjectileIndex);
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x000C16A4 File Offset: 0x000BF8A4
		protected virtual void UpdateAmmoMesh()
		{
			WeakGameEntity weakGameEntity = base.AmmoPickUpPoints[0].GameEntity;
			int num = this.StartingAmmoCount - this.AmmoCount;
			while (weakGameEntity.Parent.IsValid)
			{
				for (int i = 0; i < weakGameEntity.MultiMeshComponentCount; i++)
				{
					MetaMesh metaMesh = weakGameEntity.GetMetaMesh(i);
					for (int j = 0; j < metaMesh.MeshCount; j++)
					{
						metaMesh.GetMeshAtIndex(j).SetVectorArgument(0f, (float)num, 0f, 0f);
					}
				}
				weakGameEntity = weakGameEntity.Parent;
			}
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x000C173B File Offset: 0x000BF93B
		protected override bool IsAnyUserBelongsToFormation(Formation formation)
		{
			bool flag = base.IsAnyUserBelongsToFormation(formation);
			Agent reloaderAgent = this.ReloaderAgent;
			return flag | ((reloaderAgent != null) ? reloaderAgent.Formation : null) == formation;
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x000C175A File Offset: 0x000BF95A
		public virtual Vec3 GetGlobalVelocity()
		{
			return Vec3.Zero;
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x000C1764 File Offset: 0x000BF964
		private float ComputeProjectileCapsuleRadius()
		{
			float result = 0.01f;
			if (this.LoadedMissileItem.BodyName != null)
			{
				PhysicsShape fromResource = PhysicsShape.GetFromResource(this.LoadedMissileItem.BodyName, false);
				BoundingBox boundingBox = new BoundingBox(ref Vec3.Zero);
				fromResource.GetBoundingBox(out boundingBox);
				result = (boundingBox.max.AsVec2 - boundingBox.min.AsVec2).Length / 2f;
			}
			return result;
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x000C17D4 File Offset: 0x000BF9D4
		private void OnLoadedMissileItemChanged()
		{
			if (!this.LoadedMissileItem.StringId.Equals(this._lastLoadedMissileItemId))
			{
				this._projectileRadiusCached = this.ComputeProjectileCapsuleRadius();
				this._lastLoadedMissileItemId = this.LoadedMissileItem.StringId;
			}
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x000C180B File Offset: 0x000BFA0B
		public void SetPlayerForceUse(bool value)
		{
			this.PlayerForceUse = value;
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x000C1814 File Offset: 0x000BFA14
		protected override bool ShouldDisableTickIfMachineDisabled()
		{
			return base.AmmoPickUpPoints.Count == 0;
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x000C1824 File Offset: 0x000BFA24
		public override void OnShipCaptured(BattleSideEnum newDefaultSide)
		{
			base.OnShipCaptured(newDefaultSide);
			this.DefaultSide = newDefaultSide;
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x000C1834 File Offset: 0x000BFA34
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			(base.Ai as RangedSiegeWeaponAi).ResetThreatSeeker();
		}

		// Token: 0x040013B2 RID: 5042
		private const float DefaultMissileRadius = 0.01f;

		// Token: 0x040013B3 RID: 5043
		public const float DefaultDirectionRestriction = 2.0943952f;

		// Token: 0x040013B4 RID: 5044
		public const string CanGoAmmoPickupTag = "can_pick_up_ammo";

		// Token: 0x040013B5 RID: 5045
		public const string DontApplySidePenaltyTag = "no_ammo_pick_up_penalty";

		// Token: 0x040013B6 RID: 5046
		public const string ReloadTag = "reload";

		// Token: 0x040013B7 RID: 5047
		public const string AmmoLoadTag = "ammoload";

		// Token: 0x040013B8 RID: 5048
		public const string CameraHolderTag = "cameraHolder";

		// Token: 0x040013B9 RID: 5049
		public const string ProjectileTag = "projectile";

		// Token: 0x040013BB RID: 5051
		public string MissileItemID;

		// Token: 0x040013BC RID: 5052
		protected bool UsesMouseForAiming;

		// Token: 0x040013BD RID: 5053
		[EditableScriptComponentVariable(true, "")]
		protected int MultipleProjectileCount = 5;

		// Token: 0x040013BE RID: 5054
		private RangedSiegeWeapon.WeaponState _state;

		// Token: 0x040013BF RID: 5055
		public RangedSiegeWeapon.FiringFocus Focus;

		// Token: 0x040013C2 RID: 5058
		private int _projectileIndex;

		// Token: 0x040013C3 RID: 5059
		protected GameEntity MissileStartingPositionEntityForSimulation;

		// Token: 0x040013C4 RID: 5060
		protected Skeleton[] Skeletons;

		// Token: 0x040013C5 RID: 5061
		protected SynchedMissionObject[] SkeletonOwnerObjects;

		// Token: 0x040013C6 RID: 5062
		protected string[] SkeletonNames;

		// Token: 0x040013C7 RID: 5063
		protected string[] FireAnimations;

		// Token: 0x040013C8 RID: 5064
		protected string[] SetUpAnimations;

		// Token: 0x040013C9 RID: 5065
		protected int[] FireAnimationIndices;

		// Token: 0x040013CA RID: 5066
		protected int[] SetUpAnimationIndices;

		// Token: 0x040013CB RID: 5067
		protected SynchedMissionObject RotationObject;

		// Token: 0x040013CC RID: 5068
		private MatrixFrame _rotationObjectInitialFrame;

		// Token: 0x040013CD RID: 5069
		protected SoundEvent MoveSound;

		// Token: 0x040013CE RID: 5070
		protected SoundEvent ReloadSound;

		// Token: 0x040013CF RID: 5071
		protected int MoveSoundIndex = -1;

		// Token: 0x040013D0 RID: 5072
		protected int ReloadSoundIndex = -1;

		// Token: 0x040013D1 RID: 5073
		protected int FireSoundIndex = -1;

		// Token: 0x040013D2 RID: 5074
		protected ItemObject OriginalMissileItem;

		// Token: 0x040013D3 RID: 5075
		protected WeaponStatsData OriginalMissileWeaponStatsDataForTargeting;

		// Token: 0x040013D4 RID: 5076
		private ItemObject _loadedMissileItem;

		// Token: 0x040013D5 RID: 5077
		protected List<StandingPoint> CanPickUpAmmoStandingPoints;

		// Token: 0x040013D6 RID: 5078
		protected List<StandingPoint> ReloadStandingPoints;

		// Token: 0x040013D7 RID: 5079
		protected StandingPointWithWeaponRequirement LoadAmmoStandingPoint;

		// Token: 0x040013D8 RID: 5080
		protected Dictionary<StandingPoint, float> PilotReservePriorityValues = new Dictionary<StandingPoint, float>();

		// Token: 0x040013D9 RID: 5081
		protected Agent ReloaderAgent;

		// Token: 0x040013DA RID: 5082
		protected StandingPoint ReloaderAgentOriginalPoint;

		// Token: 0x040013DC RID: 5084
		protected bool AttackClickWillReload;

		// Token: 0x040013DD RID: 5085
		protected bool WeaponNeedsClickToReload;

		// Token: 0x040013DE RID: 5086
		protected float FinalReloadSpeed = 1f;

		// Token: 0x040013DF RID: 5087
		protected float BaseReloadSpeed = 1f;

		// Token: 0x040013E0 RID: 5088
		public int StartingAmmoCount;

		// Token: 0x040013E1 RID: 5089
		protected int CurrentAmmo = 1;

		// Token: 0x040013E3 RID: 5091
		protected float TargetDirection;

		// Token: 0x040013E4 RID: 5092
		protected float TargetReleaseAngle;

		// Token: 0x040013E5 RID: 5093
		protected float CameraDirection;

		// Token: 0x040013E6 RID: 5094
		protected float CameraReleaseAngle;

		// Token: 0x040013E7 RID: 5095
		protected float ReloadTargetReleaseAngle;

		// Token: 0x040013E8 RID: 5096
		private MatrixFrame _cameraHolderInitialFrame;

		// Token: 0x040013E9 RID: 5097
		protected float MaxRotateSpeed;

		// Token: 0x040013EA RID: 5098
		private RangedSiegeWeapon.CameraState _cameraState;

		// Token: 0x040013EB RID: 5099
		private bool _inputGiven;

		// Token: 0x040013EC RID: 5100
		protected float DontMoveTimer;

		// Token: 0x040013ED RID: 5101
		private float _inputX;

		// Token: 0x040013EE RID: 5102
		private float _inputY;

		// Token: 0x040013EF RID: 5103
		private bool _exactInputGiven;

		// Token: 0x040013F0 RID: 5104
		private float _inputTargetX;

		// Token: 0x040013F1 RID: 5105
		private float _inputTargetY;

		// Token: 0x040013F2 RID: 5106
		private Vec3 _ammoPickupCenter;

		// Token: 0x040013F3 RID: 5107
		private float _lastSyncedDirection;

		// Token: 0x040013F4 RID: 5108
		private float _lastSyncedReleaseAngle;

		// Token: 0x040013F5 RID: 5109
		private float _syncTimer;

		// Token: 0x040013F6 RID: 5110
		private float _cameraMoveBackFactor;

		// Token: 0x040013F7 RID: 5111
		public float TopReleaseAngleRestriction = 1.5707964f;

		// Token: 0x040013F8 RID: 5112
		public float BottomReleaseAngleRestriction = -1.5707964f;

		// Token: 0x040013F9 RID: 5113
		protected float CurrentDirection;

		// Token: 0x040013FA RID: 5114
		protected float CurrentReleaseAngle;

		// Token: 0x040013FB RID: 5115
		protected float ReleaseAngleRestrictionCenter;

		// Token: 0x040013FC RID: 5116
		protected float ReleaseAngleRestrictionAngle;

		// Token: 0x040013FD RID: 5117
		private float _animationTimeElapsed;

		// Token: 0x040013FE RID: 5118
		protected float TimeGapBetweenShootingEndAndReloadingStart = 0.6f;

		// Token: 0x040013FF RID: 5119
		protected float TimeGapBetweenShootActionAndProjectileLeaving;

		// Token: 0x04001400 RID: 5120
		private int _currentReloaderCount;

		// Token: 0x04001401 RID: 5121
		protected Agent LastShooterAgent;

		// Token: 0x04001402 RID: 5122
		private float _lastCanPickUpAmmoStandingPointsSortedAngle = -3.1415927f;

		// Token: 0x04001403 RID: 5123
		protected BattleSideEnum DefaultSide;

		// Token: 0x04001404 RID: 5124
		private bool _aiRequestsShoot;

		// Token: 0x04001405 RID: 5125
		private bool _aiRequestsManualReload;

		// Token: 0x04001406 RID: 5126
		private bool _hasFrameChangedInPreviousFrame;

		// Token: 0x04001407 RID: 5127
		private string _lastLoadedMissileItemId;

		// Token: 0x04001408 RID: 5128
		private float _projectileRadiusCached;

		// Token: 0x02000628 RID: 1576
		[DefineSynchedMissionObjectType(typeof(RangedSiegeWeapon))]
		public struct RangedSiegeWeaponRecord : ISynchedMissionObjectReadableRecord
		{
			// Token: 0x17000AC5 RID: 2757
			// (get) Token: 0x0600405E RID: 16478 RVA: 0x000FA7B0 File Offset: 0x000F89B0
			// (set) Token: 0x0600405F RID: 16479 RVA: 0x000FA7B8 File Offset: 0x000F89B8
			public int State { get; private set; }

			// Token: 0x17000AC6 RID: 2758
			// (get) Token: 0x06004060 RID: 16480 RVA: 0x000FA7C1 File Offset: 0x000F89C1
			// (set) Token: 0x06004061 RID: 16481 RVA: 0x000FA7C9 File Offset: 0x000F89C9
			public float TargetDirection { get; private set; }

			// Token: 0x17000AC7 RID: 2759
			// (get) Token: 0x06004062 RID: 16482 RVA: 0x000FA7D2 File Offset: 0x000F89D2
			// (set) Token: 0x06004063 RID: 16483 RVA: 0x000FA7DA File Offset: 0x000F89DA
			public float TargetReleaseAngle { get; private set; }

			// Token: 0x17000AC8 RID: 2760
			// (get) Token: 0x06004064 RID: 16484 RVA: 0x000FA7E3 File Offset: 0x000F89E3
			// (set) Token: 0x06004065 RID: 16485 RVA: 0x000FA7EB File Offset: 0x000F89EB
			public int AmmoCount { get; private set; }

			// Token: 0x17000AC9 RID: 2761
			// (get) Token: 0x06004066 RID: 16486 RVA: 0x000FA7F4 File Offset: 0x000F89F4
			// (set) Token: 0x06004067 RID: 16487 RVA: 0x000FA7FC File Offset: 0x000F89FC
			public int ProjectileIndex { get; private set; }

			// Token: 0x06004068 RID: 16488 RVA: 0x000FA808 File Offset: 0x000F8A08
			public bool ReadFromNetwork(ref bool bufferReadValid)
			{
				this.State = GameNetworkMessage.ReadIntFromPacket(CompressionMission.RangedSiegeWeaponStateCompressionInfo, ref bufferReadValid);
				this.TargetDirection = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.RadianCompressionInfo, ref bufferReadValid);
				this.TargetReleaseAngle = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.RadianCompressionInfo, ref bufferReadValid);
				this.AmmoCount = GameNetworkMessage.ReadIntFromPacket(CompressionMission.RangedSiegeWeaponAmmoCompressionInfo, ref bufferReadValid);
				this.ProjectileIndex = GameNetworkMessage.ReadIntFromPacket(CompressionMission.RangedSiegeWeaponAmmoIndexCompressionInfo, ref bufferReadValid);
				return bufferReadValid;
			}
		}

		// Token: 0x02000629 RID: 1577
		public enum WeaponState
		{
			// Token: 0x040020CF RID: 8399
			Invalid = -1,
			// Token: 0x040020D0 RID: 8400
			Idle,
			// Token: 0x040020D1 RID: 8401
			WaitingBeforeProjectileLeaving,
			// Token: 0x040020D2 RID: 8402
			Shooting,
			// Token: 0x040020D3 RID: 8403
			WaitingAfterShooting,
			// Token: 0x040020D4 RID: 8404
			WaitingBeforeReloading,
			// Token: 0x040020D5 RID: 8405
			LoadingAmmo,
			// Token: 0x040020D6 RID: 8406
			WaitingBeforeIdle,
			// Token: 0x040020D7 RID: 8407
			Reloading,
			// Token: 0x040020D8 RID: 8408
			ReloadingPaused,
			// Token: 0x040020D9 RID: 8409
			NumberOfStates
		}

		// Token: 0x0200062A RID: 1578
		public enum FiringFocus
		{
			// Token: 0x040020DB RID: 8411
			Troops,
			// Token: 0x040020DC RID: 8412
			Walls,
			// Token: 0x040020DD RID: 8413
			RangedSiegeWeapons,
			// Token: 0x040020DE RID: 8414
			PrimarySiegeWeapons
		}

		// Token: 0x0200062B RID: 1579
		public enum CameraState
		{
			// Token: 0x040020E0 RID: 8416
			StickToWeapon,
			// Token: 0x040020E1 RID: 8417
			DoNotMove,
			// Token: 0x040020E2 RID: 8418
			MoveDownToReload,
			// Token: 0x040020E3 RID: 8419
			RememberLastShotDirection,
			// Token: 0x040020E4 RID: 8420
			FreeMove,
			// Token: 0x040020E5 RID: 8421
			ApproachToCamera
		}

		// Token: 0x0200062C RID: 1580
		public enum ForceUseState
		{
			// Token: 0x040020E7 RID: 8423
			NotForced,
			// Token: 0x040020E8 RID: 8424
			ForcefullyUsed
		}

		// Token: 0x0200062D RID: 1581
		// (Invoke) Token: 0x0600406A RID: 16490
		public delegate void OnSiegeWeaponReloadDone();
	}
}
