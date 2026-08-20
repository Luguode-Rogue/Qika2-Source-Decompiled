using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000116 RID: 278
	public class BehaviorDestroySiegeWeapons : BehaviorComponent
	{
		// Token: 0x06000E18 RID: 3608 RVA: 0x0001EB00 File Offset: 0x0001CD00
		private void DetermineTargetWeapons()
		{
			this._targetWeapons = (from w in this._allWeapons
			where w is IPrimarySiegeWeapon && (w as IPrimarySiegeWeapon).WeaponSide == this._behaviorSide && w.IsDestructible && !w.IsDestroyed && !w.IsDisabled
			select w).ToList<SiegeWeapon>();
			if (this._targetWeapons.IsEmpty<SiegeWeapon>())
			{
				this._targetWeapons = (from w in this._allWeapons
				where !(w is IPrimarySiegeWeapon) && w.IsDestructible && !w.IsDestroyed && !w.IsDisabled
				select w).ToList<SiegeWeapon>();
				this._isTargetPrimaryWeapon = false;
				return;
			}
			this._isTargetPrimaryWeapon = true;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0001EB80 File Offset: 0x0001CD80
		public BehaviorDestroySiegeWeapons(Formation formation) : base(formation)
		{
			base.BehaviorCoherence = 0.2f;
			this._behaviorSide = formation.AI.Side;
			this._allWeapons = (from sw in Mission.Current.ActiveMissionObjects.FindAllWithType<SiegeWeapon>()
			where sw.Side != formation.Team.Side
			select sw).ToList<SiegeWeapon>();
			this.DetermineTargetWeapons();
			base.CurrentOrder = MovementOrder.MovementOrderCharge;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0001EC04 File Offset: 0x0001CE04
		public override TextObject GetBehaviorString()
		{
			TextObject behaviorString = base.GetBehaviorString();
			TextObject variable = GameTexts.FindText("str_formation_ai_side_strings", base.Formation.AI.Side.ToString());
			behaviorString.SetTextVariable("SIDE_STRING", variable);
			behaviorString.SetTextVariable("IS_GENERAL_SIDE", "0");
			return behaviorString;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0001EC5E File Offset: 0x0001CE5E
		public override void OnValidBehaviorSideChanged()
		{
			base.OnValidBehaviorSideChanged();
			this.DetermineTargetWeapons();
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0001EC6C File Offset: 0x0001CE6C
		public override void TickOccasionally()
		{
			base.TickOccasionally();
			this._targetWeapons.RemoveAll((SiegeWeapon tw) => tw.IsDestroyed);
			if (this._targetWeapons.Count == 0)
			{
				this.DetermineTargetWeapons();
			}
			if (base.Formation.AI.ActiveBehavior == this)
			{
				if (this._targetWeapons.Count == 0)
				{
					MovementOrder currentOrder = base.CurrentOrder;
					if (currentOrder != MovementOrder.MovementOrderCharge)
					{
						base.CurrentOrder = MovementOrder.MovementOrderCharge;
					}
					this._isTargetPrimaryWeapon = false;
				}
				else
				{
					SiegeWeapon siegeWeapon = this._targetWeapons.MinBy((SiegeWeapon tw) => base.Formation.CachedAveragePosition.DistanceSquared(tw.GameEntity.GlobalPosition.AsVec2));
					if (base.CurrentOrder.OrderEnum != MovementOrder.MovementOrderEnum.AttackEntity || this.LastTargetWeapon != siegeWeapon)
					{
						this.LastTargetWeapon = siegeWeapon;
						base.CurrentOrder = MovementOrder.MovementOrderAttackEntity(GameEntity.CreateFromWeakEntity(this.LastTargetWeapon.GameEntity), true);
					}
				}
				base.Formation.SetMovementOrder(base.CurrentOrder);
			}
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0001ED6C File Offset: 0x0001CF6C
		protected override void OnBehaviorActivatedAux()
		{
			this.DetermineTargetWeapons();
			base.Formation.SetArrangementOrder((base.Formation.QuerySystem.IsCavalryFormation || base.Formation.QuerySystem.IsRangedCavalryFormation) ? ArrangementOrder.ArrangementOrderSkein : ArrangementOrder.ArrangementOrderLine);
			base.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtEnemy);
			base.Formation.SetFiringOrder(FiringOrder.FiringOrderFireAtWill);
			base.Formation.SetFormOrder(FormOrder.FormOrderDeep, true);
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x0001EDEB File Offset: 0x0001CFEB
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0001EDF2 File Offset: 0x0001CFF2
		protected override float GetAiWeight()
		{
			if (this._targetWeapons.IsEmpty<SiegeWeapon>())
			{
				return 0f;
			}
			if (!this._isTargetPrimaryWeapon)
			{
				return 0.7f;
			}
			return 1f;
		}

		// Token: 0x0400035A RID: 858
		private readonly List<SiegeWeapon> _allWeapons;

		// Token: 0x0400035B RID: 859
		private List<SiegeWeapon> _targetWeapons;

		// Token: 0x0400035C RID: 860
		public SiegeWeapon LastTargetWeapon;

		// Token: 0x0400035D RID: 861
		private bool _isTargetPrimaryWeapon;
	}
}
