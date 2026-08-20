using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Party
{
	// Token: 0x0200006A RID: 106
	public class PartyTroopManagementItemButtonWidget : ButtonWidget
	{
		// Token: 0x060005CB RID: 1483 RVA: 0x00011571 File Offset: 0x0000F771
		public PartyTroopManagementItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001157C File Offset: 0x0000F77C
		public Widget GetActionButtonAtIndex(int index)
		{
			if (this.ActionButtonsContainer != null)
			{
				int num = 0;
				List<Widget> allChildrenRecursive = this.ActionButtonsContainer.GetAllChildrenRecursive(null);
				for (int i = 0; i < allChildrenRecursive.Count; i++)
				{
					if (allChildrenRecursive[i].Id == "ActionButton")
					{
						if (num == index)
						{
							return allChildrenRecursive[i];
						}
						num++;
					}
				}
			}
			return null;
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x000115DA File Offset: 0x0000F7DA
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x000115E2 File Offset: 0x0000F7E2
		public Widget ActionButtonsContainer
		{
			get
			{
				return this._actionButtonsContainer;
			}
			set
			{
				if (value != this._actionButtonsContainer)
				{
					this._actionButtonsContainer = value;
					base.OnPropertyChanged<Widget>(value, "ActionButtonsContainer");
				}
			}
		}

		// Token: 0x0400027B RID: 635
		private Widget _actionButtonsContainer;
	}
}
