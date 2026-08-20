using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NetworkMessages.FromClient;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.TeamAI
{
	// Token: 0x020000EF RID: 239
	internal class NavalOrderController : OrderController
	{
		// Token: 0x0600125F RID: 4703 RVA: 0x00085369 File Offset: 0x00083569
		public NavalOrderController(Mission mission, Team team, Agent owner) : base(mission, team, owner)
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00085384 File Offset: 0x00083584
		protected override void SelectAllFormations(Agent selectorAgent, bool uiFeedback)
		{
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new SelectAllFormations());
				GameNetwork.EndModuleEventAsClient();
			}
			if (uiFeedback && selectorAgent != null && base.AreGesturesEnabled())
			{
				selectorAgent.MakeVoice(SkinVoiceManager.VoiceType.Everyone, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
			}
			this._selectedFormations.Clear();
			IEnumerable<Formation> enumerable = from f in this.Team.FormationsIncludingEmpty
			where this.IsFormationSelectable(f, selectorAgent)
			select f;
			if (enumerable.Count<Formation>() == 1)
			{
				this._selectedFormations.Add(enumerable.First<Formation>());
			}
			else
			{
				foreach (Formation formation in enumerable)
				{
					if (!NavalDLCHelpers.IsAgentCaptainOfFormationShip(selectorAgent, formation))
					{
						this._selectedFormations.Add(formation);
					}
				}
			}
			base.OnSelectedFormationsCollectionChanged();
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x0008547C File Offset: 0x0008367C
		protected override void SelectFormation(Formation formation, Agent selectorAgent)
		{
			if (!this._selectedFormations.Contains(formation) && base.IsFormationSelectable(formation, selectorAgent))
			{
				if (GameNetwork.IsClient)
				{
					GameNetwork.BeginModuleEventAsClient();
					GameNetwork.WriteMessage(new SelectFormation(formation.Index));
					GameNetwork.EndModuleEventAsClient();
				}
				if (selectorAgent != null && base.AreGesturesEnabled())
				{
					OrderController.PlayFormationSelectedGesture(formation, selectorAgent);
				}
				if (NavalDLCHelpers.IsAgentCaptainOfFormationShip(selectorAgent, formation))
				{
					this._selectedFormations.Clear();
				}
				else
				{
					this._selectedFormations.RemoveAll((Formation x) => NavalDLCHelpers.IsAgentCaptainOfFormationShip(selectorAgent, x));
				}
				this._selectedFormations.Add(formation);
				base.OnSelectedFormationsCollectionChanged();
			}
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x0008553B File Offset: 0x0008373B
		public override void SetOrderWithTwoPositions(OrderType orderType, WorldPosition position1, WorldPosition position2)
		{
			this.SetOrderWithPosition(orderType, position1);
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00085548 File Offset: 0x00083748
		public override void SetOrderWithPosition(OrderType orderType, WorldPosition position)
		{
			base.BeforeSetOrder(orderType);
			this.SetSkirmishState(false);
			this.SetDefensiveState(false);
			MBList<Formation> mblist = (from sf in (base.SelectedFormations[0].Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder
			where base.SelectedFormations.Contains(sf)
			select sf).ToMBList<Formation>();
			for (int i = 0; i < mblist.Count; i++)
			{
				Formation formation = mblist[i];
				float f = (-(((float)mblist.Count - 1f) * 0.5f) + (float)i) * 20f;
				Vec2 vec = position.AsVec2 + f * ((base.SelectedFormations[0].Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.AverageEnemyShipPosition - (base.SelectedFormations[0].Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.AverageShipPosition).RightVec().Normalized();
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				if (!missionShip.IsPlayerControlled)
				{
					missionShip.ShipOrder.SetShipMovementOrder(vec);
				}
			}
			base.FireOnOrderIssued(orderType, mblist, this, Array.Empty<object>());
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x0008569C File Offset: 0x0008389C
		public override void SetOrder(OrderType orderType)
		{
			switch (orderType)
			{
			case OrderType.Charge:
			case OrderType.ChargeWithTarget:
				base.SetOrder(orderType);
				this.SetDefensiveState(false);
				goto IL_EA;
			case OrderType.StandYourGround:
				base.BeforeSetOrder(orderType);
				this.SetNavalStop();
				goto IL_EA;
			case OrderType.FollowMe:
				base.BeforeSetOrder(orderType);
				this.SetNavalFollowMeOrder();
				this.SetSkirmishState(false);
				this.SetDefensiveState(false);
				goto IL_EA;
			case OrderType.FollowEntity:
			case OrderType.AdvanceTenPaces:
			case OrderType.FallBackTenPaces:
			case OrderType.FallBack:
				break;
			case OrderType.Retreat:
				base.BeforeSetOrder(orderType);
				this.SetNavalRetreat();
				goto IL_EA;
			case OrderType.Advance:
				base.BeforeSetOrder(orderType);
				this.SetNavalEngageWithTargetFormation(null);
				goto IL_EA;
			case OrderType.LookAtEnemy:
			case OrderType.LookAtDirection:
				goto IL_EA;
			default:
				if (orderType == OrderType.Mount)
				{
					base.BeforeSetOrder(orderType);
					this.SetNavalTroopsDefensive();
					this.SetSkirmishState(false);
					this.SetDefensiveState(true);
					goto IL_EA;
				}
				if (orderType == OrderType.Dismount)
				{
					base.BeforeSetOrder(orderType);
					this.SetNavalSkirmishWithTargetFormation(null);
					this.SetSkirmishState(true);
					this.SetDefensiveState(false);
					goto IL_EA;
				}
				break;
			}
			base.SetOrder(orderType);
			IL_EA:
			base.FireOnOrderIssued(orderType, base.SelectedFormations, this, Array.Empty<object>());
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x000857A6 File Offset: 0x000839A6
		public override void SetOrderWithAgent(OrderType orderType, Agent agent)
		{
			base.SetOrderWithAgent(orderType, agent);
			if (!NavalDLCHelpers.IsShipOrdersAvailable())
			{
				this.SetSkirmishState(false);
				this.SetDefensiveState(false);
			}
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000857C8 File Offset: 0x000839C8
		private void SetSkirmishState(bool isSkirmishing)
		{
			for (int i = 0; i < base.SelectedFormations.Count; i++)
			{
				base.SelectedFormations[i].SetRidingOrder(isSkirmishing ? RidingOrder.RidingOrderDismount : RidingOrder.RidingOrderFree);
			}
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x0008580C File Offset: 0x00083A0C
		private void SetDefensiveState(bool isDefensive)
		{
			for (int i = 0; i < base.SelectedFormations.Count; i++)
			{
				base.SelectedFormations[i].SetRidingOrder(isDefensive ? RidingOrder.RidingOrderMount : RidingOrder.RidingOrderFree);
			}
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x00085850 File Offset: 0x00083A50
		public override void SetOrderWithFormation(OrderType orderType, Formation orderFormation)
		{
			if (orderType == OrderType.Advance)
			{
				base.BeforeSetOrder(orderType);
				this.SetNavalEngageWithTargetFormation(orderFormation);
				base.FireOnOrderIssued(orderType, base.SelectedFormations, this, Array.Empty<object>());
			}
			else if (orderType == OrderType.Dismount)
			{
				base.BeforeSetOrder(orderType);
				this.SetNavalSkirmishWithTargetFormation(orderFormation);
				base.FireOnOrderIssued(orderType, base.SelectedFormations, this, Array.Empty<object>());
			}
			else
			{
				base.SetOrderWithFormation(orderType, orderFormation);
			}
			this.SetSkirmishState(false);
			this.SetDefensiveState(false);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x000858C3 File Offset: 0x00083AC3
		public override void SetOrderWithOrderableObject(IOrderable target)
		{
			base.BeforeSetOrder(OrderType.FollowMe);
			this.SetNavalFollowOrder(target as MissionShip);
			base.FireOnOrderIssued(OrderType.FollowMe, base.SelectedFormations, this, Array.Empty<object>());
			this.SetSkirmishState(false);
			this.SetDefensiveState(false);
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x000858FC File Offset: 0x00083AFC
		private void SetNavalFollowOrder(MissionShip targetShip)
		{
			MBList<Formation> mblist = (from sf in (base.SelectedFormations[0].Team.TeamAI as TeamAINavalComponent).TeamNavalQuerySystem.FormationsInShipsInLeftToRightOrder
			where base.SelectedFormations.Contains(sf)
			select sf).ToMBList<Formation>();
			for (int i = 0; i < mblist.Count; i++)
			{
				Formation formation = base.SelectedFormations[i];
				float offsetDistance = (-(((float)mblist.Count - 1f) * 0.5f) + (float)i) * 20f;
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				if (missionShip != targetShip)
				{
					missionShip.ShipOrder.SetShipFollowOrder(targetShip, offsetDistance);
					missionShip.ShipOrder.SetCutLoose(true);
				}
			}
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x000859C0 File Offset: 0x00083BC0
		private void SetNavalFollowMeOrder()
		{
			MissionShip formationShip = Agent.Main.GetComponent<AgentNavalComponent>().FormationShip;
			this.SetNavalFollowOrder(formationShip);
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x000859E4 File Offset: 0x00083BE4
		private void SetNavalEngageWithTargetFormation(Formation targetFormation)
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				if (targetFormation != null || formation.CachedClosestEnemyFormation != null)
				{
					bool flag = targetFormation != null;
					MissionShip missionShip;
					this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
					if (flag)
					{
						MissionShip missionShip2;
						this._navalShipsLogic.GetShip(targetFormation.Team.TeamSide, targetFormation.FormationIndex, out missionShip2);
						missionShip.ShipOrder.SetShipEngageOrder(missionShip2);
						missionShip.ShipOrder.SetBoardingTargetShip(missionShip2);
					}
					else
					{
						missionShip.ShipOrder.SetShipEngageOrder(true);
						if (missionShip.ShipOrder.TargetShip != null)
						{
							missionShip.ShipOrder.SetBoardingTargetShip(missionShip.ShipOrder.TargetShip);
						}
					}
				}
			}
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x00085AD4 File Offset: 0x00083CD4
		private void SetNavalSkirmishWithTargetFormation(Formation targetFormation)
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				if (targetFormation != null || formation.CachedClosestEnemyFormation != null)
				{
					MissionShip missionShip;
					this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
					if (targetFormation != null)
					{
						MissionShip shipSkirmishOrder;
						this._navalShipsLogic.GetShip(targetFormation.Team.TeamSide, targetFormation.FormationIndex, out shipSkirmishOrder);
						missionShip.ShipOrder.SetShipSkirmishOrder(shipSkirmishOrder);
					}
					else
					{
						missionShip.ShipOrder.SetShipSkirmishOrder(true);
					}
					missionShip.ShipOrder.SetCutLoose(true);
				}
			}
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00085B98 File Offset: 0x00083D98
		private void SetNavalStop()
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				missionShip.ShipOrder.SetShipStopOrder();
				missionShip.ShipOrder.SetBoardingTargetShip(null);
				missionShip.ShipOrder.SetCutLoose(false);
			}
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x00085C28 File Offset: 0x00083E28
		private void SetNavalRetreat()
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				missionShip.ShipOrder.SetShipRetreatOrder();
				missionShip.ShipOrder.SetCutLoose(true);
			}
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x00085CAC File Offset: 0x00083EAC
		private void SetNavalTroopsAggressive()
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
				formation.SetRidingOrder(RidingOrder.RidingOrderDismount);
			}
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x00085D0C File Offset: 0x00083F0C
		public static MovementOrder GetNavalDefensiveMovementOrder(MissionShip missionShip)
		{
			WorldPosition position;
			missionShip.GetWorldPositionOnDeck(out position);
			return MovementOrder.MovementOrderMove(position);
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00085D28 File Offset: 0x00083F28
		private void SetNavalTroopsDefensive()
		{
			foreach (Formation formation in base.SelectedFormations)
			{
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation.Team.TeamSide, formation.FormationIndex, out missionShip);
				if (missionShip != null)
				{
					missionShip.SetPositioningOrdersToRallyPoint(true, true);
				}
				formation.SetRidingOrder(RidingOrder.RidingOrderMount);
			}
		}

		// Token: 0x04000A77 RID: 2679
		private readonly NavalShipsLogic _navalShipsLogic;
	}
}
