using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000F7 RID: 247
	public sealed class BehaviorNavalDefendInLine : NavalBehaviorComponent
	{
		// Token: 0x060012BA RID: 4794 RVA: 0x00088A1C File Offset: 0x00086C1C
		public BehaviorNavalDefendInLine(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			List<WeakGameEntity> source = new List<WeakGameEntity>();
			this._formationShipAttachmentMachines = (from ce in source
			where ce.HasScriptOfType<ShipAttachmentMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentMachine>()).ToMBList<ShipAttachmentMachine>();
			(from ce in source
			where ce.HasScriptOfType<ShipAttachmentPointMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentPointMachine>()).ToMBList<ShipAttachmentPointMachine>();
			this._navalTeamAI = (base.Formation.Team.TeamAI as TeamAINavalComponent);
			this.CalculateCurrentOrder();
			this._boardShipSubtask = new NavalBehaviorBoardShipSubtask(this._formationMainShip);
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00088B58 File Offset: 0x00086D58
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._leftAllyShip = null;
			this._rightAllyShip = null;
			if (this._navalLineOrder >= this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count || this._navalLineOrder < 0)
			{
				this._navalLineOrder = 0;
			}
			this.SetTargetShipSideAndOrder(this._tacticallyOnRightSide, this._navalLineOrder, this._isAnchor);
			if (this._helpedAllyShip != null)
			{
				this._helpedAllyShip = (this._tacticallyOnRightSide ? this._leftAllyShip : this._rightAllyShip);
			}
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00088C10 File Offset: 0x00086E10
		public void SetTargetShipSideAndOrder(bool rightSide, int navalLineOrder, bool isAnchor)
		{
			if (this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count > 0)
			{
				this._isAnchor = isAnchor;
				this._tacticallyOnRightSide = rightSide;
				this._actualRightSide = rightSide;
				this._navalLineOrder = navalLineOrder;
				Formation formation = (navalLineOrder > 0) ? this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.ElementAt(this._navalLineOrder - 1) : null;
				Formation formation2 = (navalLineOrder < this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.Count - 1) ? this._navalTeamAI.TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder.ElementAt(this._navalLineOrder + 1) : null;
				if (formation != null)
				{
					this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, formation.FormationIndex, out this._leftAllyShip);
				}
				if (formation2 != null)
				{
					this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, formation2.FormationIndex, out this._rightAllyShip);
				}
				if (this._tacticallyOnRightSide)
				{
					this._allyShip = this._leftAllyShip;
					return;
				}
				this._allyShip = this._rightAllyShip;
			}
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00088D2C File Offset: 0x00086F2C
		protected override void CalculateCurrentOrder()
		{
			if (this._navalShipsLogic == null || base.Formation.CachedClosestEnemyFormation == null || this._allyShip == null)
			{
				base.CurrentOrder = MovementOrder.MovementOrderStop;
				return;
			}
			if (this._formationMainShip == null || !this._formationMainShip.SearchShipConnection(null, true, true, true, false))
			{
				base.CurrentOrder = MovementOrder.MovementOrderStop;
				return;
			}
			if (this._currentState == BehaviorNavalDefendInLine.ShipDefenseState.BeingBoarded)
			{
				base.CurrentOrder = this._formationMainShip.GetMovementOrderToRallyPoint();
				this.CurrentFacingOrder = this._formationMainShip.GetFacingOrderToRallyPoint();
				return;
			}
			base.CurrentOrder = MovementOrder.MovementOrderCharge;
			this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00088DCC File Offset: 0x00086FCC
		private void CalculateAndSetShipOrders()
		{
			MatrixFrame globalFrame = this._formationMainShip.GlobalFrame;
			Vec2 vec = globalFrame.origin.AsVec2;
			Vec2 v = globalFrame.rotation.f.AsVec2.Normalized();
			MissionShip boardingTargetShip = null;
			BehaviorNavalDefendInLine.ShipDefenseState currentState = this._currentState;
			if (currentState != BehaviorNavalDefendInLine.ShipDefenseState.StandInLine)
			{
				if (currentState - BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp <= 1)
				{
					this._boardShipSubtask.CalculateShipOrders(out vec, out v, out boardingTargetShip);
				}
			}
			else
			{
				Vec2 vec2 = (this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition - this._navalTeamAI.TeamNavalQuerySystem.AverageShipPosition).Normalized();
				if (this._isAnchor)
				{
					bool flag = false;
					if (this._navalTeamAI.UseSpawnPathApproachPosition)
					{
						this._navalTeamAI.GetRiverApproachPosition(out vec, out v);
						MatrixFrame globalFrame2 = this._formationMainShip.GlobalFrame;
						bool flag2;
						if (globalFrame2.origin.AsVec2.DistanceSquared(vec) > 900f)
						{
							globalFrame2 = this._formationMainShip.GlobalFrame;
							flag2 = (globalFrame2.origin.AsVec2.Distance(this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition) - vec.Distance(this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition) >= 50f);
						}
						else
						{
							flag2 = false;
						}
						flag = flag2;
					}
					if (!flag)
					{
						v = vec2;
						vec = globalFrame.origin.AsVec2 + v * 15f;
					}
				}
				else
				{
					MatrixFrame globalFrame3 = this._allyShip.GlobalFrame;
					(globalFrame.origin - globalFrame3.origin).Normalize();
					MatrixFrame globalFrame2;
					Vec2 v2;
					if (this._actualRightSide)
					{
						if (!this._navalTeamAI.UseSpawnPathApproachPosition)
						{
							v2 = vec2.RightVec();
						}
						else
						{
							globalFrame2 = this._allyShip.GlobalFrame;
							v2 = globalFrame2.rotation.f.AsVec2.RightVec();
						}
					}
					else if (!this._navalTeamAI.UseSpawnPathApproachPosition)
					{
						v2 = vec2.LeftVec();
					}
					else
					{
						globalFrame2 = this._allyShip.GlobalFrame;
						v2 = globalFrame2.rotation.f.AsVec2.LeftVec();
					}
					globalFrame2 = this._allyShip.GlobalFrame;
					vec = globalFrame2.origin.AsVec2 + vec2 * 10f + v2 * 30f;
					Vec2 v3 = vec;
					globalFrame2 = this._formationMainShip.GlobalFrame;
					float num = (v3 - globalFrame2.origin.AsVec2).DotProduct(vec2);
					if (num < 0f)
					{
						vec += num * vec2;
					}
					v = vec2;
				}
			}
			if (this._formationMainShip.IsFormationAndShipAIControlled)
			{
				this._formationMainShip.ShipOrder.SetShipMovementOrder(vec, v);
				this._formationMainShip.ShipOrder.SetBoardingTargetShip(boardingTargetShip);
			}
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x000890B4 File Offset: 0x000872B4
		private void CheckAndSwitchState()
		{
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				switch (this._currentState)
				{
				case BehaviorNavalDefendInLine.ShipDefenseState.StandInLine:
					if (this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.BeingBoarded;
						return;
					}
					if (this._leftAllyShip != null && this._leftAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp;
						this._helpedAllyShip = this._leftAllyShip;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
						return;
					}
					if (this._rightAllyShip != null && this._rightAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp;
						this._helpedAllyShip = this._rightAllyShip;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
						return;
					}
					if (this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						return;
					}
					break;
				case BehaviorNavalDefendInLine.ShipDefenseState.BeingBoarded:
					if (!this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
						return;
					}
					if (!this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						return;
					}
					if (!this._formationMainShip.ShipOrder.IsEnemyOnShip)
					{
						this._formationMainShip.SearchShipConnection(null, true, false, true, true);
						return;
					}
					break;
				case BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp:
					if (this._formationMainShip.SearchShipConnection(this._helpedAllyShip, true, false, false, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.HelpingFriend;
						return;
					}
					if (this._helpedAllyShip == null || !this._helpedAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
						this._helpedAllyShip = null;
						return;
					}
					if (this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.BeingBoarded;
						this._helpedAllyShip = null;
						return;
					}
					if (this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						this._helpedAllyShip = null;
						return;
					}
					break;
				case BehaviorNavalDefendInLine.ShipDefenseState.HelpingFriend:
					if (!this._formationMainShip.SearchShipConnection(this._helpedAllyShip, true, false, false, true))
					{
						this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.GoingToHelp;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x000892BC File Offset: 0x000874BC
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00089317 File Offset: 0x00087517
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00089358 File Offset: 0x00087558
		protected override void OnBehaviorActivatedAux()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._boardShipSubtask.SetOwnerShip(this._formationMainShip);
			this._boardShipSubtask.SetTargetShipAndSide(null, this._tacticallyOnRightSide ^ this._swapSide);
			this._currentState = BehaviorNavalDefendInLine.ShipDefenseState.StandInLine;
			this._formationMainShip.ShipOrder.SetBoardingTargetShip(null);
			this._formationMainShip.ShipOrder.SetCutLoose(false);
			this._formationMainShip.ShipOrder.SetOrderOarsmenLevel(2);
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x00089464 File Offset: 0x00087664
		private void CancelPreferredTargetShipForAttachmentMachines()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._formationShipAttachmentMachines)
			{
				shipAttachmentMachine.SetPreferredTargetShip(null);
			}
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x000894B8 File Offset: 0x000876B8
		public override void OnLostAIControl()
		{
			base.OnLostAIControl();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x000894C6 File Offset: 0x000876C6
		public override void OnBehaviorCanceled()
		{
			base.OnBehaviorCanceled();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x000894D4 File Offset: 0x000876D4
		public override void TickOccasionally()
		{
			if (this._navalShipsLogic == null)
			{
				this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
				if (this._navalShipsLogic == null)
				{
					return;
				}
			}
			if (this._formationMainShip.Formation != base.Formation)
			{
				this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			}
			this.CheckAndSwitchState();
			this.CalculateAndSetShipOrders();
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00089578 File Offset: 0x00087778
		protected override float GetAiWeight()
		{
			float num = 1f;
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				if (base.Formation.QuerySystem.FormationMeleeFightingPower > 0f)
				{
					float num2 = base.Formation.CachedClosestEnemyFormation.FormationMeleeFightingPower / base.Formation.QuerySystem.FormationMeleeFightingPower;
					num *= ((num2 >= 1f) ? num2 : 1f);
				}
				else
				{
					num = 2f;
				}
			}
			float num3 = 1f / base.Formation.Team.QuerySystem.TotalPowerRatio;
			num *= ((num3 >= 1f) ? num3 : 1f);
			return ((this._currentState == BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded) ? 0f : 1f) * num * 2f * ((this._currentState != BehaviorNavalDefendInLine.ShipDefenseState.HelpingFinishedStuckBoarded && this._currentState != BehaviorNavalDefendInLine.ShipDefenseState.StandInLine) ? 5f : 1f);
		}

		// Token: 0x04000AA6 RID: 2726
		private const float DistanceToKeepWithAllyShip = 30f;

		// Token: 0x04000AA7 RID: 2727
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000AA8 RID: 2728
		private MissionShip _formationMainShip;

		// Token: 0x04000AA9 RID: 2729
		private MBReadOnlyList<ShipAttachmentMachine> _formationShipAttachmentMachines;

		// Token: 0x04000AAA RID: 2730
		private TeamAINavalComponent _navalTeamAI;

		// Token: 0x04000AAB RID: 2731
		private BehaviorNavalDefendInLine.ShipDefenseState _currentState;

		// Token: 0x04000AAC RID: 2732
		private MissionShip _leftAllyShip;

		// Token: 0x04000AAD RID: 2733
		private MissionShip _rightAllyShip;

		// Token: 0x04000AAE RID: 2734
		private MissionShip _helpedAllyShip;

		// Token: 0x04000AAF RID: 2735
		private int _navalLineOrder;

		// Token: 0x04000AB0 RID: 2736
		private bool _swapSide;

		// Token: 0x04000AB1 RID: 2737
		private bool _actualRightSide;

		// Token: 0x04000AB2 RID: 2738
		private MissionShip _allyShip;

		// Token: 0x04000AB3 RID: 2739
		private bool _tacticallyOnRightSide;

		// Token: 0x04000AB4 RID: 2740
		private bool _isAnchor;

		// Token: 0x04000AB5 RID: 2741
		private NavalBehaviorBoardShipSubtask _boardShipSubtask;

		// Token: 0x0200027E RID: 638
		private enum ShipDefenseState
		{
			// Token: 0x0400112E RID: 4398
			StandInLine,
			// Token: 0x0400112F RID: 4399
			BeingBoarded,
			// Token: 0x04001130 RID: 4400
			GoingToHelp,
			// Token: 0x04001131 RID: 4401
			HelpingFriend,
			// Token: 0x04001132 RID: 4402
			HelpingFinishedStuckBoarded
		}
	}
}
