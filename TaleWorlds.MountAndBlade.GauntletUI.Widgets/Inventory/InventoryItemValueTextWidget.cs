using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x02000141 RID: 321
	public class InventoryItemValueTextWidget : TextWidget
	{
		// Token: 0x060010DD RID: 4317 RVA: 0x0002E611 File Offset: 0x0002C811
		public InventoryItemValueTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0002E61C File Offset: 0x0002C81C
		private void HandleVisuals()
		{
			if (!this._firstHandled)
			{
				this.RegisterBrushStatesOfWidget();
				this._firstHandled = true;
			}
			switch (this.ProfitType)
			{
			case -2:
				this.SetState("VeryBad");
				return;
			case -1:
				this.SetState("Bad");
				return;
			case 0:
				this.SetState("Default");
				return;
			case 1:
				this.SetState("Good");
				return;
			case 2:
				this.SetState("VeryGood");
				return;
			default:
				return;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x0002E69E File Offset: 0x0002C89E
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x0002E6A6 File Offset: 0x0002C8A6
		[Editor(false)]
		public int ProfitType
		{
			get
			{
				return this._profitType;
			}
			set
			{
				if (this._profitType != value)
				{
					this._profitType = value;
					base.OnPropertyChanged(value, "ProfitType");
					this.HandleVisuals();
				}
			}
		}

		// Token: 0x04000799 RID: 1945
		private bool _firstHandled;

		// Token: 0x0400079A RID: 1946
		private int _profitType;
	}
}
