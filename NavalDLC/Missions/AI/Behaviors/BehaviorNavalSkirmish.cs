using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000FB RID: 251
	public sealed class BehaviorNavalSkirmish : NavalBehaviorComponent
	{
		// Token: 0x060012EA RID: 4842 RVA: 0x0008AEA8 File Offset: 0x000890A8
		public BehaviorNavalSkirmish(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0008AF08 File Offset: 0x00089108
		private void CalculateAndSetShipOrders()
		{
			if (base.Formation.CachedClosestEnemyFormation != null && this._formationMainShip.IsFormationAndShipAIControlled)
			{
				MissionShip missionShip = this._navalShipsLogic.GetShipAssignment(base.Formation.CachedClosestEnemyFormation.Team.Team.TeamSide, base.Formation.CachedClosestEnemyFormation.Formation.FormationIndex).MissionShip;
				this._formationMainShip.ShipOrder.SetShipSkirmishOrder(missionShip);
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0008AF80 File Offset: 0x00089180
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0008AFB4 File Offset: 0x000891B4
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0008B008 File Offset: 0x00089208
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0008B044 File Offset: 0x00089244
		protected override void OnBehaviorActivatedAux()
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
			this._formationMainShip.ShipOrder.SetBoardingTargetShip(null);
			this._formationMainShip.ShipOrder.SetCutLoose(false);
			this._formationMainShip.ShipOrder.SetOrderOarsmenLevel(2);
			base.Formation.SetMovementOrder(base.CurrentOrder);
			base.Formation.SetFacingOrder(this.CurrentFacingOrder);
			base.Formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderWide, true);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0008B118 File Offset: 0x00089318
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
			this.CalculateAndSetShipOrders();
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0008B144 File Offset: 0x00089344
		protected override float GetAiWeight()
		{
			if (this._formationMainShip.Formation != base.Formation)
			{
				this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			}
			float value = 0f;
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				if (base.Formation.CachedClosestEnemyFormation.FormationMeleeFightingPower > 0f)
				{
					value = base.Formation.QuerySystem.FormationMeleeFightingPower / base.Formation.CachedClosestEnemyFormation.FormationMeleeFightingPower;
				}
				else
				{
					value = 5f;
				}
			}
			return ((this._formationMainShip == null || this._formationMainShip.GetIsConnected()) ? 0f : 1.5f) * MathF.Clamp(value, 0f, 5f) * base.Formation.QuerySystem.RangedUnitRatio;
		}

		// Token: 0x04000ACC RID: 2764
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000ACD RID: 2765
		private MissionShip _formationMainShip;
	}
}
