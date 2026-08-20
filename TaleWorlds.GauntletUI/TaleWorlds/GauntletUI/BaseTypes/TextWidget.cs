using System;
using TaleWorlds.GauntletUI.Layout;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.GauntletUI.BaseTypes
{
	// Token: 0x0200006C RID: 108
	public class TextWidget : ImageWidget
	{
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x0001FAFC File Offset: 0x0001DCFC
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x0001FB04 File Offset: 0x0001DD04
		public bool AutoHideIfEmpty
		{
			get
			{
				return this._autoHideIfEmpty;
			}
			set
			{
				if (value != this._autoHideIfEmpty)
				{
					this._autoHideIfEmpty = value;
					if (this._autoHideIfEmpty)
					{
						base.IsVisible = !string.IsNullOrEmpty(this.Text);
					}
				}
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x0001FB32 File Offset: 0x0001DD32
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x0001FB3F File Offset: 0x0001DD3F
		[Editor(false)]
		public string Text
		{
			get
			{
				return this._text.Value;
			}
			set
			{
				if (this._text.Value != value)
				{
					this.SetText(value);
				}
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x0001FB5C File Offset: 0x0001DD5C
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x0001FB80 File Offset: 0x0001DD80
		[Editor(false)]
		public int IntText
		{
			get
			{
				int result;
				if (int.TryParse(this._text.Value, out result))
				{
					return result;
				}
				return -1;
			}
			set
			{
				if (this._text.Value != value.ToString())
				{
					this.SetText(value.ToString());
				}
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0001FBA8 File Offset: 0x0001DDA8
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x0001FBD0 File Offset: 0x0001DDD0
		[Editor(false)]
		public float FloatText
		{
			get
			{
				float result;
				if (float.TryParse(this._text.Value, out result))
				{
					return result;
				}
				return -1f;
			}
			set
			{
				if (this._text.Value != value.ToString())
				{
					this.SetText(value.ToString());
				}
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0001FBF8 File Offset: 0x0001DDF8
		public TextWidget(UIContext context) : base(context)
		{
			FontFactory fontFactory = context.FontFactory;
			this._text = new Text((int)base.Size.X, (int)base.Size.Y, fontFactory.DefaultFont, new Func<int, Font>(fontFactory.GetUsableFontForCharacter));
			base.LayoutImp = new TextLayout(this._text);
			this._renderOffset = Vec2.Zero;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0001FC6C File Offset: 0x0001DE6C
		protected virtual void SetText(string value)
		{
			base.SetMeasureAndLayoutDirty();
			this._text.CurrentLanguage = base.Context.FontFactory.CurrentLanguage;
			this._text.Value = value;
			base.OnPropertyChanged(this.FloatText, "FloatText");
			base.OnPropertyChanged(this.IntText, "IntText");
			base.OnPropertyChanged<string>(this.Text, "Text");
			this.RefreshTextParameters();
			if (this.AutoHideIfEmpty)
			{
				base.IsVisible = !string.IsNullOrEmpty(this.Text);
			}
			this._renderOffset = Vec2.Zero;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001FD08 File Offset: 0x0001DF08
		protected void RefreshTextParameters()
		{
			float fontSize = (float)base.ReadOnlyBrush.FontSize * base._scaleToUse;
			this._text.HorizontalAlignment = base.ReadOnlyBrush.TextHorizontalAlignment;
			this._text.VerticalAlignment = base.ReadOnlyBrush.TextVerticalAlignment;
			this._text.FontSize = fontSize;
			this._text.CurrentLanguage = base.Context.FontFactory.CurrentLanguage;
			Font font;
			if (base.ReadOnlyBrush.Font != null)
			{
				font = base.ReadOnlyBrush.Font;
			}
			else
			{
				font = base.Context.FontFactory.DefaultFont;
			}
			this._text.Font = base.Context.FontFactory.GetMappedFontForLocalization(font.Name);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001FDCC File Offset: 0x0001DFCC
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			base.OnRender(twoDimensionContext, drawContext);
			this.RefreshTextParameters();
			TextMaterial textMaterial = base.BrushRenderer.CreateTextMaterial(drawContext);
			textMaterial.AlphaFactor *= base.Context.ContextAlpha;
			Rectangle2D areaRect = this.AreaRect;
			Brush brush = base.Brush;
			Style style = (brush != null) ? brush.GetStyleOrDefault(base.CurrentState) : null;
			areaRect.AddVisualOffset(style.XOffset, style.YOffset);
			areaRect.AddVisualOffset(this._renderOffset.X, this._renderOffset.Y);
			drawContext.Draw(this._text, textMaterial, base.ParentWidget.AreaRect, areaRect);
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x0001FE76 File Offset: 0x0001E076
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x0001FE7E File Offset: 0x0001E07E
		public bool CanBreakWords
		{
			get
			{
				return this._canBreakWords;
			}
			set
			{
				if (value != this._canBreakWords)
				{
					this._canBreakWords = value;
					this._text.CanBreakWords = value;
					base.OnPropertyChanged(value, "CanBreakWords");
				}
			}
		}

		// Token: 0x0400036F RID: 879
		protected readonly Text _text;

		// Token: 0x04000370 RID: 880
		private bool _autoHideIfEmpty;

		// Token: 0x04000371 RID: 881
		protected Vec2 _renderOffset;

		// Token: 0x04000372 RID: 882
		private bool _canBreakWords = true;
	}
}
