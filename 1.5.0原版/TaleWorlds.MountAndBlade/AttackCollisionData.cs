using System;
using System.Runtime.InteropServices;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000196 RID: 406
	[EngineStruct("Attack_collision_data", false, null)]
	public struct AttackCollisionData
	{
		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x00050338 File Offset: 0x0004E538
		public bool AttackBlockedWithShield
		{
			get
			{
				return this._attackBlockedWithShield;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x00050340 File Offset: 0x0004E540
		public bool CorrectSideShieldBlock
		{
			get
			{
				return this._correctSideShieldBlock;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x00050348 File Offset: 0x0004E548
		public bool IsAlternativeAttack
		{
			get
			{
				return this._isAlternativeAttack;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x00050350 File Offset: 0x0004E550
		public bool IsColliderAgent
		{
			get
			{
				return this._isColliderAgent;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x00050358 File Offset: 0x0004E558
		public bool CollidedWithShieldOnBack
		{
			get
			{
				return this._collidedWithShieldOnBack;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x00050360 File Offset: 0x0004E560
		public bool IsMissile
		{
			get
			{
				return this._isMissile;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x00050368 File Offset: 0x0004E568
		public bool MissileBlockedWithWeapon
		{
			get
			{
				return this._missileBlockedWithWeapon;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x00050370 File Offset: 0x0004E570
		public bool MissileHasPhysics
		{
			get
			{
				return this._missileHasPhysics;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x00050378 File Offset: 0x0004E578
		public bool EntityExists
		{
			get
			{
				return this._entityExists;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x00050380 File Offset: 0x0004E580
		public bool ThrustTipHit
		{
			get
			{
				return this._thrustTipHit;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001559 RID: 5465 RVA: 0x00050388 File Offset: 0x0004E588
		public bool MissileGoneUnderWater
		{
			get
			{
				return this._missileGoneUnderWater;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x00050390 File Offset: 0x0004E590
		public bool MissileGoneOutOfBorder
		{
			get
			{
				return this._missileGoneOutOfBorder;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x00050398 File Offset: 0x0004E598
		public bool CollidedWithLastBoneSegment
		{
			get
			{
				return this._collidedWithLastBoneSegment;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x000503A0 File Offset: 0x0004E5A0
		public bool IsHorseCharge
		{
			get
			{
				return this.ChargeVelocity > 0f;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x000503AF File Offset: 0x0004E5AF
		public bool IsFallDamage
		{
			get
			{
				return this.FallSpeed > 0f;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x000503BE File Offset: 0x0004E5BE
		public CombatCollisionResult CollisionResult
		{
			get
			{
				return (CombatCollisionResult)this._collisionResult;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x0600155F RID: 5471 RVA: 0x000503C6 File Offset: 0x0004E5C6
		public int AffectorWeaponSlotOrMissileIndex { get; }

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x000503CE File Offset: 0x0004E5CE
		public int StrikeType { get; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x000503D6 File Offset: 0x0004E5D6
		public int DamageType { get; }

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x000503DE File Offset: 0x0004E5DE
		// (set) Token: 0x06001563 RID: 5475 RVA: 0x000503E6 File Offset: 0x0004E5E6
		public sbyte CollisionBoneIndex { get; private set; }

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x000503EF File Offset: 0x0004E5EF
		public BoneBodyPartType VictimHitBodyPart { get; }

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x000503F7 File Offset: 0x0004E5F7
		// (set) Token: 0x06001566 RID: 5478 RVA: 0x000503FF File Offset: 0x0004E5FF
		public sbyte AttackBoneIndex { get; private set; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x00050408 File Offset: 0x0004E608
		public Agent.UsageDirection AttackDirection { get; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x00050410 File Offset: 0x0004E610
		// (set) Token: 0x06001569 RID: 5481 RVA: 0x00050418 File Offset: 0x0004E618
		public int PhysicsMaterialIndex { get; private set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x00050421 File Offset: 0x0004E621
		// (set) Token: 0x0600156B RID: 5483 RVA: 0x00050429 File Offset: 0x0004E629
		public CombatHitResultFlags CollisionHitResultFlags { get; private set; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x00050432 File Offset: 0x0004E632
		public float AttackProgress { get; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600156D RID: 5485 RVA: 0x0005043A File Offset: 0x0004E63A
		public float CollisionDistanceOnWeapon { get; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600156E RID: 5486 RVA: 0x00050442 File Offset: 0x0004E642
		// (set) Token: 0x0600156F RID: 5487 RVA: 0x0005044A File Offset: 0x0004E64A
		public float AttackerStunPeriod { get; set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x00050453 File Offset: 0x0004E653
		// (set) Token: 0x06001571 RID: 5489 RVA: 0x0005045B File Offset: 0x0004E65B
		public float DefenderStunPeriod { get; set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x00050464 File Offset: 0x0004E664
		public float MissileTotalDamage { get; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x0005046C File Offset: 0x0004E66C
		public float MissileStartingBaseSpeed { get; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x00050474 File Offset: 0x0004E674
		public float ChargeVelocity { get; }

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x0005047C File Offset: 0x0004E67C
		// (set) Token: 0x06001576 RID: 5494 RVA: 0x00050484 File Offset: 0x0004E684
		public float FallSpeed { get; private set; }

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x0005048D File Offset: 0x0004E68D
		public Vec3 WeaponRotUp { get; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x00050495 File Offset: 0x0004E695
		public Vec3 WeaponBlowDir
		{
			get
			{
				return this._weaponBlowDir;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0005049D File Offset: 0x0004E69D
		// (set) Token: 0x0600157A RID: 5498 RVA: 0x000504A5 File Offset: 0x0004E6A5
		public Vec3 CollisionGlobalPosition { get; private set; }

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x000504AE File Offset: 0x0004E6AE
		public Vec3 MissileVelocity { get; }

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x000504B6 File Offset: 0x0004E6B6
		public Vec3 MissileStartingPosition { get; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x000504BE File Offset: 0x0004E6BE
		public Vec3 VictimAgentCurVelocity { get; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x000504C6 File Offset: 0x0004E6C6
		public Vec3 CollisionGlobalNormal { get; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x000504CE File Offset: 0x0004E6CE
		public Vec3 LastBoneSegmentRotUp { get; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x000504D6 File Offset: 0x0004E6D6
		public Vec3 LastBoneSegmentSwingDir { get; }

		// Token: 0x06001581 RID: 5505 RVA: 0x000504DE File Offset: 0x0004E6DE
		public void SetCollisionBoneIndexForAreaDamage(sbyte boneIndex)
		{
			this.CollisionBoneIndex = boneIndex;
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x000504E7 File Offset: 0x0004E6E7
		public void UpdateCollisionPositionAndBoneForReflect(int inflictedDamage, Vec3 position, sbyte boneIndex)
		{
			this.InflictedDamage = inflictedDamage;
			this.CollisionGlobalPosition = position;
			this.AttackBoneIndex = boneIndex;
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x00050500 File Offset: 0x0004E700
		private AttackCollisionData(bool attackBlockedWithShield, bool correctSideShieldBlock, bool isAlternativeAttack, bool isColliderAgent, bool collidedWithShieldOnBack, bool isMissile, bool missileBlockedWithWeapon, bool missileHasPhysics, bool entityExists, bool thrustTipHit, bool missileGoneUnderWater, bool missileGoneOutOfBorder, bool collidedWithLastBoneSegment, CombatCollisionResult collisionResult, int affectorWeaponSlotOrMissileIndex, int StrikeType, int DamageType, sbyte CollisionBoneIndex, BoneBodyPartType VictimHitBodyPart, sbyte AttackBoneIndex, Agent.UsageDirection AttackDirection, int PhysicsMaterialIndex, CombatHitResultFlags CollisionHitResultFlags, float AttackProgress, float CollisionDistanceOnWeapon, float AttackerStunPeriod, float DefenderStunPeriod, float MissileTotalDamage, float MissileStartingBaseSpeed, float ChargeVelocity, float FallSpeed, Vec3 WeaponRotUp, Vec3 weaponBlowDir, Vec3 CollisionGlobalPosition, Vec3 MissileVelocity, Vec3 MissileStartingPosition, Vec3 VictimAgentCurVelocity, Vec3 GroundNormal, Vec3 LastBoneSegmentRotUp, Vec3 LastBoneSegmentSwingDir)
		{
			this._attackBlockedWithShield = attackBlockedWithShield;
			this._correctSideShieldBlock = correctSideShieldBlock;
			this._isAlternativeAttack = isAlternativeAttack;
			this._isColliderAgent = isColliderAgent;
			this._collidedWithShieldOnBack = collidedWithShieldOnBack;
			this._isMissile = isMissile;
			this._missileBlockedWithWeapon = missileBlockedWithWeapon;
			this._missileHasPhysics = missileHasPhysics;
			this._entityExists = entityExists;
			this._thrustTipHit = thrustTipHit;
			this._missileGoneUnderWater = missileGoneUnderWater;
			this._missileGoneOutOfBorder = missileGoneOutOfBorder;
			this._collidedWithLastBoneSegment = collidedWithLastBoneSegment;
			this._collisionResult = (int)collisionResult;
			this.AffectorWeaponSlotOrMissileIndex = affectorWeaponSlotOrMissileIndex;
			this.StrikeType = StrikeType;
			this.DamageType = DamageType;
			this.CollisionBoneIndex = CollisionBoneIndex;
			this.VictimHitBodyPart = VictimHitBodyPart;
			this.AttackBoneIndex = AttackBoneIndex;
			this.AttackDirection = AttackDirection;
			this.PhysicsMaterialIndex = PhysicsMaterialIndex;
			this.CollisionHitResultFlags = CollisionHitResultFlags;
			this.AttackProgress = AttackProgress;
			this.CollisionDistanceOnWeapon = CollisionDistanceOnWeapon;
			this.AttackerStunPeriod = AttackerStunPeriod;
			this.DefenderStunPeriod = DefenderStunPeriod;
			this.MissileTotalDamage = MissileTotalDamage;
			this.MissileStartingBaseSpeed = MissileStartingBaseSpeed;
			this.ChargeVelocity = ChargeVelocity;
			this.FallSpeed = FallSpeed;
			this.WeaponRotUp = WeaponRotUp;
			this._weaponBlowDir = weaponBlowDir;
			this.CollisionGlobalPosition = CollisionGlobalPosition;
			this.MissileVelocity = MissileVelocity;
			this.MissileStartingPosition = MissileStartingPosition;
			this.VictimAgentCurVelocity = VictimAgentCurVelocity;
			this.CollisionGlobalNormal = GroundNormal;
			this.LastBoneSegmentRotUp = LastBoneSegmentRotUp;
			this.LastBoneSegmentSwingDir = LastBoneSegmentSwingDir;
			this.BaseMagnitude = 0f;
			this.MovementSpeedDamageModifier = 0f;
			this.AbsorbedByArmor = 0;
			this.InflictedDamage = 0;
			this.SelfInflictedDamage = 0;
			this.IsShieldBroken = false;
			this.IsSneakAttack = false;
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x00050684 File Offset: 0x0004E884
		public static AttackCollisionData GetAttackCollisionDataForDebugPurpose(bool _attackBlockedWithShield, bool _correctSideShieldBlock, bool _isAlternativeAttack, bool _isColliderAgent, bool _collidedWithShieldOnBack, bool _isMissile, bool _isMissileBlockedWithWeapon, bool _missileHasPhysics, bool _entityExists, bool _thrustTipHit, bool _missileGoneUnderWater, bool _missileGoneOutOfBorder, CombatCollisionResult collisionResult, int affectorWeaponSlotOrMissileIndex, int StrikeType, int DamageType, sbyte CollisionBoneIndex, BoneBodyPartType VictimHitBodyPart, sbyte AttackBoneIndex, Agent.UsageDirection AttackDirection, int PhysicsMaterialIndex, CombatHitResultFlags CollisionHitResultFlags, float AttackProgress, float CollisionDistanceOnWeapon, float AttackerStunPeriod, float DefenderStunPeriod, float MissileTotalDamage, float MissileInitialSpeed, float ChargeVelocity, float FallSpeed, Vec3 WeaponRotUp, Vec3 _weaponBlowDir, Vec3 CollisionGlobalPosition, Vec3 MissileVelocity, Vec3 MissileStartingPosition, Vec3 VictimAgentCurVelocity, Vec3 GroundNormal)
		{
			return new AttackCollisionData(_attackBlockedWithShield, _correctSideShieldBlock, _isAlternativeAttack, _isColliderAgent, _collidedWithShieldOnBack, _isMissile, _isMissileBlockedWithWeapon, _missileHasPhysics, _entityExists, _thrustTipHit, _missileGoneUnderWater, _missileGoneOutOfBorder, false, collisionResult, affectorWeaponSlotOrMissileIndex, StrikeType, DamageType, CollisionBoneIndex, VictimHitBodyPart, AttackBoneIndex, AttackDirection, PhysicsMaterialIndex, CollisionHitResultFlags, AttackProgress, CollisionDistanceOnWeapon, AttackerStunPeriod, DefenderStunPeriod, MissileTotalDamage, MissileInitialSpeed, ChargeVelocity, FallSpeed, WeaponRotUp, _weaponBlowDir, CollisionGlobalPosition, MissileVelocity, MissileStartingPosition, VictimAgentCurVelocity, GroundNormal, Vec3.Zero, Vec3.Zero);
		}

		// Token: 0x0400062C RID: 1580
		[MarshalAs(UnmanagedType.U1)]
		private bool _attackBlockedWithShield;

		// Token: 0x0400062D RID: 1581
		[MarshalAs(UnmanagedType.U1)]
		private bool _correctSideShieldBlock;

		// Token: 0x0400062E RID: 1582
		[MarshalAs(UnmanagedType.U1)]
		private bool _isAlternativeAttack;

		// Token: 0x0400062F RID: 1583
		[MarshalAs(UnmanagedType.U1)]
		private bool _isColliderAgent;

		// Token: 0x04000630 RID: 1584
		[MarshalAs(UnmanagedType.U1)]
		private bool _collidedWithShieldOnBack;

		// Token: 0x04000631 RID: 1585
		[MarshalAs(UnmanagedType.U1)]
		private bool _isMissile;

		// Token: 0x04000632 RID: 1586
		[MarshalAs(UnmanagedType.U1)]
		private bool _missileBlockedWithWeapon;

		// Token: 0x04000633 RID: 1587
		[MarshalAs(UnmanagedType.U1)]
		private bool _missileHasPhysics;

		// Token: 0x04000634 RID: 1588
		[MarshalAs(UnmanagedType.U1)]
		private bool _entityExists;

		// Token: 0x04000635 RID: 1589
		[MarshalAs(UnmanagedType.U1)]
		private bool _thrustTipHit;

		// Token: 0x04000636 RID: 1590
		[MarshalAs(UnmanagedType.U1)]
		private bool _missileGoneUnderWater;

		// Token: 0x04000637 RID: 1591
		[MarshalAs(UnmanagedType.U1)]
		private bool _missileGoneOutOfBorder;

		// Token: 0x04000638 RID: 1592
		[MarshalAs(UnmanagedType.U1)]
		private bool _collidedWithLastBoneSegment;

		// Token: 0x04000639 RID: 1593
		private int _collisionResult;

		// Token: 0x0400064C RID: 1612
		private Vec3 _weaponBlowDir;

		// Token: 0x04000654 RID: 1620
		[CustomEngineStructMemberData(true)]
		public float BaseMagnitude;

		// Token: 0x04000655 RID: 1621
		[CustomEngineStructMemberData(true)]
		public float MovementSpeedDamageModifier;

		// Token: 0x04000656 RID: 1622
		[CustomEngineStructMemberData(true)]
		public int AbsorbedByArmor;

		// Token: 0x04000657 RID: 1623
		[CustomEngineStructMemberData(true)]
		public int InflictedDamage;

		// Token: 0x04000658 RID: 1624
		[CustomEngineStructMemberData(true)]
		public int SelfInflictedDamage;

		// Token: 0x04000659 RID: 1625
		[CustomEngineStructMemberData(true)]
		[MarshalAs(UnmanagedType.U1)]
		public bool IsShieldBroken;

		// Token: 0x0400065A RID: 1626
		[CustomEngineStructMemberData(true)]
		[MarshalAs(UnmanagedType.U1)]
		public bool IsSneakAttack;
	}
}
