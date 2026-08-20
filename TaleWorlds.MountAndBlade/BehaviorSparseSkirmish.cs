using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000134 RID: 308
	public class BehaviorSparseSkirmish : BehaviorComponent
	{
		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x00026ED2 File Offset: 0x000250D2
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x00026EDA File Offset: 0x000250DA
		public GameEntity ArcherPosition
		{
			get
			{
				return this._archerPosition;
			}
			set
			{
				if (this._archerPosition != value)
				{
					this.SetArcherPosition(value);
				}
			}
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00026EF4 File Offset: 0x000250F4
		private void SetArcherPosition(GameEntity value)
		{
			this._archerPosition = value;
			if (!(this._archerPosition != null))
			{
				this._tacticalArcherPosition = null;
				WorldPosition cachedMedianPosition = base.Formation.CachedMedianPosition;
				cachedMedianPosition.SetVec2(base.Formation.CurrentPosition);
				base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
				return;
			}
			this._tacticalArcherPosition = this._archerPosition.GetFirstScriptOfType<TacticalPosition>();
			if (this._tacticalArcherPosition != null)
			{
				base.CurrentOrder = MovementOrder.MovementOrderMove(this._tacticalArcherPosition.Position);
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(this._tacticalArcherPosition.Direction);
				return;
			}
			base.CurrentOrder = MovementOrder.MovementOrderMove(this._archerPosition.GlobalPosition.ToWorldPosition());
			this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00026FBF File Offset: 0x000251BF
		public BehaviorSparseSkirmish(Formation formation) : base(formation)
		{
			this.SetArcherPosition(this._archerPosition);
			base.BehaviorCoherence = 0f;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00026FE0 File Offset: 0x000251E0
		public override void TickOccasionally()
		{
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			if (this._tacticalArcherPosition != null)
			{
				base.Formation.SetFormOrder(FormOrder.FormOrderCustom(this._tacticalArcherPosition.Width), true);
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00027034 File Offset: 0x00025234
		protected override void OnBehaviorActivatedAux()
		{
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWider, true);
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x00027094 File Offset: 0x00025294
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0002709B File Offset: 0x0002529B
		protected override float GetAiWeight()
		{
			return 2f;
		}

		// Token: 0x0400039F RID: 927
		private GameEntity _archerPosition;

		// Token: 0x040003A0 RID: 928
		private TacticalPosition _tacticalArcherPosition;
	}
}
