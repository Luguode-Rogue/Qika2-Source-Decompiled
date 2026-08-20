using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000122 RID: 290
	public class BehaviorReserve : BehaviorComponent
	{
		// Token: 0x06000E65 RID: 3685 RVA: 0x00021D91 File Offset: 0x0001FF91
		public BehaviorReserve(Formation formation) : base(formation)
		{
			this._behaviorSide = formation.AI.Side;
			this.CalculateCurrentOrder();
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00021DB4 File Offset: 0x0001FFB4
		protected override void CalculateCurrentOrder()
		{
			Formation formation = base.Formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f != base.Formation && f.AI.IsMainFormation);
			WorldPosition position;
			if (formation != null)
			{
				position = formation.CachedMedianPosition;
				Vec2 v = (base.Formation.QuerySystem.Team.AverageEnemyPosition - formation.CachedMedianPosition.AsVec2).Normalized();
				position.SetVec2(position.AsVec2 - v * (40f + base.Formation.Depth));
			}
			else
			{
				Vec2 vec = Vec2.Zero;
				int num = 0;
				foreach (Formation formation2 in base.Formation.Team.FormationsIncludingSpecialAndEmpty)
				{
					if (formation2.CountOfUnits > 0 && formation2 != base.Formation)
					{
						vec += formation2.CachedMedianPosition.AsVec2;
						num++;
					}
				}
				if (num <= 0)
				{
					base.CurrentOrder = MovementOrder.MovementOrderStop;
					return;
				}
				WorldPosition worldPosition = WorldPosition.Invalid;
				float num2 = float.MaxValue;
				vec *= 1f / (float)num;
				foreach (Formation formation3 in base.Formation.Team.FormationsIncludingSpecialAndEmpty)
				{
					if (formation3.CountOfUnits > 0 && formation3 != base.Formation)
					{
						float num3 = vec.DistanceSquared(formation3.CachedMedianPosition.AsVec2);
						if (num3 < num2)
						{
							num2 = num3;
							worldPosition = formation3.CachedMedianPosition;
						}
					}
				}
				Vec2 v2 = (base.Formation.QuerySystem.Team.AverageEnemyPosition - worldPosition.AsVec2).Normalized();
				position = worldPosition;
				position.SetVec2(position.AsVec2 - v2 * (20f + base.Formation.Depth));
			}
			base.CurrentOrder = MovementOrder.MovementOrderMove(position);
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00021FF8 File Offset: 0x000201F8
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x00022014 File Offset: 0x00020214
		protected override void OnBehaviorActivatedAux()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWider, true);
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0002207C File Offset: 0x0002027C
		protected override float GetAiWeight()
		{
			if (!base.Formation.AI.IsMainFormation)
			{
				foreach (Formation formation in base.Formation.Team.FormationsIncludingSpecialAndEmpty)
				{
					if (base.Formation != formation && formation.CountOfUnits > 0)
					{
						using (List<Team>.Enumerator enumerator2 = Mission.Current.Teams.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								Team team = enumerator2.Current;
								if (team.IsEnemyOf(base.Formation.Team))
								{
									using (List<Formation>.Enumerator enumerator3 = team.FormationsIncludingSpecialAndEmpty.GetEnumerator())
									{
										while (enumerator3.MoveNext())
										{
											if (enumerator3.Current.CountOfUnits > 0)
											{
												return 0.04f;
											}
										}
									}
								}
							}
							break;
						}
					}
				}
			}
			return 0f;
		}
	}
}
