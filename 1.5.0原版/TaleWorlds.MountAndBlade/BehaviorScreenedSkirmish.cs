using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000128 RID: 296
	public class BehaviorScreenedSkirmish : BehaviorComponent
	{
		// Token: 0x06000E91 RID: 3729 RVA: 0x00022C80 File Offset: 0x00020E80
		public BehaviorScreenedSkirmish(Formation formation) : base(formation)
		{
			this._behaviorSide = formation.AI.Side;
			this._mainFormation = formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation);
			this.CalculateCurrentOrder();
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00022CE8 File Offset: 0x00020EE8
		protected override void CalculateCurrentOrder()
		{
			Vec2 vec2;
			if (base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null && this._mainFormation != null)
			{
				Vec2 vec = (base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized();
				Vec2 v = (this._mainFormation.CachedMedianPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized();
				vec2 = ((vec.DotProduct(v) > 0.5f) ? this._mainFormation.FacingOrder.GetDirection(this._mainFormation, null) : vec);
			}
			else
			{
				vec2 = base.Formation.Direction;
			}
			WorldPosition cachedMedianPosition;
			if (this._mainFormation == null)
			{
				cachedMedianPosition = base.Formation.CachedMedianPosition;
				cachedMedianPosition.SetVec2(base.Formation.CachedAveragePosition);
			}
			else
			{
				cachedMedianPosition = this._mainFormation.CachedMedianPosition;
				cachedMedianPosition.SetVec2(cachedMedianPosition.AsVec2 - vec2 * ((this._mainFormation.Depth + base.Formation.Depth) * 0.5f));
			}
			if (!base.CurrentOrder.CreateNewOrderWorldPositionMT(base.Formation, WorldPosition.WorldPositionEnforcedCache.None).IsValid || (base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null && (!base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.IsRangedCavalryFormation || base.Formation.CachedAveragePosition.DistanceSquared(base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition.GetNavMeshVec3().AsVec2) >= base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.MissileRangeAdjusted * base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.MissileRangeAdjusted || base.CurrentOrder.CreateNewOrderWorldPositionMT(base.Formation, WorldPosition.WorldPositionEnforcedCache.NavMeshVec3).GetNavMeshVec3().DistanceSquared(cachedMedianPosition.GetNavMeshVec3()) >= base.Formation.Depth * base.Formation.Depth)))
			{
				base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
			}
			if (!this.CurrentFacingOrder.GetDirection(base.Formation, null).IsValid || this.CurrentFacingOrder.OrderEnum == FacingOrder.FacingOrderEnum.LookAtEnemy || base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation == null || base.Formation.CachedAveragePosition.DistanceSquared(base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition.GetNavMeshVec3().AsVec2) >= base.Formation.QuerySystem.MissileRangeAdjusted * base.Formation.QuerySystem.MissileRangeAdjusted || (!base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.IsRangedCavalryFormation && this.CurrentFacingOrder.GetDirection(base.Formation, null).DotProduct(vec2) <= MBMath.Lerp(0.5f, 1f, 1f - MBMath.ClampFloat(base.Formation.Width, 1f, 20f) * 0.05f, 1E-05f)))
			{
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(vec2);
			}
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00023060 File Offset: 0x00021260
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			bool flag = cachedClosestEnemyFormation == null || this._mainFormation.CachedMedianPosition.AsVec2.DistanceSquared(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2) <= base.Formation.CachedAveragePosition.DistanceSquared(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2) || base.Formation.CachedAveragePosition.DistanceSquared(base.CurrentOrder.GetPosition(base.Formation)) <= (this._mainFormation.Depth + base.Formation.Depth) * (this._mainFormation.Depth + base.Formation.Depth) * 0.25f;
			if (flag != this._isFireAtWill)
			{
				this._isFireAtWill = flag;
				base.Formation.SetFiringOrder(this._isFireAtWill ? FiringOrder.FiringOrderFireAtWill : FiringOrder.FiringOrderHoldYourFire);
			}
			if (this._mainFormation != null && MathF.Abs(this._mainFormation.Width - base.Formation.Width) > 10f)
			{
				base.Formation.SetFormOrder(FormOrder.FormOrderCustom(this._mainFormation.Width), true);
			}
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000231DC File Offset: 0x000213DC
		protected override void OnBehaviorActivatedAux()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00023244 File Offset: 0x00021444
		public override TextObject GetBehaviorString()
		{
			TextObject behaviorString = base.GetBehaviorString();
			if (this._mainFormation != null)
			{
				behaviorString.SetTextVariable("AI_SIDE", GameTexts.FindText("str_formation_ai_side_strings", this._mainFormation.AI.Side.ToString()));
				behaviorString.SetTextVariable("CLASS", GameTexts.FindText("str_formation_class_string", this._mainFormation.PhysicalClass.GetName()));
			}
			return behaviorString;
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x000232BC File Offset: 0x000214BC
		protected override float GetAiWeight()
		{
			MovementOrder currentOrder = base.CurrentOrder;
			if (currentOrder == MovementOrder.MovementOrderStop)
			{
				this.CalculateCurrentOrder();
			}
			if (this._mainFormation == null || !this._mainFormation.AI.IsMainFormation)
			{
				this._mainFormation = base.Formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation);
			}
			if (this._behaviorSide != base.Formation.AI.Side)
			{
				this._behaviorSide = base.Formation.AI.Side;
			}
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			if (this._mainFormation == null || base.Formation.AI.IsMainFormation || cachedClosestEnemyFormation == null)
			{
				return 0f;
			}
			FormationQuerySystem querySystem = base.Formation.QuerySystem;
			float num = MBMath.Lerp(0.1f, 1f, MBMath.ClampFloat(querySystem.RangedUnitRatio + querySystem.RangedCavalryUnitRatio, 0f, 0.5f) * 2f, 1E-05f);
			float num2 = this._mainFormation.Direction.Normalized().DotProduct((cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2 - this._mainFormation.CachedMedianPosition.AsVec2).Normalized());
			float num3 = MBMath.LinearExtrapolation(0.5f, 1.1f, (num2 + 1f) / 2f);
			float value = base.Formation.CachedAveragePosition.Distance(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2) / cachedClosestEnemyFormation.MovementSpeedMaximum;
			float num4 = MBMath.Lerp(0.5f, 1.2f, (8f - MBMath.ClampFloat(value, 4f, 8f)) / 4f, 1E-05f);
			return num * base.Formation.QuerySystem.MainFormationReliabilityFactor * num3 * num4;
		}

		// Token: 0x0400037F RID: 895
		private Formation _mainFormation;

		// Token: 0x04000380 RID: 896
		private bool _isFireAtWill = true;
	}
}
