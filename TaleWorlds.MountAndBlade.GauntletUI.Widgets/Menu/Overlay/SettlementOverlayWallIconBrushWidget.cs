using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.Overlay
{
	// Token: 0x02000114 RID: 276
	public class SettlementOverlayWallIconBrushWidget : BrushWidget
	{
		// Token: 0x06000ECD RID: 3789 RVA: 0x00028DC7 File Offset: 0x00026FC7
		public SettlementOverlayWallIconBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00028DD0 File Offset: 0x00026FD0
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.SetState(this.WallsLevel.ToString());
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00028DF8 File Offset: 0x00026FF8
		// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x00028E00 File Offset: 0x00027000
		[Editor(false)]
		public int WallsLevel
		{
			get
			{
				return this._wallsLevel;
			}
			set
			{
				if (this._wallsLevel != value)
				{
					this._wallsLevel = value;
					base.OnPropertyChanged(value, "WallsLevel");
				}
			}
		}

		// Token: 0x040006BC RID: 1724
		private int _wallsLevel;
	}
}
