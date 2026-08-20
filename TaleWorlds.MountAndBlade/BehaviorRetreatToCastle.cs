using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000125 RID: 293
	public class BehaviorRetreatToCastle : BehaviorComponent
	{
		// Token: 0x06000E80 RID: 3712 RVA: 0x00022854 File Offset: 0x00020A54
		public BehaviorRetreatToCastle(Formation formation) : base(formation)
		{
			WorldPosition position = Mission.Current.DeploymentPlan.GetFormationPlan(formation.Team, FormationClass.Cavalry, false).CreateNewDeploymentWorldPosition(WorldPosition.WorldPositionEnforcedCache.GroundVec3);
			base.CurrentOrder = MovementOrder.MovementOrderMove(position);
			base.BehaviorCoherence = 0f;
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0002289D File Offset: 0x00020A9D
		public override void TickOccasionally()
		{
			base.TickOccasionally();
			if (base.Formation.AI.ActiveBehavior == this)
			{
				base.Formation.SetMovementOrder(base.CurrentOrder);
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x000228C9 File Offset: 0x00020AC9
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x000228D0 File Offset: 0x00020AD0
		protected override float GetAiWeight()
		{
			return 1f;
		}
	}
}
