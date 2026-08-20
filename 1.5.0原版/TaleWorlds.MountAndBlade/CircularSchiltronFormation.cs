using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200013E RID: 318
	public class CircularSchiltronFormation : CircularFormation
	{
		// Token: 0x06000F67 RID: 3943 RVA: 0x0002A1B9 File Offset: 0x000283B9
		public CircularSchiltronFormation(IFormation owner) : base(owner)
		{
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x0002A1C2 File Offset: 0x000283C2
		public override IFormationArrangement Clone(IFormation formation)
		{
			return new CircularSchiltronFormation(formation);
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0002A1CC File Offset: 0x000283CC
		public override float MaximumWidth
		{
			get
			{
				int unitCountWithOverride = base.GetUnitCountWithOverride();
				int currentMaximumRankCount = base.GetCurrentMaximumRankCount(unitCountWithOverride);
				float radialInterval = this.owner.MaximumInterval + base.UnitDiameter;
				float distanceInterval = this.owner.MaximumDistance + base.UnitDiameter;
				return base.GetCircumferenceAux(unitCountWithOverride, currentMaximumRankCount, radialInterval, distanceInterval) / 3.1415927f;
			}
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x0002A220 File Offset: 0x00028420
		public void Form()
		{
			int unitCountWithOverride = base.GetUnitCountWithOverride();
			int currentMaximumRankCount = base.GetCurrentMaximumRankCount(unitCountWithOverride);
			float circumferenceFromRankCount = base.GetCircumferenceFromRankCount(currentMaximumRankCount);
			base.FormFromCircumference(circumferenceFromRankCount);
		}
	}
}
