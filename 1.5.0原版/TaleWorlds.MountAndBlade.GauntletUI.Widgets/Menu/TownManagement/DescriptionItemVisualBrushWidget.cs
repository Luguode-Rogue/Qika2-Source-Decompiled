using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement
{
	// Token: 0x02000107 RID: 263
	public class DescriptionItemVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000E04 RID: 3588 RVA: 0x0002683E File Offset: 0x00024A3E
		public DescriptionItemVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0002684E File Offset: 0x00024A4E
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._determinedVisual)
			{
				this.RegisterBrushStatesOfWidget();
				this.UpdateVisual(this.Type);
				this._determinedVisual = true;
			}
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x00026878 File Offset: 0x00024A78
		private void UpdateVisual(int type)
		{
			switch (type)
			{
			case 0:
				this.SetState("Gold");
				return;
			case 1:
				this.SetState("Production");
				return;
			case 2:
				this.SetState("Militia");
				return;
			case 3:
				this.SetState("Prosperity");
				return;
			case 4:
				this.SetState("Food");
				return;
			case 5:
				this.SetState("Loyalty");
				return;
			case 6:
				this.SetState("Security");
				return;
			case 7:
				this.SetState("Garrison");
				return;
			default:
				return;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0002690B File Offset: 0x00024B0B
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x00026913 File Offset: 0x00024B13
		[Editor(false)]
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (this._type != value)
				{
					this._type = value;
					base.OnPropertyChanged(value, "Type");
				}
			}
		}

		// Token: 0x0400065A RID: 1626
		private bool _determinedVisual;

		// Token: 0x0400065B RID: 1627
		private int _type = -1;
	}
}
