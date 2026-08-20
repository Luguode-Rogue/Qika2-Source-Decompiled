using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace NavalDLC.ViewModelCollection.Order
{
	// Token: 0x02000024 RID: 36
	public class NavalMissionOrderTroopControllerVM : MissionOrderTroopControllerVM
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x0000EE8D File Offset: 0x0000D08D
		public NavalMissionOrderTroopControllerVM(MissionOrderVM missionOrder, bool isDeployment, Action onTransferFinised) : base(missionOrder, isDeployment, onTransferFinised)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000EE98 File Offset: 0x0000D098
		protected override OrderTroopItemVM CreateTroopItemVM(Formation formation, Action<OrderTroopItemVM> onSelectFormation, Func<Formation, int> getFormationMorale)
		{
			return new NavalOrderTroopItemVM(formation, onSelectFormation, getFormationMorale);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000EEA4 File Offset: 0x0000D0A4
		public void OnClassesSet(List<MissionOrderVM.ClassConfiguration> classData)
		{
			if (classData == null)
			{
				return;
			}
			this._classData = classData;
			using (List<MissionOrderVM.ClassConfiguration>.Enumerator enumerator = classData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MissionOrderVM.ClassConfiguration classItem = enumerator.Current;
					NavalOrderTroopItemVM navalOrderTroopItemVM;
					if ((navalOrderTroopItemVM = (base.TroopList.FirstOrDefault((OrderTroopItemVM f) => f.Formation.Index == classItem.FormationIndex) as NavalOrderTroopItemVM)) != null)
					{
						navalOrderTroopItemVM.UpdateClassData(classItem.FormationClass);
					}
					NavalOrderTroopItemVM navalOrderTroopItemVM2;
					if ((navalOrderTroopItemVM2 = (base.TransferTargetList.FirstOrDefault((OrderTroopItemVM f) => f.Formation.Index == classItem.FormationIndex) as NavalOrderTroopItemVM)) != null)
					{
						navalOrderTroopItemVM2.UpdateClassData(classItem.FormationClass);
					}
				}
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000EF64 File Offset: 0x0000D164
		protected override void OnAfterNewTroopItemAdded()
		{
			base.OnAfterNewTroopItemAdded();
			this.OnClassesSet(this._classData);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000EF78 File Offset: 0x0000D178
		public override void SelectAllFormations(bool uiFeedback = true)
		{
			foreach (OrderSetVM orderSetVM in this.MissionOrder.OrderSets)
			{
				orderSetVM.ExecuteDeSelect();
			}
			if (base.TroopList.Count((OrderTroopItemVM x) => x.IsSelectable) == 1)
			{
				base.OnSelectFormation(base.TroopList.FirstOrDefault((OrderTroopItemVM x) => x.IsSelectable));
				return;
			}
			if (base.TroopList.Any((OrderTroopItemVM t) => t.IsSelectable))
			{
				base.OrderController.ClearSelectedFormations();
				if (Mission.Current.IsNavalBattle)
				{
					for (int i = 0; i < base.TroopList.Count; i++)
					{
						OrderTroopItemVM orderTroopItemVM = base.TroopList[i];
						if (!NavalDLCHelpers.IsPlayerCaptainOfFormationShip(orderTroopItemVM.Formation))
						{
							this.AddSelectedFormation(orderTroopItemVM);
						}
					}
				}
				else
				{
					base.OrderController.SelectAllFormations(uiFeedback);
				}
				if (uiFeedback && base.OrderController.SelectedFormations.Count > 0)
				{
					InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=xTv4tCbZ}Everybody!! Listen to me", null).ToString()));
				}
			}
			this.MissionOrder.SetActiveOrders();
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000F0EC File Offset: 0x0000D2EC
		public override void AddSelectedFormation(OrderTroopItemVM item)
		{
			if (!item.IsSelectable)
			{
				return;
			}
			if (Mission.Current.IsNavalBattle)
			{
				if (this.IsOnlyPlayerFormationSelected() && !NavalDLCHelpers.IsPlayerCaptainOfFormationShip(item.Formation))
				{
					base.SetSelectedFormation(item);
					return;
				}
				if (NavalDLCHelpers.IsPlayerCaptainOfFormationShip(item.Formation))
				{
					base.OrderController.ClearSelectedFormations();
				}
			}
			Formation formation = base.Team.GetFormation(item.InitialFormationClass);
			base.OrderController.SelectFormation(formation);
			this.MissionOrder.SetActiveOrders();
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000F16C File Offset: 0x0000D36C
		private bool IsOnlyPlayerFormationSelected()
		{
			int num = 0;
			for (int i = 0; i < base.TroopList.Count; i++)
			{
				if (base.TroopList[i].IsSelected)
				{
					num++;
					if (!NavalDLCHelpers.IsPlayerCaptainOfFormationShip(base.TroopList[i].Formation))
					{
						return false;
					}
				}
				if (num > 1)
				{
					return false;
				}
			}
			return num == 1;
		}

		// Token: 0x040000FA RID: 250
		private List<MissionOrderVM.ClassConfiguration> _classData;
	}
}
