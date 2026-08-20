using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000135 RID: 309
	public class BehaviorStop : BehaviorComponent
	{
		// Token: 0x06000F01 RID: 3841 RVA: 0x000270A2 File Offset: 0x000252A2
		public BehaviorStop(Formation formation) : base(formation)
		{
			base.CurrentOrder = MovementOrder.MovementOrderStop;
			base.BehaviorCoherence = 0f;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x000270C1 File Offset: 0x000252C1
		public override void TickOccasionally()
		{
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x000270D4 File Offset: 0x000252D4
		protected override void OnBehaviorActivatedAux()
		{
			base.Formation.SetArrangementOrder(base.Formation.QuerySystem.HasShield ? ArrangementOrder.ArrangementOrderShieldWall : ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			this._lastPlayerInformTime = Mission.Current.CurrentTime;
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0002712A File Offset: 0x0002532A
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00027131 File Offset: 0x00025331
		protected override float GetAiWeight()
		{
			return 0.01f;
		}
	}
}
