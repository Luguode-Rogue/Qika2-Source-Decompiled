using System;
using System.Runtime.InteropServices;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000252 RID: 594
	[EngineStruct("Killing_blow", false, null)]
	public struct KillingBlow
	{
		// Token: 0x06002205 RID: 8709 RVA: 0x00077AD0 File Offset: 0x00075CD0
		public KillingBlow(Blow b, Vec3 ragdollImpulsePoint, Vec3 ragdollImpulseAmount, int deathAction, int weaponItemKind, Agent.KillInfo overrideKillInfo = Agent.KillInfo.Invalid)
		{
			this.RagdollImpulseLocalPoint = ragdollImpulsePoint;
			this.RagdollImpulseAmount = ragdollImpulseAmount;
			this.DeathAction = deathAction;
			this.OverrideKillInfo = overrideKillInfo;
			this.DamageType = b.DamageType;
			this.AttackType = b.AttackType;
			this.OwnerId = b.OwnerId;
			this.VictimBodyPart = b.VictimBodyPart;
			this.WeaponClass = (int)b.WeaponRecord.WeaponClass;
			this.BlowPosition = b.GlobalPosition;
			this.WeaponRecordWeaponFlags = b.WeaponRecord.WeaponFlags;
			this.WeaponItemKind = weaponItemKind;
			this.InflictedDamage = b.InflictedDamage;
			this.IsMissile = b.IsMissile;
			this.IsValid = true;
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x00077B81 File Offset: 0x00075D81
		public bool IsHeadShot()
		{
			return this.VictimBodyPart == BoneBodyPartType.Head;
		}

		// Token: 0x04000D12 RID: 3346
		public Vec3 RagdollImpulseLocalPoint;

		// Token: 0x04000D13 RID: 3347
		public Vec3 RagdollImpulseAmount;

		// Token: 0x04000D14 RID: 3348
		public int DeathAction;

		// Token: 0x04000D15 RID: 3349
		public DamageTypes DamageType;

		// Token: 0x04000D16 RID: 3350
		public AgentAttackType AttackType;

		// Token: 0x04000D17 RID: 3351
		public int OwnerId;

		// Token: 0x04000D18 RID: 3352
		public BoneBodyPartType VictimBodyPart;

		// Token: 0x04000D19 RID: 3353
		public int WeaponClass;

		// Token: 0x04000D1A RID: 3354
		public Agent.KillInfo OverrideKillInfo;

		// Token: 0x04000D1B RID: 3355
		public Vec3 BlowPosition;

		// Token: 0x04000D1C RID: 3356
		public WeaponFlags WeaponRecordWeaponFlags;

		// Token: 0x04000D1D RID: 3357
		public int WeaponItemKind;

		// Token: 0x04000D1E RID: 3358
		public int InflictedDamage;

		// Token: 0x04000D1F RID: 3359
		[MarshalAs(UnmanagedType.U1)]
		public bool IsMissile;

		// Token: 0x04000D20 RID: 3360
		[MarshalAs(UnmanagedType.U1)]
		public bool IsValid;
	}
}
