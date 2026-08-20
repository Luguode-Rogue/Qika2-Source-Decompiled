using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using NetworkMessages.FromClient;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000151 RID: 337
	public class OrderController
	{
		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x00032624 File Offset: 0x00030824
		// (set) Token: 0x0600116D RID: 4461 RVA: 0x0003262C File Offset: 0x0003082C
		public SiegeWeaponController SiegeWeaponController { get; private set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x00032635 File Offset: 0x00030835
		public MBReadOnlyList<Formation> SelectedFormations
		{
			get
			{
				return this._selectedFormations;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x0003263D File Offset: 0x0003083D
		public bool FormationUpdateEnabledAfterSetOrder
		{
			get
			{
				return this._formationUpdateEnabledAfterSetOrder;
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06001170 RID: 4464 RVA: 0x00032648 File Offset: 0x00030848
		// (remove) Token: 0x06001171 RID: 4465 RVA: 0x00032680 File Offset: 0x00030880
		public event OnOrderIssuedDelegate OnOrderIssued;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06001172 RID: 4466 RVA: 0x000326B8 File Offset: 0x000308B8
		// (remove) Token: 0x06001173 RID: 4467 RVA: 0x000326F0 File Offset: 0x000308F0
		public event Action OnSelectedFormationsChanged;

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001174 RID: 4468 RVA: 0x00032725 File Offset: 0x00030925
		// (set) Token: 0x06001175 RID: 4469 RVA: 0x0003272D File Offset: 0x0003092D
		public Dictionary<Formation, Formation> simulationFormations { get; private set; }

		// Token: 0x06001176 RID: 4470 RVA: 0x00032738 File Offset: 0x00030938
		public OrderController(Mission mission, Team team, Agent owner)
		{
			this._mission = mission;
			this.Team = team;
			this.Owner = owner;
			this._gesturesEnabled = true;
			this._selectedFormations = new MBList<Formation>();
			this.SiegeWeaponController = new SiegeWeaponController(mission, this.Team);
			this.simulationFormations = new Dictionary<Formation, Formation>();
			this.actualWidths = new Dictionary<Formation, float>();
			this.actualUnitSpacings = new Dictionary<Formation, int>();
			this._yellingAfterChargeOrderTimer = new MissionTimer(30f);
			this._yellingAfterChargeOrderTimer.Set(-30f);
			foreach (Formation formation in this.Team.FormationsIncludingEmpty)
			{
				formation.OnWidthChanged += this.Formation_OnWidthChanged;
				formation.OnUnitSpacingChanged += this.Formation_OnUnitSpacingChanged;
			}
			if (this.Team.IsPlayerGeneral)
			{
				foreach (Formation formation2 in this.Team.FormationsIncludingEmpty)
				{
					formation2.PlayerOwner = owner;
				}
			}
			this.CreateDefaultOrderOverrides();
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0003288C File Offset: 0x00030A8C
		internal void AssignDelegatesToController(OrderController newController)
		{
			newController.OnOrderIssued = this.OnOrderIssued;
			newController.OnSelectedFormationsChanged = this.OnSelectedFormationsChanged;
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x000328A6 File Offset: 0x00030AA6
		private void Formation_OnUnitSpacingChanged(Formation formation)
		{
			this.actualUnitSpacings.Remove(formation);
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x000328B5 File Offset: 0x00030AB5
		private void Formation_OnWidthChanged(Formation formation)
		{
			this.actualWidths.Remove(formation);
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x000328C4 File Offset: 0x00030AC4
		protected void OnSelectedFormationsCollectionChanged()
		{
			Action onSelectedFormationsChanged = this.OnSelectedFormationsChanged;
			if (onSelectedFormationsChanged != null)
			{
				onSelectedFormationsChanged();
			}
			foreach (Formation key in this.SelectedFormations.Except(this.simulationFormations.Keys))
			{
				this.simulationFormations[key] = new Formation(null, -1);
			}
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x00032940 File Offset: 0x00030B40
		protected virtual void SelectFormation(Formation formation, Agent selectorAgent)
		{
			if (!this._selectedFormations.Contains(formation) && this.IsFormationSelectable(formation, selectorAgent))
			{
				if (GameNetwork.IsClient)
				{
					GameNetwork.BeginModuleEventAsClient();
					GameNetwork.WriteMessage(new SelectFormation(formation.Index));
					GameNetwork.EndModuleEventAsClient();
				}
				if (selectorAgent != null && this.AreGesturesEnabled())
				{
					OrderController.PlayFormationSelectedGesture(formation, selectorAgent);
				}
				MBDebug.Print(((formation != null) ? new FormationClass?(formation.RepresentativeClass) : null) + " added to selected formations.", 0, Debug.DebugColor.White, 17592186044416UL);
				this._selectedFormations.Add(formation);
				this.OnSelectedFormationsCollectionChanged();
				return;
			}
			Debug.FailedAssert("Formation already selected or is not selectable", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "SelectFormation", 194);
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x00032A00 File Offset: 0x00030C00
		public void SelectFormation(Formation formation)
		{
			this.SelectFormation(formation, this.Owner);
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x00032A10 File Offset: 0x00030C10
		public void DeselectFormation(Formation formation)
		{
			if (this._selectedFormations.Contains(formation))
			{
				if (GameNetwork.IsClient)
				{
					GameNetwork.BeginModuleEventAsClient();
					GameNetwork.WriteMessage(new UnselectFormation(formation.Index));
					GameNetwork.EndModuleEventAsClient();
				}
				MBDebug.Print(((formation != null) ? new FormationClass?(formation.RepresentativeClass) : null) + " is removed from selected formations.", 0, Debug.DebugColor.White, 17592186044416UL);
				this._selectedFormations.Remove(formation);
				this.OnSelectedFormationsCollectionChanged();
				return;
			}
			Debug.FailedAssert("Trying to deselect an unselected formation", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "DeselectFormation", 220);
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00032AB2 File Offset: 0x00030CB2
		public bool IsFormationListening(Formation formation)
		{
			return this.SelectedFormations.Contains(formation);
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x00032AC0 File Offset: 0x00030CC0
		public bool IsFormationSelectable(Formation formation)
		{
			return this.IsFormationSelectable(formation, this.Owner);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x00032ACF File Offset: 0x00030CCF
		public bool BackupAndDisableGesturesEnabled()
		{
			bool gesturesEnabled = this._gesturesEnabled;
			this._gesturesEnabled = false;
			return gesturesEnabled;
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x00032ADE File Offset: 0x00030CDE
		public void RestoreGesturesEnabled(bool oldValue)
		{
			this._gesturesEnabled = oldValue;
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x00032AE7 File Offset: 0x00030CE7
		protected bool IsFormationSelectable(Formation formation, Agent selectorAgent)
		{
			if (selectorAgent == null || formation.PlayerOwner == selectorAgent)
			{
				return formation.GetCountOfUnitsWithCondition((Agent agent) => agent.Health > 0f) > 0;
			}
			return false;
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x00032B1F File Offset: 0x00030D1F
		protected bool AreGesturesEnabled()
		{
			return this._gesturesEnabled && this._mission.IsOrderGesturesEnabled() && !GameNetwork.IsClientOrReplay;
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x00032B40 File Offset: 0x00030D40
		protected virtual void SelectAllFormations(Agent selectorAgent, bool uiFeedback)
		{
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new SelectAllFormations());
				GameNetwork.EndModuleEventAsClient();
			}
			if (uiFeedback && selectorAgent != null && this.AreGesturesEnabled())
			{
				selectorAgent.MakeVoice(SkinVoiceManager.VoiceType.Everyone, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
			}
			MBDebug.Print("Selected formations being cleared. Select all formations:", 0, Debug.DebugColor.White, 17592186044416UL);
			this._selectedFormations.Clear();
			IEnumerable<Formation> formationsIncludingEmpty = this.Team.FormationsIncludingEmpty;
			Func<Formation, bool> <>9__0;
			Func<Formation, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((Formation f) => f.CountOfUnits > 0 && this.IsFormationSelectable(f, selectorAgent)));
			}
			foreach (Formation formation in formationsIncludingEmpty.Where(predicate))
			{
				MBDebug.Print(formation.RepresentativeClass + " added to selected formations.", 0, Debug.DebugColor.White, 17592186044416UL);
				this._selectedFormations.Add(formation);
			}
			this.OnSelectedFormationsCollectionChanged();
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x00032C5C File Offset: 0x00030E5C
		public void SelectAllFormations(bool uiFeedback = false)
		{
			this.SelectAllFormations(this.Owner, uiFeedback);
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x00032C6C File Offset: 0x00030E6C
		public void ClearSelectedFormations()
		{
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ClearSelectedFormations());
				GameNetwork.EndModuleEventAsClient();
			}
			MBDebug.Print("Selected formations being cleared.", 0, Debug.DebugColor.White, 17592186044416UL);
			this._selectedFormations.Clear();
			this.OnSelectedFormationsCollectionChanged();
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x00032CBC File Offset: 0x00030EBC
		public unsafe virtual void SetOrder(OrderType orderType)
		{
			MBDebug.Print("SetOrder " + orderType + "on team", 0, Debug.DebugColor.White, 17592186044416UL);
			this.BeforeSetOrder(orderType);
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrder(orderType));
				GameNetwork.EndModuleEventAsClient();
			}
			switch (orderType)
			{
			case OrderType.Charge:
				using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Formation formation = enumerator.Current;
						formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
					}
					goto IL_799;
				}
				break;
			case OrderType.ChargeWithTarget:
			case OrderType.FollowMe:
			case OrderType.FollowEntity:
			case OrderType.LookAtDirection:
			case OrderType.FormCustom:
			case OrderType.CohesionHigh:
			case OrderType.CohesionMedium:
			case OrderType.CohesionLow:
			case OrderType.RideFree:
				goto IL_780;
			case OrderType.StandYourGround:
				break;
			case OrderType.Retreat:
				goto IL_298;
			case OrderType.AdvanceTenPaces:
				goto IL_154;
			case OrderType.FallBackTenPaces:
				goto IL_1BA;
			case OrderType.Advance:
				goto IL_222;
			case OrderType.FallBack:
				goto IL_25D;
			case OrderType.LookAtEnemy:
				goto IL_2D3;
			case OrderType.ArrangementLine:
				goto IL_4B8;
			case OrderType.ArrangementCloseOrder:
				goto IL_4F9;
			case OrderType.ArrangementLoose:
				goto IL_53A;
			case OrderType.ArrangementCircular:
				goto IL_57B;
			case OrderType.ArrangementSchiltron:
				goto IL_5BC;
			case OrderType.ArrangementVee:
				goto IL_5FD;
			case OrderType.ArrangementColumn:
				goto IL_63E;
			case OrderType.ArrangementScatter:
				goto IL_67F;
			case OrderType.FormDeep:
				goto IL_6C0;
			case OrderType.FormWide:
				goto IL_702;
			case OrderType.FormWider:
				goto IL_741;
			case OrderType.HoldFire:
				goto IL_318;
			case OrderType.FireAtWill:
				goto IL_353;
			case OrderType.Mount:
				goto IL_3EB;
			case OrderType.Dismount:
				goto IL_38E;
			case OrderType.AIControlOn:
				goto IL_448;
			case OrderType.AIControlOff:
				goto IL_480;
			default:
				goto IL_780;
			}
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation2 = enumerator.Current;
					formation2.SetMovementOrder(MovementOrder.MovementOrderStop);
				}
				goto IL_799;
			}
			IL_154:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation3 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation3);
					if (formation3.GetReadonlyMovementOrderReference().OrderEnum == MovementOrder.MovementOrderEnum.Move)
					{
						MovementOrder movementOrder = *formation3.GetReadonlyMovementOrderReference();
						movementOrder.Advance(formation3, 7f);
						formation3.SetMovementOrder(movementOrder);
					}
				}
				goto IL_799;
			}
			IL_1BA:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation4 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation4);
					if (formation4.GetReadonlyMovementOrderReference().OrderEnum == MovementOrder.MovementOrderEnum.Move)
					{
						MovementOrder movementOrder2 = *formation4.GetReadonlyMovementOrderReference();
						movementOrder2.FallBack(formation4, 7f);
						formation4.SetMovementOrder(movementOrder2);
					}
				}
				goto IL_799;
			}
			IL_222:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation5 = enumerator.Current;
					formation5.SetMovementOrder(MovementOrder.MovementOrderAdvance);
				}
				goto IL_799;
			}
			IL_25D:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation6 = enumerator.Current;
					formation6.SetMovementOrder(MovementOrder.MovementOrderFallBack);
				}
				goto IL_799;
			}
			IL_298:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation7 = enumerator.Current;
					formation7.SetMovementOrder(MovementOrder.MovementOrderRetreat);
				}
				goto IL_799;
			}
			IL_2D3:
			FacingOrder facingOrderLookAtEnemy = FacingOrder.FacingOrderLookAtEnemy;
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation8 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation8);
					formation8.SetFacingOrder(facingOrderLookAtEnemy);
				}
				goto IL_799;
			}
			IL_318:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation9 = enumerator.Current;
					formation9.SetFiringOrder(FiringOrder.FiringOrderHoldYourFire);
				}
				goto IL_799;
			}
			IL_353:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation10 = enumerator.Current;
					formation10.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
				}
				goto IL_799;
			}
			IL_38E:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation11 = enumerator.Current;
					if (formation11.PhysicalClass.IsMounted() || formation11.HasAnyMountedUnit)
					{
						OrderController.TryCancelStopOrder(formation11);
					}
					formation11.SetRidingOrder(RidingOrder.RidingOrderDismount);
				}
				goto IL_799;
			}
			IL_3EB:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation12 = enumerator.Current;
					if (formation12.PhysicalClass.IsMounted() || formation12.HasAnyMountedUnit)
					{
						OrderController.TryCancelStopOrder(formation12);
					}
					formation12.SetRidingOrder(RidingOrder.RidingOrderMount);
				}
				goto IL_799;
			}
			IL_448:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation13 = enumerator.Current;
					formation13.SetControlledByAI(true, false);
				}
				goto IL_799;
			}
			IL_480:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation14 = enumerator.Current;
					formation14.SetControlledByAI(false, false);
				}
				goto IL_799;
			}
			IL_4B8:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation15 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation15);
					formation15.SetArrangementOrder(ArrangementOrder.ArrangementOrderLine);
				}
				goto IL_799;
			}
			IL_4F9:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation16 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation16);
					formation16.SetArrangementOrder(ArrangementOrder.ArrangementOrderShieldWall);
				}
				goto IL_799;
			}
			IL_53A:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation17 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation17);
					formation17.SetArrangementOrder(ArrangementOrder.ArrangementOrderLoose);
				}
				goto IL_799;
			}
			IL_57B:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation18 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation18);
					formation18.SetArrangementOrder(ArrangementOrder.ArrangementOrderCircle);
				}
				goto IL_799;
			}
			IL_5BC:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation19 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation19);
					formation19.SetArrangementOrder(ArrangementOrder.ArrangementOrderSquare);
				}
				goto IL_799;
			}
			IL_5FD:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation20 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation20);
					formation20.SetArrangementOrder(ArrangementOrder.ArrangementOrderSkein);
				}
				goto IL_799;
			}
			IL_63E:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation21 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation21);
					formation21.SetArrangementOrder(ArrangementOrder.ArrangementOrderColumn);
				}
				goto IL_799;
			}
			IL_67F:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation22 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation22);
					formation22.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
				}
				goto IL_799;
			}
			IL_6C0:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation23 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation23);
					formation23.SetFormOrder(FormOrder.FormOrderDeep, true);
				}
				goto IL_799;
			}
			IL_702:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation24 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation24);
					formation24.SetFormOrder(FormOrder.FormOrderWide, true);
				}
				goto IL_799;
			}
			IL_741:
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation25 = enumerator.Current;
					OrderController.TryCancelStopOrder(formation25);
					formation25.SetFormOrder(FormOrder.FormOrderWider, true);
				}
				goto IL_799;
			}
			IL_780:
			Debug.FailedAssert("[DEBUG]Invalid order type.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "SetOrder", 622);
			IL_799:
			this.AfterSetOrder(orderType);
			this.FireOnOrderIssued(orderType, this.SelectedFormations, this, Array.Empty<object>());
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x000336D8 File Offset: 0x000318D8
		private void PlayOrderGestures(OrderType orderType)
		{
			if (!LoadingWindow.IsLoadingWindowActive)
			{
				switch (orderType)
				{
				case OrderType.Move:
				case OrderType.MoveToLineSegment:
				case OrderType.MoveToLineSegmentWithHorizontalLayout:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.Move, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.Charge:
				case OrderType.ChargeWithTarget:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.Charge, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.StandYourGround:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.Stop, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.FollowMe:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.Follow, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.Retreat:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.Retreat, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.AdvanceTenPaces:
				case OrderType.Advance:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.Advance, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.FallBackTenPaces:
				case OrderType.FallBack:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FallBack, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.LookAtEnemy:
					if (Mission.Current.IsNavalBattle)
					{
						this.Owner.MakeVoice(SkinVoiceManager.VoiceType.BoardAtWill, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					}
					else
					{
						this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FaceEnemy, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					}
					break;
				case OrderType.LookAtDirection:
					if (Mission.Current.IsNavalBattle)
					{
						this.Owner.MakeVoice(SkinVoiceManager.VoiceType.AvoidBoarding, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					}
					else
					{
						this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FaceDirection, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					}
					break;
				case OrderType.ArrangementLine:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FormLine, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.ArrangementCloseOrder:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FormShieldWall, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.ArrangementLoose:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FormLoose, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.ArrangementCircular:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FormCircle, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.ArrangementSchiltron:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FormSquare, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.ArrangementVee:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FormSkein, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.ArrangementColumn:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FormColumn, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.ArrangementScatter:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FormScatter, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.HoldFire:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.HoldFire, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.FireAtWill:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.FireAtWill, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.Mount:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.Mount, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.Dismount:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.Dismount, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.AIControlOn:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.CommandDelegate, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				case OrderType.AIControlOff:
					this.Owner.MakeVoice(SkinVoiceManager.VoiceType.CommandUndelegate, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					break;
				}
			}
			if (this._selectedFormations.Count > 0 && this.Owner != null && this.Owner.Controller != AgentControllerType.AI)
			{
				MissionWeapon wieldedWeapon = this.Owner.WieldedWeapon;
				switch (wieldedWeapon.IsEmpty ? WeaponClass.Undefined : wieldedWeapon.Item.PrimaryWeapon.WeaponClass)
				{
				case WeaponClass.Undefined:
				case WeaponClass.Sling:
				case WeaponClass.Stone:
				case WeaponClass.BallistaStone:
				{
					ActionIndexCache actionIndexCache;
					if (this.Owner.MountAgent == null)
					{
						Agent owner = this.Owner;
						int channelNo = 1;
						actionIndexCache = ((orderType == OrderType.FollowMe) ? (this.Owner.GetIsLeftStance() ? ActionIndexCache.act_command_follow_unarmed_leftstance : ActionIndexCache.act_command_follow_unarmed) : (this.Owner.GetIsLeftStance() ? ActionIndexCache.act_command_unarmed_leftstance : ActionIndexCache.act_command_unarmed));
						owner.SetActionChannel(channelNo, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						goto IL_6AE;
					}
					Agent owner2 = this.Owner;
					int channelNo2 = 1;
					actionIndexCache = ((orderType == OrderType.FollowMe) ? ActionIndexCache.act_horse_command_follow_unarmed : ActionIndexCache.act_horse_command_unarmed);
					owner2.SetActionChannel(channelNo2, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					goto IL_6AE;
				}
				case WeaponClass.Dagger:
				case WeaponClass.OneHandedSword:
				case WeaponClass.OneHandedAxe:
				case WeaponClass.Mace:
				case WeaponClass.Pick:
				case WeaponClass.OneHandedPolearm:
				case WeaponClass.ThrowingAxe:
				case WeaponClass.ThrowingKnife:
				{
					ActionIndexCache actionIndexCache;
					if (this.Owner.MountAgent == null)
					{
						Agent owner3 = this.Owner;
						int channelNo3 = 1;
						actionIndexCache = ((orderType == OrderType.FollowMe) ? (this.Owner.GetIsLeftStance() ? ActionIndexCache.act_command_follow_leftstance : ActionIndexCache.act_command_follow) : (this.Owner.GetIsLeftStance() ? ActionIndexCache.act_command_leftstance : ActionIndexCache.act_command));
						owner3.SetActionChannel(channelNo3, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						goto IL_6AE;
					}
					Agent owner4 = this.Owner;
					int channelNo4 = 1;
					actionIndexCache = ((orderType == OrderType.FollowMe) ? ActionIndexCache.act_horse_command_follow : ActionIndexCache.act_horse_command);
					owner4.SetActionChannel(channelNo4, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					goto IL_6AE;
				}
				case WeaponClass.TwoHandedSword:
				case WeaponClass.TwoHandedAxe:
				case WeaponClass.TwoHandedMace:
				case WeaponClass.TwoHandedPolearm:
				case WeaponClass.LowGripPolearm:
				case WeaponClass.Crossbow:
				case WeaponClass.Javelin:
				case WeaponClass.Pistol:
				case WeaponClass.Musket:
				{
					ActionIndexCache actionIndexCache;
					if (this.Owner.MountAgent == null)
					{
						Agent owner5 = this.Owner;
						int channelNo5 = 1;
						actionIndexCache = ((orderType == OrderType.FollowMe) ? (this.Owner.GetIsLeftStance() ? ActionIndexCache.act_command_follow_2h_leftstance : ActionIndexCache.act_command_follow_2h) : (this.Owner.GetIsLeftStance() ? ActionIndexCache.act_command_2h_leftstance : ActionIndexCache.act_command_2h));
						owner5.SetActionChannel(channelNo5, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						goto IL_6AE;
					}
					Agent owner6 = this.Owner;
					int channelNo6 = 1;
					actionIndexCache = ((orderType == OrderType.FollowMe) ? ActionIndexCache.act_horse_command_follow_2h : ActionIndexCache.act_horse_command_2h);
					owner6.SetActionChannel(channelNo6, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					goto IL_6AE;
				}
				case WeaponClass.Bow:
				{
					ActionIndexCache actionIndexCache;
					if (this.Owner.MountAgent == null)
					{
						Agent owner7 = this.Owner;
						int channelNo7 = 1;
						actionIndexCache = ((orderType == OrderType.FollowMe) ? ActionIndexCache.act_command_follow_bow : ActionIndexCache.act_command_bow);
						owner7.SetActionChannel(channelNo7, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						goto IL_6AE;
					}
					Agent owner8 = this.Owner;
					int channelNo8 = 1;
					actionIndexCache = ((orderType == OrderType.FollowMe) ? ActionIndexCache.act_horse_command_follow_bow : ActionIndexCache.act_horse_command_bow);
					owner8.SetActionChannel(channelNo8, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					goto IL_6AE;
				}
				case WeaponClass.Boulder:
				case WeaponClass.BallistaBoulder:
					goto IL_6AE;
				}
				Debug.FailedAssert("Unexpected weapon class.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "PlayOrderGestures", 821);
			}
			IL_6AE:
			foreach (Formation formation in this._selectedFormations)
			{
				Agent medianAgent = formation.GetMedianAgent(false, true, formation.CachedAveragePosition);
				float countOfUnitsWithCondition = (float)formation.GetCountOfUnitsWithCondition((Agent agent) => agent.IsFemale);
				int countOfUnits = formation.CountOfUnits;
				float value = countOfUnitsWithCondition / (float)countOfUnits;
				SoundEventParameter soundEventParameter = new SoundEventParameter("GenderRatio", value);
				if (medianAgent != null)
				{
					Vec3 position = medianAgent.Position;
					switch (orderType)
					{
					case OrderType.Move:
					case OrderType.MoveToLineSegment:
					case OrderType.MoveToLineSegmentWithHorizontalLayout:
					case OrderType.FollowMe:
					case OrderType.AdvanceTenPaces:
					case OrderType.Advance:
						MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/nods/move"), ref soundEventParameter, position);
						continue;
					case OrderType.Charge:
					case OrderType.ChargeWithTarget:
						break;
					case OrderType.StandYourGround:
						MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/nods/stop"), ref soundEventParameter, position);
						continue;
					case OrderType.FollowEntity:
					case OrderType.Retreat:
					case OrderType.FallBackTenPaces:
					case OrderType.FallBack:
					case OrderType.LookAtEnemy:
					case OrderType.LookAtDirection:
						continue;
					case OrderType.ArrangementLine:
					case OrderType.ArrangementCloseOrder:
					case OrderType.ArrangementLoose:
					case OrderType.ArrangementCircular:
					case OrderType.ArrangementSchiltron:
					case OrderType.ArrangementVee:
					case OrderType.ArrangementColumn:
					case OrderType.ArrangementScatter:
						MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/nods/formation"), ref soundEventParameter, position);
						continue;
					default:
						if (orderType != OrderType.AttackEntity)
						{
							continue;
						}
						break;
					}
					MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/nods/attack"), ref soundEventParameter, position);
					if (this._yellingAfterChargeOrderTimer.Check(true))
					{
						formation.ApplyActionOnEachUnit(delegate(Agent yellingAgent)
						{
							yellingAgent.YellingBehaviour();
						}, null);
					}
				}
			}
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x00033F44 File Offset: 0x00032144
		protected static void PlayFormationSelectedGesture(Formation formation, Agent agent)
		{
			if (formation.SecondaryLogicalClasses.Any<FormationClass>())
			{
				agent.MakeVoice(SkinVoiceManager.VoiceType.MixedFormation, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
				return;
			}
			switch (formation.LogicalClass)
			{
			case FormationClass.Infantry:
				agent.MakeVoice(SkinVoiceManager.VoiceType.Infantry, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
				return;
			case FormationClass.Ranged:
				agent.MakeVoice(SkinVoiceManager.VoiceType.Archers, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
				return;
			case FormationClass.Cavalry:
				agent.MakeVoice(SkinVoiceManager.VoiceType.Cavalry, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
				return;
			case FormationClass.HorseArcher:
				agent.MakeVoice(SkinVoiceManager.VoiceType.HorseArchers, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
				return;
			default:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "PlayFormationSelectedGesture", 906);
				return;
			}
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x00033FD8 File Offset: 0x000321D8
		private unsafe void AfterSetOrder(OrderType orderType)
		{
			MBDebug.Print("After set order called, number of selected formations: " + this.SelectedFormations.Count, 0, Debug.DebugColor.White, 17592186044416UL);
			foreach (Formation formation in this.SelectedFormations)
			{
				MBDebug.Print(((formation != null) ? new FormationClass?(formation.FormationIndex) : null) + " formation being processed.", 0, Debug.DebugColor.White, 17592186044416UL);
				if (this._formationUpdateEnabledAfterSetOrder)
				{
					bool flag = false;
					if (formation.IsPlayerTroopInFormation)
					{
						flag = (formation.GetReadonlyMovementOrderReference()->OrderEnum == MovementOrder.MovementOrderEnum.Follow);
					}
					formation.ApplyActionOnEachUnit(delegate(Agent agent)
					{
						agent.ForceUpdateCachedAndFormationValues(false, false);
					}, flag ? Mission.Current.MainAgent : null);
					formation.SetHasPendingUnitPositions(false);
				}
				MBDebug.Print("Update cached and formation values on each agent complete, number of selected formations: " + this.SelectedFormations.Count, 0, Debug.DebugColor.White, 17592186044416UL);
				this._mission.SetRandomDecideTimeOfAgentsWithIndices(formation.CollectUnitIndices(), null, null);
				MBDebug.Print("Set random decide time of agents with indices complete, number of selected formations: " + this.SelectedFormations.Count, 0, Debug.DebugColor.White, 17592186044416UL);
			}
			MBDebug.Print("After set order loop complete, number of selected formations: " + this.SelectedFormations.Count, 0, Debug.DebugColor.White, 17592186044416UL);
			if (this.Owner != null && this.AreGesturesEnabled())
			{
				this.PlayOrderGestures(orderType);
			}
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x000341BC File Offset: 0x000323BC
		protected void BeforeSetOrder(OrderType orderType)
		{
			foreach (Formation formation in (from f in this.SelectedFormations
			where !this.IsFormationSelectable(f, this.Owner)
			select f).ToList<Formation>())
			{
				this.DeselectFormation(formation);
			}
			if (!GameNetwork.IsClientOrReplay && orderType != OrderType.AIControlOff && orderType != OrderType.AIControlOn)
			{
				foreach (Formation formation2 in this.SelectedFormations)
				{
					if (formation2.IsAIControlled && formation2.PlayerOwner != null)
					{
						formation2.SetControlledByAI(false, false);
					}
				}
			}
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x0003428C File Offset: 0x0003248C
		public virtual void SetOrderWithAgent(OrderType orderType, Agent agent)
		{
			MBDebug.Print(string.Concat(new object[]
			{
				"SetOrderWithAgent ",
				orderType,
				" ",
				agent.Name,
				"on team"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			this.BeforeSetOrder(orderType);
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrderWithAgent(orderType, agent.Index));
				GameNetwork.EndModuleEventAsClient();
			}
			if (orderType == OrderType.FollowMe)
			{
				using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Formation formation = enumerator.Current;
						formation.SetMovementOrder(MovementOrder.MovementOrderFollow(agent));
					}
					goto IL_C5;
				}
			}
			Debug.FailedAssert("[DEBUG]Invalid order type.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "SetOrderWithAgent", 995);
			IL_C5:
			this.AfterSetOrder(orderType);
			this.FireOnOrderIssued(orderType, this.SelectedFormations, this, new object[]
			{
				agent
			});
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x00034390 File Offset: 0x00032590
		public virtual void SetOrderWithPosition(OrderType orderType, WorldPosition orderPosition)
		{
			MBDebug.Print(string.Concat(new object[]
			{
				"SetOrderWithPosition ",
				orderType,
				" ",
				orderPosition,
				"on team"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			this.BeforeSetOrder(orderType);
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrderWithPosition(orderType, orderPosition.GetGroundVec3()));
				GameNetwork.EndModuleEventAsClient();
			}
			if (orderType != OrderType.Move)
			{
				if (orderType != OrderType.LookAtDirection)
				{
					if (orderType != OrderType.FormCustom)
					{
						goto IL_15B;
					}
					goto IL_10E;
				}
			}
			else
			{
				using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Formation formation = enumerator.Current;
						formation.SetMovementOrder(MovementOrder.MovementOrderMove(orderPosition));
					}
					goto IL_174;
				}
			}
			FacingOrder facingOrder = FacingOrder.FacingOrderLookAtDirection(OrderController.GetOrderLookAtDirection(this.SelectedFormations, orderPosition.AsVec2));
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation2 = enumerator.Current;
					formation2.SetFacingOrder(facingOrder);
				}
				goto IL_174;
			}
			IL_10E:
			float orderFormCustomWidth = OrderController.GetOrderFormCustomWidth(this.SelectedFormations, orderPosition.GetGroundVec3());
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation3 = enumerator.Current;
					formation3.SetFormOrder(FormOrder.FormOrderCustom(orderFormCustomWidth), true);
				}
				goto IL_174;
			}
			IL_15B:
			Debug.FailedAssert("[DEBUG]Invalid order type.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "SetOrderWithPosition", 1045);
			IL_174:
			this.AfterSetOrder(orderType);
			this.FireOnOrderIssued(orderType, this.SelectedFormations, this, new object[]
			{
				orderPosition
			});
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x00034560 File Offset: 0x00032760
		public virtual void SetOrderWithFormation(OrderType orderType, Formation orderFormation)
		{
			MBDebug.Print(string.Concat(new object[]
			{
				"SetOrderWithFormation ",
				orderType,
				" ",
				orderFormation,
				"on team"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			this.BeforeSetOrder(orderType);
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrderWithFormation(orderType, orderFormation.Index));
				GameNetwork.EndModuleEventAsClient();
			}
			if (orderType != OrderType.Charge)
			{
				if (orderType != OrderType.Advance)
				{
					goto IL_F3;
				}
			}
			else
			{
				using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Formation formation = enumerator.Current;
						formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
						formation.SetTargetFormation(orderFormation);
					}
					goto IL_10C;
				}
			}
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation2 = enumerator.Current;
					formation2.SetMovementOrder(MovementOrder.MovementOrderAdvance);
					formation2.SetTargetFormation(orderFormation);
				}
				goto IL_10C;
			}
			IL_F3:
			Debug.FailedAssert("Invalid order type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "SetOrderWithFormation", 1085);
			IL_10C:
			this.AfterSetOrder(orderType);
			this.FireOnOrderIssued(orderType, this.SelectedFormations, this, new object[]
			{
				orderFormation
			});
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x000346B4 File Offset: 0x000328B4
		public void SetOrderWithFormationAndPercentage(OrderType orderType, Formation orderFormation, float percentage)
		{
			int num = (int)(percentage * 100f);
			num = MBMath.ClampInt(num, 0, 100);
			this.BeforeSetOrder(orderType);
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrderWithFormationAndPercentage(orderType, orderFormation.Index, num));
				GameNetwork.EndModuleEventAsClient();
			}
			Debug.FailedAssert("Invalid order type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "SetOrderWithFormationAndPercentage", 1123);
			this.AfterSetOrder(orderType);
			this.FireOnOrderIssued(orderType, this.SelectedFormations, this, new object[]
			{
				orderFormation,
				percentage
			});
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x00034740 File Offset: 0x00032940
		public void TransferUnitWithPriorityFunction(Formation orderFormation, int number, bool hasShield, bool hasSpear, bool hasThrown, bool isHeavy, bool isRanged, bool isMounted, bool excludeBannerman, List<Agent> excludedAgents)
		{
			Func<Agent, int> priorityFunction;
			TroopFilteringUtilities.GetPriorityFunction(TroopFilteringUtilities.GetFilter(isMounted, isRanged, !isRanged, isHeavy, hasThrown, hasSpear, hasShield), out priorityFunction);
			this.BeforeSetOrder(OrderType.Transfer);
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrderWithFormationAndNumber(OrderType.Transfer, orderFormation.Index, number));
				GameNetwork.EndModuleEventAsClient();
			}
			List<int> list = null;
			int num = this.SelectedFormations.Sum((Formation f) => f.CountOfUnits);
			int num2 = number;
			int num3 = 0;
			if (this.SelectedFormations.Count > 1)
			{
				list = new List<int>();
			}
			foreach (Formation formation in this.SelectedFormations)
			{
				int countOfUnits = formation.CountOfUnits;
				int num4 = num2 * countOfUnits / num;
				if (!GameNetwork.IsClientOrReplay)
				{
					formation.OnMassUnitTransferStart();
					orderFormation.OnMassUnitTransferStart();
					formation.TransferUnitsWithPriorityFunction(orderFormation, num4, priorityFunction, excludeBannerman, excludedAgents);
					formation.OnMassUnitTransferEnd();
					orderFormation.OnMassUnitTransferEnd();
				}
				if (list != null)
				{
					list.Add(num4);
				}
				num2 -= num4;
				num -= countOfUnits;
				num3 += num4;
			}
			if (!GameNetwork.IsClientOrReplay)
			{
				orderFormation.QuerySystem.Expire();
			}
			this.AfterSetOrder(OrderType.Transfer);
			if (this.OnOrderIssued != null)
			{
				if (list != null)
				{
					object[] array = new object[list.Count + 1];
					array[0] = number;
					for (int i = 0; i < list.Count; i++)
					{
						array[i + 1] = list[i];
					}
					this.FireOnOrderIssued(OrderType.Transfer, this.SelectedFormations, this, new object[]
					{
						orderFormation,
						array
					});
					return;
				}
				this.FireOnOrderIssued(OrderType.Transfer, this.SelectedFormations, this, new object[]
				{
					orderFormation,
					number
				});
			}
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x00034924 File Offset: 0x00032B24
		public void RearrangeFormationsAccordingToFilters(Team team, [TupleElementNames(new string[]
		{
			"formation",
			"troopCount",
			"troopFilter",
			"excludedAgents"
		})] List<ValueTuple<Formation, int, TroopTraitsMask, List<Agent>>> MassTransferData)
		{
			team.RearrangeFormationsAccordingToFilter(MassTransferData);
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x00034930 File Offset: 0x00032B30
		public void SetOrderWithFormationAndNumber(OrderType orderType, Formation orderFormation, int number)
		{
			this.BeforeSetOrder(orderType);
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrderWithFormationAndNumber(orderType, orderFormation.Index, number));
				GameNetwork.EndModuleEventAsClient();
			}
			List<int> list = null;
			if (orderType == OrderType.Transfer)
			{
				int num = this.SelectedFormations.Sum((Formation f) => f.CountOfUnits);
				int num2 = number;
				int num3 = 0;
				if (this.SelectedFormations.Count > 1)
				{
					list = new List<int>();
				}
				foreach (Formation formation in this.SelectedFormations)
				{
					int countOfUnits = formation.CountOfUnits;
					int num4 = num2 * countOfUnits / num;
					if (!GameNetwork.IsClientOrReplay)
					{
						formation.OnMassUnitTransferStart();
						orderFormation.OnMassUnitTransferStart();
						formation.TransferUnitsAux(orderFormation, num4, true, num4 < countOfUnits && orderFormation.CountOfUnits > 0 && orderFormation.OrderPositionIsValid);
						formation.OnMassUnitTransferEnd();
						orderFormation.OnMassUnitTransferEnd();
					}
					if (list != null)
					{
						list.Add(num4);
					}
					num2 -= num4;
					num -= countOfUnits;
					num3 += num4;
				}
				if (!GameNetwork.IsClientOrReplay)
				{
					orderFormation.QuerySystem.Expire();
				}
			}
			else
			{
				Debug.FailedAssert("[DEBUG]Invalid order type.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "SetOrderWithFormationAndNumber", 1365);
			}
			this.AfterSetOrder(orderType);
			if (this.OnOrderIssued != null)
			{
				if (list != null)
				{
					object[] array = new object[list.Count + 1];
					array[0] = number;
					for (int i = 0; i < list.Count; i++)
					{
						array[i + 1] = list[i];
					}
					this.FireOnOrderIssued(orderType, this.SelectedFormations, this, new object[]
					{
						orderFormation,
						array
					});
					return;
				}
				this.FireOnOrderIssued(orderType, this.SelectedFormations, this, new object[]
				{
					orderFormation,
					number
				});
			}
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x00034B2C File Offset: 0x00032D2C
		public virtual void SetOrderWithTwoPositions(OrderType orderType, WorldPosition position1, WorldPosition position2)
		{
			MBDebug.Print(string.Concat(new object[]
			{
				"SetOrderWithTwoPositions ",
				orderType,
				" ",
				position1,
				" ",
				position2,
				"on team"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			this.BeforeSetOrder(orderType);
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrderWithTwoPositions(orderType, position1.GetGroundVec3(), position2.GetGroundVec3()));
				GameNetwork.EndModuleEventAsClient();
			}
			if (orderType - OrderType.MoveToLineSegment <= 1)
			{
				bool isFormationLayoutVertical = orderType == OrderType.MoveToLineSegment;
				IEnumerable<Formation> enumerable = from f in this.SelectedFormations
				where f.CountOfUnitsWithoutDetachedOnes > 0
				select f;
				if (enumerable.Any<Formation>())
				{
					this.MoveToLineSegment(enumerable, position1, position2, isFormationLayoutVertical);
				}
			}
			else
			{
				Debug.FailedAssert("Invalid order type.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "SetOrderWithTwoPositions", 1419);
			}
			this.AfterSetOrder(orderType);
			this.FireOnOrderIssued(orderType, this.SelectedFormations, this, new object[]
			{
				position1,
				position2
			});
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x00034C54 File Offset: 0x00032E54
		public virtual void SetOrderWithOrderableObject(IOrderable target)
		{
			BattleSideEnum side = this.SelectedFormations[0].Team.Side;
			OrderType order = target.GetOrder(side);
			this.BeforeSetOrder(order);
			MissionObject missionObject = target as MissionObject;
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new ApplyOrderWithMissionObject(missionObject.Id));
				GameNetwork.EndModuleEventAsClient();
			}
			switch (order)
			{
			case OrderType.Move:
				break;
			case OrderType.MoveToLineSegment:
				goto IL_1A8;
			case OrderType.MoveToLineSegmentWithHorizontalLayout:
			{
				IPointDefendable pointDefendable = target as IPointDefendable;
				Vec3 globalPosition = pointDefendable.DefencePoints.Last<DefencePoint>().GameEntity.GlobalPosition;
				Vec3 globalPosition2 = pointDefendable.DefencePoints.First<DefencePoint>().GameEntity.GlobalPosition;
				IEnumerable<Formation> enumerable = from f in this.SelectedFormations
				where f.CountOfUnitsWithoutDetachedOnes > 0
				select f;
				if (enumerable.Any<Formation>())
				{
					WorldPosition targetLineSegmentBegin = new WorldPosition(this._mission.Scene, UIntPtr.Zero, globalPosition, false);
					WorldPosition targetLineSegmentEnd = new WorldPosition(this._mission.Scene, UIntPtr.Zero, globalPosition2, false);
					this.MoveToLineSegment(enumerable, targetLineSegmentBegin, targetLineSegmentEnd, false);
					goto IL_391;
				}
				goto IL_391;
			}
			default:
			{
				if (order == OrderType.FollowEntity)
				{
					GameEntity waitEntity = (target as UsableMachine).WaitEntity;
					Vec2 direction = waitEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized();
					foreach (Formation formation in this.SelectedFormations)
					{
						formation.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection(direction));
						formation.SetMovementOrder(MovementOrder.MovementOrderFollowEntity(waitEntity));
					}
					goto IL_391;
				}
				switch (order)
				{
				case OrderType.Use:
				{
					UsableMachine usable = target as UsableMachine;
					this.ToggleSideOrderUse(this.SelectedFormations, usable);
					goto IL_391;
				}
				case OrderType.AttackEntity:
				{
					WeakGameEntity gameEntity = missionObject.GameEntity;
					using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Formation formation2 = enumerator.Current;
							formation2.SetMovementOrder(MovementOrder.MovementOrderAttackEntity(GameEntity.CreateFromWeakEntity(gameEntity), !(missionObject is CastleGate)));
						}
						goto IL_391;
					}
					break;
				}
				case OrderType.PointDefence:
					break;
				default:
					goto IL_391;
				}
				IPointDefendable pointDefendable2 = target as IPointDefendable;
				using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Formation formation3 = enumerator.Current;
						formation3.SetMovementOrder(MovementOrder.MovementOrderMove(pointDefendable2.MiddleFrame.Origin));
					}
					goto IL_391;
				}
				break;
			}
			}
			WorldPosition position = new WorldPosition(this._mission.Scene, UIntPtr.Zero, missionObject.GameEntity.GlobalPosition, false);
			using (List<Formation>.Enumerator enumerator = this.SelectedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation4 = enumerator.Current;
					formation4.SetMovementOrder(MovementOrder.MovementOrderMove(position));
				}
				goto IL_391;
			}
			IL_1A8:
			IPointDefendable pointDefendable3 = target as IPointDefendable;
			Vec3 globalPosition3 = pointDefendable3.DefencePoints.Last<DefencePoint>().GameEntity.GlobalPosition;
			Vec3 globalPosition4 = pointDefendable3.DefencePoints.First<DefencePoint>().GameEntity.GlobalPosition;
			IEnumerable<Formation> enumerable2 = from f in this.SelectedFormations
			where f.CountOfUnitsWithoutDetachedOnes > 0
			select f;
			if (enumerable2.Any<Formation>())
			{
				WorldPosition targetLineSegmentBegin2 = new WorldPosition(this._mission.Scene, UIntPtr.Zero, globalPosition3, false);
				WorldPosition targetLineSegmentEnd2 = new WorldPosition(this._mission.Scene, UIntPtr.Zero, globalPosition4, false);
				this.MoveToLineSegment(enumerable2, targetLineSegmentBegin2, targetLineSegmentEnd2, true);
			}
			IL_391:
			this.AfterSetOrder(order);
			this.FireOnOrderIssued(order, this.SelectedFormations, this, new object[]
			{
				target
			});
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x00035048 File Offset: 0x00033248
		public unsafe static OrderType GetActiveMovementOrderOf(Formation formation)
		{
			MovementOrder movementOrder = *formation.GetReadonlyMovementOrderReference();
			switch (movementOrder.MovementState)
			{
			case MovementOrder.MovementStateEnum.Charge:
				return OrderType.Charge;
			case MovementOrder.MovementStateEnum.Hold:
			{
				movementOrder = *formation.GetReadonlyMovementOrderReference();
				OrderType orderType = movementOrder.OrderType;
				if (orderType <= OrderType.FollowMe)
				{
					if (orderType == OrderType.ChargeWithTarget)
					{
						return OrderType.Charge;
					}
					if (orderType == OrderType.FollowMe)
					{
						return OrderType.FollowMe;
					}
				}
				else
				{
					if (orderType == OrderType.Advance)
					{
						return OrderType.Advance;
					}
					if (orderType == OrderType.FallBack)
					{
						return OrderType.FallBack;
					}
				}
				return OrderType.Move;
			}
			case MovementOrder.MovementStateEnum.Retreat:
				return OrderType.Retreat;
			case MovementOrder.MovementStateEnum.StandGround:
				return OrderType.StandYourGround;
			default:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "GetActiveMovementOrderOf", 1572);
				return OrderType.Move;
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x000350DC File Offset: 0x000332DC
		public static OrderType GetActiveFacingOrderOf(Formation formation)
		{
			if (formation.FacingOrder.OrderType == OrderType.LookAtDirection)
			{
				return OrderType.LookAtDirection;
			}
			return OrderType.LookAtEnemy;
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00035100 File Offset: 0x00033300
		public static OrderType GetActiveRidingOrderOf(Formation formation)
		{
			OrderType orderType = formation.RidingOrder.OrderType;
			if (orderType == OrderType.RideFree)
			{
				return OrderType.Mount;
			}
			return orderType;
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00035128 File Offset: 0x00033328
		public static OrderType GetActiveArrangementOrderOf(Formation formation)
		{
			return formation.ArrangementOrder.OrderType;
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x00035144 File Offset: 0x00033344
		public static OrderType GetActiveFormOrderOf(Formation formation)
		{
			return formation.FormOrder.OrderType;
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x00035160 File Offset: 0x00033360
		public static OrderType GetActiveFiringOrderOf(Formation formation)
		{
			return formation.FiringOrder.OrderType;
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x0003517B File Offset: 0x0003337B
		public static OrderType GetActiveAIControlOrderOf(Formation formation)
		{
			if (formation.IsAIControlled)
			{
				return OrderType.AIControlOn;
			}
			return OrderType.AIControlOff;
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x0003518C File Offset: 0x0003338C
		public void SimulateNewOrderWithPositionAndDirection(WorldPosition formationLineBegin, WorldPosition formationLineEnd, out List<WorldPosition> simulationAgentFrames, bool isFormationLayoutVertical)
		{
			IEnumerable<Formation> enumerable = from f in this.SelectedFormations
			where f.CountOfUnitsWithoutDetachedOnes > 0
			select f;
			if (enumerable.Any<Formation>())
			{
				OrderController.SimulateNewOrderWithPositionAndDirection(enumerable, this.simulationFormations, formationLineBegin, formationLineEnd, out simulationAgentFrames, isFormationLayoutVertical);
				return;
			}
			simulationAgentFrames = new List<WorldPosition>();
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x000351E8 File Offset: 0x000333E8
		public void SimulateNewFacingOrder(Vec2 direction, out List<WorldPosition> simulationAgentFrames)
		{
			IEnumerable<Formation> enumerable = from f in this.SelectedFormations
			where f.CountOfUnitsWithoutDetachedOnes > 0
			select f;
			if (enumerable.Any<Formation>())
			{
				OrderController.SimulateNewFacingOrder(enumerable, this.simulationFormations, direction, out simulationAgentFrames);
				return;
			}
			simulationAgentFrames = new List<WorldPosition>();
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x00035240 File Offset: 0x00033440
		public void SimulateNewCustomWidthOrder(float width, out List<WorldPosition> simulationAgentFrames)
		{
			IEnumerable<Formation> enumerable = from f in this.SelectedFormations
			where f.CountOfUnitsWithoutDetachedOnes > 0
			select f;
			if (enumerable.Any<Formation>())
			{
				OrderController.SimulateNewCustomWidthOrder(enumerable, this.simulationFormations, width, out simulationAgentFrames);
				return;
			}
			simulationAgentFrames = new List<WorldPosition>();
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00035298 File Offset: 0x00033498
		private static void SimulateNewOrderWithPositionAndDirectionAux(IEnumerable<Formation> formations, Dictionary<Formation, Formation> simulationFormations, WorldPosition formationLineBegin, WorldPosition formationLineEnd, bool isSimulatingAgentFrames, out List<WorldPosition> simulationAgentFrames, bool isSimulatingFormationChanges, out List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> simulationFormationChanges, out bool isLineShort, bool isFormationLayoutVertical = true)
		{
			float length = (formationLineEnd.AsVec2 - formationLineBegin.AsVec2).Length;
			isLineShort = false;
			if (length < ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRadius))
			{
				isLineShort = true;
			}
			else
			{
				float num;
				if (isFormationLayoutVertical)
				{
					num = formations.Sum((Formation f) => f.MinimumWidth) + (float)(formations.Count<Formation>() - 1) * 1.5f;
				}
				else
				{
					num = formations.Max((Formation f) => f.Width);
				}
				if (length < num)
				{
					isLineShort = true;
				}
			}
			if (isLineShort)
			{
				float num2;
				if (isFormationLayoutVertical)
				{
					num2 = formations.Sum((Formation f) => f.Width);
					num2 += (float)(formations.Count<Formation>() - 1) * 1.5f;
				}
				else
				{
					num2 = formations.Max((Formation f) => f.Width);
				}
				Vec2 direction = formations.MaxBy((Formation f) => f.CountOfUnitsWithoutDetachedOnes).Direction;
				direction.RotateCCW(-1.5707964f);
				direction.Normalize();
				formationLineEnd = Mission.Current.GetStraightPathToTarget(formationLineBegin.AsVec2 + num2 / 2f * direction, formationLineBegin, 1f, true);
				formationLineBegin = Mission.Current.GetStraightPathToTarget(formationLineBegin.AsVec2 - num2 / 2f * direction, formationLineBegin, 1f, true);
			}
			else
			{
				formationLineEnd = Mission.Current.GetStraightPathToTarget(formationLineEnd.AsVec2, formationLineBegin, 1f, true);
			}
			if (isFormationLayoutVertical)
			{
				OrderController.SimulateNewOrderWithVerticalLayout(formations, simulationFormations, formationLineBegin, formationLineEnd, isSimulatingAgentFrames, out simulationAgentFrames, isSimulatingFormationChanges, out simulationFormationChanges);
				return;
			}
			OrderController.SimulateNewOrderWithHorizontalLayout(formations, simulationFormations, formationLineBegin, formationLineEnd, isSimulatingAgentFrames, out simulationAgentFrames, isSimulatingFormationChanges, out simulationFormationChanges);
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x0003548C File Offset: 0x0003368C
		private static Formation GetSimulationFormation(Formation formation, Dictionary<Formation, Formation> simulationFormations)
		{
			if (simulationFormations == null)
			{
				return null;
			}
			return simulationFormations[formation];
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0003549C File Offset: 0x0003369C
		private static void SimulateNewFacingOrder(IEnumerable<Formation> formations, Dictionary<Formation, Formation> simulationFormations, Vec2 direction, out List<WorldPosition> simulationAgentFrames)
		{
			simulationAgentFrames = new List<WorldPosition>();
			foreach (Formation formation in formations)
			{
				float width = formation.Width;
				WorldPosition worldPosition = formation.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.None);
				int unitSpacingReduction = 0;
				OrderController.DecreaseUnitSpacingAndWidthIfNotAllUnitsFit(formation, OrderController.GetSimulationFormation(formation, simulationFormations), worldPosition, direction, ref width, ref unitSpacingReduction);
				float num;
				OrderController.SimulateNewOrderWithFrameAndWidth(formation, OrderController.GetSimulationFormation(formation, simulationFormations), simulationAgentFrames, null, worldPosition, direction, width, unitSpacingReduction, false, out num);
			}
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00035524 File Offset: 0x00033724
		private static void SimulateNewCustomWidthOrder(IEnumerable<Formation> formations, Dictionary<Formation, Formation> simulationFormations, float width, out List<WorldPosition> simulationAgentFrames)
		{
			simulationAgentFrames = new List<WorldPosition>();
			foreach (Formation formation in formations)
			{
				float num = width;
				num = MathF.Min(num, formation.MaximumWidth);
				Mat3 identity = Mat3.Identity;
				Vec2 direction = formation.Direction;
				identity.f = direction.ToVec3(0f);
				identity.Orthonormalize();
				WorldPosition worldPosition = formation.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.None);
				int unitSpacingReduction = 0;
				Formation formation2 = formation;
				Formation simulationFormation = OrderController.GetSimulationFormation(formation, simulationFormations);
				direction = formation.Direction;
				OrderController.DecreaseUnitSpacingAndWidthIfNotAllUnitsFit(formation2, simulationFormation, worldPosition, direction, ref num, ref unitSpacingReduction);
				int count = simulationAgentFrames.Count;
				Formation formation3 = formation;
				Formation simulationFormation2 = OrderController.GetSimulationFormation(formation, simulationFormations);
				List<WorldPosition> simulationAgentFrames2 = simulationAgentFrames;
				List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> simulationFormationChanges = null;
				direction = formation.Direction;
				float num2;
				OrderController.SimulateNewOrderWithFrameAndWidth(formation3, simulationFormation2, simulationAgentFrames2, simulationFormationChanges, worldPosition, direction, num, unitSpacingReduction, false, out num2);
				float lastSimulatedFormationsOccupationWidthIfLesserThanActualWidth = Formation.GetLastSimulatedFormationsOccupationWidthIfLesserThanActualWidth(OrderController.GetSimulationFormation(formation, simulationFormations));
				if (lastSimulatedFormationsOccupationWidthIfLesserThanActualWidth > 0f)
				{
					simulationAgentFrames.RemoveRange(count, simulationAgentFrames.Count - count);
					Formation formation4 = formation;
					Formation simulationFormation3 = OrderController.GetSimulationFormation(formation, simulationFormations);
					List<WorldPosition> simulationAgentFrames3 = simulationAgentFrames;
					List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> simulationFormationChanges2 = null;
					direction = formation.Direction;
					OrderController.SimulateNewOrderWithFrameAndWidth(formation4, simulationFormation3, simulationAgentFrames3, simulationFormationChanges2, worldPosition, direction, lastSimulatedFormationsOccupationWidthIfLesserThanActualWidth, unitSpacingReduction, false, out num2);
				}
			}
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0003564C File Offset: 0x0003384C
		public static void SimulateNewOrderWithPositionAndDirection(IEnumerable<Formation> formations, Dictionary<Formation, Formation> simulationFormations, WorldPosition formationLineBegin, WorldPosition formationLineEnd, out List<WorldPosition> simulationAgentFrames, bool isFormationLayoutVertical = true)
		{
			List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> list;
			bool flag;
			OrderController.SimulateNewOrderWithPositionAndDirectionAux(formations, simulationFormations, formationLineBegin, formationLineEnd, true, out simulationAgentFrames, false, out list, out flag, isFormationLayoutVertical);
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0003566C File Offset: 0x0003386C
		public static void SimulateNewOrderWithPositionAndDirection(IEnumerable<Formation> formations, Dictionary<Formation, Formation> simulationFormations, WorldPosition formationLineBegin, WorldPosition formationLineEnd, out List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> formationChanges, out bool isLineShort, bool isFormationLayoutVertical = true)
		{
			List<WorldPosition> list;
			OrderController.SimulateNewOrderWithPositionAndDirectionAux(formations, simulationFormations, formationLineBegin, formationLineEnd, false, out list, true, out formationChanges, out isLineShort, isFormationLayoutVertical);
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x0003568C File Offset: 0x0003388C
		private static void SimulateNewOrderWithVerticalLayout(IEnumerable<Formation> formations, Dictionary<Formation, Formation> simulationFormations, WorldPosition formationLineBegin, WorldPosition formationLineEnd, bool isSimulatingAgentFrames, out List<WorldPosition> simulationAgentFrames, bool isSimulatingFormationChanges, out List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> simulationFormationChanges)
		{
			simulationAgentFrames = ((!isSimulatingAgentFrames) ? null : new List<WorldPosition>());
			simulationFormationChanges = ((!isSimulatingFormationChanges) ? null : new List<ValueTuple<Formation, int, float, WorldPosition, Vec2>>());
			Vec2 vec = formationLineEnd.AsVec2 - formationLineBegin.AsVec2;
			float length = vec.Length;
			vec.Normalize();
			float num = MathF.Max(0f, length - (float)(formations.Count<Formation>() - 1) * 1.5f);
			float num2 = formations.Sum((Formation f) => f.Width);
			bool flag = num.ApproximatelyEqualsTo(num2, 0.1f);
			float num3 = formations.Sum((Formation f) => f.MinimumWidth);
			formations.Count<Formation>();
			Vec2 vec2 = new Vec2(-vec.y, vec.x).Normalized();
			float num4 = 0f;
			foreach (Formation formation in formations)
			{
				float minimumWidth = formation.MinimumWidth;
				float num5 = flag ? formation.Width : MathF.Min((num < num2) ? formation.Width : float.MaxValue, num * (minimumWidth / num3));
				num5 = MathF.Min(num5, formation.MaximumWidth);
				WorldPosition worldPosition = formationLineBegin;
				worldPosition.SetVec2(worldPosition.AsVec2 + vec * (num5 * 0.5f + num4));
				int unitSpacingReduction = 0;
				OrderController.DecreaseUnitSpacingAndWidthIfNotAllUnitsFit(formation, OrderController.GetSimulationFormation(formation, simulationFormations), worldPosition, vec2, ref num5, ref unitSpacingReduction);
				float num6;
				OrderController.SimulateNewOrderWithFrameAndWidth(formation, OrderController.GetSimulationFormation(formation, simulationFormations), simulationAgentFrames, simulationFormationChanges, worldPosition, vec2, num5, unitSpacingReduction, false, out num6);
				num4 += num5 + 1.5f;
			}
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x00035874 File Offset: 0x00033A74
		private static void DecreaseUnitSpacingAndWidthIfNotAllUnitsFit(Formation formation, Formation simulationFormation, in WorldPosition formationPosition, in Vec2 formationDirection, ref float formationWidth, ref int unitSpacingReduction)
		{
			if (simulationFormation.UnitSpacing != formation.UnitSpacing)
			{
				simulationFormation = new Formation(null, -1);
			}
			int unitIndex = formation.CountOfUnitsWithoutDetachedOnes - 1;
			float num = formationWidth;
			do
			{
				WorldPosition? worldPosition;
				Vec2? vec;
				formation.GetUnitPositionWithIndexAccordingToNewOrder(simulationFormation, unitIndex, formationPosition, formationDirection, formationWidth, formation.UnitSpacing - unitSpacingReduction, out worldPosition, out vec, out num);
				if (worldPosition != null)
				{
					break;
				}
				unitSpacingReduction++;
			}
			while (formation.UnitSpacing - unitSpacingReduction >= 0);
			unitSpacingReduction = MathF.Min(unitSpacingReduction, formation.UnitSpacing);
			if (unitSpacingReduction > 0)
			{
				formationWidth = num;
			}
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x000358FC File Offset: 0x00033AFC
		private static float GetGapBetweenLinesOfFormation(Formation f, float unitSpacing)
		{
			float num = 0f;
			float num2 = 0.2f;
			if (f.HasAnyMountedUnit && !(f.RidingOrder == RidingOrder.RidingOrderDismount))
			{
				num = 2f;
				num2 = 0.6f;
			}
			return num + unitSpacing * num2;
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00035940 File Offset: 0x00033B40
		private static void SimulateNewOrderWithHorizontalLayout(IEnumerable<Formation> formations, Dictionary<Formation, Formation> simulationFormations, WorldPosition formationLineBegin, WorldPosition formationLineEnd, bool isSimulatingAgentFrames, out List<WorldPosition> simulationAgentFrames, bool isSimulatingFormationChanges, out List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> simulationFormationChanges)
		{
			simulationAgentFrames = ((!isSimulatingAgentFrames) ? null : new List<WorldPosition>());
			simulationFormationChanges = ((!isSimulatingFormationChanges) ? null : new List<ValueTuple<Formation, int, float, WorldPosition, Vec2>>());
			Vec2 vec = formationLineEnd.AsVec2 - formationLineBegin.AsVec2;
			float num = vec.Normalize();
			float num2 = formations.Max((Formation f) => f.MinimumWidth);
			if (num < num2)
			{
				num = num2;
			}
			Vec2 v = new Vec2(-vec.y, vec.x).Normalized();
			float num3 = 0f;
			foreach (Formation formation in formations)
			{
				float num4 = num;
				num4 = MathF.Min(num4, formation.MaximumWidth);
				WorldPosition worldPosition = formationLineBegin;
				worldPosition.SetVec2((formationLineEnd.AsVec2 + formationLineBegin.AsVec2) * 0.5f - v * num3);
				int num5 = 0;
				OrderController.DecreaseUnitSpacingAndWidthIfNotAllUnitsFit(formation, OrderController.GetSimulationFormation(formation, simulationFormations), worldPosition, v, ref num4, ref num5);
				float num6;
				OrderController.SimulateNewOrderWithFrameAndWidth(formation, OrderController.GetSimulationFormation(formation, simulationFormations), simulationAgentFrames, simulationFormationChanges, worldPosition, v, num4, num5, true, out num6);
				num3 += num6 + OrderController.GetGapBetweenLinesOfFormation(formation, (float)(formation.UnitSpacing - num5));
			}
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x00035AB4 File Offset: 0x00033CB4
		private static void SimulateNewOrderWithFrameAndWidth(Formation formation, Formation simulationFormation, List<WorldPosition> simulationAgentFrames, List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> simulationFormationChanges, in WorldPosition formationPosition, in Vec2 formationDirection, float formationWidth, int unitSpacingReduction, bool simulateFormationDepth, out float simulatedFormationDepth)
		{
			int num = 0;
			float num2 = simulateFormationDepth ? 0f : float.NaN;
			bool flag = Mission.Current.Mode != MissionMode.Deployment || Mission.Current.IsOrderPositionAvailable(formationPosition, formation.Team);
			foreach (Agent agent in from u in formation.GetUnitsWithoutDetachedOnes()
			orderby MBCommon.Hash(u.Index, u)
			select u)
			{
				WorldPosition? worldPosition = null;
				Vec2? vec = null;
				if (flag)
				{
					formation.GetUnitPositionWithIndexAccordingToNewOrder(simulationFormation, num, formationPosition, formationDirection, formationWidth, formation.UnitSpacing - unitSpacingReduction, out worldPosition, out vec);
				}
				else
				{
					worldPosition = new WorldPosition?(agent.GetWorldPosition());
					vec = new Vec2?(agent.GetMovementDirection());
				}
				if (worldPosition != null)
				{
					if (simulationAgentFrames != null)
					{
						simulationAgentFrames.Add(worldPosition.Value);
					}
					if (simulateFormationDepth)
					{
						WorldPosition worldPosition2 = formationPosition;
						Vec2 asVec = worldPosition2.AsVec2;
						worldPosition2 = formationPosition;
						Vec2 asVec2 = worldPosition2.AsVec2;
						Vec2 vec2 = formationDirection;
						float num3 = Vec2.DistanceToLine(asVec, asVec2 + vec2.RightVec(), worldPosition.Value.AsVec2);
						if (num3 > num2)
						{
							num2 = num3;
						}
					}
				}
				num++;
			}
			if (flag)
			{
				if (simulationFormationChanges != null)
				{
					simulationFormationChanges.Add(ValueTuple.Create<Formation, int, float, WorldPosition, Vec2>(formation, unitSpacingReduction, formationWidth, formationPosition, formationDirection));
				}
			}
			else
			{
				WorldPosition item = formation.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.None);
				if (simulationFormationChanges != null)
				{
					simulationFormationChanges.Add(ValueTuple.Create<Formation, int, float, WorldPosition, Vec2>(formation, unitSpacingReduction, formationWidth, item, formation.Direction));
				}
			}
			simulatedFormationDepth = num2 + formation.UnitDiameter;
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00035C74 File Offset: 0x00033E74
		public void SimulateDestinationFrames(out List<WorldPosition> simulationAgentFrames, float minDistance = 3f)
		{
			List<Formation> selectedFormations = this.SelectedFormations;
			simulationAgentFrames = new List<WorldPosition>(100);
			float minDistanceSq = minDistance * minDistance;
			Action<Agent, List<WorldPosition>> <>9__0;
			foreach (Formation formation in selectedFormations)
			{
				Action<Agent, List<WorldPosition>> action;
				if ((action = <>9__0) == null)
				{
					action = (<>9__0 = delegate(Agent agent, List<WorldPosition> localSimulationAgentFrames)
					{
						WorldPosition item;
						if (this._mission.IsTeleportingAgents && !agent.CanTeleport())
						{
							item = agent.GetWorldPosition();
						}
						else
						{
							item = agent.Formation.GetOrderPositionOfUnit(agent);
						}
						bool flag = item.IsValid;
						if (!GameNetwork.IsMultiplayer && this._mission.Mode == MissionMode.Deployment && !this._mission.IsNavalBattle)
						{
							IMissionDeploymentPlan deploymentPlan = agent.Mission.DeploymentPlan;
							if (deploymentPlan.SupportsNavmesh(agent.Team))
							{
								deploymentPlan.ProjectPositionToDeploymentBoundaries(agent.Formation.Team, ref item);
							}
							flag = this._mission.IsFormationUnitPositionAvailable(ref item, agent.Formation.Team);
						}
						if (flag && agent.Position.AsVec2.DistanceSquared(item.AsVec2) >= minDistanceSq)
						{
							localSimulationAgentFrames.Add(item);
						}
					});
				}
				formation.ApplyActionOnEachUnit(action, simulationAgentFrames);
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x00035D04 File Offset: 0x00033F04
		private void ToggleSideOrderUse(IEnumerable<Formation> formations, UsableMachine usable)
		{
			IEnumerable<Formation> enumerable = formations.Where(new Func<Formation, bool>(usable.IsUsedByFormation));
			if (enumerable.IsEmpty<Formation>())
			{
				foreach (Formation formation in formations)
				{
					formation.StartUsingMachine(usable, true);
				}
				if (!usable.HasWaitFrame)
				{
					return;
				}
				using (IEnumerator<Formation> enumerator = formations.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Formation formation2 = enumerator.Current;
						formation2.SetMovementOrder(MovementOrder.MovementOrderFollowEntity(usable.WaitEntity));
					}
					return;
				}
			}
			foreach (Formation formation3 in enumerable)
			{
				formation3.StopUsingMachine(usable, true);
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x00035DE4 File Offset: 0x00033FE4
		private static int GetLineOrderByClass(FormationClass formationClass)
		{
			FormationClass[] array = new FormationClass[8];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.6DE253DA153DA622C93844B719DADEA29978BADD).FieldHandle);
			return Array.IndexOf<FormationClass>(array, formationClass);
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x00035DFD File Offset: 0x00033FFD
		public static IEnumerable<Formation> SortFormationsForHorizontalLayout(IEnumerable<Formation> formations)
		{
			return from f in formations
			orderby OrderController.GetLineOrderByClass(f.FormationIndex)
			select f;
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00035E24 File Offset: 0x00034024
		private static IEnumerable<Formation> GetSortedFormations(IEnumerable<Formation> formations, bool isFormationLayoutVertical)
		{
			if (isFormationLayoutVertical)
			{
				return formations;
			}
			return OrderController.SortFormationsForHorizontalLayout(formations);
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00035E34 File Offset: 0x00034034
		private void MoveToLineSegment(IEnumerable<Formation> formations, WorldPosition TargetLineSegmentBegin, WorldPosition TargetLineSegmentEnd, bool isFormationLayoutVertical = true)
		{
			foreach (Formation formation in formations)
			{
				int value;
				if (this.actualUnitSpacings.TryGetValue(formation, out value))
				{
					formation.SetPositioning(null, null, new int?(value));
				}
				float customWidth;
				if (this.actualWidths.TryGetValue(formation, out customWidth))
				{
					formation.SetFormOrder(FormOrder.FormOrderCustom(customWidth), true);
				}
			}
			formations = OrderController.GetSortedFormations(formations, isFormationLayoutVertical);
			List<ValueTuple<Formation, int, float, WorldPosition, Vec2>> list;
			bool flag;
			OrderController.SimulateNewOrderWithPositionAndDirection(formations, this.simulationFormations, TargetLineSegmentBegin, TargetLineSegmentEnd, out list, out flag, isFormationLayoutVertical);
			if (!formations.Any<Formation>())
			{
				return;
			}
			foreach (ValueTuple<Formation, int, float, WorldPosition, Vec2> valueTuple in list)
			{
				Formation item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				float item3 = valueTuple.Item3;
				WorldPosition item4 = valueTuple.Item4;
				Vec2 item5 = valueTuple.Item5;
				int unitSpacing = item.UnitSpacing;
				float width = item.Width;
				if (item2 > 0)
				{
					int value2 = MathF.Max(item.UnitSpacing - item2, 0);
					item.SetPositioning(null, null, new int?(value2));
					if (item.UnitSpacing != unitSpacing)
					{
						this.actualUnitSpacings[item] = unitSpacing;
					}
				}
				if (item.Width != item3 && item.ArrangementOrder.OrderEnum != ArrangementOrder.ArrangementOrderEnum.Column)
				{
					item.SetFormOrder(FormOrder.FormOrderCustom(item3), true);
					if (flag)
					{
						this.actualWidths[item] = width;
					}
				}
				if (!flag)
				{
					item.SetMovementOrder(MovementOrder.MovementOrderMove(item4));
					item.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection(item5));
					item.SetFormOrder(FormOrder.FormOrderCustom(item3), true);
					MBList<Formation> appliedFormations = new MBList<Formation>
					{
						item
					};
					this.FireOnOrderIssued(OrderType.Move, appliedFormations, this, new object[]
					{
						item4
					});
					this.FireOnOrderIssued(OrderType.LookAtDirection, appliedFormations, this, new object[]
					{
						item5
					});
					this.FireOnOrderIssued(OrderType.FormCustom, appliedFormations, this, new object[]
					{
						item3
					});
				}
				else
				{
					Formation formation2 = formations.MaxBy((Formation f) => f.CountOfUnitsWithoutDetachedOnes);
					OrderType activeFacingOrderOf = OrderController.GetActiveFacingOrderOf(formation2);
					if (activeFacingOrderOf == OrderType.LookAtEnemy)
					{
						item.SetMovementOrder(MovementOrder.MovementOrderMove(item4));
						MBList<Formation> appliedFormations2 = new MBList<Formation>
						{
							item
						};
						this.FireOnOrderIssued(OrderType.Move, appliedFormations2, this, new object[]
						{
							item4
						});
						this.FireOnOrderIssued(OrderType.LookAtEnemy, appliedFormations2, this, Array.Empty<object>());
					}
					else if (activeFacingOrderOf == OrderType.LookAtDirection)
					{
						item.SetMovementOrder(MovementOrder.MovementOrderMove(item4));
						item.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection(formation2.Direction));
						MBList<Formation> appliedFormations3 = new MBList<Formation>
						{
							item
						};
						this.FireOnOrderIssued(OrderType.Move, appliedFormations3, this, new object[]
						{
							item4
						});
						this.FireOnOrderIssued(OrderType.LookAtDirection, appliedFormations3, this, new object[]
						{
							formation2.Direction
						});
					}
					else
					{
						Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "MoveToLineSegment", 2386);
					}
				}
			}
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x000361A8 File Offset: 0x000343A8
		public static Vec2 GetOrderLookAtDirection(IEnumerable<Formation> formations, Vec2 target)
		{
			if (!formations.Any<Formation>())
			{
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\OrderController.cs", "GetOrderLookAtDirection", 2406);
				return Vec2.One;
			}
			Formation formation = formations.MaxBy((Formation f) => f.CountOfUnitsWithoutDetachedOnes);
			return (target - formation.OrderPosition).Normalized();
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00036218 File Offset: 0x00034418
		public static float GetOrderFormCustomWidth(IEnumerable<Formation> formations, Vec3 orderPosition)
		{
			return (Agent.Main.Position - orderPosition).Length;
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00036240 File Offset: 0x00034440
		public void TransferUnits(Formation source, Formation target, int count)
		{
			source.TransferUnitsAux(target, count, false, count < source.CountOfUnits && target.CountOfUnits > 0);
			this.FireOnOrderIssued(OrderType.Transfer, new MBList<Formation>
			{
				source
			}, this, new object[]
			{
				target,
				count
			});
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x00036294 File Offset: 0x00034494
		public IEnumerable<Formation> SplitFormation(Formation formation, int count = 2)
		{
			if (!formation.IsSplittableByAI || formation.CountOfUnitsWithoutDetachedOnes < count)
			{
				return new List<Formation>
				{
					formation
				};
			}
			MBDebug.Print(string.Concat(new object[]
			{
				(formation.Team.Side == BattleSideEnum.Attacker) ? "Attacker team" : "Defender team",
				" formation ",
				(int)formation.FormationIndex,
				" split"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			List<Formation> list = new List<Formation>
			{
				formation
			};
			while (count > 1)
			{
				int num = formation.CountOfUnits / count;
				for (int i = 0; i < 8; i++)
				{
					Formation formation2 = formation.Team.GetFormation((FormationClass)i);
					if (formation2.CountOfUnits == 0)
					{
						formation.TransferUnitsAux(formation2, num, false, false);
						list.Add(formation2);
						this.FireOnOrderIssued(OrderType.Transfer, new MBList<Formation>
						{
							formation
						}, this, new object[]
						{
							formation2,
							num
						});
						break;
					}
				}
				count--;
			}
			return list;
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00036394 File Offset: 0x00034594
		protected void FireOnOrderIssued(OrderType orderType, MBReadOnlyList<Formation> appliedFormations, OrderController orderController, params object[] delegateParams)
		{
			if (this.OnOrderIssued != null)
			{
				this.OnOrderIssued(orderType, appliedFormations, orderController, delegateParams);
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x000363AE File Offset: 0x000345AE
		[Conditional("DEBUG")]
		public void TickDebug()
		{
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x000363B0 File Offset: 0x000345B0
		public void AddOrderOverride(Func<Formation, MovementOrder, MovementOrder> orderOverride)
		{
			if (this.orderOverrides == null)
			{
				this.orderOverrides = new List<Func<Formation, MovementOrder, MovementOrder>>();
				this.overridenOrders = new List<ValueTuple<Formation, OrderType>>();
			}
			this.orderOverrides.Add(orderOverride);
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x000363DC File Offset: 0x000345DC
		public OrderType GetOverridenOrderType(Formation formation)
		{
			if (this.overridenOrders == null)
			{
				return OrderType.None;
			}
			ValueTuple<Formation, OrderType> valueTuple = this.overridenOrders.FirstOrDefault((ValueTuple<Formation, OrderType> oo) => oo.Item1 == formation);
			if (valueTuple.Item1 != null)
			{
				return valueTuple.Item2;
			}
			return OrderType.None;
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00036428 File Offset: 0x00034628
		public void SetFormationUpdateEnabledAfterSetOrder(bool value)
		{
			this._formationUpdateEnabledAfterSetOrder = value;
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x00036431 File Offset: 0x00034631
		private void CreateDefaultOrderOverrides()
		{
			this.AddOrderOverride(delegate(Formation formation, MovementOrder order)
			{
				if (formation.ArrangementOrder.OrderType == OrderType.ArrangementCloseOrder && order.OrderType == OrderType.StandYourGround)
				{
					Vec2 cachedAveragePosition = formation.CachedAveragePosition;
					WorldPosition cachedMedianPosition = formation.CachedMedianPosition;
					cachedMedianPosition.SetVec2(cachedAveragePosition + formation.Direction * formation.Depth * (0.5f + formation.CachedMovementSpeed));
					return MovementOrder.MovementOrderMove(cachedMedianPosition);
				}
				return MovementOrder.MovementOrderStop;
			});
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x00036458 File Offset: 0x00034658
		public static void TryCancelStopOrder(Formation formation)
		{
			if (!GameNetwork.IsClientOrReplay && formation.GetReadonlyMovementOrderReference().OrderEnum == MovementOrder.MovementOrderEnum.Stop)
			{
				WorldPosition position = formation.CreateNewOrderWorldPosition(WorldPosition.WorldPositionEnforcedCache.None);
				if (position.IsValid)
				{
					formation.SetMovementOrder(MovementOrder.MovementOrderMove(position));
				}
			}
		}

		// Token: 0x04000435 RID: 1077
		public const float FormationGapInLine = 1.5f;

		// Token: 0x04000436 RID: 1078
		protected readonly Mission _mission;

		// Token: 0x04000437 RID: 1079
		public readonly Team Team;

		// Token: 0x04000438 RID: 1080
		public Agent Owner;

		// Token: 0x0400043A RID: 1082
		protected readonly MBList<Formation> _selectedFormations;

		// Token: 0x0400043E RID: 1086
		private Dictionary<Formation, float> actualWidths;

		// Token: 0x0400043F RID: 1087
		private Dictionary<Formation, int> actualUnitSpacings;

		// Token: 0x04000440 RID: 1088
		private List<Func<Formation, MovementOrder, MovementOrder>> orderOverrides;

		// Token: 0x04000441 RID: 1089
		private List<ValueTuple<Formation, OrderType>> overridenOrders;

		// Token: 0x04000442 RID: 1090
		protected bool _formationUpdateEnabledAfterSetOrder = true;

		// Token: 0x04000443 RID: 1091
		private bool _gesturesEnabled;

		// Token: 0x04000444 RID: 1092
		private MissionTimer _yellingAfterChargeOrderTimer;
	}
}
