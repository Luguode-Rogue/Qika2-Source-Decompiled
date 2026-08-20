using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000179 RID: 377
	public class FormationQuerySystem
	{
		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x000492A9 File Offset: 0x000474A9
		public TeamQuerySystem Team
		{
			get
			{
				return this.Formation.Team.QuerySystem;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x000492BB File Offset: 0x000474BB
		public float FormationPower
		{
			get
			{
				return this._formationPower.Value;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x000492C8 File Offset: 0x000474C8
		public float FormationPowerReadOnly
		{
			get
			{
				return this._formationPower.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x000492D5 File Offset: 0x000474D5
		public float FormationMeleeFightingPower
		{
			get
			{
				return this._formationMeleeFightingPower.Value;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x000492E2 File Offset: 0x000474E2
		public float FormationMeleeFightingPowerReadOnly
		{
			get
			{
				return this._formationMeleeFightingPower.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x000492EF File Offset: 0x000474EF
		public Vec2 EstimatedDirection
		{
			get
			{
				return this._estimatedDirection.Value;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x000492FC File Offset: 0x000474FC
		public Vec2 EstimatedDirectionReadOnly
		{
			get
			{
				return this._estimatedDirection.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00049309 File Offset: 0x00047509
		public float EstimatedInterval
		{
			get
			{
				return this._estimatedInterval.Value;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060013C4 RID: 5060 RVA: 0x00049316 File Offset: 0x00047516
		public float EstimatedIntervalReadOnly
		{
			get
			{
				return this._estimatedInterval.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x00049323 File Offset: 0x00047523
		public Vec2 AverageAllyPosition
		{
			get
			{
				return this._averageAllyPosition.Value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060013C6 RID: 5062 RVA: 0x00049330 File Offset: 0x00047530
		public Vec2 AverageAllyPositionReadOnly
		{
			get
			{
				return this._averageAllyPosition.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060013C7 RID: 5063 RVA: 0x0004933D File Offset: 0x0004753D
		public float IdealAverageDisplacement
		{
			get
			{
				return this._idealAverageDisplacement.Value;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060013C8 RID: 5064 RVA: 0x0004934A File Offset: 0x0004754A
		public float IdealAverageDisplacementReadOnly
		{
			get
			{
				return this._idealAverageDisplacement.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060013C9 RID: 5065 RVA: 0x00049357 File Offset: 0x00047557
		public MBList<Agent> LocalAllyUnits
		{
			get
			{
				return this._localAllyUnits.Value;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060013CA RID: 5066 RVA: 0x00049364 File Offset: 0x00047564
		public MBList<Agent> LocalAllyUnitsReadOnly
		{
			get
			{
				return this._localAllyUnits.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060013CB RID: 5067 RVA: 0x00049371 File Offset: 0x00047571
		public MBList<Agent> LocalEnemyUnits
		{
			get
			{
				return this._localEnemyUnits.Value;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x0004937E File Offset: 0x0004757E
		public MBList<Agent> LocalEnemyUnitsReadOnly
		{
			get
			{
				return this._localEnemyUnits.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060013CD RID: 5069 RVA: 0x0004938B File Offset: 0x0004758B
		public FormationClass MainClass
		{
			get
			{
				return this._mainClass.Value;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x00049398 File Offset: 0x00047598
		public FormationClass MainClassReadOnly
		{
			get
			{
				return this._mainClass.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060013CF RID: 5071 RVA: 0x000493A5 File Offset: 0x000475A5
		public float InfantryUnitRatio
		{
			get
			{
				return this._infantryUnitRatio.Value;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x000493B2 File Offset: 0x000475B2
		public float InfantryUnitRatioReadOnly
		{
			get
			{
				return this._infantryUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x000493BF File Offset: 0x000475BF
		public float HasShieldUnitRatio
		{
			get
			{
				return this._hasShieldUnitRatio.Value;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x000493CC File Offset: 0x000475CC
		public float HasShieldUnitRatioReadOnly
		{
			get
			{
				return this._hasShieldUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x000493D9 File Offset: 0x000475D9
		public float HasThrowingUnitRatio
		{
			get
			{
				return this._hasThrowingUnitRatio.Value;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x000493E6 File Offset: 0x000475E6
		public float HasThrowingUnitRatioReadOnly
		{
			get
			{
				return this._hasThrowingUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x000493F3 File Offset: 0x000475F3
		public float RangedUnitRatio
		{
			get
			{
				return this._rangedUnitRatio.Value;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x00049400 File Offset: 0x00047600
		public float RangedUnitRatioReadOnly
		{
			get
			{
				return this._rangedUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x0004940D File Offset: 0x0004760D
		public int InsideCastleUnitCountIncludingUnpositioned
		{
			get
			{
				return this._insideCastleUnitCountIncludingUnpositioned.Value;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x0004941A File Offset: 0x0004761A
		public int InsideCastleUnitCountIncludingUnpositionedReadOnly
		{
			get
			{
				return this._insideCastleUnitCountIncludingUnpositioned.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060013D9 RID: 5081 RVA: 0x00049427 File Offset: 0x00047627
		public int InsideCastleUnitCountPositioned
		{
			get
			{
				return this._insideCastleUnitCountPositioned.Value;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x00049434 File Offset: 0x00047634
		public int InsideCastleUnitCountPositionedReadOnly
		{
			get
			{
				return this._insideCastleUnitCountPositioned.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x00049441 File Offset: 0x00047641
		public float CavalryUnitRatio
		{
			get
			{
				return this._cavalryUnitRatio.Value;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x0004944E File Offset: 0x0004764E
		public float CavalryUnitRatioReadOnly
		{
			get
			{
				return this._cavalryUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x0004945B File Offset: 0x0004765B
		public float RangedCavalryUnitRatio
		{
			get
			{
				return this._rangedCavalryUnitRatio.Value;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x00049468 File Offset: 0x00047668
		public float RangedCavalryUnitRatioReadOnly
		{
			get
			{
				return this._rangedCavalryUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x00049475 File Offset: 0x00047675
		public bool IsMeleeFormation
		{
			get
			{
				return this._isMeleeFormation.Value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x00049482 File Offset: 0x00047682
		public bool IsMeleeFormationReadOnly
		{
			get
			{
				return this._isMeleeFormation.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0004948F File Offset: 0x0004768F
		public bool IsInfantryFormation
		{
			get
			{
				return this._isInfantryFormation.Value;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x0004949C File Offset: 0x0004769C
		public bool IsInfantryFormationReadOnly
		{
			get
			{
				return this._isInfantryFormation.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x000494A9 File Offset: 0x000476A9
		public bool HasShield
		{
			get
			{
				return this._hasShield.Value;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060013E4 RID: 5092 RVA: 0x000494B6 File Offset: 0x000476B6
		public bool HasShieldReadOnly
		{
			get
			{
				return this._hasShield.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x000494C3 File Offset: 0x000476C3
		public bool HasThrowing
		{
			get
			{
				return this._hasThrowing.Value;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x000494D0 File Offset: 0x000476D0
		public bool HasThrowingReadOnly
		{
			get
			{
				return this._hasThrowing.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x000494DD File Offset: 0x000476DD
		public bool IsRangedFormation
		{
			get
			{
				return this._isRangedFormation.Value;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060013E8 RID: 5096 RVA: 0x000494EA File Offset: 0x000476EA
		public bool IsRangedFormationReadOnly
		{
			get
			{
				return this._isRangedFormation.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060013E9 RID: 5097 RVA: 0x000494F7 File Offset: 0x000476F7
		public bool IsCavalryFormation
		{
			get
			{
				return this._isCavalryFormation.Value;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x00049504 File Offset: 0x00047704
		public bool IsCavalryFormationReadOnly
		{
			get
			{
				return this._isCavalryFormation.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x00049511 File Offset: 0x00047711
		public bool IsRangedCavalryFormation
		{
			get
			{
				return this._isRangedCavalryFormation.Value;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x0004951E File Offset: 0x0004771E
		public bool IsRangedCavalryFormationReadOnly
		{
			get
			{
				return this._isRangedCavalryFormation.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x0004952B File Offset: 0x0004772B
		public float MovementSpeedMaximum
		{
			get
			{
				return this._movementSpeedMaximum.Value;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060013EE RID: 5102 RVA: 0x00049538 File Offset: 0x00047738
		public float MovementSpeedMaximumReadOnly
		{
			get
			{
				return this._movementSpeedMaximum.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x00049545 File Offset: 0x00047745
		public float MaximumMissileRange
		{
			get
			{
				return this._maximumMissileRange.Value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x00049552 File Offset: 0x00047752
		public float MaximumMissileRangeReadOnly
		{
			get
			{
				return this._maximumMissileRange.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x0004955F File Offset: 0x0004775F
		public float MissileRangeAdjusted
		{
			get
			{
				return this._missileRangeAdjusted.Value;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x0004956C File Offset: 0x0004776C
		public float MissileRangeAdjustedReadOnly
		{
			get
			{
				return this._missileRangeAdjusted.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x00049579 File Offset: 0x00047779
		public float LocalInfantryUnitRatio
		{
			get
			{
				return this._localInfantryUnitRatio.Value;
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x00049586 File Offset: 0x00047786
		public float LocalInfantryUnitRatioReadOnly
		{
			get
			{
				return this._localInfantryUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x00049593 File Offset: 0x00047793
		public float LocalRangedUnitRatio
		{
			get
			{
				return this._localRangedUnitRatio.Value;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x000495A0 File Offset: 0x000477A0
		public float LocalRangedUnitRatioReadOnly
		{
			get
			{
				return this._localRangedUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x000495AD File Offset: 0x000477AD
		public float LocalCavalryUnitRatio
		{
			get
			{
				return this._localCavalryUnitRatio.Value;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x000495BA File Offset: 0x000477BA
		public float LocalCavalryUnitRatioReadOnly
		{
			get
			{
				return this._localCavalryUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x000495C7 File Offset: 0x000477C7
		public float LocalRangedCavalryUnitRatio
		{
			get
			{
				return this._localRangedCavalryUnitRatio.Value;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x000495D4 File Offset: 0x000477D4
		public float LocalRangedCavalryUnitRatioReadOnly
		{
			get
			{
				return this._localRangedCavalryUnitRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x000495E1 File Offset: 0x000477E1
		public float LocalAllyPower
		{
			get
			{
				return this._localAllyPower.Value;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x000495EE File Offset: 0x000477EE
		public float LocalAllyPowerReadOnly
		{
			get
			{
				return this._localAllyPower.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x060013FD RID: 5117 RVA: 0x000495FB File Offset: 0x000477FB
		public float LocalEnemyPower
		{
			get
			{
				return this._localEnemyPower.Value;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x00049608 File Offset: 0x00047808
		public float LocalEnemyPowerReadOnly
		{
			get
			{
				return this._localEnemyPower.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x00049615 File Offset: 0x00047815
		public float LocalPowerRatio
		{
			get
			{
				return this._localPowerRatio.Value;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x00049622 File Offset: 0x00047822
		public float LocalPowerRatioReadOnly
		{
			get
			{
				return this._localPowerRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x0004962F File Offset: 0x0004782F
		public float CasualtyRatio
		{
			get
			{
				return this._casualtyRatio.Value;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x0004963C File Offset: 0x0004783C
		public float CasualtyRatioReadOnly
		{
			get
			{
				return this._casualtyRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001403 RID: 5123 RVA: 0x00049649 File Offset: 0x00047849
		public bool HasRecentlyTakenRangedDamage
		{
			get
			{
				return this._hasRecentlyTakenRangedDamage.Value;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x00049656 File Offset: 0x00047856
		public bool HasRecentlyTakenRangedDamageReadOnly
		{
			get
			{
				return this._hasRecentlyTakenRangedDamage.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x00049663 File Offset: 0x00047863
		public bool IsUnderRangedAttack
		{
			get
			{
				return this._isUnderRangedAttack.Value;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x00049670 File Offset: 0x00047870
		public bool IsUnderRangedAttackReadOnly
		{
			get
			{
				return this._isUnderRangedAttack.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001407 RID: 5127 RVA: 0x0004967D File Offset: 0x0004787D
		public float UnderRangedAttackRatio
		{
			get
			{
				return this._underRangedAttackRatio.Value;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0004968A File Offset: 0x0004788A
		public float UnderRangedAttackRatioReadOnly
		{
			get
			{
				return this._underRangedAttackRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x00049697 File Offset: 0x00047897
		public float MakingRangedAttackRatio
		{
			get
			{
				return this._makingRangedAttackRatio.Value;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x000496A4 File Offset: 0x000478A4
		public float MakingRangedAttackRatioReadOnly
		{
			get
			{
				return this._makingRangedAttackRatio.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600140B RID: 5131 RVA: 0x000496B1 File Offset: 0x000478B1
		public Formation MainFormation
		{
			get
			{
				return this._mainFormation.Value;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x000496BE File Offset: 0x000478BE
		public Formation MainFormationReadOnly
		{
			get
			{
				return this._mainFormation.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600140D RID: 5133 RVA: 0x000496CB File Offset: 0x000478CB
		public float MainFormationReliabilityFactor
		{
			get
			{
				return this._mainFormationReliabilityFactor.Value;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x000496D8 File Offset: 0x000478D8
		public float MainFormationReliabilityFactorReadOnly
		{
			get
			{
				return this._mainFormationReliabilityFactor.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x000496E5 File Offset: 0x000478E5
		public Vec2 WeightedAverageEnemyPosition
		{
			get
			{
				return this._weightedAverageEnemyPosition.Value;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x000496F2 File Offset: 0x000478F2
		public Vec2 WeightedAverageEnemyPositionReadOnly
		{
			get
			{
				return this._weightedAverageEnemyPosition.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x000496FF File Offset: 0x000478FF
		public Agent ClosestEnemyAgent
		{
			get
			{
				return this._closestEnemyAgent.Value;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x0004970C File Offset: 0x0004790C
		public Agent ClosestEnemyAgentReadOnly
		{
			get
			{
				return this._closestEnemyAgent.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x0004971C File Offset: 0x0004791C
		public FormationQuerySystem ClosestSignificantlyLargeEnemyFormation
		{
			get
			{
				if (this._closestSignificantlyLargeEnemyFormation.Value == null || this._closestSignificantlyLargeEnemyFormation.Value.CountOfUnits == 0)
				{
					this._closestSignificantlyLargeEnemyFormation.Expire();
				}
				Formation value = this._closestSignificantlyLargeEnemyFormation.Value;
				if (value == null)
				{
					return null;
				}
				return value.QuerySystem;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x00049769 File Offset: 0x00047969
		public FormationQuerySystem ClosestSignificantlyLargeEnemyFormationReadOnly
		{
			get
			{
				Formation cachedValueUnlessTooOld = this._closestSignificantlyLargeEnemyFormation.GetCachedValueUnlessTooOld();
				if (cachedValueUnlessTooOld == null)
				{
					return null;
				}
				return cachedValueUnlessTooOld.QuerySystem;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x00049784 File Offset: 0x00047984
		public FormationQuerySystem FastestSignificantlyLargeEnemyFormation
		{
			get
			{
				if (this._fastestSignificantlyLargeEnemyFormation.Value == null || this._fastestSignificantlyLargeEnemyFormation.Value.CountOfUnits == 0)
				{
					this._fastestSignificantlyLargeEnemyFormation.Expire();
				}
				Formation value = this._fastestSignificantlyLargeEnemyFormation.Value;
				if (value == null)
				{
					return null;
				}
				return value.QuerySystem;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x000497D1 File Offset: 0x000479D1
		public FormationQuerySystem FastestSignificantlyLargeEnemyFormationReadOnly
		{
			get
			{
				Formation cachedValueUnlessTooOld = this._fastestSignificantlyLargeEnemyFormation.GetCachedValueUnlessTooOld();
				if (cachedValueUnlessTooOld == null)
				{
					return null;
				}
				return cachedValueUnlessTooOld.QuerySystem;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001417 RID: 5143 RVA: 0x000497E9 File Offset: 0x000479E9
		public Vec2 HighGroundCloseToForeseenBattleGround
		{
			get
			{
				return this._highGroundCloseToForeseenBattleGround.Value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001418 RID: 5144 RVA: 0x000497F6 File Offset: 0x000479F6
		public Vec2 HighGroundCloseToForeseenBattleGroundReadOnly
		{
			get
			{
				return this._highGroundCloseToForeseenBattleGround.GetCachedValueUnlessTooOld();
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001419 RID: 5145 RVA: 0x00049803 File Offset: 0x00047A03
		public bool IsUnderCavalryChargeFromFront
		{
			get
			{
				return this._isUnderCavalryChargeFromFront.Value;
			}
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x00049810 File Offset: 0x00047A10
		public FormationQuerySystem(Formation formation)
		{
			FormationQuerySystem.<>c__DisplayClass236_0 CS$<>8__locals1 = new FormationQuerySystem.<>c__DisplayClass236_0();
			CS$<>8__locals1.formation = formation;
			base..ctor();
			CS$<>8__locals1.<>4__this = this;
			this.Formation = CS$<>8__locals1.formation;
			Mission mission = Mission.Current;
			this._formationPower = new QueryData<float>(new Func<float>(CS$<>8__locals1.formation.GetFormationPower), 2.5f);
			this._formationMeleeFightingPower = new QueryData<float>(new Func<float>(CS$<>8__locals1.formation.GetFormationMeleeFightingPower), 2.5f);
			this._estimatedDirection = new QueryData<Vec2>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnitsWithoutDetachedOnes > 0)
				{
					Vec2 averagePositionOfUnits = CS$<>8__locals1.formation.GetAveragePositionOfUnits(true, true);
					float num = 0f;
					float num2 = 0f;
					Vec2 orderLocalAveragePosition = CS$<>8__locals1.formation.OrderLocalAveragePosition;
					int num3 = 0;
					foreach (IFormationUnit formationUnit in CS$<>8__locals1.formation.UnitsWithoutLooseDetachedOnes)
					{
						Agent agent = (Agent)formationUnit;
						Vec2? localPositionOfUnitOrDefault = CS$<>8__locals1.formation.Arrangement.GetLocalPositionOfUnitOrDefault(agent);
						if (localPositionOfUnitOrDefault != null)
						{
							Vec2 value = localPositionOfUnitOrDefault.Value;
							Vec2 asVec = agent.Position.AsVec2;
							num += (value.x - orderLocalAveragePosition.x) * (asVec.x - averagePositionOfUnits.x) + (value.y - orderLocalAveragePosition.y) * (asVec.y - averagePositionOfUnits.y);
							num2 += (value.x - orderLocalAveragePosition.x) * (asVec.y - averagePositionOfUnits.y) - (value.y - orderLocalAveragePosition.y) * (asVec.x - averagePositionOfUnits.x);
							num3++;
						}
					}
					if (num3 > 0)
					{
						float num4 = 1f / (float)num3;
						num *= num4;
						num2 *= num4;
						float num5 = MathF.Sqrt(num * num + num2 * num2);
						if (num5 > 0f)
						{
							float num6 = MathF.Acos(MBMath.ClampFloat(num / num5, -1f, 1f));
							Vec2 result = Vec2.FromRotation(num6);
							Vec2 result2 = Vec2.FromRotation(-num6);
							float num7 = 0f;
							float num8 = 0f;
							foreach (IFormationUnit formationUnit2 in CS$<>8__locals1.formation.UnitsWithoutLooseDetachedOnes)
							{
								Agent agent2 = (Agent)formationUnit2;
								Vec2? localPositionOfUnitOrDefault2 = CS$<>8__locals1.formation.Arrangement.GetLocalPositionOfUnitOrDefault(agent2);
								if (localPositionOfUnitOrDefault2 != null)
								{
									Vec2 v = result.TransformToParentUnitF(localPositionOfUnitOrDefault2.Value - orderLocalAveragePosition);
									Vec2 v2 = result2.TransformToParentUnitF(localPositionOfUnitOrDefault2.Value - orderLocalAveragePosition);
									Vec2 asVec2 = agent2.Position.AsVec2;
									num7 += (v - asVec2 + averagePositionOfUnits).LengthSquared;
									num8 += (v2 - asVec2 + averagePositionOfUnits).LengthSquared;
								}
							}
							if (num7 >= num8)
							{
								return result2;
							}
							return result;
						}
					}
				}
				return new Vec2(0f, 1f);
			}, 0.2f);
			this._estimatedInterval = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnitsWithoutDetachedOnes > 0)
				{
					Vec2 estimatedDirection = CS$<>8__locals1.formation.QuerySystem.EstimatedDirection;
					Vec2 currentPosition = CS$<>8__locals1.formation.CurrentPosition;
					float num = 0f;
					float num2 = 0f;
					foreach (IFormationUnit formationUnit in CS$<>8__locals1.formation.UnitsWithoutLooseDetachedOnes)
					{
						Agent agent = (Agent)formationUnit;
						Vec2? localPositionOfUnitOrDefault = CS$<>8__locals1.formation.Arrangement.GetLocalPositionOfUnitOrDefault(agent);
						if (localPositionOfUnitOrDefault != null)
						{
							Vec2 v = estimatedDirection.TransformToLocalUnitF(agent.Position.AsVec2 - currentPosition);
							Vec2 va = localPositionOfUnitOrDefault.Value - v;
							Vec2 vb = CS$<>8__locals1.formation.Arrangement.GetLocalPositionOfUnitOrDefaultWithAdjustment(agent, 1f).Value - localPositionOfUnitOrDefault.Value;
							if (vb.IsNonZero())
							{
								float num3 = vb.Normalize();
								float num4 = Vec2.DotProduct(va, vb);
								num += num4 * num3;
								num2 += num3 * num3;
							}
						}
					}
					if (num2 != 0f)
					{
						return Math.Max(0f, -num / num2 + CS$<>8__locals1.formation.Interval);
					}
				}
				return CS$<>8__locals1.formation.Interval;
			}, 0.2f);
			this._averageAllyPosition = new QueryData<Vec2>(delegate()
			{
				int num = 0;
				Vec2 vec = Vec2.Zero;
				using (List<Team>.Enumerator enumerator = mission.Teams.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsFriendOf(CS$<>8__locals1.formation.Team))
						{
							foreach (Formation formation2 in CS$<>8__locals1.<>4__this.Formation.Team.FormationsIncludingSpecialAndEmpty)
							{
								if (formation2.CountOfUnits > 0 && formation2 != CS$<>8__locals1.formation)
								{
									num += formation2.CountOfUnits;
									vec += formation2.GetAveragePositionOfUnits(false, false) * (float)formation2.CountOfUnits;
								}
							}
						}
					}
				}
				if (num > 0)
				{
					return vec * (1f / (float)num);
				}
				return CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition;
			}, 5f);
			this._idealAverageDisplacement = new QueryData<float>(() => MathF.Sqrt(CS$<>8__locals1.formation.Width * CS$<>8__locals1.formation.Width * 0.5f * 0.5f + CS$<>8__locals1.formation.Depth * CS$<>8__locals1.formation.Depth * 0.5f * 0.5f) / 2f, 5f);
			this._localAllyUnits = new QueryData<MBList<Agent>>(() => mission.GetNearbyAllyAgents(CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition, 30f, CS$<>8__locals1.formation.Team, CS$<>8__locals1.<>4__this._localAllyUnits.GetCachedValue()), 5f, new MBList<Agent>());
			this._localEnemyUnits = new QueryData<MBList<Agent>>(() => mission.GetNearbyEnemyAgents(CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition, 30f, CS$<>8__locals1.formation.Team, CS$<>8__locals1.<>4__this._localEnemyUnits.GetCachedValue()), 5f, new MBList<Agent>());
			this._infantryUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits > 0)
				{
					return (float)CS$<>8__locals1.formation.GetCountOfUnitsBelongingToPhysicalClass(FormationClass.Infantry, false) / (float)CS$<>8__locals1.formation.CountOfUnits;
				}
				return 0f;
			}, 2.5f);
			this._hasShieldUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits > 0)
				{
					return (float)CS$<>8__locals1.formation.GetCountOfUnitsWithCondition(new Func<Agent, bool>(QueryLibrary.HasShield)) / (float)CS$<>8__locals1.formation.CountOfUnits;
				}
				return 0f;
			}, 2.5f);
			this._hasThrowingUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits > 0)
				{
					return (float)CS$<>8__locals1.formation.GetCountOfUnitsWithCondition(new Func<Agent, bool>(QueryLibrary.HasThrown)) / (float)CS$<>8__locals1.formation.CountOfUnits;
				}
				return 0f;
			}, 2.5f);
			this._rangedUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits > 0)
				{
					return (float)CS$<>8__locals1.formation.GetCountOfUnitsBelongingToPhysicalClass(FormationClass.Ranged, false) / (float)CS$<>8__locals1.formation.CountOfUnits;
				}
				return 0f;
			}, 2.5f);
			this._cavalryUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits > 0)
				{
					return (float)CS$<>8__locals1.formation.GetCountOfUnitsBelongingToPhysicalClass(FormationClass.Cavalry, false) / (float)CS$<>8__locals1.formation.CountOfUnits;
				}
				return 0f;
			}, 2.5f);
			this._rangedCavalryUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits > 0)
				{
					return (float)CS$<>8__locals1.formation.GetCountOfUnitsBelongingToPhysicalClass(FormationClass.HorseArcher, false) / (float)CS$<>8__locals1.formation.CountOfUnits;
				}
				return 0f;
			}, 2.5f);
			this._isMeleeFormation = new QueryData<bool>(() => CS$<>8__locals1.<>4__this.InfantryUnitRatio + CS$<>8__locals1.<>4__this.CavalryUnitRatio > CS$<>8__locals1.<>4__this.RangedUnitRatio + CS$<>8__locals1.<>4__this.RangedCavalryUnitRatio, 5f);
			this._isInfantryFormation = new QueryData<bool>(() => CS$<>8__locals1.<>4__this.InfantryUnitRatio >= CS$<>8__locals1.<>4__this.RangedUnitRatio && CS$<>8__locals1.<>4__this.InfantryUnitRatio >= CS$<>8__locals1.<>4__this.CavalryUnitRatio && CS$<>8__locals1.<>4__this.InfantryUnitRatio >= CS$<>8__locals1.<>4__this.RangedCavalryUnitRatio, 5f);
			this._hasShield = new QueryData<bool>(() => CS$<>8__locals1.<>4__this.HasShieldUnitRatio >= 0.4f, 5f);
			this._hasThrowing = new QueryData<bool>(() => CS$<>8__locals1.<>4__this.HasThrowingUnitRatio >= 0.5f, 5f);
			this._isRangedFormation = new QueryData<bool>(() => CS$<>8__locals1.<>4__this.RangedUnitRatio > CS$<>8__locals1.<>4__this.InfantryUnitRatio && CS$<>8__locals1.<>4__this.RangedUnitRatio >= CS$<>8__locals1.<>4__this.CavalryUnitRatio && CS$<>8__locals1.<>4__this.RangedUnitRatio >= CS$<>8__locals1.<>4__this.RangedCavalryUnitRatio, 5f);
			this._isCavalryFormation = new QueryData<bool>(() => CS$<>8__locals1.<>4__this.CavalryUnitRatio > CS$<>8__locals1.<>4__this.InfantryUnitRatio && CS$<>8__locals1.<>4__this.CavalryUnitRatio > CS$<>8__locals1.<>4__this.RangedUnitRatio && CS$<>8__locals1.<>4__this.CavalryUnitRatio >= CS$<>8__locals1.<>4__this.RangedCavalryUnitRatio, 5f);
			this._isRangedCavalryFormation = new QueryData<bool>(() => CS$<>8__locals1.<>4__this.RangedCavalryUnitRatio > CS$<>8__locals1.<>4__this.InfantryUnitRatio && CS$<>8__locals1.<>4__this.RangedCavalryUnitRatio > CS$<>8__locals1.<>4__this.RangedUnitRatio && CS$<>8__locals1.<>4__this.RangedCavalryUnitRatio > CS$<>8__locals1.<>4__this.CavalryUnitRatio, 5f);
			QueryData<float>.SetupSyncGroup(new IQueryData[]
			{
				this._infantryUnitRatio,
				this._hasShieldUnitRatio,
				this._rangedUnitRatio,
				this._cavalryUnitRatio,
				this._rangedCavalryUnitRatio,
				this._isMeleeFormation,
				this._isInfantryFormation,
				this._hasShield,
				this._isRangedFormation,
				this._isCavalryFormation,
				this._isRangedCavalryFormation
			});
			this._movementSpeedMaximum = new QueryData<float>(new Func<float>(CS$<>8__locals1.formation.GetAverageMaximumMovementSpeedOfUnits), 10f);
			this._maximumMissileRange = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits == 0)
				{
					return 0f;
				}
				float maximumRange = 0f;
				CS$<>8__locals1.formation.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					if (agent.MaximumMissileRange > maximumRange)
					{
						maximumRange = agent.MaximumMissileRange;
					}
				}, null);
				return maximumRange;
			}, 10f);
			this._missileRangeAdjusted = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits == 0)
				{
					return 0f;
				}
				float sum = 0f;
				CS$<>8__locals1.formation.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					sum += agent.MissileRangeAdjusted;
				}, null);
				return sum / (float)CS$<>8__locals1.formation.CountOfUnits;
			}, 10f);
			this._localInfantryUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.<>4__this.LocalAllyUnits.Count != 0)
				{
					return 1f * (float)CS$<>8__locals1.<>4__this.LocalAllyUnits.Count(new Func<Agent, bool>(QueryLibrary.IsInfantry)) / (float)CS$<>8__locals1.<>4__this.LocalAllyUnits.Count;
				}
				return 0f;
			}, 15f);
			this._localRangedUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.<>4__this.LocalAllyUnits.Count != 0)
				{
					return 1f * (float)CS$<>8__locals1.<>4__this.LocalAllyUnits.Count(new Func<Agent, bool>(QueryLibrary.IsRanged)) / (float)CS$<>8__locals1.<>4__this.LocalAllyUnits.Count;
				}
				return 0f;
			}, 15f);
			this._localCavalryUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.<>4__this.LocalAllyUnits.Count != 0)
				{
					return 1f * (float)CS$<>8__locals1.<>4__this.LocalAllyUnits.Count(new Func<Agent, bool>(QueryLibrary.IsCavalry)) / (float)CS$<>8__locals1.<>4__this.LocalAllyUnits.Count;
				}
				return 0f;
			}, 15f);
			this._localRangedCavalryUnitRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.<>4__this.LocalAllyUnits.Count != 0)
				{
					return 1f * (float)CS$<>8__locals1.<>4__this.LocalAllyUnits.Count(new Func<Agent, bool>(QueryLibrary.IsRangedCavalry)) / (float)CS$<>8__locals1.<>4__this.LocalAllyUnits.Count;
				}
				return 0f;
			}, 15f);
			QueryData<float>.SetupSyncGroup(new IQueryData[]
			{
				this._localInfantryUnitRatio,
				this._localRangedUnitRatio,
				this._localCavalryUnitRatio,
				this._localRangedCavalryUnitRatio
			});
			this._localAllyPower = new QueryData<float>(() => CS$<>8__locals1.<>4__this.LocalAllyUnits.Sum((Agent lau) => lau.CharacterPowerCached), 5f);
			this._localEnemyPower = new QueryData<float>(() => CS$<>8__locals1.<>4__this.LocalEnemyUnits.Sum((Agent leu) => leu.CharacterPowerCached), 5f);
			this._localPowerRatio = new QueryData<float>(() => MBMath.ClampFloat(MathF.Sqrt((CS$<>8__locals1.<>4__this.LocalAllyUnits.Sum((Agent lau) => lau.CharacterPowerCached) + 1f) * 1f / (CS$<>8__locals1.<>4__this.LocalEnemyUnits.Sum((Agent leu) => leu.CharacterPowerCached) + 1f)), 0.5f, 1.75f), 5f);
			this._casualtyRatio = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.formation.CountOfUnits == 0)
				{
					return 0f;
				}
				CasualtyHandler missionBehavior = mission.GetMissionBehavior<CasualtyHandler>();
				int num = (missionBehavior != null) ? missionBehavior.GetCasualtyCountOfFormation(CS$<>8__locals1.formation) : 0;
				return 1f - (float)num * 1f / (float)(num + CS$<>8__locals1.formation.CountOfUnits);
			}, 10f);
			this._isUnderRangedAttack = new QueryData<bool>(() => CS$<>8__locals1.formation.GetLastRecievedContactTypeOfUnits(5f) == Agent.LastRecievedAttackType.RangedContact, 3f);
			this._hasRecentlyTakenRangedDamage = new QueryData<bool>(() => CS$<>8__locals1.formation.HasUnitWithLastRecievedAttackType(Agent.LastRecievedAttackType.RangedHit, 10f), 3f);
			this._underRangedAttackRatio = new QueryData<float>(delegate()
			{
				float currentTime = Mission.Current.CurrentTime;
				int countOfUnitsWithCondition = CS$<>8__locals1.formation.GetCountOfUnitsWithCondition((Agent agent) => currentTime - agent.LastRecievedRangedHitTime < 10f);
				if (CS$<>8__locals1.formation.CountOfUnits <= 0)
				{
					return 0f;
				}
				return (float)countOfUnitsWithCondition / (float)CS$<>8__locals1.formation.CountOfUnits;
			}, 3f);
			this._makingRangedAttackRatio = new QueryData<float>(delegate()
			{
				float currentTime = Mission.Current.CurrentTime;
				int countOfUnitsWithCondition = CS$<>8__locals1.formation.GetCountOfUnitsWithCondition((Agent agent) => currentTime - agent.LastRangedHitTime < 10f);
				if (CS$<>8__locals1.formation.CountOfUnits <= 0)
				{
					return 0f;
				}
				return (float)countOfUnitsWithCondition / (float)CS$<>8__locals1.formation.CountOfUnits;
			}, 3f);
			this._closestEnemyAgent = new QueryData<Agent>(delegate()
			{
				float num = float.MaxValue;
				Agent result = null;
				foreach (Team team in mission.Teams)
				{
					if (team.IsEnemyOf(CS$<>8__locals1.formation.Team))
					{
						foreach (Agent agent in team.ActiveAgents)
						{
							float num2 = agent.Position.DistanceSquared(new Vec3(CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition, CS$<>8__locals1.<>4__this.Formation.CachedMedianPosition.GetNavMeshZ(), -1f));
							if (num2 < num)
							{
								num = num2;
								result = agent;
							}
						}
					}
				}
				return result;
			}, 1.5f);
			this._closestSignificantlyLargeEnemyFormation = new QueryData<Formation>(delegate()
			{
				float num = float.MaxValue;
				Formation formation2 = null;
				float num2 = float.MaxValue;
				Formation formation3 = null;
				foreach (Team team in mission.Teams)
				{
					if (team.IsEnemyOf(CS$<>8__locals1.formation.Team))
					{
						foreach (Formation formation4 in team.FormationsIncludingSpecialAndEmpty)
						{
							if (formation4.CountOfUnits > 0)
							{
								if (formation4.QuerySystem.FormationPower / CS$<>8__locals1.<>4__this.FormationPower > 0.2f || formation4.QuerySystem.FormationPower * CS$<>8__locals1.<>4__this.Team.TeamPower / (formation4.Team.QuerySystem.TeamPower * CS$<>8__locals1.<>4__this.FormationPower) > 0.2f)
								{
									float num3 = formation4.CachedMedianPosition.GetNavMeshVec3MT().DistanceSquared(new Vec3(CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition, CS$<>8__locals1.<>4__this.Formation.CachedMedianPosition.GetNavMeshZMT(), -1f));
									if (num3 < num)
									{
										num = num3;
										formation2 = formation4;
									}
								}
								else if (formation2 == null)
								{
									float num4 = formation4.CachedMedianPosition.GetNavMeshVec3MT().DistanceSquared(new Vec3(CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition, CS$<>8__locals1.<>4__this.Formation.CachedMedianPosition.GetNavMeshZMT(), -1f));
									if (num4 < num2)
									{
										num2 = num4;
										formation3 = formation4;
									}
								}
							}
						}
					}
				}
				return formation2 ?? formation3;
			}, 1.5f);
			this._fastestSignificantlyLargeEnemyFormation = new QueryData<Formation>(delegate()
			{
				float num = float.MaxValue;
				Formation formation2 = null;
				float num2 = float.MaxValue;
				Formation formation3 = null;
				foreach (Team team in mission.Teams)
				{
					if (team.IsEnemyOf(CS$<>8__locals1.formation.Team))
					{
						foreach (Formation formation4 in team.FormationsIncludingSpecialAndEmpty)
						{
							if (formation4.CountOfUnits > 0)
							{
								if (formation4.QuerySystem.FormationPower / CS$<>8__locals1.<>4__this.FormationPower > 0.2f || formation4.QuerySystem.FormationPower * CS$<>8__locals1.<>4__this.Team.TeamPower / (formation4.Team.QuerySystem.TeamPower * CS$<>8__locals1.<>4__this.FormationPower) > 0.2f)
								{
									float num3 = formation4.CachedMedianPosition.GetNavMeshVec3().DistanceSquared(new Vec3(CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition, CS$<>8__locals1.<>4__this.Formation.CachedMedianPosition.GetNavMeshZ(), -1f)) / (formation4.CachedMovementSpeed * formation4.CachedMovementSpeed);
									if (num3 < num)
									{
										num = num3;
										formation2 = formation4;
									}
								}
								else if (formation2 == null)
								{
									float num4 = formation4.CachedMedianPosition.GetNavMeshVec3().DistanceSquared(new Vec3(CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition, CS$<>8__locals1.<>4__this.Formation.CachedMedianPosition.GetNavMeshZ(), -1f)) / (formation4.CachedMovementSpeed * formation4.CachedMovementSpeed);
									if (num4 < num2)
									{
										num2 = num4;
										formation3 = formation4;
									}
								}
							}
						}
					}
				}
				return formation2 ?? formation3;
			}, 1.5f);
			this._mainClass = new QueryData<FormationClass>(delegate()
			{
				FormationClass result = FormationClass.Infantry;
				float num = CS$<>8__locals1.<>4__this.InfantryUnitRatio;
				if (CS$<>8__locals1.<>4__this.RangedUnitRatio > num)
				{
					result = FormationClass.Ranged;
					num = CS$<>8__locals1.<>4__this.RangedUnitRatio;
				}
				if (CS$<>8__locals1.<>4__this.CavalryUnitRatio > num)
				{
					result = FormationClass.Cavalry;
					num = CS$<>8__locals1.<>4__this.CavalryUnitRatio;
				}
				if (CS$<>8__locals1.<>4__this.RangedCavalryUnitRatio > num)
				{
					result = FormationClass.HorseArcher;
				}
				return result;
			}, 15f);
			this._mainFormation = new QueryData<Formation>(delegate()
			{
				IEnumerable<Formation> formationsIncludingSpecialAndEmpty = CS$<>8__locals1.formation.Team.FormationsIncludingSpecialAndEmpty;
				Func<Formation, bool> predicate;
				if ((predicate = CS$<>8__locals1.<>9__52) == null)
				{
					predicate = (CS$<>8__locals1.<>9__52 = ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation && f != CS$<>8__locals1.formation));
				}
				return formationsIncludingSpecialAndEmpty.FirstOrDefault(predicate);
			}, 15f);
			this._mainFormationReliabilityFactor = new QueryData<float>(delegate()
			{
				if (CS$<>8__locals1.<>4__this.MainFormation == null)
				{
					return 0f;
				}
				float num = (CS$<>8__locals1.<>4__this.MainFormation.GetReadonlyMovementOrderReference().OrderEnum == MovementOrder.MovementOrderEnum.Charge || CS$<>8__locals1.<>4__this.MainFormation.GetReadonlyMovementOrderReference().OrderEnum == MovementOrder.MovementOrderEnum.ChargeToTarget || CS$<>8__locals1.<>4__this.MainFormation.GetReadonlyMovementOrderReference() == MovementOrder.MovementOrderRetreat) ? 0.5f : 1f;
				float num2 = CS$<>8__locals1.<>4__this.MainFormation.HasUnitWithLastRecievedAttackType(Agent.LastRecievedAttackType.MeleeHit, 3f) ? 0.8f : 1f;
				return num * num2;
			}, 5f);
			this._weightedAverageEnemyPosition = new QueryData<Vec2>(() => CS$<>8__locals1.<>4__this.Formation.Team.GetWeightedAverageOfEnemies(CS$<>8__locals1.<>4__this.Formation.CurrentPosition), 0.5f);
			this._highGroundCloseToForeseenBattleGround = new QueryData<Vec2>(delegate()
			{
				WorldPosition cachedMedianPosition = CS$<>8__locals1.<>4__this.Formation.CachedMedianPosition;
				cachedMedianPosition.SetVec2(CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition);
				WorldPosition medianTargetFormationPosition = CS$<>8__locals1.<>4__this.Team.MedianTargetFormationPosition;
				return mission.FindPositionWithBiggestSlopeTowardsDirectionInSquare(ref cachedMedianPosition, CS$<>8__locals1.<>4__this.Formation.CachedAveragePosition.Distance(CS$<>8__locals1.<>4__this.Team.MedianTargetFormationPosition.AsVec2) * 0.5f, ref medianTargetFormationPosition).AsVec2;
			}, 10f);
			this._insideCastleUnitCountIncludingUnpositioned = new QueryData<int>(() => CS$<>8__locals1.<>4__this.Formation.CountUnitsOnNavMeshIDMod10(1, false), 3f);
			this._insideCastleUnitCountPositioned = new QueryData<int>(() => CS$<>8__locals1.<>4__this.Formation.CountUnitsOnNavMeshIDMod10(1, true), 3f);
			this._isUnderCavalryChargeFromFront = new QueryData<bool>(delegate()
			{
				FormationQuerySystem closestSignificantlyLargeEnemyFormation = CS$<>8__locals1.<>4__this.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
				if (closestSignificantlyLargeEnemyFormation != null && closestSignificantlyLargeEnemyFormation.IsCavalryFormationReadOnly)
				{
					Vec2 cachedCurrentVelocity = closestSignificantlyLargeEnemyFormation.Formation.CachedCurrentVelocity;
					float num = cachedCurrentVelocity.Normalize();
					Vec2 v = CS$<>8__locals1.<>4__this.Formation.CachedMedianPosition.AsVec2 - closestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition.AsVec2;
					float num2 = v.Normalize();
					bool flag = cachedCurrentVelocity.DotProduct(v) > 0.75f;
					bool flag2 = CS$<>8__locals1.<>4__this.Formation.Arrangement is CircularFormation || CS$<>8__locals1.<>4__this.Formation.Arrangement is SquareFormation || v.DotProduct(CS$<>8__locals1.<>4__this.Formation.Direction) < -0.75f;
					if (flag && flag2)
					{
						return num2 / num < 15f;
					}
				}
				return false;
			}, 2f);
			this.InitializeTelemetryScopeNames();
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x00049F08 File Offset: 0x00048108
		public void EvaluateAllPreliminaryQueryData()
		{
			float currentTime = Mission.Current.CurrentTime;
			this._infantryUnitRatio.Evaluate(currentTime);
			this._hasShieldUnitRatio.Evaluate(currentTime);
			this._rangedUnitRatio.Evaluate(currentTime);
			this._cavalryUnitRatio.Evaluate(currentTime);
			this._rangedCavalryUnitRatio.Evaluate(currentTime);
			this._isInfantryFormation.Evaluate(currentTime);
			this._hasShield.Evaluate(currentTime);
			this._isRangedFormation.Evaluate(currentTime);
			this._isCavalryFormation.Evaluate(currentTime);
			this._isRangedCavalryFormation.Evaluate(currentTime);
			this._isMeleeFormation.Evaluate(currentTime);
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x00049FA4 File Offset: 0x000481A4
		public void ForceExpireCavalryUnitRatio()
		{
			this._cavalryUnitRatio.Expire();
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x00049FB4 File Offset: 0x000481B4
		public void Expire()
		{
			this._formationPower.Expire();
			this._formationMeleeFightingPower.Expire();
			this._estimatedDirection.Expire();
			this._averageAllyPosition.Expire();
			this._idealAverageDisplacement.Expire();
			this._localAllyUnits.Expire();
			this._localEnemyUnits.Expire();
			this._mainClass.Expire();
			this._infantryUnitRatio.Expire();
			this._hasShieldUnitRatio.Expire();
			this._rangedUnitRatio.Expire();
			this._cavalryUnitRatio.Expire();
			this._rangedCavalryUnitRatio.Expire();
			this._isMeleeFormation.Expire();
			this._isInfantryFormation.Expire();
			this._hasShield.Expire();
			this._isRangedFormation.Expire();
			this._isCavalryFormation.Expire();
			this._isRangedCavalryFormation.Expire();
			this._movementSpeedMaximum.Expire();
			this._maximumMissileRange.Expire();
			this._missileRangeAdjusted.Expire();
			this._localInfantryUnitRatio.Expire();
			this._localRangedUnitRatio.Expire();
			this._localCavalryUnitRatio.Expire();
			this._localRangedCavalryUnitRatio.Expire();
			this._localAllyPower.Expire();
			this._localEnemyPower.Expire();
			this._localPowerRatio.Expire();
			this._casualtyRatio.Expire();
			this._isUnderRangedAttack.Expire();
			this._underRangedAttackRatio.Expire();
			this._makingRangedAttackRatio.Expire();
			this._mainFormation.Expire();
			this._mainFormationReliabilityFactor.Expire();
			this._weightedAverageEnemyPosition.Expire();
			this._closestSignificantlyLargeEnemyFormation.Expire();
			this._fastestSignificantlyLargeEnemyFormation.Expire();
			this._highGroundCloseToForeseenBattleGround.Expire();
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x0004A170 File Offset: 0x00048370
		public void ExpireAfterUnitAddRemove()
		{
			this._formationPower.Expire();
			float currentTime = Mission.Current.CurrentTime;
			this._infantryUnitRatio.Evaluate(currentTime);
			this._hasShieldUnitRatio.Evaluate(currentTime);
			this._rangedUnitRatio.Evaluate(currentTime);
			this._cavalryUnitRatio.Evaluate(currentTime);
			this._rangedCavalryUnitRatio.Evaluate(currentTime);
			this._isMeleeFormation.Evaluate(currentTime);
			this._isInfantryFormation.Evaluate(currentTime);
			this._hasShield.Evaluate(currentTime);
			this._isRangedFormation.Evaluate(currentTime);
			this._isCavalryFormation.Evaluate(currentTime);
			this._isRangedCavalryFormation.Evaluate(currentTime);
			this._mainClass.Evaluate(currentTime);
			if (this.Formation.CountOfUnits == 0)
			{
				this._infantryUnitRatio.SetValue(0f, currentTime);
				this._hasShieldUnitRatio.SetValue(0f, currentTime);
				this._rangedUnitRatio.SetValue(0f, currentTime);
				this._cavalryUnitRatio.SetValue(0f, currentTime);
				this._rangedCavalryUnitRatio.SetValue(0f, currentTime);
				this._isMeleeFormation.SetValue(false, currentTime);
				this._isInfantryFormation.SetValue(true, currentTime);
				this._hasShield.SetValue(false, currentTime);
				this._isRangedFormation.SetValue(false, currentTime);
				this._isCavalryFormation.SetValue(false, currentTime);
				this._isRangedCavalryFormation.SetValue(false, currentTime);
			}
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0004A2D6 File Offset: 0x000484D6
		private void InitializeTelemetryScopeNames()
		{
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x0004A2D8 File Offset: 0x000484D8
		public float GetClassWeightedFactor(float infantryWeight, float rangedWeight, float cavalryWeight, float rangedCavalryWeight)
		{
			return this.InfantryUnitRatio * infantryWeight + this.RangedUnitRatio * rangedWeight + this.CavalryUnitRatio * cavalryWeight + this.RangedCavalryUnitRatio * rangedCavalryWeight;
		}

		// Token: 0x04000508 RID: 1288
		public readonly Formation Formation;

		// Token: 0x04000509 RID: 1289
		private readonly QueryData<float> _formationPower;

		// Token: 0x0400050A RID: 1290
		private readonly QueryData<float> _formationMeleeFightingPower;

		// Token: 0x0400050B RID: 1291
		private readonly QueryData<Vec2> _estimatedDirection;

		// Token: 0x0400050C RID: 1292
		private readonly QueryData<float> _estimatedInterval;

		// Token: 0x0400050D RID: 1293
		private readonly QueryData<Vec2> _averageAllyPosition;

		// Token: 0x0400050E RID: 1294
		private readonly QueryData<float> _idealAverageDisplacement;

		// Token: 0x0400050F RID: 1295
		private readonly QueryData<MBList<Agent>> _localAllyUnits;

		// Token: 0x04000510 RID: 1296
		private readonly QueryData<MBList<Agent>> _localEnemyUnits;

		// Token: 0x04000511 RID: 1297
		private readonly QueryData<FormationClass> _mainClass;

		// Token: 0x04000512 RID: 1298
		private readonly QueryData<float> _infantryUnitRatio;

		// Token: 0x04000513 RID: 1299
		private readonly QueryData<float> _hasShieldUnitRatio;

		// Token: 0x04000514 RID: 1300
		private readonly QueryData<float> _hasThrowingUnitRatio;

		// Token: 0x04000515 RID: 1301
		private readonly QueryData<float> _rangedUnitRatio;

		// Token: 0x04000516 RID: 1302
		private readonly QueryData<int> _insideCastleUnitCountIncludingUnpositioned;

		// Token: 0x04000517 RID: 1303
		private readonly QueryData<int> _insideCastleUnitCountPositioned;

		// Token: 0x04000518 RID: 1304
		private readonly QueryData<float> _cavalryUnitRatio;

		// Token: 0x04000519 RID: 1305
		private readonly QueryData<float> _rangedCavalryUnitRatio;

		// Token: 0x0400051A RID: 1306
		private readonly QueryData<bool> _isMeleeFormation;

		// Token: 0x0400051B RID: 1307
		private readonly QueryData<bool> _isInfantryFormation;

		// Token: 0x0400051C RID: 1308
		private readonly QueryData<bool> _hasShield;

		// Token: 0x0400051D RID: 1309
		private readonly QueryData<bool> _hasThrowing;

		// Token: 0x0400051E RID: 1310
		private readonly QueryData<bool> _isRangedFormation;

		// Token: 0x0400051F RID: 1311
		private readonly QueryData<bool> _isCavalryFormation;

		// Token: 0x04000520 RID: 1312
		private readonly QueryData<bool> _isRangedCavalryFormation;

		// Token: 0x04000521 RID: 1313
		private readonly QueryData<float> _movementSpeedMaximum;

		// Token: 0x04000522 RID: 1314
		private readonly QueryData<float> _maximumMissileRange;

		// Token: 0x04000523 RID: 1315
		private readonly QueryData<float> _missileRangeAdjusted;

		// Token: 0x04000524 RID: 1316
		private readonly QueryData<float> _localInfantryUnitRatio;

		// Token: 0x04000525 RID: 1317
		private readonly QueryData<float> _localRangedUnitRatio;

		// Token: 0x04000526 RID: 1318
		private readonly QueryData<float> _localCavalryUnitRatio;

		// Token: 0x04000527 RID: 1319
		private readonly QueryData<float> _localRangedCavalryUnitRatio;

		// Token: 0x04000528 RID: 1320
		private readonly QueryData<float> _localAllyPower;

		// Token: 0x04000529 RID: 1321
		private readonly QueryData<float> _localEnemyPower;

		// Token: 0x0400052A RID: 1322
		private readonly QueryData<float> _localPowerRatio;

		// Token: 0x0400052B RID: 1323
		private readonly QueryData<float> _casualtyRatio;

		// Token: 0x0400052C RID: 1324
		private readonly QueryData<bool> _hasRecentlyTakenRangedDamage;

		// Token: 0x0400052D RID: 1325
		private readonly QueryData<bool> _isUnderRangedAttack;

		// Token: 0x0400052E RID: 1326
		private readonly QueryData<float> _underRangedAttackRatio;

		// Token: 0x0400052F RID: 1327
		private readonly QueryData<float> _makingRangedAttackRatio;

		// Token: 0x04000530 RID: 1328
		private readonly QueryData<Formation> _mainFormation;

		// Token: 0x04000531 RID: 1329
		private readonly QueryData<float> _mainFormationReliabilityFactor;

		// Token: 0x04000532 RID: 1330
		private readonly QueryData<Vec2> _weightedAverageEnemyPosition;

		// Token: 0x04000533 RID: 1331
		private readonly QueryData<Agent> _closestEnemyAgent;

		// Token: 0x04000534 RID: 1332
		private readonly QueryData<Formation> _closestSignificantlyLargeEnemyFormation;

		// Token: 0x04000535 RID: 1333
		private readonly QueryData<Formation> _fastestSignificantlyLargeEnemyFormation;

		// Token: 0x04000536 RID: 1334
		private readonly QueryData<Vec2> _highGroundCloseToForeseenBattleGround;

		// Token: 0x04000537 RID: 1335
		private readonly QueryData<bool> _isUnderCavalryChargeFromFront;
	}
}
