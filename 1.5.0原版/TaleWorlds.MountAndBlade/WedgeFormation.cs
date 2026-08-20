using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200014A RID: 330
	public class WedgeFormation : LineFormation
	{
		// Token: 0x0600111F RID: 4383 RVA: 0x0003158F File Offset: 0x0002F78F
		public WedgeFormation(IFormation owner) : base(owner, true)
		{
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00031599 File Offset: 0x0002F799
		public override IFormationArrangement Clone(IFormation formation)
		{
			return new WedgeFormation(formation);
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x000315A4 File Offset: 0x0002F7A4
		private int GetUnitCountOfRank(int rankIndex)
		{
			int b = rankIndex * 2 * 3 + 3;
			return MathF.Min(base.FileCount, b);
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x000315C8 File Offset: 0x0002F7C8
		protected override bool IsUnitPositionRestrained(int fileIndex, int rankIndex)
		{
			if (base.IsUnitPositionRestrained(fileIndex, rankIndex))
			{
				return true;
			}
			int unitCountOfRank = this.GetUnitCountOfRank(rankIndex);
			int num = (base.FileCount - unitCountOfRank) / 2;
			return fileIndex < num || fileIndex >= num + unitCountOfRank;
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00031604 File Offset: 0x0002F804
		protected override void MakeRestrainedPositionsUnavailable()
		{
			for (int i = 0; i < base.FileCount; i++)
			{
				for (int j = 0; j < base.RankCount; j++)
				{
					if (this.IsUnitPositionRestrained(i, j))
					{
						this.UnitPositionAvailabilities[i, j] = 1;
					}
				}
			}
		}
	}
}
