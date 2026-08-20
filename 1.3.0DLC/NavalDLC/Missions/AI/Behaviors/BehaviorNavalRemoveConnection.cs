using System;
using System.Collections.Generic;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000FA RID: 250
	public sealed class BehaviorNavalRemoveConnection : NavalBehaviorComponent
	{
		// Token: 0x060012E2 RID: 4834 RVA: 0x0008AB4C File Offset: 0x00088D4C
		public BehaviorNavalRemoveConnection(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			this.CalculateCurrentOrder();
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0008ABAE File Offset: 0x00088DAE
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x0008ABE1 File Offset: 0x00088DE1
		protected override void CalculateCurrentOrder()
		{
			base.CurrentOrder = ((this._formationMainShip != null) ? NavalOrderController.GetNavalDefensiveMovementOrder(this._formationMainShip) : MovementOrder.MovementOrderStop);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0008AC03 File Offset: 0x00088E03
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0008AC38 File Offset: 0x00088E38
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x0008AC70 File Offset: 0x00088E70
		protected override void OnBehaviorActivatedAux()
		{
			this._readyToSeparate = false;
			this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			if (this._formationMainShip != null)
			{
				this._formationMainShip.ShipOrder.SetBoardingTargetShip(null);
				this._formationMainShip.ShipOrder.SetCutLoose(false);
				this._formationMainShip.ShipOrder.SetOrderOarsmenLevel(2);
				this._formationMainShip.ShipOrder.SetShipStopOrder();
			}
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0008AD58 File Offset: 0x00088F58
		public override void TickOccasionally()
		{
			this.CalculateCurrentOrder();
			base.Formation.SetMovementOrder(base.CurrentOrder);
			if (!this._readyToSeparate && this._formationMainShip != null)
			{
				int num = 0;
				using (List<IFormationUnit>.Enumerator enumerator = base.Formation.UnitsWithoutLooseDetachedOnes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Agent agent;
						if ((agent = (enumerator.Current as Agent)) != null)
						{
							int currentNavigationFaceId = agent.GetCurrentNavigationFaceId();
							if (currentNavigationFaceId >= 0 && !this._formationMainShip.IsAgentOnShipNavmesh(currentNavigationFaceId))
							{
								num++;
							}
						}
					}
				}
				if ((float)num <= (float)base.Formation.CountOfUnitsWithoutLooseDetachedOnes * 0.2f)
				{
					this._readyToSeparate = true;
				}
			}
			if (this._readyToSeparate)
			{
				this._formationMainShip.ShipOrder.SetCutLoose(true);
			}
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0008AE30 File Offset: 0x00089030
		protected override float GetAiWeight()
		{
			if (this._formationMainShip.Formation != base.Formation)
			{
				this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			}
			if (!this._formationMainShip.GetIsConnected() || this._formationMainShip.SearchShipConnection(null, true, true, true, true))
			{
				return 0f;
			}
			return 5000f;
		}

		// Token: 0x04000AC9 RID: 2761
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000ACA RID: 2762
		private MissionShip _formationMainShip;

		// Token: 0x04000ACB RID: 2763
		private bool _readyToSeparate;
	}
}
