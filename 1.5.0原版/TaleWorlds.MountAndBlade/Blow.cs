using System;
using System.Runtime.InteropServices;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001E9 RID: 489
	[EngineStruct("Blow", false, null)]
	public struct Blow
	{
		// Token: 0x06001CBE RID: 7358 RVA: 0x000621CD File Offset: 0x000603CD
		public Blow(int ownerId)
		{
			this = default(Blow);
			this.OwnerId = ownerId;
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001CBF RID: 7359 RVA: 0x000621DD File Offset: 0x000603DD
		public bool IsMissile
		{
			get
			{
				return this.WeaponRecord.IsMissile;
			}
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x000621EA File Offset: 0x000603EA
		public bool IsBlowCrit(int maxHitPointsOfVictim)
		{
			return (float)this.InflictedDamage > (float)maxHitPointsOfVictim * 0.5f;
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x000621FD File Offset: 0x000603FD
		public bool IsBlowLow(int maxHitPointsOfVictim)
		{
			return (float)this.InflictedDamage <= (float)maxHitPointsOfVictim * 0.1f;
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00062213 File Offset: 0x00060413
		public bool IsHeadShot()
		{
			return this.VictimBodyPart == BoneBodyPartType.Head;
		}

		// Token: 0x040009A6 RID: 2470
		public BlowWeaponRecord WeaponRecord;

		// Token: 0x040009A7 RID: 2471
		public Vec3 GlobalPosition;

		// Token: 0x040009A8 RID: 2472
		public Vec3 Direction;

		// Token: 0x040009A9 RID: 2473
		public Vec3 SwingDirection;

		// Token: 0x040009AA RID: 2474
		public int InflictedDamage;

		// Token: 0x040009AB RID: 2475
		public int SelfInflictedDamage;

		// Token: 0x040009AC RID: 2476
		public float BaseMagnitude;

		// Token: 0x040009AD RID: 2477
		public float DefenderStunPeriod;

		// Token: 0x040009AE RID: 2478
		public float AttackerStunPeriod;

		// Token: 0x040009AF RID: 2479
		public float AbsorbedByArmor;

		// Token: 0x040009B0 RID: 2480
		public float MovementSpeedDamageModifier;

		// Token: 0x040009B1 RID: 2481
		public StrikeType StrikeType;

		// Token: 0x040009B2 RID: 2482
		public AgentAttackType AttackType;

		// Token: 0x040009B3 RID: 2483
		[CustomEngineStructMemberData("blow_flags")]
		public BlowFlags BlowFlag;

		// Token: 0x040009B4 RID: 2484
		public int OwnerId;

		// Token: 0x040009B5 RID: 2485
		public sbyte BoneIndex;

		// Token: 0x040009B6 RID: 2486
		public BoneBodyPartType VictimBodyPart;

		// Token: 0x040009B7 RID: 2487
		public DamageTypes DamageType;

		// Token: 0x040009B8 RID: 2488
		[MarshalAs(UnmanagedType.U1)]
		public bool NoIgnore;

		// Token: 0x040009B9 RID: 2489
		[MarshalAs(UnmanagedType.U1)]
		public bool DamageCalculated;

		// Token: 0x040009BA RID: 2490
		[MarshalAs(UnmanagedType.U1)]
		public bool IsFallDamage;

		// Token: 0x040009BB RID: 2491
		public float DamagedPercentage;
	}
}
