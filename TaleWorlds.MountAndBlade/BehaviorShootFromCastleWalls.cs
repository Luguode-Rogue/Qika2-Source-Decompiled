using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200012E RID: 302
	public class BehaviorShootFromCastleWalls : BehaviorComponent
	{
		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x000250BE File Offset: 0x000232BE
		// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x000250C6 File Offset: 0x000232C6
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
					this.OnArcherPositionSet(value);
				}
			}
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x000250DD File Offset: 0x000232DD
		public BehaviorShootFromCastleWalls(Formation formation) : base(formation)
		{
			this.OnArcherPositionSet(this._archerPosition);
			base.BehaviorCoherence = 0f;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00025100 File Offset: 0x00023300
		private void OnArcherPositionSet(GameEntity value)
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
			this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(this._archerPosition.GetGlobalFrame().rotation.f.AsVec2);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x000251EC File Offset: 0x000233EC
		public override void TickOccasionally()
		{
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			if (this._tacticalArcherPosition != null)
			{
				base.Formation.SetFormOrder(FormOrder.FormOrderCustom(this._tacticalArcherPosition.Width), true);
			}
			foreach (Team team in base.Formation.Team.Mission.Teams)
			{
				if (team.IsEnemyOf(base.Formation.Team))
				{
					if (!this._areStrategicArcherAreasAbandoned)
					{
						if (team.QuerySystem.InsideWallsRatio > 0.6f)
						{
							base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
							this._areStrategicArcherAreasAbandoned = true;
							break;
						}
						break;
					}
					else
					{
						if (team.QuerySystem.InsideWallsRatio <= 0.4f)
						{
							base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
							this._areStrategicArcherAreasAbandoned = false;
							break;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00025304 File Offset: 0x00023504
		protected override void OnBehaviorActivatedAux()
		{
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x00025364 File Offset: 0x00023564
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0002536B File Offset: 0x0002356B
		protected override float GetAiWeight()
		{
			return 10f * (base.Formation.QuerySystem.RangedCavalryUnitRatio + base.Formation.QuerySystem.RangedUnitRatio);
		}

		// Token: 0x0400038E RID: 910
		private GameEntity _archerPosition;

		// Token: 0x0400038F RID: 911
		private TacticalPosition _tacticalArcherPosition;

		// Token: 0x04000390 RID: 912
		private bool _areStrategicArcherAreasAbandoned;
	}
}
