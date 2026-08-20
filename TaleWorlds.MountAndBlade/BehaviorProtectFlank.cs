using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200011E RID: 286
	public class BehaviorProtectFlank : BehaviorComponent
	{
		// Token: 0x06000E4E RID: 3662 RVA: 0x00020D2C File Offset: 0x0001EF2C
		public BehaviorProtectFlank(Formation formation) : base(formation)
		{
			this._protectFlankState = BehaviorProtectFlank.BehaviorState.HoldingFlank;
			this._behaviorSide = formation.AI.Side;
			this._mainFormation = formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation);
			this.CalculateCurrentOrder();
			base.CurrentOrder = this._movementOrder;
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00020DA0 File Offset: 0x0001EFA0
		protected override void CalculateCurrentOrder()
		{
			if (this._mainFormation == null || base.Formation.AI.IsMainFormation || base.Formation.CachedClosestEnemyFormation == null)
			{
				base.CurrentOrder = MovementOrder.MovementOrderStop;
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
				return;
			}
			if (this._protectFlankState == BehaviorProtectFlank.BehaviorState.HoldingFlank || this._protectFlankState == BehaviorProtectFlank.BehaviorState.Returning)
			{
				Vec2 direction = this._mainFormation.Direction;
				Vec2 v = (base.Formation.QuerySystem.Team.MedianTargetFormationPosition.AsVec2 - this._mainFormation.CachedMedianPosition.AsVec2).Normalized();
				Vec2 vec;
				if (this._behaviorSide == FormationAI.BehaviorSide.Right || this.FlankSide == FormationAI.BehaviorSide.Right)
				{
					vec = this._mainFormation.CurrentPosition + v.RightVec().Normalized() * (this._mainFormation.Width + base.Formation.Width + 10f);
					vec -= v * (this._mainFormation.Depth + base.Formation.Depth);
				}
				else if (this._behaviorSide == FormationAI.BehaviorSide.Left || this.FlankSide == FormationAI.BehaviorSide.Left)
				{
					vec = this._mainFormation.CurrentPosition + v.LeftVec().Normalized() * (this._mainFormation.Width + base.Formation.Width + 10f);
					vec -= v * (this._mainFormation.Depth + base.Formation.Depth);
				}
				else
				{
					vec = this._mainFormation.CurrentPosition + v * ((this._mainFormation.Depth + base.Formation.Depth) * 0.5f + 10f);
				}
				WorldPosition cachedMedianPosition = this._mainFormation.CachedMedianPosition;
				cachedMedianPosition.SetVec2(vec);
				this._movementOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
				base.CurrentOrder = this._movementOrder;
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(direction);
			}
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00020FB8 File Offset: 0x0001F1B8
		private void CheckAndChangeState()
		{
			Vec2 position = this._movementOrder.GetPosition(base.Formation);
			switch (this._protectFlankState)
			{
			case BehaviorProtectFlank.BehaviorState.HoldingFlank:
			{
				FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
				if (cachedClosestEnemyFormation != null)
				{
					float num = 50f + (base.Formation.Depth + cachedClosestEnemyFormation.Formation.Depth) / 2f;
					if (cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2.DistanceSquared(position) < num * num)
					{
						this._chargeToTargetOrder = MovementOrder.MovementOrderChargeToTarget(cachedClosestEnemyFormation.Formation);
						base.CurrentOrder = this._chargeToTargetOrder;
						this._protectFlankState = BehaviorProtectFlank.BehaviorState.Charging;
						return;
					}
				}
				break;
			}
			case BehaviorProtectFlank.BehaviorState.Charging:
			{
				FormationQuerySystem cachedClosestEnemyFormation2 = base.Formation.CachedClosestEnemyFormation;
				if (cachedClosestEnemyFormation2 == null)
				{
					base.CurrentOrder = this._movementOrder;
					this._protectFlankState = BehaviorProtectFlank.BehaviorState.Returning;
					return;
				}
				float num2 = 60f + (base.Formation.Depth + cachedClosestEnemyFormation2.Formation.Depth) / 2f;
				if (base.Formation.CachedAveragePosition.DistanceSquared(position) > num2 * num2)
				{
					base.CurrentOrder = this._movementOrder;
					this._protectFlankState = BehaviorProtectFlank.BehaviorState.Returning;
					return;
				}
				break;
			}
			case BehaviorProtectFlank.BehaviorState.Returning:
				if (base.Formation.CachedAveragePosition.DistanceSquared(position) < 400f)
				{
					this._protectFlankState = BehaviorProtectFlank.BehaviorState.HoldingFlank;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00021110 File Offset: 0x0001F310
		public override void OnValidBehaviorSideChanged()
		{
			base.OnValidBehaviorSideChanged();
			this._mainFormation = base.Formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation);
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00021160 File Offset: 0x0001F360
		public override void TickOccasionally()
		{
			this.CheckAndChangeState();
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			if (this._protectFlankState == BehaviorProtectFlank.BehaviorState.HoldingFlank && base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null && base.Formation.CachedAveragePosition.DistanceSquared(base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition.AsVec2) > 1600f && base.Formation.QuerySystem.UnderRangedAttackRatio > 0.2f - ((base.Formation.ArrangementOrder.OrderEnum == ArrangementOrder.ArrangementOrderEnum.Loose) ? 0.1f : 0f))
			{
				base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
				return;
			}
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00021250 File Offset: 0x0001F450
		protected override void OnBehaviorActivatedAux()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000212B8 File Offset: 0x0001F4B8
		public override TextObject GetBehaviorString()
		{
			TextObject behaviorString = base.GetBehaviorString();
			TextObject variable = GameTexts.FindText("str_formation_ai_side_strings", base.Formation.AI.Side.ToString());
			behaviorString.SetTextVariable("IS_GENERAL_SIDE", "0");
			behaviorString.SetTextVariable("SIDE_STRING", variable);
			if (this._mainFormation != null)
			{
				behaviorString.SetTextVariable("AI_SIDE", GameTexts.FindText("str_formation_ai_side_strings", this._mainFormation.AI.Side.ToString()));
				behaviorString.SetTextVariable("CLASS", GameTexts.FindText("str_formation_class_string", this._mainFormation.PhysicalClass.GetName()));
			}
			return behaviorString;
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00021378 File Offset: 0x0001F578
		protected override float GetAiWeight()
		{
			if (this._mainFormation == null || !this._mainFormation.AI.IsMainFormation)
			{
				this._mainFormation = base.Formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation);
			}
			if (this._mainFormation == null || base.Formation.AI.IsMainFormation)
			{
				return 0f;
			}
			return 1.2f;
		}

		// Token: 0x0400036F RID: 879
		private Formation _mainFormation;

		// Token: 0x04000370 RID: 880
		public FormationAI.BehaviorSide FlankSide;

		// Token: 0x04000371 RID: 881
		private BehaviorProtectFlank.BehaviorState _protectFlankState;

		// Token: 0x04000372 RID: 882
		private MovementOrder _movementOrder;

		// Token: 0x04000373 RID: 883
		private MovementOrder _chargeToTargetOrder;

		// Token: 0x02000442 RID: 1090
		private enum BehaviorState
		{
			// Token: 0x040019A5 RID: 6565
			HoldingFlank,
			// Token: 0x040019A6 RID: 6566
			Charging,
			// Token: 0x040019A7 RID: 6567
			Returning
		}
	}
}
