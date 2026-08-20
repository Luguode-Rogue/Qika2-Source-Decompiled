using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200011D RID: 285
	public class BehaviorMountedSkirmish : BehaviorComponent
	{
		// Token: 0x06000E49 RID: 3657 RVA: 0x00020741 File Offset: 0x0001E941
		public BehaviorMountedSkirmish(Formation formation) : base(formation)
		{
			this.CalculateCurrentOrder();
			base.BehaviorCoherence = 0.5f;
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0002076C File Offset: 0x0001E96C
		protected override void CalculateCurrentOrder()
		{
			WorldPosition cachedMedianPosition = base.Formation.CachedMedianPosition;
			this._isEnemyReachable = (base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation != null && (!(base.Formation.Team.TeamAI is TeamAISiegeComponent) || !TeamAISiegeComponent.IsFormationInsideCastle(base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation, false, 0.4f)));
			if (!this._isEnemyReachable)
			{
				cachedMedianPosition.SetVec2(base.Formation.CachedAveragePosition);
			}
			else
			{
				bool engaging;
				if ((base.Formation.QuerySystem.AverageAllyPosition - base.Formation.Team.QuerySystem.AverageEnemyPosition).LengthSquared <= 3600f)
				{
					engaging = true;
				}
				else if (!this._engaging)
				{
					engaging = ((base.Formation.CachedAveragePosition - base.Formation.QuerySystem.AverageAllyPosition).LengthSquared <= 3600f);
				}
				else
				{
					engaging = (base.Formation.QuerySystem.UnderRangedAttackRatio <= base.Formation.QuerySystem.MakingRangedAttackRatio && ((!base.Formation.QuerySystem.FastestSignificantlyLargeEnemyFormation.IsCavalryFormation && !base.Formation.QuerySystem.FastestSignificantlyLargeEnemyFormation.IsRangedCavalryFormation) || (base.Formation.CachedAveragePosition - base.Formation.QuerySystem.FastestSignificantlyLargeEnemyFormation.Formation.CachedMedianPosition.AsVec2).LengthSquared / (base.Formation.QuerySystem.FastestSignificantlyLargeEnemyFormation.Formation.CachedMovementSpeed * base.Formation.QuerySystem.FastestSignificantlyLargeEnemyFormation.Formation.CachedMovementSpeed) >= 16f));
				}
				this._engaging = engaging;
				if (this._engaging)
				{
					Vec2 vec = (base.Formation.CachedAveragePosition - base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.CachedAveragePosition).Normalized().LeftVec();
					FormationQuerySystem closestSignificantlyLargeEnemyFormation = base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation;
					float num = 50f + (base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation.Width + base.Formation.Depth) * 0.5f;
					float num2 = 0f;
					Formation formation = base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation;
					foreach (Team team in Mission.Current.Teams)
					{
						if (team.IsEnemyOf(base.Formation.Team))
						{
							foreach (Formation formation2 in team.FormationsIncludingSpecialAndEmpty)
							{
								if (formation2.CountOfUnits > 0 && formation2.QuerySystem != closestSignificantlyLargeEnemyFormation)
								{
									Vec2 v = formation2.CachedAveragePosition - closestSignificantlyLargeEnemyFormation.Formation.CachedAveragePosition;
									float num3 = v.Normalize();
									if (vec.DotProduct(v) > 0.8f && num3 < num && num3 > num2)
									{
										num2 = num3;
										formation = formation2;
									}
								}
							}
						}
					}
					if (!(base.Formation.Team.TeamAI is TeamAISiegeComponent) && base.Formation.QuerySystem.RangedCavalryUnitRatio > 0.95f && base.Formation.QuerySystem.ClosestSignificantlyLargeEnemyFormation.Formation == formation)
					{
						base.CurrentOrder = MovementOrder.MovementOrderCharge;
						return;
					}
					bool flag = formation.QuerySystem.IsCavalryFormation || formation.QuerySystem.IsRangedCavalryFormation;
					float num4 = flag ? 35f : 20f;
					num4 += (formation.Depth + base.Formation.Width) * 0.5f;
					num4 = MathF.Min(num4, base.Formation.QuerySystem.MissileRangeAdjusted - base.Formation.Width * 0.5f);
					BehaviorMountedSkirmish.Ellipse ellipse = new BehaviorMountedSkirmish.Ellipse(formation.CachedMedianPosition.AsVec2, num4, formation.Width * 0.5f * (flag ? 1.5f : 1f), formation.Direction);
					cachedMedianPosition.SetVec2(ellipse.GetTargetPos(base.Formation.CachedAveragePosition, 20f));
				}
				else
				{
					cachedMedianPosition = new WorldPosition(Mission.Current.Scene, new Vec3(base.Formation.QuerySystem.AverageAllyPosition, base.Formation.Team.QuerySystem.MedianPosition.GetNavMeshZ() + 100f, -1f));
				}
			}
			base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00020C94 File Offset: 0x0001EE94
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x00020CB0 File Offset: 0x0001EEB0
		protected override void OnBehaviorActivatedAux()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00020D15 File Offset: 0x0001EF15
		protected override float GetAiWeight()
		{
			if (!this._isEnemyReachable)
			{
				return 0.1f;
			}
			return 1f;
		}

		// Token: 0x0400036D RID: 877
		private bool _engaging = true;

		// Token: 0x0400036E RID: 878
		private bool _isEnemyReachable = true;

		// Token: 0x02000441 RID: 1089
		private struct Ellipse
		{
			// Token: 0x060038BB RID: 14523 RVA: 0x000E89A7 File Offset: 0x000E6BA7
			public Ellipse(Vec2 center, float radius, float halfLength, Vec2 direction)
			{
				this._center = center;
				this._radius = radius;
				this._halfLength = halfLength;
				this._direction = direction;
			}

			// Token: 0x060038BC RID: 14524 RVA: 0x000E89C8 File Offset: 0x000E6BC8
			public Vec2 GetTargetPos(Vec2 position, float distance)
			{
				Vec2 v = this._direction.LeftVec();
				Vec2 vec = this._center + v * this._halfLength;
				Vec2 vec2 = this._center - v * this._halfLength;
				Vec2 vec3 = position - this._center;
				bool flag = vec3.Normalized().DotProduct(this._direction) > 0f;
				Vec2 v2 = vec3.DotProduct(v) * v;
				bool flag2 = v2.Length < this._halfLength;
				bool flag3 = true;
				if (flag2)
				{
					position = this._center + v2 + this._direction * (this._radius * (float)(flag ? 1 : -1));
				}
				else
				{
					flag3 = (v2.DotProduct(v) > 0f);
					Vec2 v3 = (position - (flag3 ? vec : vec2)).Normalized();
					position = (flag3 ? vec : vec2) + v3 * this._radius;
				}
				Vec2 vec4 = this._center + v2;
				float num = 6.2831855f * this._radius;
				while (distance > 0f)
				{
					if (flag2 && flag)
					{
						float num2 = ((vec - vec4).Length < distance) ? (vec - vec4).Length : distance;
						position = vec4 + (vec - vec4).Normalized() * num2;
						position += this._direction * this._radius;
						distance -= num2;
						flag2 = false;
						flag3 = true;
					}
					else if (!flag2 && flag3)
					{
						Vec2 v4 = (position - vec).Normalized();
						float num3 = MathF.Acos(MBMath.ClampFloat(this._direction.DotProduct(v4), -1f, 1f));
						float num4 = 6.2831855f * (distance / num);
						float num5 = (num3 + num4 < 3.1415927f) ? (num3 + num4) : 3.1415927f;
						float num6 = (num5 - num3) / 3.1415927f * (num / 2f);
						Vec2 direction = this._direction;
						direction.RotateCCW(num5);
						position = vec + direction * this._radius;
						distance -= num6;
						flag2 = true;
						flag = false;
					}
					else if (flag2)
					{
						float num7 = ((vec2 - vec4).Length < distance) ? (vec2 - vec4).Length : distance;
						position = vec4 + (vec2 - vec4).Normalized() * num7;
						position -= this._direction * this._radius;
						distance -= num7;
						flag2 = false;
						flag3 = false;
					}
					else
					{
						Vec2 vec5 = (position - vec2).Normalized();
						float num8 = MathF.Acos(MBMath.ClampFloat(this._direction.DotProduct(vec5), -1f, 1f));
						float num9 = 6.2831855f * (distance / num);
						float num10 = (num8 - num9 > 0f) ? (num8 - num9) : 0f;
						float num11 = num8 - num10;
						float num12 = num11 / 3.1415927f * (num / 2f);
						Vec2 v5 = vec5;
						v5.RotateCCW(num11);
						position = vec2 + v5 * this._radius;
						distance -= num12;
						flag2 = true;
						flag = true;
					}
				}
				return position;
			}

			// Token: 0x040019A0 RID: 6560
			private readonly Vec2 _center;

			// Token: 0x040019A1 RID: 6561
			private readonly float _radius;

			// Token: 0x040019A2 RID: 6562
			private readonly float _halfLength;

			// Token: 0x040019A3 RID: 6563
			private readonly Vec2 _direction;
		}
	}
}
