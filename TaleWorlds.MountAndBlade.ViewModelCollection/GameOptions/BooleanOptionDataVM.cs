using System;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x0200006A RID: 106
	public class BooleanOptionDataVM : GenericOptionDataVM
	{
		// Token: 0x0600082B RID: 2091 RVA: 0x0001C024 File Offset: 0x0001A224
		public BooleanOptionDataVM(OptionsVM optionsVM, IBooleanOptionData option, TextObject name, TextObject description) : base(optionsVM, option, name, description, OptionsVM.OptionsDataType.BooleanOption)
		{
			this._booleanOptionData = option;
			this._initialValue = option.GetValue(false).Equals(1f);
			this.OptionValueAsBoolean = this._initialValue;
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x0001C06A File Offset: 0x0001A26A
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x0001C072 File Offset: 0x0001A272
		[DataSourceProperty]
		public bool OptionValueAsBoolean
		{
			get
			{
				return this._optionValue;
			}
			set
			{
				if (value != this._optionValue)
				{
					this._optionValue = value;
					base.OnPropertyChangedWithValue(value, "OptionValueAsBoolean");
					this.UpdateValue();
				}
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0001C098 File Offset: 0x0001A298
		public override void UpdateValue()
		{
			this.Option.SetValue((float)(this.OptionValueAsBoolean ? 1 : 0));
			this.Option.Commit();
			this._optionsVM.SetConfig(this.Option, (float)(this.OptionValueAsBoolean ? 1 : 0));
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0001C0E6 File Offset: 0x0001A2E6
		public override void Cancel()
		{
			this.OptionValueAsBoolean = this._initialValue;
			this.UpdateValue();
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0001C0FA File Offset: 0x0001A2FA
		public override void SetValue(float value)
		{
			this.OptionValueAsBoolean = ((int)value == 1);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0001C107 File Offset: 0x0001A307
		public override void ResetData()
		{
			this.OptionValueAsBoolean = ((int)this.Option.GetDefaultValue() == 1);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0001C11E File Offset: 0x0001A31E
		public override bool IsChanged()
		{
			return this._initialValue != this.OptionValueAsBoolean;
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001C131 File Offset: 0x0001A331
		public override void ApplyValue()
		{
			if (this._initialValue != this.OptionValueAsBoolean)
			{
				this._initialValue = this.OptionValueAsBoolean;
			}
		}

		// Token: 0x040003B0 RID: 944
		private bool _initialValue;

		// Token: 0x040003B1 RID: 945
		private readonly IBooleanOptionData _booleanOptionData;

		// Token: 0x040003B2 RID: 946
		private bool _optionValue;
	}
}
