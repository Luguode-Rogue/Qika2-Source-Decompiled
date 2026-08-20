using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.Behaviors
{
	// Token: 0x020000F9 RID: 249
	public sealed class BehaviorNavalRamming : NavalBehaviorComponent
	{
		// Token: 0x060012D9 RID: 4825 RVA: 0x0008A5C8 File Offset: 0x000887C8
		public BehaviorNavalRamming(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.8f;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0008A628 File Offset: 0x00088828
		private void CalculateAndSetShipOrders()
		{
			if (base.Formation.CachedClosestEnemyFormation != null && this._formationMainShip.IsFormationAndShipAIControlled)
			{
				MissionShip missionShip = this._navalShipsLogic.GetShipAssignment(base.Formation.CachedClosestEnemyFormation.Team.Team.TeamSide, base.Formation.CachedClosestEnemyFormation.Formation.FormationIndex).MissionShip;
				Vec3 origin = missionShip.GlobalFrame.origin;
				ShipOrder shipOrder = this._formationMainShip.ShipOrder;
				Vec2 asVec = (origin + (origin - this._formationMainShip.GlobalFrame.origin) * 2f).AsVec2;
				shipOrder.SetShipMovementOrder(asVec);
				if (this._ignoredShip != missionShip)
				{
					if (this._ignoredShip != null)
					{
						this._formationMainShip.AIController.RemoveShipFromCollisionIgnoreListOnAccountOfRamming(this._ignoredShip);
					}
					this._formationMainShip.AIController.AddShipToCollisionIgnoreListOnAccountOfRamming(missionShip);
					this._ignoredShip = missionShip;
				}
			}
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0008A724 File Offset: 0x00088924
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0008A778 File Offset: 0x00088978
		public override void RefreshShipReferences()
		{
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0008A7AB File Offset: 0x000889AB
		public override void ResetBehavior()
		{
			base.ResetBehavior();
			this._formationMainShip = this._navalShipsLogic.GetShipAssignment(base.Formation.Team.TeamSide, base.Formation.FormationIndex).MissionShip;
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0008A7E4 File Offset: 0x000889E4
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
			this._isRammingActive = true;
			this._ignoredShip = null;
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x0008A8C6 File Offset: 0x00088AC6
		public override void OnBehaviorCanceled()
		{
			this._isRammingActive = false;
			if (this._ignoredShip != null)
			{
				this._formationMainShip.AIController.RemoveShipFromCollisionIgnoreListOnAccountOfRamming(this._ignoredShip);
			}
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x0008A8ED File Offset: 0x00088AED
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

		// Token: 0x060012E1 RID: 4833 RVA: 0x0008A918 File Offset: 0x00088B18
		protected override float GetAiWeight()
		{
			if (this._formationMainShip.Formation != base.Formation)
			{
				this._navalShipsLogic.GetShip(base.Formation.Team.TeamSide, base.Formation.FormationIndex, out this._formationMainShip);
			}
			if (base.Formation.CachedClosestEnemyFormation != null)
			{
				MatrixFrame globalFrame = this._navalShipsLogic.GetShipAssignment(base.Formation.CachedClosestEnemyFormation.Team.Team.TeamSide, base.Formation.CachedClosestEnemyFormation.Formation.FormationIndex).MissionShip.GlobalFrame;
				Vec3 vec = globalFrame.origin - this._formationMainShip.GlobalFrame.origin;
				float num = vec.AsVec2.Normalized().DotProduct(this._formationMainShip.Physics.LinearVelocity.AsVec2.Normalized());
				if (num > 0.9f * (this._isRammingActive ? 0.5f : 1f))
				{
					float num2 = num * 1.5f;
					num = Math.Abs(this._formationMainShip.Physics.LinearVelocity.AsVec2.Normalized().DotProduct(globalFrame.rotation.f.AsVec2.Normalized()));
					if (num <= 0.1f * (this._isRammingActive ? 2f : 1f))
					{
						float length = this._formationMainShip.Physics.LinearVelocity.Length;
						if (length > 3f * (this._isRammingActive ? 0.5f : 1f))
						{
							float num3 = vec.AsVec2.Length / length;
							if (num3 < 30f * (this._isRammingActive ? 2f : 1f))
							{
								if (num3 <= 10f)
								{
									num3 = 10f;
								}
								float num4 = 1.5f - num;
								float num5 = length / 3f;
								float num6 = 30f / num3;
								return num2 * num4 * num5 * num6;
							}
						}
					}
				}
			}
			return 0f;
		}

		// Token: 0x04000AC5 RID: 2757
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000AC6 RID: 2758
		private MissionShip _formationMainShip;

		// Token: 0x04000AC7 RID: 2759
		private MissionShip _ignoredShip;

		// Token: 0x04000AC8 RID: 2760
		private bool _isRammingActive;
	}
}
