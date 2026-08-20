using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Clan
{
	// Token: 0x02000174 RID: 372
	public class ClanFinanceTextWidget : TextWidget
	{
		// Token: 0x06001382 RID: 4994 RVA: 0x000351FA File Offset: 0x000333FA
		public ClanFinanceTextWidget(UIContext context) : base(context)
		{
			base.intPropertyChanged += this.IntText_PropertyChanged;
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x00035215 File Offset: 0x00033415
		private void IntText_PropertyChanged(PropertyOwnerObject widget, string propertyName, int propertyValue)
		{
			if (this.NegativeMarkWidget != null && propertyName == "IntText")
			{
				this.NegativeMarkWidget.IsVisible = (propertyValue < 0);
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x0003523C File Offset: 0x0003343C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.Text != null && base.Text != string.Empty)
			{
				base.Text = MathF.Abs(base.IntText).ToString();
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x00035283 File Offset: 0x00033483
		// (set) Token: 0x06001386 RID: 4998 RVA: 0x0003528B File Offset: 0x0003348B
		[Editor(false)]
		public TextWidget NegativeMarkWidget
		{
			get
			{
				return this._negativeMarkWidget;
			}
			set
			{
				if (this._negativeMarkWidget != value)
				{
					this._negativeMarkWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NegativeMarkWidget");
				}
			}
		}

		// Token: 0x040008D7 RID: 2263
		private TextWidget _negativeMarkWidget;
	}
}
