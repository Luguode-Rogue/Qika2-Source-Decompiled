using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Credits
{
	// Token: 0x02000160 RID: 352
	public class CreditsTextWidget : RichTextWidget
	{
		// Token: 0x060012A6 RID: 4774 RVA: 0x0003365A File Offset: 0x0003185A
		public CreditsTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00033664 File Offset: 0x00031864
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.overrideFont != null)
			{
				this._richText.StyleFontContainer.ClearFonts();
				foreach (Style style in base.ReadOnlyBrush.Styles)
				{
					this._richText.StyleFontContainer.Add(style.Name, this.overrideFont, (float)style.FontSize * base._scaleToUse);
				}
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00033700 File Offset: 0x00031900
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x00033708 File Offset: 0x00031908
		[Editor(false)]
		public string OverrideFont
		{
			get
			{
				return this._overrideFont;
			}
			set
			{
				if (this._overrideFont != value)
				{
					this._overrideFont = value;
					base.OnPropertyChanged<string>(value, "OverrideFont");
					this.overrideFont = base.Context.FontFactory.GetFont(this.OverrideFont);
				}
			}
		}

		// Token: 0x04000876 RID: 2166
		private Font overrideFont;

		// Token: 0x04000877 RID: 2167
		private string _overrideFont;
	}
}
