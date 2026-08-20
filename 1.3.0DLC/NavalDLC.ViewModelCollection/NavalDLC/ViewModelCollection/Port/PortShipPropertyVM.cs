using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x0200000B RID: 11
	public class PortShipPropertyVM : ViewModel
	{
		// Token: 0x0600003A RID: 58 RVA: 0x0000573C File Offset: 0x0000393C
		public PortShipPropertyVM(TextObject title, TextObject value)
		{
			this._titleText = title;
			this._valueText = value;
			this.RefreshValues();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00005758 File Offset: 0x00003958
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Text = this.CreateLabeledValueText(this._titleText, this._valueText).ToString();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000577D File Offset: 0x0000397D
		private TextObject CreateLabeledValueText(TextObject label, TextObject value)
		{
			TextObject textObject = new TextObject("{=!}<span style=\"Label\">{LABEL}</span>: {VALUE}", null);
			textObject.SetTextVariable("LABEL", label);
			textObject.SetTextVariable("VALUE", value);
			return textObject;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000057A4 File Offset: 0x000039A4
		// (set) Token: 0x0600003E RID: 62 RVA: 0x000057AC File Offset: 0x000039AC
		[DataSourceProperty]
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				if (value != this._text)
				{
					this._text = value;
					base.OnPropertyChangedWithValue<string>(value, "Text");
				}
			}
		}

		// Token: 0x04000011 RID: 17
		private readonly TextObject _titleText;

		// Token: 0x04000012 RID: 18
		private readonly TextObject _valueText;

		// Token: 0x04000013 RID: 19
		private string _text;
	}
}
