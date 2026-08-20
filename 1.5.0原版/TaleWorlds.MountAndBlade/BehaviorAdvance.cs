using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200010B RID: 267
	public sealed class BehaviorAdvance : BehaviorComponent
	{
		// Token: 0x06000DA6 RID: 3494 RVA: 0x0001A2F2 File Offset: 0x000184F2
		public BehaviorAdvance(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._switchedToShieldWallTimer = new Timer(0f, 0f, true);
			this.CalculateCurrentOrder();
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0001A330 File Offset: 0x00018530
		protected override void CalculateCurrentOrder()
		{
			Formation.FormationIntegrityDataGroup cachedFormationIntegrityData = base.Formation.CachedFormationIntegrityData;
			if (this._switchedToShieldWallRecently && !this._switchedToShieldWallTimer.Check(Mission.Current.CurrentTime) && cachedFormationIntegrityData.DeviationOfPositionsExcludeFarAgents > cachedFormationIntegrityData.AverageMaxUnlimitedSpeedExcludeFarAgents * 0.5f)
			{
				WorldPosition cachedMedianPosition = base.Formation.CachedMedianPosition;
				if (this._reformPosition.IsValid)
				{
					cachedMedianPosition.SetVec2(this._reformPosition);
				}
				else
				{
					Vec2 v = (base.Formation.QuerySystem.Team.MedianTargetFormationPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized();
					this._reformPosition = base.Formation.CachedAveragePosition + v * 5f;
					cachedMedianPosition.SetVec2(this._reformPosition);
				}
				base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
				return;
			}
			this._switchedToShieldWallRecently = false;
			bool flag = false;
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			if (cachedClosestEnemyFormation != null && cachedClosestEnemyFormation.IsCavalryFormation)
			{
				Vec2 vec = base.Formation.CachedAveragePosition - cachedClosestEnemyFormation.Formation.CachedAveragePosition;
				float num = vec.Normalize();
				Vec2 cachedCurrentVelocity = cachedClosestEnemyFormation.Formation.CachedCurrentVelocity;
				float num2 = cachedCurrentVelocity.Normalize();
				if (num < 30f && num2 > 2f && vec.DotProduct(cachedCurrentVelocity) > 0.5f)
				{
					flag = true;
					WorldPosition cachedMedianPosition2 = base.Formation.CachedMedianPosition;
					if (this._reformPosition.IsValid)
					{
						cachedMedianPosition2.SetVec2(this._reformPosition);
					}
					else
					{
						Vec2 v2 = (base.Formation.QuerySystem.Team.MedianTargetFormationPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized();
						this._reformPosition = base.Formation.CachedAveragePosition + v2 * 5f;
						cachedMedianPosition2.SetVec2(this._reformPosition);
					}
					base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition2);
				}
			}
			if (!flag)
			{
				this._reformPosition = Vec2.Invalid;
				int num3 = 0;
				bool flag2 = false;
				foreach (Team team in Mission.Current.Teams)
				{
					if (team.IsEnemyOf(base.Formation.Team))
					{
						using (List<Formation>.Enumerator enumerator2 = team.FormationsIncludingSpecialAndEmpty.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (enumerator2.Current.CountOfUnits > 0)
								{
									num3++;
									flag2 = (num3 == 1);
									if (num3 > 1)
									{
										break;
									}
								}
							}
						}
					}
				}
				FormationQuerySystem formationQuerySystem = flag2 ? base.Formation.CachedClosestEnemyFormation : base.Formation.QuerySystem.Team.MedianTargetFormation;
				if (formationQuerySystem != null)
				{
					WorldPosition cachedMedianPosition3 = formationQuerySystem.Formation.CachedMedianPosition;
					cachedMedianPosition3.SetVec2(cachedMedianPosition3.AsVec2 + formationQuerySystem.Formation.Direction * formationQuerySystem.Formation.Depth * 0.5f);
					Vec2 direction = -formationQuerySystem.Formation.Direction;
					base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition3);
					this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(direction);
					return;
				}
				FormationQuerySystem medianTargetFormation = base.Formation.QuerySystem.Team.MedianTargetFormation;
				WorldPosition position = flag2 ? base.Formation.CachedClosestEnemyFormation.Formation.CachedMedianPosition : ((medianTargetFormation != null) ? base.Formation.QuerySystem.Team.MedianTargetFormationPosition : WorldPosition.Invalid);
				Vec2 direction2 = (medianTargetFormation != null) ? (base.Formation.QuerySystem.Team.MedianTargetFormationPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized() : Vec2.Invalid;
				if (position.IsValid)
				{
					base.CurrentOrder = MovementOrder.MovementOrderMove(position);
				}
				if (direction2.IsValid)
				{
					this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(direction2);
				}
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0001A77C File Offset: 0x0001897C
		protected override void OnBehaviorActivatedAux()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			this._isInShieldWallDistance = false;
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0001A7EC File Offset: 0x000189EC
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			if (base.Formation.PhysicalClass.IsMeleeInfantry())
			{
				bool flag = false;
				if (base.Formation.CachedClosestEnemyFormation != null && base.Formation.QuerySystem.IsUnderRangedAttack)
				{
					float num = base.Formation.CachedAveragePosition.DistanceSquared(base.Formation.CachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2);
					if (num < 6400f + (this._isInShieldWallDistance ? 3600f : 0f) && num > 100f - (this._isInShieldWallDistance ? 75f : 0f))
					{
						flag = true;
					}
				}
				if (flag != this._isInShieldWallDistance)
				{
					this._isInShieldWallDistance = flag;
					if (this._isInShieldWallDistance)
					{
						if (base.Formation.QuerySystem.HasShield)
						{
							base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
						}
						else
						{
							base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
						}
						this._switchedToShieldWallRecently = true;
						this._switchedToShieldWallTimer.Reset(Mission.Current.CurrentTime, 5f);
					}
					else
					{
						base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
					}
				}
			}
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0001A954 File Offset: 0x00018B54
		protected override float GetAiWeight()
		{
			return 1f;
		}

		// Token: 0x04000316 RID: 790
		private bool _isInShieldWallDistance;

		// Token: 0x04000317 RID: 791
		private bool _switchedToShieldWallRecently;

		// Token: 0x04000318 RID: 792
		private Timer _switchedToShieldWallTimer;

		// Token: 0x04000319 RID: 793
		private Vec2 _reformPosition = Vec2.Invalid;
	}
}
