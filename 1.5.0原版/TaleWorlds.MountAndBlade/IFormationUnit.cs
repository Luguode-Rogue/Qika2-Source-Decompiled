using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000144 RID: 324
	public interface IFormationUnit
	{
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001048 RID: 4168
		IFormationArrangement Formation { get; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001049 RID: 4169
		// (set) Token: 0x0600104A RID: 4170
		int FormationFileIndex { get; set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600104B RID: 4171
		// (set) Token: 0x0600104C RID: 4172
		int FormationRankIndex { get; set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600104D RID: 4173
		IFormationUnit FollowedUnit { get; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600104E RID: 4174
		bool IsShieldUsageEncouraged { get; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600104F RID: 4175
		bool IsPlayerUnit { get; }
	}
}
