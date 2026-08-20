using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200010E RID: 270
	public class BehaviorCavalryScreen : BehaviorComponent
	{
		// Token: 0x06000DC0 RID: 3520 RVA: 0x0001BE20 File Offset: 0x0001A020
		public BehaviorCavalryScreen(Formation formation) : base(formation)
		{
			this._behaviorSide = formation.AI.Side;
			this._mainFormation = formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation);
			this.CalculateCurrentOrder();
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0001BE80 File Offset: 0x0001A080
		public override void OnValidBehaviorSideChanged()
		{
			base.OnValidBehaviorSideChanged();
			this._mainFormation = base.Formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation);
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0001BED0 File Offset: 0x0001A0D0
		protected override void CalculateCurrentOrder()
		{
			if (this._mainFormation == null || base.Formation.AI.IsMainFormation || (base.Formation.AI.Side != FormationAI.BehaviorSide.Left && base.Formation.AI.Side != FormationAI.BehaviorSide.Right))
			{
				this._flankingEnemyCavalryFormation = null;
				WorldPosition cachedMedianPosition = base.Formation.CachedMedianPosition;
				cachedMedianPosition.SetVec2(base.Formation.CachedAveragePosition);
				base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
				return;
			}
			float currentTime = Mission.Current.CurrentTime;
			if (this._threatFormationCacheTime + 5f < currentTime)
			{
				this._threatFormationCacheTime = currentTime;
				Vec2 vec = ((base.Formation.AI.Side == FormationAI.BehaviorSide.Left) ? this._mainFormation.Direction.LeftVec() : this._mainFormation.Direction.RightVec()).Normalized() - this._mainFormation.Direction.Normalized();
				this._flankingEnemyCavalryFormation = null;
				float num = float.MinValue;
				foreach (Team team in Mission.Current.Teams)
				{
					if (team.IsEnemyOf(base.Formation.Team))
					{
						foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
						{
							if (formation.CountOfUnits > 0)
							{
								Vec2 vec2 = formation.CachedMedianPosition.AsVec2 - this._mainFormation.CachedMedianPosition.AsVec2;
								if (vec.Normalized().DotProduct(vec2.Normalized()) > 0.9238795f)
								{
									float formationPower = formation.QuerySystem.FormationPower;
									if (formationPower > num)
									{
										num = formationPower;
										this._flankingEnemyCavalryFormation = formation;
									}
								}
							}
						}
					}
				}
			}
			WorldPosition cachedMedianPosition2;
			if (this._flankingEnemyCavalryFormation == null)
			{
				cachedMedianPosition2 = base.Formation.CachedMedianPosition;
				cachedMedianPosition2.SetVec2(base.Formation.CachedAveragePosition);
			}
			else
			{
				Vec2 v = this._flankingEnemyCavalryFormation.CachedMedianPosition.AsVec2 - this._mainFormation.CachedMedianPosition.AsVec2;
				float f = v.Normalize() * 0.5f;
				cachedMedianPosition2 = this._mainFormation.CachedMedianPosition;
				cachedMedianPosition2.SetVec2(cachedMedianPosition2.AsVec2 + f * v);
			}
			base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition2);
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0001C190 File Offset: 0x0001A390
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0001C1AC File Offset: 0x0001A3AC
		protected override void OnBehaviorActivatedAux()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderSkein);
			base.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0001C214 File Offset: 0x0001A414
		public override TextObject GetBehaviorString()
		{
			TextObject behaviorString = base.GetBehaviorString();
			TextObject variable = GameTexts.FindText("str_formation_ai_side_strings", base.Formation.AI.Side.ToString());
			behaviorString.SetTextVariable("SIDE_STRING", variable);
			if (this._mainFormation != null)
			{
				behaviorString.SetTextVariable("AI_SIDE", GameTexts.FindText("str_formation_ai_side_strings", this._mainFormation.AI.Side.ToString()));
				behaviorString.SetTextVariable("CLASS", GameTexts.FindText("str_formation_class_string", this._mainFormation.PhysicalClass.GetName()));
			}
			return behaviorString;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0001C2C4 File Offset: 0x0001A4C4
		protected override float GetAiWeight()
		{
			if (this._mainFormation == null || !this._mainFormation.AI.IsMainFormation)
			{
				this._mainFormation = base.Formation.Team.FormationsIncludingEmpty.FirstOrDefaultQ((Formation f) => f.CountOfUnits > 0 && f.AI.IsMainFormation);
			}
			if (this._flankingEnemyCavalryFormation == null)
			{
				return 0f;
			}
			return 1.2f;
		}

		// Token: 0x04000333 RID: 819
		private Formation _mainFormation;

		// Token: 0x04000334 RID: 820
		private Formation _flankingEnemyCavalryFormation;

		// Token: 0x04000335 RID: 821
		private float _threatFormationCacheTime;

		// Token: 0x04000336 RID: 822
		private const float _threatFormationCacheExpireTime = 5f;
	}
}
