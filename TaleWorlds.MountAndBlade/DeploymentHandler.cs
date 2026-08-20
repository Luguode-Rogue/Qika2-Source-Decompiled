using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000284 RID: 644
	public abstract class DeploymentHandler : MissionLogic
	{
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x0600241A RID: 9242 RVA: 0x000820B8 File Offset: 0x000802B8
		// (remove) Token: 0x0600241B RID: 9243 RVA: 0x000820F0 File Offset: 0x000802F0
		public event Action OnPlayerSideDeploymentReady;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x0600241C RID: 9244 RVA: 0x00082128 File Offset: 0x00080328
		// (remove) Token: 0x0600241D RID: 9245 RVA: 0x00082160 File Offset: 0x00080360
		public event Action OnEnemySideDeploymentReady;

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x0600241E RID: 9246 RVA: 0x00082195 File Offset: 0x00080395
		public Team PlayerTeam
		{
			get
			{
				return base.Mission.PlayerTeam;
			}
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000821A2 File Offset: 0x000803A2
		public DeploymentHandler(bool isPlayerAttacker)
		{
			this.IsPlayerAttacker = isPlayerAttacker;
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x000821B1 File Offset: 0x000803B1
		public override void OnBehaviorInitialize()
		{
			this._deploymentMissionController = base.Mission.GetMissionBehavior<DeploymentMissionController>();
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x000821C4 File Offset: 0x000803C4
		public override void EarlyStart()
		{
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x000821C6 File Offset: 0x000803C6
		public override void AfterStart()
		{
			this.PreviousMissionMode = base.Mission.Mode;
			base.Mission.SetMissionMode(MissionMode.Deployment, true);
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x000821E6 File Offset: 0x000803E6
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			base.Mission.SetMissionMode(this.PreviousMissionMode, false);
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x00082200 File Offset: 0x00080400
		public override void OnBattleSideSpawned(BattleSideEnum side)
		{
			if (side == base.Mission.PlayerTeam.Side)
			{
				Action onPlayerSideDeploymentReady = this.OnPlayerSideDeploymentReady;
				if (onPlayerSideDeploymentReady == null)
				{
					return;
				}
				onPlayerSideDeploymentReady();
				return;
			}
			else
			{
				Action onEnemySideDeploymentReady = this.OnEnemySideDeploymentReady;
				if (onEnemySideDeploymentReady == null)
				{
					return;
				}
				onEnemySideDeploymentReady();
				return;
			}
		}

		// Token: 0x06002425 RID: 9253
		public abstract void AutoDeployTeamUsingDeploymentPlan(Team playerTeam);

		// Token: 0x06002426 RID: 9254
		public abstract void ForceUpdateAllUnits();

		// Token: 0x06002427 RID: 9255 RVA: 0x00082236 File Offset: 0x00080436
		public virtual void FinishDeployment()
		{
			this._deploymentMissionController.FinishDeployment();
			(base.Mission ?? Mission.Current).IsTeleportingAgents = false;
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x00082258 File Offset: 0x00080458
		public void InitializeDeploymentPoints()
		{
			if (!this._areDeploymentPointsInitialized)
			{
				foreach (DeploymentPoint deploymentPoint in base.Mission.ActiveMissionObjects.FindAllWithType<DeploymentPoint>())
				{
					deploymentPoint.Hide();
				}
				this._areDeploymentPointsInitialized = true;
			}
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000822BC File Offset: 0x000804BC
		public static void OrderController_OnOrderIssued_Aux(OrderType orderType, MBReadOnlyList<Formation> appliedFormations, OrderController orderController = null, params object[] delegateParams)
		{
			DeploymentHandler.<>c__DisplayClass22_0 CS$<>8__locals1;
			CS$<>8__locals1.appliedFormations = appliedFormations;
			CS$<>8__locals1.orderController = orderController;
			bool flag = false;
			using (List<Formation>.Enumerator enumerator = CS$<>8__locals1.appliedFormations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.CountOfUnits > 0)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			switch (orderType)
			{
			case OrderType.None:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\MissionLogics\\DeploymentHandler.cs", "OrderController_OnOrderIssued_Aux", 159);
				return;
			case OrderType.Move:
			case OrderType.MoveToLineSegment:
			case OrderType.MoveToLineSegmentWithHorizontalLayout:
			case OrderType.FollowMe:
			case OrderType.FollowEntity:
			case OrderType.Advance:
			case OrderType.FallBack:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForcePositioning|22_1(ref CS$<>8__locals1);
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.Charge:
			case OrderType.ChargeWithTarget:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForcePositioning|22_1(ref CS$<>8__locals1);
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.StandYourGround:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForcePositioning|22_1(ref CS$<>8__locals1);
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.Retreat:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForcePositioning|22_1(ref CS$<>8__locals1);
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.LookAtEnemy:
			case OrderType.LookAtDirection:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForcePositioning|22_1(ref CS$<>8__locals1);
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.ArrangementLine:
			case OrderType.ArrangementCloseOrder:
			case OrderType.ArrangementLoose:
			case OrderType.ArrangementCircular:
			case OrderType.ArrangementSchiltron:
			case OrderType.ArrangementVee:
			case OrderType.ArrangementColumn:
			case OrderType.ArrangementScatter:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.FormCustom:
			case OrderType.FormDeep:
			case OrderType.FormWide:
			case OrderType.FormWider:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.CohesionHigh:
			case OrderType.CohesionMedium:
			case OrderType.CohesionLow:
			case OrderType.HoldFire:
			case OrderType.FireAtWill:
				return;
			case OrderType.Mount:
			case OrderType.Dismount:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.AIControlOn:
			case OrderType.AIControlOff:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForcePositioning|22_1(ref CS$<>8__locals1);
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.Transfer:
			case OrderType.Use:
			case OrderType.AttackEntity:
				DeploymentHandler.<OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref CS$<>8__locals1);
				return;
			case OrderType.PointDefence:
				Debug.FailedAssert("will be removed", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\MissionLogics\\DeploymentHandler.cs", "OrderController_OnOrderIssued_Aux", 231);
				return;
			}
			Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\MissionLogics\\DeploymentHandler.cs", "OrderController_OnOrderIssued_Aux", 234);
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x000824A4 File Offset: 0x000806A4
		public virtual void HandleGeneralsDeploymentFrames()
		{
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x000824A8 File Offset: 0x000806A8
		[CompilerGenerated]
		internal unsafe static void <OrderController_OnOrderIssued_Aux>g__ForceUpdateFormationParams|22_0(ref DeploymentHandler.<>c__DisplayClass22_0 A_0)
		{
			foreach (Formation formation in A_0.appliedFormations)
			{
				if (formation.CountOfUnits > 0 && (A_0.orderController == null || A_0.orderController.FormationUpdateEnabledAfterSetOrder))
				{
					MovementOrder movementOrder = *formation.GetReadonlyMovementOrderReference();
					bool flag = false;
					if (formation.IsPlayerTroopInFormation)
					{
						flag = (movementOrder.OrderEnum == MovementOrder.MovementOrderEnum.Follow);
					}
					bool flag2 = movementOrder.OrderEnum == MovementOrder.MovementOrderEnum.Stop;
					OrderController.TryCancelStopOrder(formation);
					formation.ApplyActionOnEachUnit(delegate(Agent agent)
					{
						agent.ForceUpdateCachedAndFormationValues(true, false);
					}, flag ? Mission.Current.InitialPlayerAgent : null);
					formation.SetHasPendingUnitPositions(false);
					if (flag2)
					{
						formation.SetMovementOrder(MovementOrder.MovementOrderStop);
					}
				}
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x00082594 File Offset: 0x00080794
		[CompilerGenerated]
		internal unsafe static void <OrderController_OnOrderIssued_Aux>g__ForcePositioning|22_1(ref DeploymentHandler.<>c__DisplayClass22_0 A_0)
		{
			foreach (Formation formation in A_0.appliedFormations)
			{
				if (formation.CountOfUnits > 0)
				{
					Vec2 direction = formation.FacingOrder.GetDirection(formation, null);
					Formation formation2 = formation;
					MovementOrder movementOrder = *formation.GetReadonlyMovementOrderReference();
					formation2.SetPositioning(new WorldPosition?(movementOrder.CreateNewOrderWorldPositionMT(formation, WorldPosition.WorldPositionEnforcedCache.None)), new Vec2?(direction), null);
				}
			}
		}

		// Token: 0x04000DE2 RID: 3554
		protected MissionMode PreviousMissionMode;

		// Token: 0x04000DE3 RID: 3555
		protected readonly bool IsPlayerAttacker;

		// Token: 0x04000DE4 RID: 3556
		protected DeploymentMissionController _deploymentMissionController;

		// Token: 0x04000DE5 RID: 3557
		private bool _areDeploymentPointsInitialized;
	}
}
