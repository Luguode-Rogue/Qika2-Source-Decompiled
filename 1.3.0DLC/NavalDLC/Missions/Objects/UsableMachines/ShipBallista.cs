using System;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B7 RID: 183
	public class ShipBallista : Ballista
	{
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x0006ED99 File Offset: 0x0006CF99
		protected override float HorizontalAimSensitivity
		{
			get
			{
				return this._horizontalAimSensitivity;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x0006EDA1 File Offset: 0x0006CFA1
		protected override float VerticalAimSensitivity
		{
			get
			{
				return this._verticalAimSensitivity;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0006EDA9 File Offset: 0x0006CFA9
		protected override bool WeaponMovesDownToReload
		{
			get
			{
				return !(base.Ai as ShipBallistaAI).IsUnderDirectControl && base.PilotAgent.IsAIControlled;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0006EDCA File Offset: 0x0006CFCA
		public override string MultipleProjectileId
		{
			get
			{
				return "ballista_c_projectile_grape";
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0006EDD1 File Offset: 0x0006CFD1
		public override string MultipleProjectileFlyingId
		{
			get
			{
				return "ballista_c_projectile_grape_projectile";
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x0006EDD8 File Offset: 0x0006CFD8
		public override string MultipleFireProjectileId
		{
			get
			{
				return "ballista_c_projectile_grape_fire";
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0006EDDF File Offset: 0x0006CFDF
		public override string MultipleFireProjectileFlyingId
		{
			get
			{
				return "ballista_c_projectile_grape_fire_projectile";
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0006EDE8 File Offset: 0x0006CFE8
		protected override void OnInit()
		{
			this._ship = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
			base.OnInit();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0006EE3E File Offset: 0x0006D03E
		private void OnShipSpawned(MissionShip ship)
		{
			if (ship == this._ship)
			{
				this.DefaultSide = ship.BattleSide;
			}
			this._navalShipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0006EE6C File Offset: 0x0006D06C
		public override float GetTargetReleaseAngle(Vec3 target)
		{
			Vec3 globalVelocity = this.GetGlobalVelocity();
			float missileStartingSpeed = (this.ShootingSpeed * this.ShootingDirection + globalVelocity).Normalize();
			return Mission.GetMissileVerticalAimCorrection(target - base.MissileStartingGlobalPositionForSimulation, missileStartingSpeed, ref this.OriginalMissileWeaponStatsDataForTargeting, ItemObject.GetAirFrictionConstant(this.OriginalMissileItem.PrimaryWeapon.WeaponClass, this.OriginalMissileItem.PrimaryWeapon.WeaponFlags)) + base.GameEntity.GetGlobalFrame().rotation.GetEulerAngles().x.ToRadians();
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0006EF04 File Offset: 0x0006D104
		public override Vec3 GetEstimatedTargetMovementVector(Vec3 targetPosition, Vec3 targetVelocity)
		{
			Vec3 v = this.ShootingSpeed * this.ShootingDirection + this.GetGlobalVelocity();
			float f = v.Normalize();
			float num = 0f;
			float missileTravelTimeApproximation = this.GetMissileTravelTimeApproximation(base.MissileStartingGlobalPositionForSimulation, targetPosition, v * f, ItemObject.GetAirFrictionConstant(this.OriginalMissileItem.PrimaryWeapon.WeaponClass, this.OriginalMissileItem.PrimaryWeapon.WeaponFlags));
			Vec3 vec = targetPosition + targetVelocity * missileTravelTimeApproximation;
			int num2 = 0;
			while (MathF.Abs(missileTravelTimeApproximation - num) > 1E-05f && num2++ < 10)
			{
				num = missileTravelTimeApproximation;
				missileTravelTimeApproximation = this.GetMissileTravelTimeApproximation(base.MissileStartingGlobalPositionForSimulation, vec, v * f, ItemObject.GetAirFrictionConstant(this.OriginalMissileItem.PrimaryWeapon.WeaponClass, this.OriginalMissileItem.PrimaryWeapon.WeaponFlags));
				vec = targetPosition + targetVelocity * missileTravelTimeApproximation;
			}
			return vec - targetPosition;
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0006EFF8 File Offset: 0x0006D1F8
		private float GetMissileTravelTimeApproximation(Vec3 startingPos, Vec3 targetPos, Vec3 velocity, float airFriction)
		{
			Vec3 vec = startingPos;
			float num = 0f;
			do
			{
				vec += velocity * 0.02f;
				velocity += MBGlobals.GravitationalAcceleration * 0.02f;
				float num2 = velocity.Normalize();
				num2 -= airFriction * num2 * num2 * 0.02f;
				velocity *= num2;
				num += 0.02f;
			}
			while (vec.DistanceSquared(targetPos) >= 0.1f && (vec.DistanceSquared(startingPos) <= 100f || vec.z >= targetPos.z));
			return num;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0006F08C File Offset: 0x0006D28C
		protected override Mission.Missile ShootProjectileAux(ItemObject missileItem, bool randomizeMissileSpeed)
		{
			Vec3 direction;
			Mat3 orientation;
			float speed;
			float baseSpeed;
			base.SetupProjectileToShoot(randomizeMissileSpeed, out direction, out orientation, out speed, out baseSpeed);
			if (base.PlayerForceUse)
			{
				this.LastShooterAgent = Agent.Main;
			}
			MissionObject missionObjectToIgnore = base.GameEntity.Root.GetFirstScriptOfType<MissionObject>() ?? this;
			Mission mission = Mission.Current;
			Agent lastShooterAgent = this.LastShooterAgent;
			ItemModifier itemModifier = null;
			IAgentOriginBase origin = this.LastShooterAgent.Origin;
			Mission.Missile missile = mission.AddCustomMissile(lastShooterAgent, new MissionWeapon(missileItem, itemModifier, (origin != null) ? origin.Banner : null, 1), this.ProjectileEntityCurrentGlobalPosition, direction, orientation, baseSpeed, speed, false, missionObjectToIgnore, -1);
			this._navalShipsLogic.AddShipSiegeEngineMissile(missile);
			return missile;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0006F128 File Offset: 0x0006D328
		public override Vec3 GetGlobalVelocity()
		{
			return this._ship.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(base.MissileStartingGlobalPositionForSimulation);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0006F140 File Offset: 0x0006D340
		protected override bool CheckFriendlyFireForObjects(Vec3 globalTargetPosition)
		{
			if (base.CheckFriendlyFireForObjects(globalTargetPosition))
			{
				return true;
			}
			foreach (MissionShip missionShip in this._ship.ShipsLogic.AllShips)
			{
				if (missionShip != this._ship && missionShip.Team != null && this._ship.Team != null && missionShip.Team.TeamSide == this._ship.Team.TeamSide)
				{
					MatrixFrame globalFrame = missionShip.GameEntity.GetGlobalFrame();
					Vec3 max = missionShip.Physics.PhysicsBoundingBoxWithChildren.max;
					Vec3 min = missionShip.Physics.PhysicsBoundingBoxWithChildren.min;
					Vec3 center = missionShip.Physics.PhysicsBoundingBoxWithChildren.center;
					Vec2 asVec = globalFrame.TransformToParent(center).AsVec2;
					Vec2 vec = globalFrame.rotation.f.AsVec2.Normalized();
					Vec2 asVec2 = (max - min).AsVec2;
					Oriented2DArea oriented2DArea = new Oriented2DArea(ref asVec, ref vec, ref asVec2);
					LineSegment2D lineSegment2D = new LineSegment2D(globalTargetPosition.AsVec2, base.MissileStartingGlobalPositionForSimulation.AsVec2);
					if (oriented2DArea.Intersects(lineSegment2D, 1f))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0006F2C4 File Offset: 0x0006D4C4
		public override float ProcessTargetValue(float baseValue, TargetFlags flags)
		{
			if (flags.HasAnyFlag(TargetFlags.NotAThreat))
			{
				return -1000f;
			}
			if (flags.HasAnyFlag(TargetFlags.IsShip))
			{
				baseValue *= 2f;
			}
			if (flags.HasAnyFlag(TargetFlags.DebugThreat))
			{
				baseValue *= 10000f;
			}
			return baseValue;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0006F303 File Offset: 0x0006D503
		protected override void DetermineDefaultBattleSide()
		{
			this.DefaultSide = this._ship.BattleSide;
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0006F316 File Offset: 0x0006D516
		public override UsableMachineAIBase CreateAIBehaviorObject()
		{
			return new ShipBallistaAI(this);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0006F31E File Offset: 0x0006D51E
		protected override void GetSoundEventIndices()
		{
			this.MoveSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/ballista_naval/move");
			this.ReloadSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/ballista_naval/reload");
			this.FireSoundIndex = SoundEvent.GetEventIdFromString("event:/mission/ballista_naval/fire");
		}

		// Token: 0x040008E8 RID: 2280
		private MissionShip _ship;

		// Token: 0x040008E9 RID: 2281
		[EditableScriptComponentVariable(true, "")]
		private float _horizontalAimSensitivity = 0.5f;

		// Token: 0x040008EA RID: 2282
		[EditableScriptComponentVariable(true, "")]
		private float _verticalAimSensitivity = 0.5f;

		// Token: 0x040008EB RID: 2283
		private NavalShipsLogic _navalShipsLogic;
	}
}
