using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D6 RID: 214
	public struct NavalShipDeploymentLimit
	{
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x0007C0C4 File Offset: 0x0007A2C4
		public bool IsValid
		{
			get
			{
				return this.NetDeploymentLimit > 0;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x0007C0CF File Offset: 0x0007A2CF
		public int NetDeploymentLimit
		{
			get
			{
				return MathF.Min(MathF.Min(this.PartiesLimit, this.SkeletalCrewLimit), this.BattleAllocationLimit);
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x0007C0ED File Offset: 0x0007A2ED
		public int NetDeploymentLimitWithoutSkeletal
		{
			get
			{
				return MathF.Min(this.PartiesLimit, this.BattleAllocationLimit);
			}
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0007C100 File Offset: 0x0007A300
		public NavalShipDeploymentLimit(int partiesLimit, int skeletalCrewLimit, int battleAllocationLimit = 8)
		{
			this.PartiesLimit = partiesLimit;
			this.SkeletalCrewLimit = skeletalCrewLimit;
			this.BattleAllocationLimit = battleAllocationLimit;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0007C117 File Offset: 0x0007A317
		public NavalShipDeploymentLimit(int commonLimit)
		{
			this.PartiesLimit = commonLimit;
			this.SkeletalCrewLimit = commonLimit;
			this.BattleAllocationLimit = commonLimit;
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0007C12E File Offset: 0x0007A32E
		public static NavalShipDeploymentLimit Invalid()
		{
			return new NavalShipDeploymentLimit(0, 0, 0);
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0007C138 File Offset: 0x0007A338
		public static NavalShipDeploymentLimit Max()
		{
			return new NavalShipDeploymentLimit(8, 8, 8);
		}

		// Token: 0x040009E4 RID: 2532
		public readonly int PartiesLimit;

		// Token: 0x040009E5 RID: 2533
		public readonly int SkeletalCrewLimit;

		// Token: 0x040009E6 RID: 2534
		public readonly int BattleAllocationLimit;
	}
}
