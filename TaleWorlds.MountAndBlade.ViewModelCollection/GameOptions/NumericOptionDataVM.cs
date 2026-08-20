using System;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x02000071 RID: 113
	public class NumericOptionDataVM : GenericOptionDataVM
	{
		// Token: 0x060008C5 RID: 2245 RVA: 0x0001D3B0 File Offset: 0x0001B5B0
		public NumericOptionDataVM(OptionsVM optionsVM, INumericOptionData option, TextObject name, TextObject description) : base(optionsVM, option, name, description, OptionsVM.OptionsDataType.NumericOption)
		{
			this._numericOptionData = option;
			this._initialValue = this._numericOptionData.GetValue(false);
			this.Min = this._numericOptionData.GetMinValue();
			this.Max = this._numericOptionData.GetMaxValue();
			this.IsDiscrete = this._numericOptionData.GetIsDiscrete();
			this.DiscreteIncrementInterval = this._numericOptionData.GetDiscreteIncrementInterval();
			this.UpdateContinuously = this._numericOptionData.GetShouldUpdateContinuously();
			this.OptionValue = this._initialValue;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0001D444 File Offset: 0x0001B644
		private string GetValueAsString()
		{
			string result = this.IsDiscrete ? ((int)this._optionValue).ToString() : this._optionValue.ToString("F");
			if (this._numericOptionData.IsNative() || this._numericOptionData.IsAction())
			{
				return result;
			}
			ManagedOptions.ManagedOptionsType managedOptionsType = (ManagedOptions.ManagedOptionsType)this._numericOptionData.GetOptionType();
			if (managedOptionsType != ManagedOptions.ManagedOptionsType.AutoSaveInterval)
			{
				return result;
			}
			if ((int)this.Min < (int)this._optionValue)
			{
				return result;
			}
			return new TextObject("{=1JlzQIXE}Disabled", null).ToString();
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0001D4D1 File Offset: 0x0001B6D1
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x0001D4D9 File Offset: 0x0001B6D9
		[DataSourceProperty]
		public int DiscreteIncrementInterval
		{
			get
			{
				return this._discreteIncrementInterval;
			}
			set
			{
				if (value != this._discreteIncrementInterval)
				{
					this._discreteIncrementInterval = value;
					base.OnPropertyChangedWithValue(value, "DiscreteIncrementInterval");
				}
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0001D4F7 File Offset: 0x0001B6F7
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x0001D4FF File Offset: 0x0001B6FF
		[DataSourceProperty]
		public float Min
		{
			get
			{
				return this._min;
			}
			set
			{
				if (value != this._min)
				{
					this._min = value;
					base.OnPropertyChangedWithValue(value, "Min");
				}
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x0001D51D File Offset: 0x0001B71D
		// (set) Token: 0x060008CC RID: 2252 RVA: 0x0001D525 File Offset: 0x0001B725
		[DataSourceProperty]
		public float Max
		{
			get
			{
				return this._max;
			}
			set
			{
				if (value != this._max)
				{
					this._max = value;
					base.OnPropertyChangedWithValue(value, "Max");
				}
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x0001D543 File Offset: 0x0001B743
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x0001D54B File Offset: 0x0001B74B
		[DataSourceProperty]
		public float OptionValue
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
					base.OnPropertyChangedWithValue(value, "OptionValue");
					base.OnPropertyChanged("OptionValueAsString");
					this.UpdateValue();
				}
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0001D57A File Offset: 0x0001B77A
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0001D582 File Offset: 0x0001B782
		[DataSourceProperty]
		public bool IsDiscrete
		{
			get
			{
				return this._isDiscrete;
			}
			set
			{
				if (value != this._isDiscrete)
				{
					this._isDiscrete = value;
					base.OnPropertyChangedWithValue(value, "IsDiscrete");
				}
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0001D5A0 File Offset: 0x0001B7A0
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x0001D5A8 File Offset: 0x0001B7A8
		[DataSourceProperty]
		public bool UpdateContinuously
		{
			get
			{
				return this._updateContinuously;
			}
			set
			{
				if (value != this._updateContinuously)
				{
					this._updateContinuously = value;
					base.OnPropertyChangedWithValue(value, "UpdateContinuously");
				}
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0001D5C6 File Offset: 0x0001B7C6
		[DataSourceProperty]
		public string OptionValueAsString
		{
			get
			{
				return this.GetValueAsString();
			}
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0001D5CE File Offset: 0x0001B7CE
		public override void UpdateValue()
		{
			this.Option.SetValue(this.OptionValue);
			this.Option.Commit();
			this._optionsVM.SetConfig(this.Option, this.OptionValue);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0001D603 File Offset: 0x0001B803
		public override void Cancel()
		{
			this.OptionValue = this._initialValue;
			this.UpdateValue();
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0001D617 File Offset: 0x0001B817
		public override void SetValue(float value)
		{
			this.OptionValue = value;
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0001D620 File Offset: 0x0001B820
		public override void ResetData()
		{
			this.OptionValue = this.Option.GetDefaultValue();
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0001D633 File Offset: 0x0001B833
		public override bool IsChanged()
		{
			return this._initialValue != this.OptionValue;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0001D646 File Offset: 0x0001B846
		public override void ApplyValue()
		{
			if (this._initialValue != this.OptionValue)
			{
				this._initialValue = this.OptionValue;
			}
		}

		// Token: 0x040003EF RID: 1007
		private float _initialValue;

		// Token: 0x040003F0 RID: 1008
		private INumericOptionData _numericOptionData;

		// Token: 0x040003F1 RID: 1009
		private int _discreteIncrementInterval;

		// Token: 0x040003F2 RID: 1010
		private float _min;

		// Token: 0x040003F3 RID: 1011
		private float _max;

		// Token: 0x040003F4 RID: 1012
		private float _optionValue;

		// Token: 0x040003F5 RID: 1013
		private bool _isDiscrete;

		// Token: 0x040003F6 RID: 1014
		private bool _updateContinuously;
	}
}
