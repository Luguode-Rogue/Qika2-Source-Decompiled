using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000113 RID: 275
	public class BehaviorDefendKeyPosition : BehaviorComponent
	{
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0001DEDF File Offset: 0x0001C0DF
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x0001DEEC File Offset: 0x0001C0EC
		public WorldPosition DefensePosition
		{
			get
			{
				return this._behaviorPosition.Value;
			}
			set
			{
				this._defensePosition = value;
			}
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0001DEF8 File Offset: 0x0001C0F8
		public BehaviorDefendKeyPosition(Formation formation) : base(formation)
		{
			this._behaviorPosition = new QueryData<WorldPosition>(() => Mission.Current.FindBestDefendingPosition(this.EnemyClusterPosition, this._defensePosition), 5f);
			this.CalculateCurrentOrder();
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0001DF44 File Offset: 0x0001C144
		protected override void CalculateCurrentOrder()
		{
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			Vec2 direction;
			if (cachedClosestEnemyFormation == null)
			{
				direction = base.Formation.Direction;
			}
			else
			{
				direction = ((base.Formation.Direction.DotProduct((cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized()) < 0.5f) ? (cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2 - base.Formation.CachedAveragePosition) : base.Formation.Direction).Normalized();
			}
			if (this.DefensePosition.IsValid)
			{
				base.CurrentOrder = MovementOrder.MovementOrderMove(this.DefensePosition);
			}
			else
			{
				WorldPosition cachedMedianPosition = base.Formation.CachedMedianPosition;
				cachedMedianPosition.SetVec2(base.Formation.CachedAveragePosition);
				base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
			}
			this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(direction);
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0001E050 File Offset: 0x0001C250
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			if (base.Formation.QuerySystem.HasShield && base.Formation.CachedAveragePosition.DistanceSquared(base.CurrentOrder.GetPosition(base.Formation)) < base.Formation.Depth * base.Formation.Depth * 4f)
			{
				base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
				return;
			}
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0001E0FE File Offset: 0x0001C2FE
		protected override void OnBehaviorActivatedAux()
		{
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0001E131 File Offset: 0x0001C331
		protected override float GetAiWeight()
		{
			return 10f;
		}

		// Token: 0x04000353 RID: 851
		private WorldPosition _defensePosition = WorldPosition.Invalid;

		// Token: 0x04000354 RID: 852
		public WorldPosition EnemyClusterPosition = WorldPosition.Invalid;

		// Token: 0x04000355 RID: 853
		private readonly QueryData<WorldPosition> _behaviorPosition;
	}
}
