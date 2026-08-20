using System;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace NavalDLC.ViewModelCollection.Order
{
	// Token: 0x02000026 RID: 38
	public class NavalOrderTroopItemVM : OrderTroopItemVM
	{
		// Token: 0x060002F0 RID: 752 RVA: 0x0000F234 File Offset: 0x0000D434
		public NavalOrderTroopItemVM(Formation formation, Action<OrderTroopItemVM> setSelected, Func<Formation, int> getMorale) : base(formation, setSelected, getMorale)
		{
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._troopCountTextObj = GameTexts.FindText("str_LEFT_over_RIGHT_no_space", null);
			this._healthTextObj = GameTexts.FindText("str_NUMBER_percent", null);
			this.UpdateVisuals();
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000F28C File Offset: 0x0000D48C
		public override void UpdateVisuals()
		{
			base.UpdateVisuals();
			MissionShip missionShip;
			if (this.Formation != null && this._navalShipsLogic != null && this._navalShipsLogic.GetShip(TeamSideEnum.PlayerTeam, this.Formation.FormationIndex, out missionShip))
			{
				if (string.IsNullOrEmpty(this.PrefabId) || missionShip != this._cachedShip)
				{
					this._cachedShip = missionShip;
					this.HasShip = (this._cachedShip != null);
					MissionShip cachedShip = this._cachedShip;
					this.IsShipActive = (cachedShip != null && cachedShip.HitPoints > 0f);
					this.PrefabId = ((this._cachedShip != null) ? NavalUIHelper.GetPrefabIdOfShipHull(this._cachedShip.ShipOrigin.Hull) : null);
					return;
				}
			}
			else
			{
				this.PrefabId = null;
				this.HasShip = false;
				this._cachedShip = null;
				this.IsShipActive = false;
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000F360 File Offset: 0x0000D560
		public override void Update()
		{
			base.Update();
			MissionShip cachedShip = this._cachedShip;
			this.IsShipActive = (cachedShip != null && cachedShip.HitPoints > 0f);
			if (this.IsShipActive)
			{
				this.TroopCountText = this._troopCountTextObj.SetTextVariable("LEFT", this.Formation.CountOfUnits.ToString()).SetTextVariable("RIGHT", this._cachedShip.CrewSizeOnMainDeck.ToString()).ToString();
				this.HealthText = this._healthTextObj.SetTextVariable("NUMBER", ((int)(this._cachedShip.HitPoints / this._cachedShip.MaxHealth * 100f)).ToString()).ToString();
				return;
			}
			this.TroopCountText = this.Formation.CountOfUnits.ToString();
			this.HealthText = this._healthTextObj.SetTextVariable("NUMBER", 0).ToString();
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000F460 File Offset: 0x0000D660
		public override void RefreshTargetedOrderVisual()
		{
			if (!this.IsShipActive)
			{
				base.RefreshTargetedOrderVisual();
				return;
			}
			bool flag = false;
			string currentOrderIconId = null;
			string currentTargetFormationType = null;
			if (this._cachedShip.ShipOrder.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Engage && this._cachedShip.ShipOrder.TargetShip != null)
			{
				flag = true;
				currentTargetFormationType = "Ship_" + this._cachedShip.ShipOrder.TargetShip.ShipOrigin.Hull.Type.ToString();
				currentOrderIconId = "order_movement_advance";
			}
			if (!flag)
			{
				for (int i = 0; i < base.ActiveOrders.Count; i++)
				{
					OrderItemVM orderItemVM = base.ActiveOrders[i];
					if (orderItemVM.Order.IsTargeted())
					{
						Formation targetFormation = this.Formation.TargetFormation;
						if (targetFormation != null)
						{
							MissionShip missionShip;
							this._navalShipsLogic.GetShip(targetFormation, out missionShip);
							if (missionShip != null)
							{
								currentTargetFormationType = "Ship_" + missionShip.ShipOrigin.Hull.Type.ToString();
							}
							else
							{
								currentTargetFormationType = MissionFormationMarkerTargetVM.GetFormationType(targetFormation.PhysicalClass);
							}
							flag = true;
						}
						currentOrderIconId = orderItemVM.OrderIconId;
					}
				}
			}
			base.HasTarget = flag;
			base.CurrentOrderIconId = currentOrderIconId;
			base.CurrentTargetFormationType = currentTargetFormationType;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000F5A7 File Offset: 0x0000D7A7
		public void UpdateClassData(DeploymentFormationClass formationClass)
		{
			this.FormationClassInt = (int)formationClass;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000F5B0 File Offset: 0x0000D7B0
		public override TextObject GetVisibleNameOfFormationForMessage()
		{
			if (this.IsShipActive)
			{
				return this._cachedShip.ShipOrigin.Name;
			}
			return base.GetVisibleNameOfFormationForMessage();
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000F5D1 File Offset: 0x0000D7D1
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000F5D9 File Offset: 0x0000D7D9
		[DataSourceProperty]
		public string TroopCountText
		{
			get
			{
				return this._troopCountText;
			}
			set
			{
				if (value != this._troopCountText)
				{
					this._troopCountText = value;
					base.OnPropertyChangedWithValue<string>(value, "TroopCountText");
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000F5FC File Offset: 0x0000D7FC
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000F604 File Offset: 0x0000D804
		[DataSourceProperty]
		public string HealthText
		{
			get
			{
				return this._healthText;
			}
			set
			{
				if (value != this._healthText)
				{
					this._healthText = value;
					base.OnPropertyChangedWithValue<string>(value, "HealthText");
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000F627 File Offset: 0x0000D827
		// (set) Token: 0x060002FB RID: 763 RVA: 0x0000F62F File Offset: 0x0000D82F
		[DataSourceProperty]
		public int FormationClassInt
		{
			get
			{
				return this._formationClassInt;
			}
			set
			{
				if (value != this._formationClassInt)
				{
					this._formationClassInt = value;
					base.OnPropertyChangedWithValue(value, "FormationClassInt");
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000F64D File Offset: 0x0000D84D
		// (set) Token: 0x060002FD RID: 765 RVA: 0x0000F655 File Offset: 0x0000D855
		[DataSourceProperty]
		public string PrefabId
		{
			get
			{
				return this._prefabId;
			}
			set
			{
				if (value != this._prefabId)
				{
					this._prefabId = value;
					base.OnPropertyChangedWithValue<string>(value, "PrefabId");
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000F678 File Offset: 0x0000D878
		// (set) Token: 0x060002FF RID: 767 RVA: 0x0000F680 File Offset: 0x0000D880
		[DataSourceProperty]
		public bool HasShip
		{
			get
			{
				return this._hasShip;
			}
			set
			{
				if (value != this._hasShip)
				{
					this._hasShip = value;
					base.OnPropertyChangedWithValue(value, "HasShip");
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000F69E File Offset: 0x0000D89E
		// (set) Token: 0x06000301 RID: 769 RVA: 0x0000F6A6 File Offset: 0x0000D8A6
		[DataSourceProperty]
		public bool IsShipActive
		{
			get
			{
				return this._isShipActive;
			}
			set
			{
				if (value != this._isShipActive)
				{
					this._isShipActive = value;
					base.OnPropertyChangedWithValue(value, "IsShipActive");
				}
			}
		}

		// Token: 0x040000FC RID: 252
		private readonly NavalShipsLogic _navalShipsLogic;

		// Token: 0x040000FD RID: 253
		private readonly TextObject _troopCountTextObj;

		// Token: 0x040000FE RID: 254
		private readonly TextObject _healthTextObj;

		// Token: 0x040000FF RID: 255
		private MissionShip _cachedShip;

		// Token: 0x04000100 RID: 256
		private string _troopCountText;

		// Token: 0x04000101 RID: 257
		private string _healthText;

		// Token: 0x04000102 RID: 258
		private int _formationClassInt = 5;

		// Token: 0x04000103 RID: 259
		private string _prefabId;

		// Token: 0x04000104 RID: 260
		private bool _hasShip;

		// Token: 0x04000105 RID: 261
		private bool _isShipActive;
	}
}
