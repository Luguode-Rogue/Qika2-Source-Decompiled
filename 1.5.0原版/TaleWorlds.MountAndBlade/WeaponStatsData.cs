using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000398 RID: 920
	[EngineStruct("Weapon_stats_data", false, null)]
	public struct WeaponStatsData
	{
		// Token: 0x04001672 RID: 5746
		public MatrixFrame WeaponFrame;

		// Token: 0x04001673 RID: 5747
		public Vec3 RotationSpeed;

		// Token: 0x04001674 RID: 5748
		public ulong WeaponFlags;

		// Token: 0x04001675 RID: 5749
		public uint Properties;

		// Token: 0x04001676 RID: 5750
		public int WeaponClass;

		// Token: 0x04001677 RID: 5751
		public int AmmoClass;

		// Token: 0x04001678 RID: 5752
		public int ItemUsageIndex;

		// Token: 0x04001679 RID: 5753
		public int ThrustSpeed;

		// Token: 0x0400167A RID: 5754
		public int SwingSpeed;

		// Token: 0x0400167B RID: 5755
		public int MissileSpeed;

		// Token: 0x0400167C RID: 5756
		public int ShieldArmor;

		// Token: 0x0400167D RID: 5757
		public int ThrustDamage;

		// Token: 0x0400167E RID: 5758
		public int SwingDamage;

		// Token: 0x0400167F RID: 5759
		public int DefendSpeed;

		// Token: 0x04001680 RID: 5760
		public int Accuracy;

		// Token: 0x04001681 RID: 5761
		public int WeaponLength;

		// Token: 0x04001682 RID: 5762
		public float WeaponBalance;

		// Token: 0x04001683 RID: 5763
		public float SweetSpot;

		// Token: 0x04001684 RID: 5764
		public short MaxDataValue;

		// Token: 0x04001685 RID: 5765
		public short ReloadPhaseCount;

		// Token: 0x04001686 RID: 5766
		public int ThrustDamageType;

		// Token: 0x04001687 RID: 5767
		public int SwingDamageType;
	}
}
