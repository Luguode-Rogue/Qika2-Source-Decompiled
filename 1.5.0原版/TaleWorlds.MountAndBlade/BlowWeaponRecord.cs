using System;
using System.Runtime.InteropServices;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001EB RID: 491
	[EngineStruct("Blow_weapon_record", false, null)]
	public struct BlowWeaponRecord
	{
		// Token: 0x06001CC3 RID: 7363 RVA: 0x00062220 File Offset: 0x00060420
		public void FillAsMeleeBlow(ItemObject item, WeaponComponentData weaponComponentData, int affectorWeaponSlot, sbyte weaponAttachBoneIndex)
		{
			this._isMissile = false;
			if (weaponComponentData != null)
			{
				this.ItemFlags = item.ItemFlags;
				this.WeaponFlags = weaponComponentData.WeaponFlags;
				this.WeaponClass = weaponComponentData.WeaponClass;
				this.BoneNoToAttach = weaponAttachBoneIndex;
				this.AffectorWeaponSlotOrMissileIndex = affectorWeaponSlot;
				this.Weight = item.Weight;
				this._isMaterialMetal = weaponComponentData.PhysicsMaterial.Contains("metal");
				return;
			}
			this._isMaterialMetal = false;
			this.AffectorWeaponSlotOrMissileIndex = -1;
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x0006229C File Offset: 0x0006049C
		public void FillAsMissileBlow(ItemObject item, WeaponComponentData weaponComponentData, int missileIndex, sbyte weaponAttachBoneIndex, Vec3 startingPosition, Vec3 currentPosition, Vec3 velocity)
		{
			this._isMissile = true;
			this.StartingPosition = startingPosition;
			this.CurrentPosition = currentPosition;
			this.Velocity = velocity;
			this.ItemFlags = item.ItemFlags;
			this.WeaponFlags = weaponComponentData.WeaponFlags;
			this.WeaponClass = weaponComponentData.WeaponClass;
			this.BoneNoToAttach = weaponAttachBoneIndex;
			this.AffectorWeaponSlotOrMissileIndex = missileIndex;
			this.Weight = item.Weight;
			this._isMaterialMetal = weaponComponentData.PhysicsMaterial.Contains("metal");
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x0006231D File Offset: 0x0006051D
		public bool HasWeapon()
		{
			return this.AffectorWeaponSlotOrMissileIndex >= 0;
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001CC6 RID: 7366 RVA: 0x0006232B File Offset: 0x0006052B
		public bool IsMissile
		{
			get
			{
				return this._isMissile;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x00062333 File Offset: 0x00060533
		public bool IsShield
		{
			get
			{
				return !this.WeaponFlags.HasAnyFlag(WeaponFlags.WeaponMask) && this.WeaponFlags.HasAllFlags(WeaponFlags.HasHitPoints | WeaponFlags.CanBlockRanged);
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x00062357 File Offset: 0x00060557
		public bool IsRanged
		{
			get
			{
				return this.WeaponFlags.HasAnyFlag(WeaponFlags.RangedWeapon);
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x00062366 File Offset: 0x00060566
		public bool IsAmmo
		{
			get
			{
				return !this.WeaponFlags.HasAnyFlag(WeaponFlags.WeaponMask) && this.WeaponFlags.HasAnyFlag(WeaponFlags.Consumable);
			}
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x0006238C File Offset: 0x0006058C
		public int GetHitSound(bool isOwnerHumanoid, bool isCriticalBlow, bool isLowBlow, bool isNonTipThrust, AgentAttackType attackType, DamageTypes damageType)
		{
			int result;
			if (this.HasWeapon())
			{
				if (this.IsRanged || this.IsAmmo)
				{
					switch (this.WeaponClass)
					{
					case WeaponClass.Sling:
					case WeaponClass.Stone:
					case WeaponClass.BallistaStone:
						if (isCriticalBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatThrowingStoneHigh;
						}
						if (isLowBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatThrowingStoneLow;
						}
						return CombatSoundContainer.SoundCodeMissionCombatThrowingStoneMed;
					case WeaponClass.Boulder:
					case WeaponClass.BallistaBoulder:
						if (isCriticalBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatBoulderHigh;
						}
						if (isLowBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatBoulderLow;
						}
						return CombatSoundContainer.SoundCodeMissionCombatBoulderMed;
					case WeaponClass.ThrowingAxe:
						if (isCriticalBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatThrowingAxeHigh;
						}
						if (isLowBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatThrowingAxeLow;
						}
						return CombatSoundContainer.SoundCodeMissionCombatThrowingAxeMed;
					case WeaponClass.ThrowingKnife:
						if (isCriticalBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatThrowingDaggerHigh;
						}
						if (isLowBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatThrowingDaggerLow;
						}
						return CombatSoundContainer.SoundCodeMissionCombatThrowingDaggerMed;
					case WeaponClass.Javelin:
						if (isCriticalBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatMissileHigh;
						}
						if (isLowBlow)
						{
							return CombatSoundContainer.SoundCodeMissionCombatMissileLow;
						}
						return CombatSoundContainer.SoundCodeMissionCombatMissileMed;
					}
					if (isCriticalBlow)
					{
						result = CombatSoundContainer.SoundCodeMissionCombatMissileHigh;
					}
					else if (isLowBlow)
					{
						result = CombatSoundContainer.SoundCodeMissionCombatMissileLow;
					}
					else
					{
						result = CombatSoundContainer.SoundCodeMissionCombatMissileMed;
					}
				}
				else if (this.IsShield)
				{
					if (this._isMaterialMetal)
					{
						result = CombatSoundContainer.SoundCodeMissionCombatMetalShieldBash;
					}
					else
					{
						result = CombatSoundContainer.SoundCodeMissionCombatWoodShieldBash;
					}
				}
				else if (attackType == AgentAttackType.Bash)
				{
					result = CombatSoundContainer.SoundCodeMissionCombatBluntLow;
				}
				else
				{
					if (isNonTipThrust)
					{
						damageType = DamageTypes.Blunt;
					}
					switch (damageType)
					{
					case DamageTypes.Cut:
						if (isCriticalBlow)
						{
							result = CombatSoundContainer.SoundCodeMissionCombatCutHigh;
						}
						else if (isLowBlow)
						{
							result = CombatSoundContainer.SoundCodeMissionCombatCutLow;
						}
						else
						{
							result = CombatSoundContainer.SoundCodeMissionCombatCutMed;
						}
						break;
					case DamageTypes.Pierce:
						if (isCriticalBlow)
						{
							result = CombatSoundContainer.SoundCodeMissionCombatPierceHigh;
						}
						else if (isLowBlow)
						{
							result = CombatSoundContainer.SoundCodeMissionCombatPierceLow;
						}
						else
						{
							result = CombatSoundContainer.SoundCodeMissionCombatPierceMed;
						}
						break;
					case DamageTypes.Blunt:
						if (isCriticalBlow)
						{
							result = CombatSoundContainer.SoundCodeMissionCombatBluntHigh;
						}
						else if (isLowBlow)
						{
							result = CombatSoundContainer.SoundCodeMissionCombatBluntLow;
						}
						else
						{
							result = CombatSoundContainer.SoundCodeMissionCombatBluntMed;
						}
						break;
					default:
						result = CombatSoundContainer.SoundCodeMissionCombatBluntMed;
						Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\BlowWeaponRecord.cs", "GetHitSound", 250);
						break;
					}
				}
			}
			else if (!isOwnerHumanoid)
			{
				result = CombatSoundContainer.SoundCodeMissionCombatChargeDamage;
			}
			else if (attackType == AgentAttackType.Kick)
			{
				result = CombatSoundContainer.SoundCodeMissionCombatKick;
			}
			else if (isCriticalBlow)
			{
				result = CombatSoundContainer.SoundCodeMissionCombatPunchHigh;
			}
			else if (isLowBlow)
			{
				result = CombatSoundContainer.SoundCodeMissionCombatPunchLow;
			}
			else
			{
				result = CombatSoundContainer.SoundCodeMissionCombatPunchMed;
			}
			return result;
		}

		// Token: 0x040009C6 RID: 2502
		public Vec3 StartingPosition;

		// Token: 0x040009C7 RID: 2503
		public Vec3 CurrentPosition;

		// Token: 0x040009C8 RID: 2504
		public Vec3 Velocity;

		// Token: 0x040009C9 RID: 2505
		public ItemFlags ItemFlags;

		// Token: 0x040009CA RID: 2506
		public WeaponFlags WeaponFlags;

		// Token: 0x040009CB RID: 2507
		public WeaponClass WeaponClass;

		// Token: 0x040009CC RID: 2508
		public sbyte BoneNoToAttach;

		// Token: 0x040009CD RID: 2509
		public int AffectorWeaponSlotOrMissileIndex;

		// Token: 0x040009CE RID: 2510
		public float Weight;

		// Token: 0x040009CF RID: 2511
		[CustomEngineStructMemberData(true)]
		[MarshalAs(UnmanagedType.U1)]
		private bool _isMissile;

		// Token: 0x040009D0 RID: 2512
		[MarshalAs(UnmanagedType.U1)]
		private bool _isMaterialMetal;
	}
}
