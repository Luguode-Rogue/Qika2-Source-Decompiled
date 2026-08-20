using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000136 RID: 310
	public class BehaviorTacticalCharge : BehaviorComponent
	{
		// Token: 0x06000F06 RID: 3846 RVA: 0x00027138 File Offset: 0x00025338
		public BehaviorTacticalCharge(Formation formation) : base(formation)
		{
			this._lastTarget = null;
			base.CurrentOrder = MovementOrder.MovementOrderCharge;
			this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
			this._chargeState = BehaviorTacticalCharge.ChargeState.Undetermined;
			base.BehaviorCoherence = 0.5f;
			this._desiredChargeStopDistance = 20f;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00027194 File Offset: 0x00025394
		public override void TickOccasionally()
		{
			base.TickOccasionally();
			if (base.Formation.AI.ActiveBehavior != this)
			{
				return;
			}
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x000271E4 File Offset: 0x000253E4
		private BehaviorTacticalCharge.ChargeState CheckAndChangeState()
		{
			BehaviorTacticalCharge.ChargeState result = this._chargeState;
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			if (cachedClosestEnemyFormation == null)
			{
				result = BehaviorTacticalCharge.ChargeState.Undetermined;
			}
			else
			{
				switch (this._chargeState)
				{
				case BehaviorTacticalCharge.ChargeState.Undetermined:
					if ((!base.Formation.QuerySystem.IsCavalryFormation && !base.Formation.QuerySystem.IsRangedCavalryFormation) || base.Formation.CachedAveragePosition.Distance(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2) / base.Formation.QuerySystem.MovementSpeedMaximum <= 5f)
					{
						result = BehaviorTacticalCharge.ChargeState.Charging;
					}
					break;
				case BehaviorTacticalCharge.ChargeState.Charging:
					if (this._lastTarget == null || this._lastTarget.Formation.CountOfUnits == 0)
					{
						result = BehaviorTacticalCharge.ChargeState.Undetermined;
					}
					else if (!base.Formation.QuerySystem.IsCavalryFormation && !base.Formation.QuerySystem.IsRangedCavalryFormation)
					{
						if (!base.Formation.QuerySystem.IsInfantryFormation || !cachedClosestEnemyFormation.IsCavalryFormation)
						{
							result = BehaviorTacticalCharge.ChargeState.Charging;
						}
						else
						{
							Vec2 vec = base.Formation.CachedAveragePosition - cachedClosestEnemyFormation.Formation.CachedAveragePosition;
							float num = vec.Normalize();
							Vec2 cachedCurrentVelocity = cachedClosestEnemyFormation.Formation.CachedCurrentVelocity;
							float num2 = cachedCurrentVelocity.Normalize();
							if (num / num2 <= 6f && vec.DotProduct(cachedCurrentVelocity) > 0.5f)
							{
								this._chargeState = BehaviorTacticalCharge.ChargeState.Bracing;
							}
						}
					}
					else if (this._initialChargeDirection.DotProduct(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2 - base.Formation.CachedAveragePosition) <= 0f)
					{
						result = BehaviorTacticalCharge.ChargeState.ChargingPast;
					}
					break;
				case BehaviorTacticalCharge.ChargeState.ChargingPast:
					if (this._chargingPastTimer.Check(Mission.Current.CurrentTime) || base.Formation.CachedAveragePosition.Distance(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2) >= this._desiredChargeStopDistance)
					{
						result = BehaviorTacticalCharge.ChargeState.Reforming;
					}
					break;
				case BehaviorTacticalCharge.ChargeState.Reforming:
					if (this._reformTimer.Check(Mission.Current.CurrentTime) || base.Formation.CachedAveragePosition.Distance(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2) <= 30f)
					{
						result = BehaviorTacticalCharge.ChargeState.Charging;
					}
					break;
				case BehaviorTacticalCharge.ChargeState.Bracing:
				{
					bool flag = false;
					if (base.Formation.QuerySystem.IsInfantryFormation && cachedClosestEnemyFormation.IsCavalryFormation)
					{
						Vec2 vec2 = base.Formation.CachedAveragePosition - cachedClosestEnemyFormation.Formation.CachedAveragePosition;
						float num3 = vec2.Normalize();
						Vec2 cachedCurrentVelocity2 = cachedClosestEnemyFormation.Formation.CachedCurrentVelocity;
						float num4 = cachedCurrentVelocity2.Normalize();
						if (num3 / num4 <= 8f && vec2.DotProduct(cachedCurrentVelocity2) > 0.33f)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						this._bracePosition = Vec2.Invalid;
						this._chargeState = BehaviorTacticalCharge.ChargeState.Charging;
					}
					break;
				}
				}
			}
			return result;
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x000274E0 File Offset: 0x000256E0
		protected override void CalculateCurrentOrder()
		{
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			if (cachedClosestEnemyFormation == null)
			{
				base.CurrentOrder = MovementOrder.MovementOrderCharge;
				return;
			}
			if (base.Formation.QuerySystem.IsCavalryFormation || base.Formation.QuerySystem.IsRangedCavalryFormation)
			{
				base.CurrentOrder = MovementOrder.MovementOrderChargeToTarget(cachedClosestEnemyFormation.Formation);
				return;
			}
			BehaviorTacticalCharge.ChargeState chargeState = this.CheckAndChangeState();
			if (chargeState != this._chargeState)
			{
				this._chargeState = chargeState;
				switch (this._chargeState)
				{
				case BehaviorTacticalCharge.ChargeState.Undetermined:
					base.CurrentOrder = MovementOrder.MovementOrderCharge;
					break;
				case BehaviorTacticalCharge.ChargeState.Charging:
					this._lastTarget = cachedClosestEnemyFormation;
					if (base.Formation.QuerySystem.IsCavalryFormation || base.Formation.QuerySystem.IsRangedCavalryFormation)
					{
						this._initialChargeDirection = this._lastTarget.Formation.CachedMedianPosition.AsVec2 - base.Formation.CachedAveragePosition;
						float value = this._initialChargeDirection.Normalize();
						this._desiredChargeStopDistance = MBMath.ClampFloat(value, 20f, 50f);
					}
					break;
				case BehaviorTacticalCharge.ChargeState.ChargingPast:
					this._chargingPastTimer = new Timer(Mission.Current.CurrentTime, 5f, true);
					break;
				case BehaviorTacticalCharge.ChargeState.Reforming:
					this._reformTimer = new Timer(Mission.Current.CurrentTime, 2f, true);
					break;
				case BehaviorTacticalCharge.ChargeState.Bracing:
				{
					Vec2 v = (base.Formation.QuerySystem.Team.MedianTargetFormationPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized();
					this._bracePosition = base.Formation.CachedAveragePosition + v * 5f;
					break;
				}
				}
			}
			switch (this._chargeState)
			{
			case BehaviorTacticalCharge.ChargeState.Undetermined:
				if (cachedClosestEnemyFormation != null && (base.Formation.QuerySystem.IsCavalryFormation || base.Formation.QuerySystem.IsRangedCavalryFormation))
				{
					base.CurrentOrder = MovementOrder.MovementOrderMove(cachedClosestEnemyFormation.Formation.CachedMedianPosition);
				}
				else
				{
					base.CurrentOrder = MovementOrder.MovementOrderCharge;
				}
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
				return;
			case BehaviorTacticalCharge.ChargeState.Charging:
			{
				if (base.Formation.QuerySystem.IsCavalryFormation || base.Formation.QuerySystem.IsRangedCavalryFormation)
				{
					Vec2 vec = (this._lastTarget.Formation.CachedMedianPosition.AsVec2 - base.Formation.CachedAveragePosition).Normalized();
					WorldPosition cachedMedianPosition = this._lastTarget.Formation.CachedMedianPosition;
					Vec2 vec2 = cachedMedianPosition.AsVec2 + vec * this._desiredChargeStopDistance;
					cachedMedianPosition.SetVec2(vec2);
					base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition);
					this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(vec);
					return;
				}
				if (base.Formation.Width >= cachedClosestEnemyFormation.Formation.Width * (1f + ((base.Formation.GetReadonlyMovementOrderReference().OrderEnum != MovementOrder.MovementOrderEnum.Charge) ? 0.1f : 0f)))
				{
					base.CurrentOrder = MovementOrder.MovementOrderCharge;
					this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
					return;
				}
				WorldPosition cachedMedianPosition2 = cachedClosestEnemyFormation.Formation.CachedMedianPosition;
				base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition2);
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
				return;
			}
			case BehaviorTacticalCharge.ChargeState.ChargingPast:
			{
				Vec2 vec3 = (base.Formation.CachedAveragePosition - this._lastTarget.Formation.CachedMedianPosition.AsVec2).Normalized();
				this._lastReformDestination = this._lastTarget.Formation.CachedMedianPosition;
				Vec2 vec4 = this._lastTarget.Formation.CachedMedianPosition.AsVec2 + vec3 * this._desiredChargeStopDistance;
				this._lastReformDestination.SetVec2(vec4);
				base.CurrentOrder = MovementOrder.MovementOrderMove(this._lastReformDestination);
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtDirection(vec3);
				return;
			}
			case BehaviorTacticalCharge.ChargeState.Reforming:
				base.CurrentOrder = MovementOrder.MovementOrderMove(this._lastReformDestination);
				this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
				return;
			case BehaviorTacticalCharge.ChargeState.Bracing:
			{
				WorldPosition cachedMedianPosition3 = base.Formation.CachedMedianPosition;
				cachedMedianPosition3.SetVec2(this._bracePosition);
				base.CurrentOrder = MovementOrder.MovementOrderMove(cachedMedianPosition3);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x00027930 File Offset: 0x00025B30
		protected override void OnBehaviorActivatedAux()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			if (base.Formation.QuerySystem.IsCavalryFormation || base.Formation.QuerySystem.IsRangedCavalryFormation)
			{
				base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderSkein);
			}
			else
			{
				base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			}
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000279CC File Offset: 0x00025BCC
		public override TextObject GetBehaviorString()
		{
			TextObject behaviorString = base.GetBehaviorString();
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				behaviorString.SetTextVariable("AI_SIDE", GameTexts.FindText("str_formation_ai_side_strings", base.Formation.CachedClosestEnemyFormation.Formation.AI.Side.ToString()));
				behaviorString.SetTextVariable("CLASS", GameTexts.FindText("str_formation_class_string", base.Formation.CachedClosestEnemyFormation.Formation.PhysicalClass.GetName()));
			}
			return behaviorString;
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x00027A5C File Offset: 0x00025C5C
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00027A64 File Offset: 0x00025C64
		private float CalculateAIWeight()
		{
			FormationQuerySystem querySystem = base.Formation.QuerySystem;
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			if (cachedClosestEnemyFormation == null)
			{
				return 0f;
			}
			float num = base.Formation.CachedAveragePosition.Distance(cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2) / querySystem.MovementSpeedMaximum;
			float num3;
			if (!querySystem.IsCavalryFormation && !querySystem.IsRangedCavalryFormation)
			{
				float num2 = MBMath.ClampFloat(num, 4f, 10f);
				num3 = MBMath.Lerp(0.8f, 1f, 1f - (num2 - 4f) / 6f, 1E-05f);
			}
			else if (num <= 4f)
			{
				float num4 = MBMath.ClampFloat(num, 0f, 4f);
				num3 = MBMath.Lerp(0.8f, 1.2f, num4 / 4f, 1E-05f);
			}
			else
			{
				float num5 = MBMath.ClampFloat(num, 4f, 10f);
				num3 = MBMath.Lerp(0.8f, 1.2f, 1f - (num5 - 4f) / 6f, 1E-05f);
			}
			float num6 = 1f;
			if (num <= 4f)
			{
				float length = (base.Formation.CachedAveragePosition - cachedClosestEnemyFormation.Formation.CachedMedianPosition.AsVec2).Length;
				if (length > 1E-45f)
				{
					WorldPosition cachedMedianPosition = base.Formation.CachedMedianPosition;
					cachedMedianPosition.SetVec2(base.Formation.CachedAveragePosition);
					float navMeshZ = cachedMedianPosition.GetNavMeshZ();
					if (!float.IsNaN(navMeshZ))
					{
						float value = (navMeshZ - cachedClosestEnemyFormation.Formation.CachedMedianPosition.GetNavMeshZ()) / length;
						num6 = MBMath.Lerp(0.9f, 1.1f, (MBMath.ClampFloat(value, -0.58f, 0.58f) + 0.58f) / 1.16f, 1E-05f);
					}
				}
			}
			float num7 = 1f;
			if (num <= 4f && num >= 1.5f)
			{
				num7 = 1.2f;
			}
			float num8 = 1f;
			if (num <= 4f && cachedClosestEnemyFormation.Formation.CachedClosestEnemyFormation != querySystem)
			{
				num8 = 1.2f;
			}
			float num9 = querySystem.GetClassWeightedFactor(1f, 1f, 1.5f, 1.5f) * cachedClosestEnemyFormation.GetClassWeightedFactor(1f, 1f, 0.5f, 0.5f);
			return num3 * num6 * num7 * num8 * num9;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00027CD8 File Offset: 0x00025ED8
		protected override float GetAiWeight()
		{
			float result = 0f;
			FormationQuerySystem cachedClosestEnemyFormation = base.Formation.CachedClosestEnemyFormation;
			if (cachedClosestEnemyFormation != null)
			{
				bool flag;
				if (!(base.Formation.Team.TeamAI is TeamAISiegeComponent))
				{
					flag = true;
				}
				else if ((base.Formation.Team.TeamAI as TeamAISiegeComponent).CalculateIsChargePastWallsApplicable(base.Formation.AI.Side))
				{
					flag = true;
				}
				else
				{
					bool flag2 = TeamAISiegeComponent.IsFormationInsideCastle(cachedClosestEnemyFormation.Formation, true, 0.51f);
					flag = (flag2 == TeamAISiegeComponent.IsFormationInsideCastle(base.Formation, true, flag2 ? 0.9f : 0.1f));
				}
				if (flag)
				{
					result = this.CalculateAIWeight();
				}
			}
			return result;
		}

		// Token: 0x040003A1 RID: 929
		private BehaviorTacticalCharge.ChargeState _chargeState;

		// Token: 0x040003A2 RID: 930
		private FormationQuerySystem _lastTarget;

		// Token: 0x040003A3 RID: 931
		private Vec2 _initialChargeDirection;

		// Token: 0x040003A4 RID: 932
		private float _desiredChargeStopDistance;

		// Token: 0x040003A5 RID: 933
		private WorldPosition _lastReformDestination;

		// Token: 0x040003A6 RID: 934
		private Timer _chargingPastTimer;

		// Token: 0x040003A7 RID: 935
		private Timer _reformTimer;

		// Token: 0x040003A8 RID: 936
		private Vec2 _bracePosition = Vec2.Invalid;

		// Token: 0x02000451 RID: 1105
		private enum ChargeState
		{
			// Token: 0x040019D6 RID: 6614
			Undetermined,
			// Token: 0x040019D7 RID: 6615
			Charging,
			// Token: 0x040019D8 RID: 6616
			ChargingPast,
			// Token: 0x040019D9 RID: 6617
			Reforming,
			// Token: 0x040019DA RID: 6618
			Bracing
		}
	}
}
