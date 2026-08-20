using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000126 RID: 294
	public class BehaviorRetreatToKeep : BehaviorComponent
	{
		// Token: 0x06000E84 RID: 3716 RVA: 0x000228D7 File Offset: 0x00020AD7
		public BehaviorRetreatToKeep(Formation formation) : base(formation)
		{
			base.CurrentOrder = MovementOrder.MovementOrderRetreat;
			base.BehaviorCoherence = 0f;
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x000228F6 File Offset: 0x00020AF6
		public override void TickOccasionally()
		{
			base.TickOccasionally();
			if (base.Formation.AI.ActiveBehavior == this)
			{
				base.Formation.SetMovementOrder(base.CurrentOrder);
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x00022922 File Offset: 0x00020B22
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00022929 File Offset: 0x00020B29
		protected override float GetAiWeight()
		{
			return 1f;
		}
	}
}
