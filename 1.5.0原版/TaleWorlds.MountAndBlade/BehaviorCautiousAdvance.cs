using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200010D RID: 269
	public sealed class BehaviorCautiousAdvance : BehaviorComponent
	{
		// Token: 0x06000DB8 RID: 3512 RVA: 0x0001B3F4 File Offset: 0x000195F4
		public BehaviorCautiousAdvance()
		{
			base.BehaviorCoherence = 1f;
			this._cantShootTimer = new Timer(0f, 0f, true);
			this._switchedToShieldWallTimer = new Timer(0f, 0f, true);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0001B468 File Offset: 0x00019668
		public BehaviorCautiousAdvance(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 1f;
			this._cantShootTimer = new Timer(0f, 0f, true);
			this._switchedToShieldWallTimer = new Timer(0f, 0f, true);
			this.CalculateCurrentOrder();
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0001B4E4 File Offset: 0x000196E4
		protected override void CalculateCurrentOrder()
		{
			WorldPosition cachedMedianPosition = base.Formation.CachedMedianPosition;
			bool flag = false;
			Vec2 vec;
			if (this._targetFormation == null || this._archerFormation == null)
			{
				vec = base.Formation.Direction;
				cachedMedianPosition.SetVec2(base.Formation.CachedAveragePosition);
			}
			else
			{
				vec = this._targetFormation.Formation.CachedMedianPosition.AsVec2 - base.Formation.CachedAveragePosition;
				float num = vec.Normalize();
				float num2 = this._archerFormation.QuerySystem.RangedUnitRatio * 0.5f / (float)this._archerFormation.Arrangement.RankCount;
				switch (this._behaviorState)
				{
				case BehaviorCautiousAdvance.BehaviorState.Approaching:
					if (num < this._cantShootDistance * 0.8f)
					{
						this._behaviorState = BehaviorCautiousAdvance.BehaviorState.Shooting;
						this._cantShoot = false;
						flag = true;
					}
					else if (this._archerFormation.QuerySystem.MakingRangedAttackRatio >= num2 * 1.2f)
					{
						this._behaviorState = BehaviorCautiousAdvance.BehaviorState.Shooting;
						this._cantShoot = false;
						flag = true;
					}
					if (this._behaviorState == BehaviorCautiousAdvance.BehaviorState.Shooting)
					{
						this._shootPosition = base.Formation.CachedAveragePosition + vec * 5f;
					}
					break;
				case BehaviorCautiousAdvance.BehaviorState.Shooting:
					if (this._archerFormation.QuerySystem.MakingRangedAttackRatio <= num2)
					{
						if (num > this._archerFormation.QuerySystem.MaximumMissileRange)
						{
							this._behaviorState = BehaviorCautiousAdvance.BehaviorState.Approaching;
							this._cantShootDistance = MathF.Min(this._cantShootDistance, this._archerFormation.QuerySystem.MaximumMissileRange * 0.9f);
							this._shootPosition = Vec2.Invalid;
						}
						else if (!this._cantShoot)
						{
							this._cantShoot = true;
							this._cantShootTimer.Reset(Mission.Current.CurrentTime, (this._archerFormation == null) ? 10f : MBMath.Lerp(10f, 15f, (MBMath.ClampFloat((float)this._archerFormation.CountOfUnits, 10f, 60f) - 10f) * 0.02f, 1E-05f));
						}
						else if (this._cantShootTimer.Check(Mission.Current.CurrentTime))
						{
							this._behaviorState = BehaviorCautiousAdvance.BehaviorState.Approaching;
							this._cantShootDistance = MathF.Min(this._cantShootDistance, num);
							this._shootPosition = Vec2.Invalid;
						}
					}
					else
					{
						this._cantShootDistance = MathF.Max(this._cantShootDistance, num);
						this._cantShoot = false;
						if (((!this._targetFormation.IsRangedFormation && !this._targetFormation.IsRangedCavalryFormation) || (num < this._targetFormation.MissileRangeAdjusted && this._targetFormation.MakingRangedAttackRatio < 0.1f)) && num < MathF.Min(this._archerFormation.QuerySystem.MissileRangeAdjusted * 0.4f, this._cantShootDistance * 0.667f))
						{
							this._behaviorState = BehaviorCautiousAdvance.BehaviorState.PullingBack;
							this._shootPosition = Vec2.Invalid;
						}
					}
					break;
				case BehaviorCautiousAdvance.BehaviorState.PullingBack:
					if (num > MathF.Min(this._cantShootDistance, this._archerFormation.QuerySystem.MissileRangeAdjusted) * 0.8f)
					{
						this._behaviorState = BehaviorCautiousAdvance.BehaviorState.Shooting;
						this._cantShoot = false;
						this._shootPosition = base.Formation.CachedAveragePosition + vec * 5f;
						flag = true;
					}
					break;
				}
				switch (this._behaviorState)
				{
				case BehaviorCautiousAdvance.BehaviorState.Approaching:
				{
					cachedMedianPosition = this._targetFormation.Formation.CachedMedianPosition;
					Formation.FormationIntegrityDataGroup cachedFormationIntegrityData = base.Formation.CachedFormationIntegrityData;
					if (this._switchedToShieldWallRecently && !this._switchedToShieldWallTimer.Check(Mission.Current.CurrentTime) && cachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents > cachedFormationIntegrityData.AverageMaxUnlimitedSpeedExcludeFarAgents * 0.5f)
					{
						if (this._reformPosition.IsValid)
						{
							cachedMedianPosition.SetVec2(this._reformPosition);
						}
						else
						{
							vec = (base.Formation.QuerySystem.Team.MedianTargetFormationPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized();
							this._reformPosition = base.Formation.CachedAveragePosition + vec * 5f;
							cachedMedianPosition.SetVec2(this._reformPosition);
						}
					}
					else
					{
						this._switchedToShieldWallRecently = false;
						this._reformPosition = Vec2.Invalid;
						cachedMedianPosition.SetVec2(this._targetFormation.Formation.CachedAveragePosition);
					}
					break;
				}
				case BehaviorCautiousAdvance.BehaviorState.Shooting:
					if (this._shootPosition.IsValid)
					{
						cachedMedianPosition.SetVec2(this._shootPosition);
					}
					else
					{
						cachedMedianPosition.SetVec2(base.Formation.CachedAveragePosition);
					}
					break;
				case BehaviorCautiousAdvance.BehaviorState.PullingBack:
					cachedMedianPosition = base.Formation.CachedMedianPosition;
					cachedMedianPosition.SetVec2(base.Formation.CachedAveragePosition);
					break;
				}
			}
			if (!base.CurrentOrder.CreateNewOrderWorldPositionMT(base.Formation, WorldPosition.WorldPositionEnforcedCache.None).IsValid || this._behaviorState != BehaviorCautiousAdvance.BehaviorState.Shooting || flag || base.CurrentOrder.CreateNewOrderWorldPositionMT(base.Formation, WorldPosition.WorldPositionEnforcedCache.NavMeshVec3).GetNavMeshVec3().DistanceSquared(cachedMedianPosition.GetNavMeshVec3()) >= base.Formation.Depth * base.Formation.Depth)
			{
				base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
			}
			if (!this.CurrentFacingOrder.GetDirection(base.Formation, null).IsValid || this._behaviorState != BehaviorCautiousAdvance.BehaviorState.Shooting || flag || this.CurrentFacingOrder.GetDirection(base.Formation, null).DotProduct(vec) <= MBMath.Lerp(0.5f, 1f, 1f - MBMath.ClampFloat(base.Formation.Width, 1f, 20f) * 0.05f, 1E-05f))
			{
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(vec);
			}
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0001BAD4 File Offset: 0x00019CD4
		protected override void OnBehaviorActivatedAux()
		{
			IEnumerable<Formation> source = base.Formation.Team.FormationsIncludingEmpty.WhereQ((Formation f) => f.CountOfUnits > 0 && f != base.Formation && f.QuerySystem.IsRangedFormation);
			if (source.AnyQ<Formation>())
			{
				this._archerFormation = source.MaxBy((Formation f) => f.QuerySystem.FormationPower);
			}
			this._cantShoot = false;
			this._cantShootDistance = float.MaxValue;
			this._behaviorState = BehaviorCautiousAdvance.BehaviorState.Shooting;
			this._cantShootTimer.Reset(Mission.Current.CurrentTime, (this._archerFormation == null) ? 10f : MBMath.Lerp(10f, 15f, (MBMath.ClampFloat((float)this._archerFormation.CountOfUnits, 10f, 60f) - 10f) * 0.02f, 1E-05f));
			this._targetFormation = (base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation ?? base.Formation.CachedClosestEnemyFormation);
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			this._isInShieldWallDistance = true;
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0001BC33 File Offset: 0x00019E33
		public override void OnBehaviorCanceled()
		{
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0001BC38 File Offset: 0x00019E38
		public override void TickOccasionally()
		{
			this._targetFormation = (base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation ?? base.Formation.CachedClosestEnemyFormation);
			if (base.Formation.PhysicalClass.IsMeleeInfantry())
			{
				bool flag = this._targetFormation != null && (base.Formation.QuerySystem.IsUnderRangedAttack || base.Formation.CachedAveragePosition.DistanceSquared(base.CurrentOrder.GetPosition(base.Formation)) < 25f + (this._isInShieldWallDistance ? 75f : 0f)) && base.Formation.CachedAveragePosition.DistanceSquared(this._targetFormation.Formation.CachedMedianPosition.AsVec2) > 100f - (this._isInShieldWallDistance ? 75f : 0f);
				if (flag != this._isInShieldWallDistance)
				{
					this._isInShieldWallDistance = flag;
					if (this._isInShieldWallDistance)
					{
						ArrangementOrder arrangementOrder = base.Formation.QuerySystem.HasShield ? ArrangementOrder.ArrangementOrderShieldWall : ArrangementOrder.ArrangementOrderLoose;
						if (base.Formation.ArrangementOrder != arrangementOrder)
						{
							base.Formation.SetArrangementOrder(arrangementOrder);
							this._switchedToShieldWallRecently = true;
							this._switchedToShieldWallTimer.Reset(Mission.Current.CurrentTime, 5f);
						}
					}
					else if (!(base.Formation.ArrangementOrder == ArrangementOrder.ArrangementOrderLine))
					{
						base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
					}
				}
			}
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0001BDF8 File Offset: 0x00019FF8
		protected override float GetAiWeight()
		{
			return 1f;
		}

		// Token: 0x04000328 RID: 808
		private bool _isInShieldWallDistance;

		// Token: 0x04000329 RID: 809
		private bool _switchedToShieldWallRecently;

		// Token: 0x0400032A RID: 810
		private Timer _switchedToShieldWallTimer;

		// Token: 0x0400032B RID: 811
		private Vec2 _reformPosition = Vec2.Invalid;

		// Token: 0x0400032C RID: 812
		private Formation _archerFormation;

		// Token: 0x0400032D RID: 813
		private bool _cantShoot;

		// Token: 0x0400032E RID: 814
		private float _cantShootDistance = float.MaxValue;

		// Token: 0x0400032F RID: 815
		private BehaviorCautiousAdvance.BehaviorState _behaviorState = BehaviorCautiousAdvance.BehaviorState.Shooting;

		// Token: 0x04000330 RID: 816
		private Timer _cantShootTimer;

		// Token: 0x04000331 RID: 817
		private Vec2 _shootPosition = Vec2.Invalid;

		// Token: 0x04000332 RID: 818
		private FormationQuerySystem _targetFormation;

		// Token: 0x02000434 RID: 1076
		private enum BehaviorState
		{
			// Token: 0x0400197B RID: 6523
			Approaching,
			// Token: 0x0400197C RID: 6524
			Shooting,
			// Token: 0x0400197D RID: 6525
			PullingBack
		}
	}
}
