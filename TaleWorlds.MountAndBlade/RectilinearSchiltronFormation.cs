using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000147 RID: 327
	public class RectilinearSchiltronFormation : SquareFormation
	{
		// Token: 0x060010F5 RID: 4341 RVA: 0x00030AAC File Offset: 0x0002ECAC
		public RectilinearSchiltronFormation(IFormation owner) : base(owner)
		{
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x00030AB5 File Offset: 0x0002ECB5
		public override IFormationArrangement Clone(IFormation formation)
		{
			return new RectilinearSchiltronFormation(formation);
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x00030AC0 File Offset: 0x0002ECC0
		public override float MaximumWidth
		{
			get
			{
				int num;
				int maximumRankCount = SquareFormation.GetMaximumRankCount(base.GetUnitCountWithOverride(), out num);
				return SquareFormation.GetSideWidthFromUnitCount(base.GetUnitsPerSideFromRankCount(maximumRankCount), this.owner.MaximumInterval, base.UnitDiameter);
			}
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x00030AF8 File Offset: 0x0002ECF8
		public void Form()
		{
			int num;
			int maximumRankCount = SquareFormation.GetMaximumRankCount(base.GetUnitCountWithOverride(), out num);
			base.FormFromRankCount(maximumRankCount);
		}
	}
}
