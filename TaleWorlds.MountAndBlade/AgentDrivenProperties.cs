using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000100 RID: 256
	public class AgentDrivenProperties
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00017245 File Offset: 0x00015445
		internal float[] Values
		{
			get
			{
				return this._statValues;
			}
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0001724D File Offset: 0x0001544D
		public AgentDrivenProperties()
		{
			this._statValues = new float[98];
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00017262 File Offset: 0x00015462
		public float GetStat(DrivenProperty propertyEnum)
		{
			return this._statValues[(int)propertyEnum];
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0001726C File Offset: 0x0001546C
		public void SetStat(DrivenProperty propertyEnum, float value)
		{
			this._statValues[(int)propertyEnum] = value;
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00017277 File Offset: 0x00015477
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x00017281 File Offset: 0x00015481
		public float SwingSpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.SwingSpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.SwingSpeedMultiplier, value);
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0001728C File Offset: 0x0001548C
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x00017296 File Offset: 0x00015496
		public float ThrustOrRangedReadySpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.ThrustOrRangedReadySpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.ThrustOrRangedReadySpeedMultiplier, value);
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x000172A1 File Offset: 0x000154A1
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x000172AB File Offset: 0x000154AB
		public float HandlingMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.HandlingMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.HandlingMultiplier, value);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x000172B6 File Offset: 0x000154B6
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x000172C0 File Offset: 0x000154C0
		public float ReloadSpeed
		{
			get
			{
				return this.GetStat(DrivenProperty.ReloadSpeed);
			}
			set
			{
				this.SetStat(DrivenProperty.ReloadSpeed, value);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x000172CB File Offset: 0x000154CB
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x000172D5 File Offset: 0x000154D5
		public float MissileSpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.MissileSpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.MissileSpeedMultiplier, value);
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x000172E0 File Offset: 0x000154E0
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x000172EA File Offset: 0x000154EA
		public float WeaponInaccuracy
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponInaccuracy);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponInaccuracy, value);
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x000172F5 File Offset: 0x000154F5
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x000172FF File Offset: 0x000154FF
		public float WeaponMaxMovementAccuracyPenalty
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponWorstMobileAccuracyPenalty);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponWorstMobileAccuracyPenalty, value);
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x0001730A File Offset: 0x0001550A
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x00017314 File Offset: 0x00015514
		public float WeaponMaxUnsteadyAccuracyPenalty
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponWorstUnsteadyAccuracyPenalty);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponWorstUnsteadyAccuracyPenalty, value);
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x0001731F File Offset: 0x0001551F
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x00017329 File Offset: 0x00015529
		public float WeaponBestAccuracyWaitTime
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponBestAccuracyWaitTime);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponBestAccuracyWaitTime, value);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00017334 File Offset: 0x00015534
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x0001733E File Offset: 0x0001553E
		public float WeaponUnsteadyBeginTime
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponUnsteadyBeginTime);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponUnsteadyBeginTime, value);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00017349 File Offset: 0x00015549
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x00017353 File Offset: 0x00015553
		public float WeaponUnsteadyEndTime
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponUnsteadyEndTime);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponUnsteadyEndTime, value);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x0001735E File Offset: 0x0001555E
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x00017368 File Offset: 0x00015568
		public float WeaponRotationalAccuracyPenaltyInRadians
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponRotationalAccuracyPenaltyInRadians);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponRotationalAccuracyPenaltyInRadians, value);
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00017373 File Offset: 0x00015573
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x0001737D File Offset: 0x0001557D
		public float WeaponExternalAccelerationAccuracyPenalty
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponExternalAccelerationAccuracyPenalty);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponExternalAccelerationAccuracyPenalty, value);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00017388 File Offset: 0x00015588
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x00017392 File Offset: 0x00015592
		public float ArmorEncumbrance
		{
			get
			{
				return this.GetStat(DrivenProperty.ArmorEncumbrance);
			}
			set
			{
				this.SetStat(DrivenProperty.ArmorEncumbrance, value);
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0001739D File Offset: 0x0001559D
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x000173A7 File Offset: 0x000155A7
		public float DamageMultiplierBonus
		{
			get
			{
				return this.GetStat(DrivenProperty.DamageMultiplierBonus);
			}
			set
			{
				this.SetStat(DrivenProperty.DamageMultiplierBonus, value);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x000173B2 File Offset: 0x000155B2
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x000173BC File Offset: 0x000155BC
		public float ThrowingWeaponDamageMultiplierBonus
		{
			get
			{
				return this.GetStat(DrivenProperty.ThrowingWeaponDamageMultiplierBonus);
			}
			set
			{
				this.SetStat(DrivenProperty.ThrowingWeaponDamageMultiplierBonus, value);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x000173C7 File Offset: 0x000155C7
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x000173D1 File Offset: 0x000155D1
		public float MeleeWeaponDamageMultiplierBonus
		{
			get
			{
				return this.GetStat(DrivenProperty.MeleeWeaponDamageMultiplierBonus);
			}
			set
			{
				this.SetStat(DrivenProperty.MeleeWeaponDamageMultiplierBonus, value);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x000173DC File Offset: 0x000155DC
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x000173E6 File Offset: 0x000155E6
		public float ArmorPenetrationMultiplierCrossbow
		{
			get
			{
				return this.GetStat(DrivenProperty.ArmorPenetrationMultiplierCrossbow);
			}
			set
			{
				this.SetStat(DrivenProperty.ArmorPenetrationMultiplierCrossbow, value);
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x000173F1 File Offset: 0x000155F1
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x000173FB File Offset: 0x000155FB
		public float ArmorPenetrationMultiplierBow
		{
			get
			{
				return this.GetStat(DrivenProperty.ArmorPenetrationMultiplierBow);
			}
			set
			{
				this.SetStat(DrivenProperty.ArmorPenetrationMultiplierBow, value);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00017406 File Offset: 0x00015606
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x00017410 File Offset: 0x00015610
		public float WeaponsEncumbrance
		{
			get
			{
				return this.GetStat(DrivenProperty.WeaponsEncumbrance);
			}
			set
			{
				this.SetStat(DrivenProperty.WeaponsEncumbrance, value);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0001741B File Offset: 0x0001561B
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x00017425 File Offset: 0x00015625
		public float ArmorHead
		{
			get
			{
				return this.GetStat(DrivenProperty.ArmorHead);
			}
			set
			{
				this.SetStat(DrivenProperty.ArmorHead, value);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00017430 File Offset: 0x00015630
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x0001743A File Offset: 0x0001563A
		public float ArmorTorso
		{
			get
			{
				return this.GetStat(DrivenProperty.ArmorTorso);
			}
			set
			{
				this.SetStat(DrivenProperty.ArmorTorso, value);
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x00017445 File Offset: 0x00015645
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x0001744F File Offset: 0x0001564F
		public float ArmorLegs
		{
			get
			{
				return this.GetStat(DrivenProperty.ArmorLegs);
			}
			set
			{
				this.SetStat(DrivenProperty.ArmorLegs, value);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0001745A File Offset: 0x0001565A
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00017464 File Offset: 0x00015664
		public float ArmorArms
		{
			get
			{
				return this.GetStat(DrivenProperty.ArmorArms);
			}
			set
			{
				this.SetStat(DrivenProperty.ArmorArms, value);
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0001746F File Offset: 0x0001566F
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00017479 File Offset: 0x00015679
		public float AttributeRiding
		{
			get
			{
				return this.GetStat(DrivenProperty.AttributeRiding);
			}
			set
			{
				this.SetStat(DrivenProperty.AttributeRiding, value);
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x00017484 File Offset: 0x00015684
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0001748E File Offset: 0x0001568E
		public float AttributeShield
		{
			get
			{
				return this.GetStat(DrivenProperty.AttributeShield);
			}
			set
			{
				this.SetStat(DrivenProperty.AttributeShield, value);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00017499 File Offset: 0x00015699
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x000174A3 File Offset: 0x000156A3
		public float AttributeShieldMissileCollisionBodySizeAdder
		{
			get
			{
				return this.GetStat(DrivenProperty.AttributeShieldMissileCollisionBodySizeAdder);
			}
			set
			{
				this.SetStat(DrivenProperty.AttributeShieldMissileCollisionBodySizeAdder, value);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x000174AE File Offset: 0x000156AE
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x000174B8 File Offset: 0x000156B8
		public float ShieldBashStunDurationMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.ShieldBashStunDurationMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.ShieldBashStunDurationMultiplier, value);
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x000174C3 File Offset: 0x000156C3
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x000174CD File Offset: 0x000156CD
		public float KickStunDurationMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.KickStunDurationMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.KickStunDurationMultiplier, value);
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x000174D8 File Offset: 0x000156D8
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x000174E2 File Offset: 0x000156E2
		public float ReloadMovementPenaltyFactor
		{
			get
			{
				return this.GetStat(DrivenProperty.ReloadMovementPenaltyFactor);
			}
			set
			{
				this.SetStat(DrivenProperty.ReloadMovementPenaltyFactor, value);
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x000174ED File Offset: 0x000156ED
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x000174F7 File Offset: 0x000156F7
		public float TopSpeedReachDuration
		{
			get
			{
				return this.GetStat(DrivenProperty.TopSpeedReachDuration);
			}
			set
			{
				this.SetStat(DrivenProperty.TopSpeedReachDuration, value);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00017502 File Offset: 0x00015702
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x0001750C File Offset: 0x0001570C
		public float MaxSpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.MaxSpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.MaxSpeedMultiplier, value);
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00017517 File Offset: 0x00015717
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x00017521 File Offset: 0x00015721
		public float CombatMaxSpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.CombatMaxSpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.CombatMaxSpeedMultiplier, value);
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x0001752C File Offset: 0x0001572C
		// (set) Token: 0x06000C90 RID: 3216 RVA: 0x00017536 File Offset: 0x00015736
		public float CrouchedSpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.CrouchedSpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.CrouchedSpeedMultiplier, value);
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00017541 File Offset: 0x00015741
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x0001754B File Offset: 0x0001574B
		public float AttributeHorseArchery
		{
			get
			{
				return this.GetStat(DrivenProperty.AttributeHorseArchery);
			}
			set
			{
				this.SetStat(DrivenProperty.AttributeHorseArchery, value);
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x00017556 File Offset: 0x00015756
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x00017560 File Offset: 0x00015760
		public float AttributeCourage
		{
			get
			{
				return this.GetStat(DrivenProperty.AttributeCourage);
			}
			set
			{
				this.SetStat(DrivenProperty.AttributeCourage, value);
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0001756B File Offset: 0x0001576B
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x00017575 File Offset: 0x00015775
		public float MountManeuver
		{
			get
			{
				return this.GetStat(DrivenProperty.MountManeuver);
			}
			set
			{
				this.SetStat(DrivenProperty.MountManeuver, value);
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x00017580 File Offset: 0x00015780
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x0001758A File Offset: 0x0001578A
		public float MountSpeed
		{
			get
			{
				return this.GetStat(DrivenProperty.MountSpeed);
			}
			set
			{
				this.SetStat(DrivenProperty.MountSpeed, value);
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x00017595 File Offset: 0x00015795
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x0001759F File Offset: 0x0001579F
		public float MountDashAccelerationMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.MountDashAccelerationMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.MountDashAccelerationMultiplier, value);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x000175AA File Offset: 0x000157AA
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x000175B4 File Offset: 0x000157B4
		public float MountChargeDamage
		{
			get
			{
				return this.GetStat(DrivenProperty.MountChargeDamage);
			}
			set
			{
				this.SetStat(DrivenProperty.MountChargeDamage, value);
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x000175BF File Offset: 0x000157BF
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x000175C9 File Offset: 0x000157C9
		public float MountDifficulty
		{
			get
			{
				return this.GetStat(DrivenProperty.MountDifficulty);
			}
			set
			{
				this.SetStat(DrivenProperty.MountDifficulty, value);
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x000175D4 File Offset: 0x000157D4
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x000175DE File Offset: 0x000157DE
		public float BipedalRangedReadySpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.BipedalRangedReadySpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.BipedalRangedReadySpeedMultiplier, value);
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x000175E9 File Offset: 0x000157E9
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x000175F3 File Offset: 0x000157F3
		public float BipedalRangedReloadSpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.BipedalRangedReloadSpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.BipedalRangedReloadSpeedMultiplier, value);
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x000175FE File Offset: 0x000157FE
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x00017608 File Offset: 0x00015808
		public float AiShooterErrorWoRangeUpdate
		{
			get
			{
				return this.GetStat(DrivenProperty.AiShooterErrorWoRangeUpdate);
			}
			set
			{
				this.SetStat(DrivenProperty.AiShooterErrorWoRangeUpdate, value);
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00017613 File Offset: 0x00015813
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x0001761C File Offset: 0x0001581C
		public float AiRangedHorsebackMissileRange
		{
			get
			{
				return this.GetStat(DrivenProperty.AiRangedHorsebackMissileRange);
			}
			set
			{
				this.SetStat(DrivenProperty.AiRangedHorsebackMissileRange, value);
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00017626 File Offset: 0x00015826
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x0001762F File Offset: 0x0001582F
		public float AiFacingMissileWatch
		{
			get
			{
				return this.GetStat(DrivenProperty.AiFacingMissileWatch);
			}
			set
			{
				this.SetStat(DrivenProperty.AiFacingMissileWatch, value);
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x00017639 File Offset: 0x00015839
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x00017642 File Offset: 0x00015842
		public float AiFlyingMissileCheckRadius
		{
			get
			{
				return this.GetStat(DrivenProperty.AiFlyingMissileCheckRadius);
			}
			set
			{
				this.SetStat(DrivenProperty.AiFlyingMissileCheckRadius, value);
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0001764C File Offset: 0x0001584C
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x00017655 File Offset: 0x00015855
		public float AiShootFreq
		{
			get
			{
				return this.GetStat(DrivenProperty.AiShootFreq);
			}
			set
			{
				this.SetStat(DrivenProperty.AiShootFreq, value);
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0001765F File Offset: 0x0001585F
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x00017668 File Offset: 0x00015868
		public float AiWaitBeforeShootFactor
		{
			get
			{
				return this.GetStat(DrivenProperty.AiWaitBeforeShootFactor);
			}
			set
			{
				this.SetStat(DrivenProperty.AiWaitBeforeShootFactor, value);
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x00017672 File Offset: 0x00015872
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x0001767B File Offset: 0x0001587B
		public float AIBlockOnDecideAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AIBlockOnDecideAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AIBlockOnDecideAbility, value);
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00017685 File Offset: 0x00015885
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x0001768E File Offset: 0x0001588E
		public float AIParryOnDecideAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AIParryOnDecideAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AIParryOnDecideAbility, value);
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x00017698 File Offset: 0x00015898
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x000176A1 File Offset: 0x000158A1
		public float AiTryChamberAttackOnDecide
		{
			get
			{
				return this.GetStat(DrivenProperty.AiTryChamberAttackOnDecide);
			}
			set
			{
				this.SetStat(DrivenProperty.AiTryChamberAttackOnDecide, value);
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x000176AB File Offset: 0x000158AB
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x000176B4 File Offset: 0x000158B4
		public float AIAttackOnParryChance
		{
			get
			{
				return this.GetStat(DrivenProperty.AIAttackOnParryChance);
			}
			set
			{
				this.SetStat(DrivenProperty.AIAttackOnParryChance, value);
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x000176BE File Offset: 0x000158BE
		// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x000176C8 File Offset: 0x000158C8
		public float AiAttackOnParryTiming
		{
			get
			{
				return this.GetStat(DrivenProperty.AiAttackOnParryTiming);
			}
			set
			{
				this.SetStat(DrivenProperty.AiAttackOnParryTiming, value);
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x000176D3 File Offset: 0x000158D3
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x000176DD File Offset: 0x000158DD
		public float AIDecideOnAttackChance
		{
			get
			{
				return this.GetStat(DrivenProperty.AIDecideOnAttackChance);
			}
			set
			{
				this.SetStat(DrivenProperty.AIDecideOnAttackChance, value);
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x000176E8 File Offset: 0x000158E8
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x000176F2 File Offset: 0x000158F2
		public float AIParryOnAttackAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AIParryOnAttackAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AIParryOnAttackAbility, value);
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x000176FD File Offset: 0x000158FD
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x00017707 File Offset: 0x00015907
		public float AiKick
		{
			get
			{
				return this.GetStat(DrivenProperty.AiKick);
			}
			set
			{
				this.SetStat(DrivenProperty.AiKick, value);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00017712 File Offset: 0x00015912
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x0001771C File Offset: 0x0001591C
		public float AiAttackCalculationMaxTimeFactor
		{
			get
			{
				return this.GetStat(DrivenProperty.AiAttackCalculationMaxTimeFactor);
			}
			set
			{
				this.SetStat(DrivenProperty.AiAttackCalculationMaxTimeFactor, value);
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x00017727 File Offset: 0x00015927
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x00017731 File Offset: 0x00015931
		public float AiDecideOnAttackWhenReceiveHitTiming
		{
			get
			{
				return this.GetStat(DrivenProperty.AiDecideOnAttackWhenReceiveHitTiming);
			}
			set
			{
				this.SetStat(DrivenProperty.AiDecideOnAttackWhenReceiveHitTiming, value);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0001773C File Offset: 0x0001593C
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x00017746 File Offset: 0x00015946
		public float AiDecideOnAttackContinueAction
		{
			get
			{
				return this.GetStat(DrivenProperty.AiDecideOnAttackContinueAction);
			}
			set
			{
				this.SetStat(DrivenProperty.AiDecideOnAttackContinueAction, value);
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00017751 File Offset: 0x00015951
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x0001775B File Offset: 0x0001595B
		public float AiDecideOnAttackingContinue
		{
			get
			{
				return this.GetStat(DrivenProperty.AiDecideOnAttackingContinue);
			}
			set
			{
				this.SetStat(DrivenProperty.AiDecideOnAttackingContinue, value);
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00017766 File Offset: 0x00015966
		// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x00017770 File Offset: 0x00015970
		public float AIParryOnAttackingContinueAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AIParryOnAttackingContinueAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AIParryOnAttackingContinueAbility, value);
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x0001777B File Offset: 0x0001597B
		// (set) Token: 0x06000CCA RID: 3274 RVA: 0x00017785 File Offset: 0x00015985
		public float AIDecideOnRealizeEnemyBlockingAttackAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AIDecideOnRealizeEnemyBlockingAttackAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AIDecideOnRealizeEnemyBlockingAttackAbility, value);
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x00017790 File Offset: 0x00015990
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x0001779A File Offset: 0x0001599A
		public float AIRealizeBlockingFromIncorrectSideAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AIRealizeBlockingFromIncorrectSideAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AIRealizeBlockingFromIncorrectSideAbility, value);
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x000177A5 File Offset: 0x000159A5
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x000177AF File Offset: 0x000159AF
		public float AiAttackingShieldDefenseChance
		{
			get
			{
				return this.GetStat(DrivenProperty.AiAttackingShieldDefenseChance);
			}
			set
			{
				this.SetStat(DrivenProperty.AiAttackingShieldDefenseChance, value);
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x000177BA File Offset: 0x000159BA
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x000177C4 File Offset: 0x000159C4
		public float AiAttackingShieldDefenseTimer
		{
			get
			{
				return this.GetStat(DrivenProperty.AiAttackingShieldDefenseTimer);
			}
			set
			{
				this.SetStat(DrivenProperty.AiAttackingShieldDefenseTimer, value);
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x000177CF File Offset: 0x000159CF
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x000177D9 File Offset: 0x000159D9
		public float AiCheckApplyMovementInterval
		{
			get
			{
				return this.GetStat(DrivenProperty.AiCheckApplyMovementInterval);
			}
			set
			{
				this.SetStat(DrivenProperty.AiCheckApplyMovementInterval, value);
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x000177E4 File Offset: 0x000159E4
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x000177EE File Offset: 0x000159EE
		public float AiCheckCalculateMovementInterval
		{
			get
			{
				return this.GetStat(DrivenProperty.AiCheckCalculateMovementInterval);
			}
			set
			{
				this.SetStat(DrivenProperty.AiCheckCalculateMovementInterval, value);
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x000177F9 File Offset: 0x000159F9
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x00017803 File Offset: 0x00015A03
		public float AiCheckDecideSimpleBehaviorInterval
		{
			get
			{
				return this.GetStat(DrivenProperty.AiCheckDecideSimpleBehaviorInterval);
			}
			set
			{
				this.SetStat(DrivenProperty.AiCheckDecideSimpleBehaviorInterval, value);
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x0001780E File Offset: 0x00015A0E
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x00017818 File Offset: 0x00015A18
		public float AiCheckDoSimpleBehaviorInterval
		{
			get
			{
				return this.GetStat(DrivenProperty.AiCheckDoSimpleBehaviorInterval);
			}
			set
			{
				this.SetStat(DrivenProperty.AiCheckDoSimpleBehaviorInterval, value);
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00017823 File Offset: 0x00015A23
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x0001782D File Offset: 0x00015A2D
		public float AiMovementDelayFactor
		{
			get
			{
				return this.GetStat(DrivenProperty.AiMovementDelayFactor);
			}
			set
			{
				this.SetStat(DrivenProperty.AiMovementDelayFactor, value);
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00017838 File Offset: 0x00015A38
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x00017842 File Offset: 0x00015A42
		public float AiParryDecisionChangeValue
		{
			get
			{
				return this.GetStat(DrivenProperty.AiParryDecisionChangeValue);
			}
			set
			{
				this.SetStat(DrivenProperty.AiParryDecisionChangeValue, value);
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x0001784D File Offset: 0x00015A4D
		// (set) Token: 0x06000CDE RID: 3294 RVA: 0x00017857 File Offset: 0x00015A57
		public float AiDefendWithShieldDecisionChanceValue
		{
			get
			{
				return this.GetStat(DrivenProperty.AiDefendWithShieldDecisionChanceValue);
			}
			set
			{
				this.SetStat(DrivenProperty.AiDefendWithShieldDecisionChanceValue, value);
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x00017862 File Offset: 0x00015A62
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x0001786C File Offset: 0x00015A6C
		public float AiMoveEnemySideTimeValue
		{
			get
			{
				return this.GetStat(DrivenProperty.AiMoveEnemySideTimeValue);
			}
			set
			{
				this.SetStat(DrivenProperty.AiMoveEnemySideTimeValue, value);
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x00017877 File Offset: 0x00015A77
		// (set) Token: 0x06000CE2 RID: 3298 RVA: 0x00017881 File Offset: 0x00015A81
		public float AiMinimumDistanceToContinueFactor
		{
			get
			{
				return this.GetStat(DrivenProperty.AiMinimumDistanceToContinueFactor);
			}
			set
			{
				this.SetStat(DrivenProperty.AiMinimumDistanceToContinueFactor, value);
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0001788C File Offset: 0x00015A8C
		// (set) Token: 0x06000CE4 RID: 3300 RVA: 0x00017896 File Offset: 0x00015A96
		public float AiChargeHorsebackTargetDistFactor
		{
			get
			{
				return this.GetStat(DrivenProperty.AiChargeHorsebackTargetDistFactor);
			}
			set
			{
				this.SetStat(DrivenProperty.AiChargeHorsebackTargetDistFactor, value);
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x000178A1 File Offset: 0x00015AA1
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x000178AB File Offset: 0x00015AAB
		public float AiRangerLeadErrorMin
		{
			get
			{
				return this.GetStat(DrivenProperty.AiRangerLeadErrorMin);
			}
			set
			{
				this.SetStat(DrivenProperty.AiRangerLeadErrorMin, value);
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x000178B6 File Offset: 0x00015AB6
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x000178C0 File Offset: 0x00015AC0
		public float AiRangerLeadErrorMax
		{
			get
			{
				return this.GetStat(DrivenProperty.AiRangerLeadErrorMax);
			}
			set
			{
				this.SetStat(DrivenProperty.AiRangerLeadErrorMax, value);
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x000178CB File Offset: 0x00015ACB
		// (set) Token: 0x06000CEA RID: 3306 RVA: 0x000178D5 File Offset: 0x00015AD5
		public float AiRangerVerticalErrorMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.AiRangerVerticalErrorMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.AiRangerVerticalErrorMultiplier, value);
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x000178E0 File Offset: 0x00015AE0
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x000178EA File Offset: 0x00015AEA
		public float AiRangerHorizontalErrorMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.AiRangerHorizontalErrorMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.AiRangerHorizontalErrorMultiplier, value);
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x000178F5 File Offset: 0x00015AF5
		// (set) Token: 0x06000CEE RID: 3310 RVA: 0x000178FF File Offset: 0x00015AFF
		public float AIAttackOnDecideChance
		{
			get
			{
				return this.GetStat(DrivenProperty.AIAttackOnDecideChance);
			}
			set
			{
				this.SetStat(DrivenProperty.AIAttackOnDecideChance, value);
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x0001790A File Offset: 0x00015B0A
		// (set) Token: 0x06000CF0 RID: 3312 RVA: 0x00017914 File Offset: 0x00015B14
		public float AiRaiseShieldDelayTimeBase
		{
			get
			{
				return this.GetStat(DrivenProperty.AiRaiseShieldDelayTimeBase);
			}
			set
			{
				this.SetStat(DrivenProperty.AiRaiseShieldDelayTimeBase, value);
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x0001791F File Offset: 0x00015B1F
		// (set) Token: 0x06000CF2 RID: 3314 RVA: 0x00017929 File Offset: 0x00015B29
		public float AiUseShieldAgainstEnemyMissileProbability
		{
			get
			{
				return this.GetStat(DrivenProperty.AiUseShieldAgainstEnemyMissileProbability);
			}
			set
			{
				this.SetStat(DrivenProperty.AiUseShieldAgainstEnemyMissileProbability, value);
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x00017934 File Offset: 0x00015B34
		// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x00017943 File Offset: 0x00015B43
		public int AiSpeciesIndex
		{
			get
			{
				return MathF.Round(this.GetStat(DrivenProperty.AiSpeciesIndex));
			}
			set
			{
				this.SetStat(DrivenProperty.AiSpeciesIndex, (float)value);
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x0001794F File Offset: 0x00015B4F
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x00017959 File Offset: 0x00015B59
		public float AiRandomizedDefendDirectionChance
		{
			get
			{
				return this.GetStat(DrivenProperty.AiRandomizedDefendDirectionChance);
			}
			set
			{
				this.SetStat(DrivenProperty.AiRandomizedDefendDirectionChance, value);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x00017964 File Offset: 0x00015B64
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x0001796E File Offset: 0x00015B6E
		public float AiShooterError
		{
			get
			{
				return this.GetStat(DrivenProperty.AiShooterError);
			}
			set
			{
				this.SetStat(DrivenProperty.AiShooterError, value);
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x00017979 File Offset: 0x00015B79
		// (set) Token: 0x06000CFA RID: 3322 RVA: 0x00017983 File Offset: 0x00015B83
		public float AiWeaponFavorMultiplierMelee
		{
			get
			{
				return this.GetStat(DrivenProperty.AiWeaponFavorMultiplierMelee);
			}
			set
			{
				this.SetStat(DrivenProperty.AiWeaponFavorMultiplierMelee, value);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000CFB RID: 3323 RVA: 0x0001798E File Offset: 0x00015B8E
		// (set) Token: 0x06000CFC RID: 3324 RVA: 0x00017998 File Offset: 0x00015B98
		public float AiWeaponFavorMultiplierRanged
		{
			get
			{
				return this.GetStat(DrivenProperty.AiWeaponFavorMultiplierRanged);
			}
			set
			{
				this.SetStat(DrivenProperty.AiWeaponFavorMultiplierRanged, value);
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x000179A3 File Offset: 0x00015BA3
		// (set) Token: 0x06000CFE RID: 3326 RVA: 0x000179AD File Offset: 0x00015BAD
		public float AiWeaponFavorMultiplierPolearm
		{
			get
			{
				return this.GetStat(DrivenProperty.AiWeaponFavorMultiplierPolearm);
			}
			set
			{
				this.SetStat(DrivenProperty.AiWeaponFavorMultiplierPolearm, value);
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x000179B8 File Offset: 0x00015BB8
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x000179C2 File Offset: 0x00015BC2
		public float AISetNoAttackTimerAfterBeingHitAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AISetNoAttackTimerAfterBeingHitAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AISetNoAttackTimerAfterBeingHitAbility, value);
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x000179CD File Offset: 0x00015BCD
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x000179D7 File Offset: 0x00015BD7
		public float AISetNoAttackTimerAfterBeingParriedAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AISetNoAttackTimerAfterBeingParriedAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AISetNoAttackTimerAfterBeingParriedAbility, value);
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x000179E2 File Offset: 0x00015BE2
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x000179EC File Offset: 0x00015BEC
		public float AISetNoDefendTimerAfterHittingAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AISetNoDefendTimerAfterHittingAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AISetNoDefendTimerAfterHittingAbility, value);
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x000179F7 File Offset: 0x00015BF7
		// (set) Token: 0x06000D06 RID: 3334 RVA: 0x00017A01 File Offset: 0x00015C01
		public float AISetNoDefendTimerAfterParryingAbility
		{
			get
			{
				return this.GetStat(DrivenProperty.AISetNoDefendTimerAfterParryingAbility);
			}
			set
			{
				this.SetStat(DrivenProperty.AISetNoDefendTimerAfterParryingAbility, value);
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x00017A0C File Offset: 0x00015C0C
		// (set) Token: 0x06000D08 RID: 3336 RVA: 0x00017A16 File Offset: 0x00015C16
		public float AIEstimateStunDurationPrecision
		{
			get
			{
				return this.GetStat(DrivenProperty.AIEstimateStunDurationPrecision);
			}
			set
			{
				this.SetStat(DrivenProperty.AIEstimateStunDurationPrecision, value);
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00017A21 File Offset: 0x00015C21
		// (set) Token: 0x06000D0A RID: 3338 RVA: 0x00017A2B File Offset: 0x00015C2B
		public float AIHoldingReadyMaxDuration
		{
			get
			{
				return this.GetStat(DrivenProperty.AIHoldingReadyMaxDuration);
			}
			set
			{
				this.SetStat(DrivenProperty.AIHoldingReadyMaxDuration, value);
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x00017A36 File Offset: 0x00015C36
		// (set) Token: 0x06000D0C RID: 3340 RVA: 0x00017A40 File Offset: 0x00015C40
		public float AIHoldingReadyVariationPercentage
		{
			get
			{
				return this.GetStat(DrivenProperty.AIHoldingReadyVariationPercentage);
			}
			set
			{
				this.SetStat(DrivenProperty.AIHoldingReadyVariationPercentage, value);
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x00017A4B File Offset: 0x00015C4B
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x00017A55 File Offset: 0x00015C55
		public float OffhandWeaponDefendSpeedMultiplier
		{
			get
			{
				return this.GetStat(DrivenProperty.OffhandWeaponDefendSpeedMultiplier);
			}
			set
			{
				this.SetStat(DrivenProperty.OffhandWeaponDefendSpeedMultiplier, value);
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x00017A60 File Offset: 0x00015C60
		internal float[] InitializeDrivenProperties(Agent agent, Equipment spawnEquipment, AgentBuildData agentBuildData)
		{
			MissionGameModels.Current.AgentStatCalculateModel.InitializeAgentStats(agent, spawnEquipment, this, agentBuildData);
			MissionGameModels.Current.AgentStatCalculateModel.UpdateAgentStats(agent, this);
			return this._statValues;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00017A8C File Offset: 0x00015C8C
		internal float[] UpdateDrivenProperties(Agent agent)
		{
			MissionGameModels.Current.AgentStatCalculateModel.UpdateAgentStats(agent, this);
			return this._statValues;
		}

		// Token: 0x040002C8 RID: 712
		private readonly float[] _statValues;
	}
}
