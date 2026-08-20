using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapBar
{
	// Token: 0x02000128 RID: 296
	public class MapBarCustomValueTextWidget : TextWidget
	{
		// Token: 0x06000F91 RID: 3985 RVA: 0x0002B225 File Offset: 0x00029425
		public MapBarCustomValueTextWidget(UIContext context) : base(context)
		{
			base.OverrideDefaultStateSwitchingEnabled = true;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0002B238 File Offset: 0x00029438
		private void RefreshTextAnimation(int valueDifference)
		{
			if (valueDifference <= 0)
			{
				if (valueDifference < 0)
				{
					if (base.CurrentState == "Negative")
					{
						base.BrushRenderer.RestartAnimation();
						return;
					}
					this.SetState("Negative");
				}
				return;
			}
			if (base.CurrentState == "Positive")
			{
				base.BrushRenderer.RestartAnimation();
				return;
			}
			this.SetState("Positive");
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0002B2A0 File Offset: 0x000294A0
		private void RefreshFontColor()
		{
			Color fontColor;
			if (this.IsWarning)
			{
				fontColor = this.WarningColor;
			}
			else
			{
				fontColor = this.NormalColor;
			}
			foreach (Style style in base.Brush.Styles)
			{
				style.FontColor = fontColor;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x0002B310 File Offset: 0x00029510
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x0002B318 File Offset: 0x00029518
		[Editor(false)]
		public int ValueAsInt
		{
			get
			{
				return this._valueAsInt;
			}
			set
			{
				if (value != this._valueAsInt)
				{
					this.RefreshTextAnimation(value - this._valueAsInt);
					this._valueAsInt = value;
					base.OnPropertyChanged(value, "ValueAsInt");
				}
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x0002B344 File Offset: 0x00029544
		// (set) Token: 0x06000F97 RID: 3991 RVA: 0x0002B34C File Offset: 0x0002954C
		[Editor(false)]
		public bool IsWarning
		{
			get
			{
				return this._isWarning;
			}
			set
			{
				if (value != this._isWarning)
				{
					this._isWarning = value;
					base.OnPropertyChanged(value, "IsWarning");
					this.RefreshFontColor();
				}
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x0002B370 File Offset: 0x00029570
		// (set) Token: 0x06000F99 RID: 3993 RVA: 0x0002B378 File Offset: 0x00029578
		[Editor(false)]
		public Color NormalColor
		{
			get
			{
				return this._normalColor;
			}
			set
			{
				if (value != this._normalColor)
				{
					this._normalColor = value;
					base.OnPropertyChanged(value, "NormalColor");
					this.RefreshFontColor();
				}
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x0002B3A1 File Offset: 0x000295A1
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x0002B3A9 File Offset: 0x000295A9
		[Editor(false)]
		public Color WarningColor
		{
			get
			{
				return this._warningColor;
			}
			set
			{
				if (value != this._warningColor)
				{
					this._warningColor = value;
					base.OnPropertyChanged(value, "WarningColor");
					this.RefreshFontColor();
				}
			}
		}

		// Token: 0x04000712 RID: 1810
		private bool _isWarning;

		// Token: 0x04000713 RID: 1811
		private Color _normalColor;

		// Token: 0x04000714 RID: 1812
		private Color _warningColor;

		// Token: 0x04000715 RID: 1813
		private int _valueAsInt;
	}
}
