using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000146 RID: 326
	public class TransposedLineFormation : LineFormation
	{
		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x000309DB File Offset: 0x0002EBDB
		public override float IntervalMultiplier
		{
			get
			{
				return 1.5f;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x000309E2 File Offset: 0x0002EBE2
		public override float DistanceMultiplier
		{
			get
			{
				return 1.5f;
			}
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x000309E9 File Offset: 0x0002EBE9
		public TransposedLineFormation(IFormation owner) : base(owner, true)
		{
			base.IsStaggered = false;
			this.IsTransforming = true;
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00030A01 File Offset: 0x0002EC01
		public override IFormationArrangement Clone(IFormation formation)
		{
			return new TransposedLineFormation(formation);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x00030A0C File Offset: 0x0002EC0C
		public override void RearrangeFrom(IFormationArrangement arrangement)
		{
			ColumnFormation columnFormation;
			if ((columnFormation = (arrangement as ColumnFormation)) != null)
			{
				base.FormFromFlankWidth(columnFormation.ColumnCount, false);
			}
			else
			{
				int num = MathF.Ceiling(MathF.Sqrt((float)(arrangement.UnitCount / ColumnFormation.ArrangementAspectRatio)));
				if (num > 0 && (float)(arrangement.UnitCount / num - 1) * (base.UnitDiameter + base.Distance) + base.UnitDiameter > 100f)
				{
					(this.owner as Formation).SetPositioning(null, null, new int?(0));
				}
				base.FormFromFlankWidth(num, false);
			}
			base.RearrangeFrom(arrangement);
		}
	}
}
