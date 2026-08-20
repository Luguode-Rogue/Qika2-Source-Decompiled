using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x02000021 RID: 33
	public class GamepadCursorMarkerWidget : BrushWidget
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x00006BB6 File Offset: 0x00004DB6
		public GamepadCursorMarkerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00006BBF File Offset: 0x00004DBF
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00006BC7 File Offset: 0x00004DC7
		public bool FlipVisual
		{
			get
			{
				return this._flipVisual;
			}
			set
			{
				if (value != this._flipVisual)
				{
					this._flipVisual = value;
					base.Brush.DefaultLayer.HorizontalFlip = value;
				}
			}
		}

		// Token: 0x040000C8 RID: 200
		private bool _flipVisual;
	}
}
