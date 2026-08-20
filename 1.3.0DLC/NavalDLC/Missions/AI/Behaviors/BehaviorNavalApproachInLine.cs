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
	// Token: 0x020000F6 RID: 246
	public sealed class BehaviorNavalApproachInLine : NavalBehaviorComponent
	{
		// Token: 0x060012AD RID: 4781 RVA: 0x00087D30 File Offset: 0x00085F30
		public BehaviorNavalApproachInLine(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			List<WeakGameEntity> source = new List<WeakGameEntity>();
			this._formationShipAttachmentMachines = (from ce in source
			where ce.HasScriptOfType<ShipAttachmentMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentMachine>()).ToMBList<ShipAttachmentMachine>();
			this._formationShipAttachmentPointMachines = (from ce in source
			where ce.HasScriptOfType<ShipAttachmentPointMachine>()
			select ce.GetFirstScriptOfType<ShipAttachmentPointMachine>()).ToMBList<ShipAttachmentPointMachine>();
			this._navalTeamAI = (base.Formation.Team.TeamAI as TeamAINavalComponent);
			this.CalculateCurrentOrder();
			this._boardShipSubtask = new NavalBehaviorBoardShipSubtask(this._formationMainShip);
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00087E70 File Offset: 0x00086070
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

		// Token: 0x060012AF RID: 4783 RVA: 0x00087F28 File Offset: 0x00086128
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

		// Token: 0x060012B0 RID: 4784 RVA: 0x00088044 File Offset: 0x00086244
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
			if (this._currentState == BehaviorNavalApproachInLine.ShipDefenseState.BeingBoarded)
			{
				base.CurrentOrder = this._formationMainShip.GetMovementOrderToRallyPoint();
				this.CurrentFacingOrder = this._formationMainShip.GetFacingOrderToRallyPoint();
				return;
			}
			base.CurrentOrder = MovementOrder.MovementOrderCharge;
			this.CurrentFacingOrder = FacingOrder.FacingOrderLookAtEnemy;
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x000880E4 File Offset: 0x000862E4
		private void CalculateAndSetShipOrders()
		{
			MatrixFrame globalFrame = this._formationMainShip.GlobalFrame;
			Vec2 vec = globalFrame.origin.AsVec2;
			globalFrame = this._formationMainShip.GlobalFrame;
			Vec2 v = globalFrame.rotation.f.AsVec2;
			MissionShip boardingTargetShip = null;
			BehaviorNavalApproachInLine.ShipDefenseState currentState = this._currentState;
			if (currentState != BehaviorNavalApproachInLine.ShipDefenseState.StandInLine)
			{
				if (currentState - BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp <= 1)
				{
					this._boardShipSubtask.CalculateShipOrders(out vec, out v, out boardingTargetShip);
				}
			}
			else
			{
				Vec2 vec2 = (this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition - this._navalTeamAI.TeamNavalQuerySystem.AverageShipPosition).Normalized();
				if (this._isAnchor)
				{
					Vec2 vec3 = this._navalTeamAI.TeamNavalQuerySystem.AverageShipPosition * (float)this._navalTeamAI.TeamNavalQuerySystem.TeamShipsWithFormationsInLeftToRightOrder.Count;
					vec3 -= this._formationMainShip.GameEntity.GlobalPosition.AsVec2;
					vec3 /= (float)(this._navalTeamAI.TeamNavalQuerySystem.TeamShipsWithFormationsInLeftToRightOrder.Count - 1);
					Vec2 v2 = this._formationMainShip.GameEntity.GlobalPosition.AsVec2 - vec3;
					float num = vec2.DotProduct(v2);
					bool flag = false;
					if (this._navalTeamAI.UseSpawnPathApproachPosition)
					{
						this._navalTeamAI.GetRiverApproachPosition(out vec, out v);
						globalFrame = this._formationMainShip.GlobalFrame;
						bool flag2;
						if (globalFrame.origin.AsVec2.DistanceSquared(vec) > 900f)
						{
							globalFrame = this._formationMainShip.GlobalFrame;
							flag2 = (globalFrame.origin.AsVec2.Distance(this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition) - vec.Distance(this._navalTeamAI.TeamNavalQuerySystem.AverageEnemyShipPosition) >= 50f);
						}
						else
						{
							flag2 = false;
						}
						flag = flag2;
					}
					if (!flag)
					{
						if (this._hasPulledAhead)
						{
							if (num <= 10f)
							{
								this._hasPulledAhead = false;
							}
						}
						else if (num >= 20f)
						{
							this._hasPulledAhead = true;
						}
						v = vec2;
						if (this._hasPulledAhead)
						{
							globalFrame = this._formationMainShip.GlobalFrame;
							vec = globalFrame.origin.AsVec2 + v * 15f;
						}
						else
						{
							globalFrame = this._formationMainShip.GlobalFrame;
							vec = globalFrame.origin.AsVec2 + v * 450f;
						}
					}
				}
				else
				{
					(this._formationMainShip.GlobalFrame.origin - this._allyShip.GlobalFrame.origin).Normalize();
					Vec2 v3;
					if (this._actualRightSide)
					{
						if (!this._navalTeamAI.UseSpawnPathApproachPosition)
						{
							v3 = vec2.RightVec();
						}
						else
						{
							globalFrame = this._allyShip.GlobalFrame;
							v3 = globalFrame.rotation.f.AsVec2.RightVec();
						}
					}
					else if (!this._navalTeamAI.UseSpawnPathApproachPosition)
					{
						v3 = vec2.LeftVec();
					}
					else
					{
						globalFrame = this._allyShip.GlobalFrame;
						v3 = globalFrame.rotation.f.AsVec2.LeftVec();
					}
					globalFrame = this._allyShip.GlobalFrame;
					vec = globalFrame.origin.AsVec2 + vec2 * 30f + v3 * 30f;
					Vec2 v4 = vec;
					globalFrame = this._formationMainShip.GlobalFrame;
					float num2 = (v4 - globalFrame.origin.AsVec2).DotProduct(vec2);
					if (num2 < 0f)
					{
						vec += num2 * vec2;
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

		// Token: 0x060012B2 RID: 4786 RVA: 0x000884E0 File Offset: 0x000866E0
		private void CheckAndSwitchState()
		{
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				switch (this._currentState)
				{
				case BehaviorNavalApproachInLine.ShipDefenseState.StandInLine:
					if (this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.BeingBoarded;
						return;
					}
					if (this._leftAllyShip != null && this._leftAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp;
						this._helpedAllyShip = this._leftAllyShip;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
						return;
					}
					if (this._rightAllyShip != null && this._rightAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp;
						this._helpedAllyShip = this._rightAllyShip;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
						return;
					}
					if (this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						return;
					}
					break;
				case BehaviorNavalApproachInLine.ShipDefenseState.BeingBoarded:
					if (!this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.StandInLine;
						return;
					}
					if (!this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						return;
					}
					break;
				case BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp:
					if (this._formationMainShip.SearchShipConnection(this._helpedAllyShip, true, false, false, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.HelpingFriend;
						return;
					}
					if (this._helpedAllyShip == null || !this._helpedAllyShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.StandInLine;
						this._helpedAllyShip = null;
						return;
					}
					if (this._formationMainShip.SearchShipConnection(null, true, true, true, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.BeingBoarded;
						this._helpedAllyShip = null;
						return;
					}
					if (this._formationMainShip.GetIsConnected())
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded;
						this._helpedAllyShip = null;
						return;
					}
					break;
				case BehaviorNavalApproachInLine.ShipDefenseState.HelpingFriend:
					if (!this._formationMainShip.SearchShipConnection(this._helpedAllyShip, true, false, false, true))
					{
						this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.GoingToHelp;
						this._boardShipSubtask.SetTargetShipAndSide(this._helpedAllyShip, this._tacticallyOnRightSide);
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x000886C4 File Offset: 0x000868C4
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.StandInLine;
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00088720 File Offset: 0x00086920
		protected override void OnBehaviorActivatedAux()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._boardShipSubtask.SetOwnerShip(this._formationMainShip);
			this._boardShipSubtask.SetTargetShipAndSide(null, this._tacticallyOnRightSide);
			this._currentState = BehaviorNavalApproachInLine.ShipDefenseState.StandInLine;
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

		// Token: 0x060012B5 RID: 4789 RVA: 0x00088824 File Offset: 0x00086A24
		private void CancelPreferredTargetShipForAttachmentMachines()
		{
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._formationShipAttachmentMachines)
			{
				shipAttachmentMachine.SetPreferredTargetShip(null);
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00088878 File Offset: 0x00086A78
		public override void OnLostAIControl()
		{
			base.OnLostAIControl();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00088886 File Offset: 0x00086A86
		public override void OnBehaviorCanceled()
		{
			base.OnBehaviorCanceled();
			this.CancelPreferredTargetShipForAttachmentMachines();
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00088894 File Offset: 0x00086A94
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
			MissionShip formationMainShip;
			if (this._formationMainShip.Formation != base.Formation && this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out formationMainShip))
			{
				this._formationMainShip = formationMainShip;
			}
			this.CheckAndSwitchState();
			this.CalculateAndSetShipOrders();
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0008893C File Offset: 0x00086B3C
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
			return ((this._currentState == BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded) ? 0f : 1f) * num * 2f * ((this._currentState != BehaviorNavalApproachInLine.ShipDefenseState.HelpingFinishedStuckBoarded && this._currentState != BehaviorNavalApproachInLine.ShipDefenseState.StandInLine) ? 5f : 1f);
		}

		// Token: 0x04000A95 RID: 2709
		private const float DistanceToKeepWithAllyShip = 30f;

		// Token: 0x04000A96 RID: 2710
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000A97 RID: 2711
		private MissionShip _formationMainShip;

		// Token: 0x04000A98 RID: 2712
		private MBReadOnlyList<ShipAttachmentMachine> _formationShipAttachmentMachines;

		// Token: 0x04000A99 RID: 2713
		private MBReadOnlyList<ShipAttachmentPointMachine> _formationShipAttachmentPointMachines;

		// Token: 0x04000A9A RID: 2714
		private TeamAINavalComponent _navalTeamAI;

		// Token: 0x04000A9B RID: 2715
		private BehaviorNavalApproachInLine.ShipDefenseState _currentState;

		// Token: 0x04000A9C RID: 2716
		private MissionShip _leftAllyShip;

		// Token: 0x04000A9D RID: 2717
		private MissionShip _rightAllyShip;

		// Token: 0x04000A9E RID: 2718
		private MissionShip _helpedAllyShip;

		// Token: 0x04000A9F RID: 2719
		private int _navalLineOrder;

		// Token: 0x04000AA0 RID: 2720
		private bool _actualRightSide;

		// Token: 0x04000AA1 RID: 2721
		private MissionShip _allyShip;

		// Token: 0x04000AA2 RID: 2722
		private bool _tacticallyOnRightSide;

		// Token: 0x04000AA3 RID: 2723
		private bool _isAnchor;

		// Token: 0x04000AA4 RID: 2724
		private bool _hasPulledAhead;

		// Token: 0x04000AA5 RID: 2725
		private NavalBehaviorBoardShipSubtask _boardShipSubtask;

		// Token: 0x0200027C RID: 636
		private enum ShipDefenseState
		{
			// Token: 0x04001123 RID: 4387
			StandInLine,
			// Token: 0x04001124 RID: 4388
			BeingBoarded,
			// Token: 0x04001125 RID: 4389
			GoingToHelp,
			// Token: 0x04001126 RID: 4390
			HelpingFriend,
			// Token: 0x04001127 RID: 4391
			HelpingFinishedStuckBoarded
		}
	}
}
