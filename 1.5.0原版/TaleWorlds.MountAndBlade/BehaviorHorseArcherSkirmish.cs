using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200011C RID: 284
	public class BehaviorHorseArcherSkirmish : BehaviorComponent
	{
		// Token: 0x06000E44 RID: 3652 RVA: 0x000202BC File Offset: 0x0001E4BC
		public BehaviorHorseArcherSkirmish(Formation formation) : base(formation)
		{
			this.CalculateCurrentOrder();
			base.BehaviorCoherence = 0.5f;
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x000202DD File Offset: 0x0001E4DD
		protected override float GetAiWeight()
		{
			if (!this._isEnemyReachable)
			{
				return 0.09f;
			}
			return 0.9f;
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x000202F4 File Offset: 0x0001E4F4
		protected override void OnBehaviorActivatedAux()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0002035C File Offset: 0x0001E55C
		protected override void CalculateCurrentOrder()
		{
			WorldPosition position = base.Formation.CachedMedianPosition;
			this._isEnemyReachable = (base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null && (!(base.Formation.Team.TeamAI is TeamAISiegeComponent) || !TeamAISiegeComponent.IsFormationInsideCastle(base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation, false, 0.4f)));
			Vec2 cachedAveragePosition = base.Formation.CachedAveragePosition;
			if (!this._isEnemyReachable)
			{
				position.SetVec2(cachedAveragePosition);
			}
			else
			{
				WorldPosition cachedMedianPosition = base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition;
				int num = 0;
				Vec2 vec = Vec2.Zero;
				foreach (Formation formation in base.Formation.Team.FormationsIncludingSpecialAndEmpty)
				{
					if (formation != base.Formation && formation.CountOfUnits > 0)
					{
						num++;
						vec += formation.CachedMedianPosition.AsVec2;
					}
				}
				if (num > 0)
				{
					vec /= (float)num;
				}
				else
				{
					vec = cachedAveragePosition;
				}
				WorldPosition medianTargetFormationPosition = base.Formation.QuerySystem.Team.MedianTargetFormationPosition;
				Vec2 v = (medianTargetFormationPosition.AsVec2 - vec).Normalized();
				float missileRangeAdjusted = base.Formation.QuerySystem.MissileRangeAdjusted;
				if (this._rushMode)
				{
					float num2 = cachedAveragePosition.DistanceSquared(cachedMedianPosition.AsVec2);
					if (num2 > base.Formation.QuerySystem.MissileRangeAdjusted * base.Formation.QuerySystem.MissileRangeAdjusted)
					{
						position = medianTargetFormationPosition;
						position.SetVec2(position.AsVec2 - v * (missileRangeAdjusted - (10f + base.Formation.Depth * 0.5f)));
					}
					else if (base.Formation.CachedClosestEnemyFormation.IsCavalryFormation || num2 <= 400f || base.Formation.QuerySystem.UnderRangedAttackRatio >= 0.4f)
					{
						position = base.Formation.QuerySystem.Team.MedianPosition;
						position.SetVec2(vec - (((num > 0) ? 30f : 80f) + base.Formation.Depth) * v);
						this._rushMode = false;
					}
					else
					{
						position = base.Formation.QuerySystem.Team.MedianPosition;
						Vec2 v2 = (cachedMedianPosition.AsVec2 - cachedAveragePosition).Normalized();
						position.SetVec2(cachedMedianPosition.AsVec2 - v2 * (missileRangeAdjusted - (10f + base.Formation.Depth * 0.5f)));
					}
				}
				else
				{
					if (num > 0)
					{
						position = base.Formation.QuerySystem.Team.MedianPosition;
						position.SetVec2(vec - (30f + base.Formation.Depth) * v);
					}
					else
					{
						position = base.Formation.CachedClosestEnemyFormation.Formation.CachedMedianPosition;
						position.SetVec2(position.AsVec2 - 80f * v);
					}
					if (position.AsVec2.DistanceSquared(cachedAveragePosition) <= 400f)
					{
						position = medianTargetFormationPosition;
						position.SetVec2(position.AsVec2 - v * (missileRangeAdjusted - (10f + base.Formation.Depth * 0.5f)));
						this._rushMode = true;
					}
				}
			}
			base.CurrentOrder = MovementOrder.MovementOrderMove(position);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00020728 File Offset: 0x0001E928
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x0400036B RID: 875
		private bool _rushMode;

		// Token: 0x0400036C RID: 876
		private bool _isEnemyReachable = true;
	}
}
