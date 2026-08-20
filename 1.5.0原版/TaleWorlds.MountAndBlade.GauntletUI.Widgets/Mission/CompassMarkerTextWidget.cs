using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000D9 RID: 217
	public class CompassMarkerTextWidget : TextWidget
	{
		// Token: 0x06000B12 RID: 2834 RVA: 0x0001F285 File Offset: 0x0001D485
		public CompassMarkerTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0001F28E File Offset: 0x0001D48E
		private void UpdateBrush()
		{
			if (this.PrimaryBrush != null && this.SecondaryBrush != null)
			{
				base.Brush = (this.IsPrimary ? this.PrimaryBrush : this.SecondaryBrush);
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x0001F2BC File Offset: 0x0001D4BC
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x0001F2C4 File Offset: 0x0001D4C4
		public bool IsPrimary
		{
			get
			{
				return this._isPrimary;
			}
			set
			{
				if (this._isPrimary != value)
				{
					this._isPrimary = value;
					base.OnPropertyChanged(value, "IsPrimary");
					this.UpdateBrush();
				}
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x0001F2E8 File Offset: 0x0001D4E8
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x0001F2F0 File Offset: 0x0001D4F0
		public float Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (Math.Abs(this._position - value) > 1E-45f)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x0001F319 File Offset: 0x0001D519
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x0001F321 File Offset: 0x0001D521
		public Brush PrimaryBrush
		{
			get
			{
				return this._primaryBrush;
			}
			set
			{
				if (this._primaryBrush != value)
				{
					this._primaryBrush = value;
					base.OnPropertyChanged<Brush>(value, "PrimaryBrush");
					this.UpdateBrush();
				}
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x0001F345 File Offset: 0x0001D545
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x0001F34D File Offset: 0x0001D54D
		public Brush SecondaryBrush
		{
			get
			{
				return this._secondaryBrush;
			}
			set
			{
				if (this._secondaryBrush != value)
				{
					this._secondaryBrush = value;
					base.OnPropertyChanged<Brush>(value, "SecondaryBrush");
					this.UpdateBrush();
				}
			}
		}

		// Token: 0x04000504 RID: 1284
		private bool _isPrimary;

		// Token: 0x04000505 RID: 1285
		private float _position;

		// Token: 0x04000506 RID: 1286
		private Brush _primaryBrush;

		// Token: 0x04000507 RID: 1287
		private Brush _secondaryBrush;
	}
}
