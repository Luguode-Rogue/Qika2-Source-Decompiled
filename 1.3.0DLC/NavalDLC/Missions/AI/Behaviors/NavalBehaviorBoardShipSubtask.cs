using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000FC RID: 252
	internal class NavalBehaviorBoardShipSubtask
	{
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x0008B228 File Offset: 0x00089428
		// (set) Token: 0x060012F3 RID: 4851 RVA: 0x0008B230 File Offset: 0x00089430
		public NavalBehaviorBoardShipSubtask.ShipBoardingState State { get; private set; }

		// Token: 0x060012F4 RID: 4852 RVA: 0x0008B239 File Offset: 0x00089439
		public NavalBehaviorBoardShipSubtask(MissionShip selfShip)
		{
			this._selfShip = selfShip;
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0008B253 File Offset: 0x00089453
		public void OnBehaviorActivatedAux()
		{
			this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0008B25C File Offset: 0x0008945C
		public void SetOwnerShip(MissionShip selfShip)
		{
			this._selfShip = selfShip;
			this.SetTargetShipAndSide(this._givenTargetToBoard, this._givenSideToBoardIsRight);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0008B278 File Offset: 0x00089478
		public void SetTargetShipAndSide(MissionShip targetShip, bool rightSide)
		{
			if (this._givenTargetToBoard != targetShip || this._effectiveTarget != targetShip || this._givenSideToBoardIsRight != rightSide || this._effectiveSideToBoardIsRight != rightSide || this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck)
			{
				this._givenTargetToBoard = targetShip;
				this._effectiveTarget = targetShip;
				this._givenSideToBoardIsRight = rightSide;
				this._effectiveSideToBoardIsRight = rightSide;
				this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway;
			}
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0008B2D5 File Offset: 0x000894D5
		public MissionShip GetCurrentGivenTarget()
		{
			return this._givenTargetToBoard;
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0008B2DD File Offset: 0x000894DD
		public MissionShip GetCurrentEffectiveTargetShip()
		{
			return this._effectiveTarget;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0008B2E5 File Offset: 0x000894E5
		public float GetEffectiveDistanceToObjective()
		{
			if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected)
			{
				return 0f;
			}
			if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck)
			{
				return float.MaxValue;
			}
			return this._cachedEffectiveDistance;
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0008B30C File Offset: 0x0008950C
		private void CheckAndSwitchState()
		{
			if (this._givenTargetToBoard != null && this._effectiveTarget != null)
			{
				if (this.State != NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected && this.State != NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck && this._selfShip.GetIsConnected())
				{
					if (this._selfShip.SearchShipConnection(this._givenTargetToBoard, true, false, false, true))
					{
						this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected;
						return;
					}
					this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck;
					return;
				}
				else
				{
					MatrixFrame globalFrame = this._effectiveTarget.GlobalFrame;
					MatrixFrame globalFrame2 = this._selfShip.GlobalFrame;
					Vec2 v = this._effectiveSideToBoardIsRight ? globalFrame.rotation.f.AsVec2.LeftVec().Normalized() : globalFrame.rotation.f.AsVec2.RightVec().Normalized();
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway && ((globalFrame.origin.AsVec2 - globalFrame2.origin.AsVec2).LengthSquared < 900f || (globalFrame.origin.AsVec2 + v * 12f - globalFrame2.origin.AsVec2).LengthSquared < 2500f))
					{
						this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose;
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose && ((globalFrame.origin.AsVec2 - globalFrame2.origin.AsVec2).LengthSquared < 900f || (globalFrame.origin.AsVec2 + v * 12f - globalFrame2.origin.AsVec2).LengthSquared < 900f))
					{
						this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.AdjustingOrientation;
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.AdjustingOrientation)
					{
						if ((globalFrame.origin.AsVec2 + v * 12f - globalFrame2.origin.AsVec2).LengthSquared > 2500f)
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose;
						}
						else if (Math.Abs(globalFrame2.rotation.f.AsVec2.Normalized().DotProduct(globalFrame.rotation.f.AsVec2.Normalized())) > 0.8f)
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.InPosition;
						}
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.InPosition)
					{
						if (this._selfShip.GetIsConnected())
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected;
						}
						else if (Math.Abs(globalFrame2.rotation.f.AsVec2.Normalized().DotProduct(globalFrame.rotation.f.AsVec2.Normalized())) < 0.6f)
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.AdjustingOrientation;
						}
						else if ((globalFrame.origin.AsVec2 + v * 12f - globalFrame2.origin.AsVec2).LengthSquared > 2500f)
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose;
						}
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected)
					{
						if (!this._selfShip.GetIsConnected())
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose;
						}
						else if (!this._selfShip.SearchShipConnection(this._givenTargetToBoard, true, false, false, true))
						{
							this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck;
						}
					}
					if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck && !this._selfShip.GetIsConnected())
					{
						this.State = NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway;
					}
				}
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0008B67C File Offset: 0x0008987C
		private bool IsEffectivelyRightSide()
		{
			if (this.State == NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway)
			{
				return this._givenSideToBoardIsRight;
			}
			return (this._selfShip.GameEntity.GlobalPosition.AsVec2 - this._givenTargetToBoard.GameEntity.GlobalPosition.AsVec2).DotProduct(this._givenTargetToBoard.GlobalFrame.rotation.f.AsVec2.LeftVec()) >= 0f;
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0008B70C File Offset: 0x0008990C
		private bool IsRelevantSideOfEnemyShipRight(MissionShip testedShip)
		{
			Vec2 vec;
			MatrixFrame globalFrame;
			if (this.State != NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway)
			{
				vec = this._selfShip.GameEntity.GlobalPosition.AsVec2 - testedShip.GameEntity.GlobalPosition.AsVec2;
				globalFrame = testedShip.GlobalFrame;
				return vec.DotProduct(globalFrame.rotation.f.AsVec2.RightVec()) >= 0f;
			}
			vec = this._selfShip.GameEntity.GlobalPosition.AsVec2 - testedShip.GameEntity.GlobalPosition.AsVec2;
			globalFrame = testedShip.GlobalFrame;
			if (vec.DotProduct(globalFrame.rotation.f.AsVec2) < 0f)
			{
				return this._givenSideToBoardIsRight;
			}
			return !this._givenSideToBoardIsRight;
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0008B7F8 File Offset: 0x000899F8
		private void DetermineEffectiveTargetShip()
		{
			this._effectiveSideToBoardIsRight = this.IsRelevantSideOfEnemyShipRight(this._givenTargetToBoard);
			this._effectiveTarget = this._givenTargetToBoard.GetOutermostConnectedShipFromSide(this._effectiveSideToBoardIsRight, out this._effectiveSideToBoardIsRight, 0UL);
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0008B82C File Offset: 0x00089A2C
		private void ApproachFromDistance(MissionShip enemyShip, out Vec2 desiredPosition)
		{
			Vec2 vec = (enemyShip.GameEntity.GlobalPosition.AsVec2 - this._selfShip.GameEntity.GlobalPosition.AsVec2).Normalized();
			desiredPosition = enemyShip.GlobalFrame.origin.AsVec2 + (this._effectiveSideToBoardIsRight ? vec.RightVec().Normalized() : vec.LeftVec().Normalized()) * 12f;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0008B8CC File Offset: 0x00089ACC
		private void GettingCloseCase(MissionShip enemyShip, out Vec2 desiredPosition, out Vec2 desiredDirection)
		{
			Vec2 vec = this._selfShip.GameEntity.GlobalPosition.AsVec2 - enemyShip.GameEntity.GlobalPosition.AsVec2;
			if (enemyShip == this._givenTargetToBoard)
			{
				MatrixFrame globalFrame = enemyShip.GlobalFrame;
				desiredPosition = globalFrame.origin.AsVec2 + ((vec.DotProduct(globalFrame.rotation.f.AsVec2.LeftVec()) >= 0f) ? globalFrame.rotation.f.AsVec2.LeftVec().Normalized() : globalFrame.rotation.f.AsVec2.RightVec().Normalized()) * 12f;
			}
			else
			{
				this.ApproachFromDistance(enemyShip, out desiredPosition);
			}
			enemyShip.GlobalFrame.origin - this._selfShip.GlobalFrame.origin;
			MatrixFrame globalFrame2 = enemyShip.GlobalFrame;
			Vec2 asVec = globalFrame2.rotation.f.AsVec2;
			globalFrame2 = this._selfShip.GlobalFrame;
			if (asVec.DotProduct(globalFrame2.rotation.f.AsVec2) >= 0f)
			{
				globalFrame2 = enemyShip.GlobalFrame;
				desiredDirection = globalFrame2.rotation.f.AsVec2.Normalized();
				return;
			}
			globalFrame2 = enemyShip.GlobalFrame;
			desiredDirection = -globalFrame2.rotation.f.AsVec2.Normalized();
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0008BA7C File Offset: 0x00089C7C
		public void CalculateShipOrders(out Vec2 desiredPosition, out Vec2 desiredDirection, out MissionShip boardingTargetShip)
		{
			this.CheckAndSwitchState();
			MatrixFrame globalFrame = this._selfShip.GlobalFrame;
			desiredPosition = globalFrame.origin.AsVec2;
			desiredDirection = this._selfShip.GlobalFrame.rotation.f.AsVec2.Normalized();
			boardingTargetShip = null;
			if (this._givenTargetToBoard != null && this._effectiveTarget != null)
			{
				this.DetermineEffectiveTargetShip();
				switch (this.State)
				{
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.ApproachFromFarAway:
					this.ApproachFromDistance(this._effectiveTarget, out desiredPosition);
					boardingTargetShip = null;
					break;
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.GettingClose:
					this.GettingCloseCase(this._effectiveTarget, out desiredPosition, out desiredDirection);
					boardingTargetShip = null;
					break;
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.AdjustingOrientation:
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.InPosition:
					this.GettingCloseCase(this._effectiveTarget, out desiredPosition, out desiredDirection);
					boardingTargetShip = this._effectiveTarget;
					break;
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.Connected:
					boardingTargetShip = this._givenTargetToBoard;
					break;
				case NavalBehaviorBoardShipSubtask.ShipBoardingState.InactiveStuck:
					boardingTargetShip = null;
					break;
				}
				this._cachedEffectiveDistance = desiredPosition.Distance(globalFrame.origin.AsVec2);
			}
		}

		// Token: 0x04000ACE RID: 2766
		private const float MinimumBoardingDistance = 3f;

		// Token: 0x04000ACF RID: 2767
		private const float IdealBoardingDistance = 12f;

		// Token: 0x04000AD0 RID: 2768
		private const float MaximumBoardingDistance = 30f;

		// Token: 0x04000AD1 RID: 2769
		private const float DriftedAwayDistance = 50f;

		// Token: 0x04000AD2 RID: 2770
		private MissionShip _selfShip;

		// Token: 0x04000AD3 RID: 2771
		private MissionShip _givenTargetToBoard;

		// Token: 0x04000AD4 RID: 2772
		private MissionShip _effectiveTarget;

		// Token: 0x04000AD5 RID: 2773
		private bool _givenSideToBoardIsRight;

		// Token: 0x04000AD6 RID: 2774
		private bool _effectiveSideToBoardIsRight;

		// Token: 0x04000AD7 RID: 2775
		private float _cachedEffectiveDistance = float.MaxValue;

		// Token: 0x02000282 RID: 642
		public enum ShipBoardingState
		{
			// Token: 0x04001144 RID: 4420
			ApproachFromFarAway,
			// Token: 0x04001145 RID: 4421
			GettingClose,
			// Token: 0x04001146 RID: 4422
			AdjustingOrientation,
			// Token: 0x04001147 RID: 4423
			InPosition,
			// Token: 0x04001148 RID: 4424
			Connected,
			// Token: 0x04001149 RID: 4425
			InactiveStuck
		}
	}
}
