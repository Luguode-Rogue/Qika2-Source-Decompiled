using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Kingdom
{
	// Token: 0x02000132 RID: 306
	public class KingdomClanTypeVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000FFC RID: 4092 RVA: 0x0002C25A File Offset: 0x0002A45A
		public KingdomClanTypeVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0002C26C File Offset: 0x0002A46C
		private void UpdateTypeVisual()
		{
			if (this.Type == 0)
			{
				this.SetState("Normal");
				return;
			}
			if (this.Type == 1)
			{
				this.SetState("Leader");
				return;
			}
			if (this.Type == 2)
			{
				this.SetState("Mercenary");
				return;
			}
			Debug.FailedAssert("This clan type is not defined in widget", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Kingdom\\KingdomClanTypeVisualBrushWidget.cs", "UpdateTypeVisual", 37);
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x0002C2CD File Offset: 0x0002A4CD
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x0002C2D5 File Offset: 0x0002A4D5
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
					this.UpdateTypeVisual();
				}
			}
		}

		// Token: 0x04000741 RID: 1857
		private int _type = -1;
	}
}
