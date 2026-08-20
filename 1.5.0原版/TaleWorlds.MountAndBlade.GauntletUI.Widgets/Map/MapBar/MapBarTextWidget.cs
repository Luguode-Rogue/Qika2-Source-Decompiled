using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapBar
{
	// Token: 0x0200012A RID: 298
	public class MapBarTextWidget : TextWidget
	{
		// Token: 0x06000FA6 RID: 4006 RVA: 0x0002B4C8 File Offset: 0x000296C8
		public MapBarTextWidget(UIContext context) : base(context)
		{
			base.intPropertyChanged += this.TextPropertyChanged;
			base.OverrideDefaultStateSwitchingEnabled = true;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0002B4F4 File Offset: 0x000296F4
		private void TextPropertyChanged(PropertyOwnerObject widget, string propertyName, int propertyValue)
		{
			if (propertyName == "IntText")
			{
				if (this._prevValue != -99)
				{
					if (propertyValue - this._prevValue > 0)
					{
						if (base.CurrentState == "Positive")
						{
							base.BrushRenderer.RestartAnimation();
						}
						else
						{
							this.SetState("Positive");
						}
					}
					else if (propertyValue - this._prevValue < 0)
					{
						if (base.CurrentState == "Negative")
						{
							base.BrushRenderer.RestartAnimation();
						}
						else
						{
							this.SetState("Negative");
						}
					}
				}
				this._prevValue = propertyValue;
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0002B590 File Offset: 0x00029790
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

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x0002B600 File Offset: 0x00029800
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x0002B608 File Offset: 0x00029808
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

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x0002B62C File Offset: 0x0002982C
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x0002B634 File Offset: 0x00029834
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

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0002B65D File Offset: 0x0002985D
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x0002B665 File Offset: 0x00029865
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

		// Token: 0x0400071B RID: 1819
		private int _prevValue = -99;

		// Token: 0x0400071C RID: 1820
		private bool _isWarning;

		// Token: 0x0400071D RID: 1821
		private Color _normalColor;

		// Token: 0x0400071E RID: 1822
		private Color _warningColor;
	}
}
