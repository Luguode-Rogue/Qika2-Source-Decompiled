using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200014F RID: 335
	public enum OrderType
	{
		// Token: 0x0400040A RID: 1034
		None,
		// Token: 0x0400040B RID: 1035
		Move,
		// Token: 0x0400040C RID: 1036
		MoveToLineSegment,
		// Token: 0x0400040D RID: 1037
		MoveToLineSegmentWithHorizontalLayout,
		// Token: 0x0400040E RID: 1038
		Charge,
		// Token: 0x0400040F RID: 1039
		ChargeWithTarget,
		// Token: 0x04000410 RID: 1040
		StandYourGround,
		// Token: 0x04000411 RID: 1041
		FollowMe,
		// Token: 0x04000412 RID: 1042
		FollowEntity,
		// Token: 0x04000413 RID: 1043
		Retreat,
		// Token: 0x04000414 RID: 1044
		AdvanceTenPaces,
		// Token: 0x04000415 RID: 1045
		FallBackTenPaces,
		// Token: 0x04000416 RID: 1046
		Advance,
		// Token: 0x04000417 RID: 1047
		FallBack,
		// Token: 0x04000418 RID: 1048
		LookAtEnemy,
		// Token: 0x04000419 RID: 1049
		LookAtDirection,
		// Token: 0x0400041A RID: 1050
		ArrangementLine,
		// Token: 0x0400041B RID: 1051
		ArrangementCloseOrder,
		// Token: 0x0400041C RID: 1052
		ArrangementLoose,
		// Token: 0x0400041D RID: 1053
		ArrangementCircular,
		// Token: 0x0400041E RID: 1054
		ArrangementSchiltron,
		// Token: 0x0400041F RID: 1055
		ArrangementVee,
		// Token: 0x04000420 RID: 1056
		ArrangementColumn,
		// Token: 0x04000421 RID: 1057
		ArrangementScatter,
		// Token: 0x04000422 RID: 1058
		FormCustom,
		// Token: 0x04000423 RID: 1059
		FormDeep,
		// Token: 0x04000424 RID: 1060
		FormWide,
		// Token: 0x04000425 RID: 1061
		FormWider,
		// Token: 0x04000426 RID: 1062
		CohesionHigh,
		// Token: 0x04000427 RID: 1063
		CohesionMedium,
		// Token: 0x04000428 RID: 1064
		CohesionLow,
		// Token: 0x04000429 RID: 1065
		HoldFire,
		// Token: 0x0400042A RID: 1066
		FireAtWill,
		// Token: 0x0400042B RID: 1067
		RideFree,
		// Token: 0x0400042C RID: 1068
		Mount,
		// Token: 0x0400042D RID: 1069
		Dismount,
		// Token: 0x0400042E RID: 1070
		AIControlOn,
		// Token: 0x0400042F RID: 1071
		AIControlOff,
		// Token: 0x04000430 RID: 1072
		Transfer,
		// Token: 0x04000431 RID: 1073
		Use,
		// Token: 0x04000432 RID: 1074
		AttackEntity,
		// Token: 0x04000433 RID: 1075
		PointDefence,
		// Token: 0x04000434 RID: 1076
		Count
	}
}
