using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.Order
{
	// Token: 0x020000E5 RID: 229
	public class OrderFormationClassVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000BE1 RID: 3041 RVA: 0x00020F37 File Offset: 0x0001F137
		public OrderFormationClassVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00020F48 File Offset: 0x0001F148
		private void UpdateVisual()
		{
			switch (this.FormationClassValue)
			{
			case 0:
				this.SetState("Infantry");
				return;
			case 1:
				this.SetState("Ranged");
				return;
			case 2:
				this.SetState("Cavalry");
				return;
			case 3:
				this.SetState("HorseArcher");
				return;
			default:
				this.SetState("Infantry");
				return;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00020FAF File Offset: 0x0001F1AF
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x00020FB7 File Offset: 0x0001F1B7
		[Editor(false)]
		public int FormationClassValue
		{
			get
			{
				return this._formationClassValue;
			}
			set
			{
				if (this._formationClassValue != value)
				{
					this._formationClassValue = value;
					base.OnPropertyChanged(value, "FormationClassValue");
					this.UpdateVisual();
				}
			}
		}

		// Token: 0x0400055D RID: 1373
		private int _formationClassValue = -1;
	}
}
