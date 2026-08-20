using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x0200006D RID: 109
	public abstract class GenericOptionDataVM : ViewModel
	{
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0001C8A7 File Offset: 0x0001AAA7
		public bool IsNative
		{
			get
			{
				return this.Option.IsNative();
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x0001C8B4 File Offset: 0x0001AAB4
		public bool IsAction
		{
			get
			{
				return this.Option.IsAction();
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0001C8C4 File Offset: 0x0001AAC4
		protected GenericOptionDataVM(OptionsVM optionsVM, IOptionData option, TextObject name, TextObject description, OptionsVM.OptionsDataType typeID)
		{
			this._nameObj = name;
			this._descriptionObj = description;
			this._optionsVM = optionsVM;
			this.Option = option;
			this.OptionTypeID = (int)typeID;
			this.Hint = new HintViewModel();
			this.RefreshValues();
			this.UpdateEnableState();
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0001C921 File Offset: 0x0001AB21
		public virtual void UpdateData(bool initUpdate)
		{
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0001C923 File Offset: 0x0001AB23
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameObj.ToString();
			this.Description = this._descriptionObj.ToString();
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0001C94D File Offset: 0x0001AB4D
		public object GetOptionType()
		{
			return this.Option.GetOptionType();
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0001C95A File Offset: 0x0001AB5A
		public IOptionData GetOptionData()
		{
			return this.Option;
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x0001C962 File Offset: 0x0001AB62
		public void ResetToDefault()
		{
			this.SetValue(this.Option.GetDefaultValue());
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0001C978 File Offset: 0x0001AB78
		public void UpdateEnableState()
		{
			ValueTuple<string, bool> isDisabledAndReasonID = this.Option.GetIsDisabledAndReasonID();
			if (!string.IsNullOrEmpty(isDisabledAndReasonID.Item1))
			{
				this.Hint.HintText = Module.CurrentModule.GlobalTextManager.FindText(isDisabledAndReasonID.Item1, null);
			}
			else
			{
				this.Hint.HintText = TextObject.GetEmpty();
			}
			this.IsEnabled = !isDisabledAndReasonID.Item2;
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x0001C9E8 File Offset: 0x0001ABE8
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x0001CA0B File Offset: 0x0001AC0B
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x0001CA13 File Offset: 0x0001AC13
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x0001CA36 File Offset: 0x0001AC36
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x0001CA3E File Offset: 0x0001AC3E
		[DataSourceProperty]
		public string[] ImageIDs
		{
			get
			{
				return this._imageIDs;
			}
			set
			{
				if (value != this._imageIDs)
				{
					this._imageIDs = value;
					base.OnPropertyChangedWithValue<string[]>(value, "ImageIDs");
				}
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x0001CA5C File Offset: 0x0001AC5C
		// (set) Token: 0x0600087D RID: 2173 RVA: 0x0001CA64 File Offset: 0x0001AC64
		[DataSourceProperty]
		public int OptionTypeID
		{
			get
			{
				return this._optionTypeId;
			}
			set
			{
				if (value != this._optionTypeId)
				{
					this._optionTypeId = value;
					base.OnPropertyChangedWithValue(value, "OptionTypeID");
				}
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x0001CA82 File Offset: 0x0001AC82
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x0001CA8A File Offset: 0x0001AC8A
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x0001CAA8 File Offset: 0x0001ACA8
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x0001CAB0 File Offset: 0x0001ACB0
		[DataSourceProperty]
		public HintViewModel Hint
		{
			get
			{
				return this._hint;
			}
			set
			{
				if (value != this._hint)
				{
					this._hint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "Hint");
				}
			}
		}

		// Token: 0x06000882 RID: 2178
		public abstract void UpdateValue();

		// Token: 0x06000883 RID: 2179
		public abstract void Cancel();

		// Token: 0x06000884 RID: 2180
		public abstract bool IsChanged();

		// Token: 0x06000885 RID: 2181
		public abstract void SetValue(float value);

		// Token: 0x06000886 RID: 2182
		public abstract void ResetData();

		// Token: 0x06000887 RID: 2183
		public abstract void ApplyValue();

		// Token: 0x040003CB RID: 971
		private TextObject _nameObj;

		// Token: 0x040003CC RID: 972
		private TextObject _descriptionObj;

		// Token: 0x040003CD RID: 973
		protected OptionsVM _optionsVM;

		// Token: 0x040003CE RID: 974
		protected IOptionData Option;

		// Token: 0x040003CF RID: 975
		private string _description;

		// Token: 0x040003D0 RID: 976
		private string _name;

		// Token: 0x040003D1 RID: 977
		private int _optionTypeId = -1;

		// Token: 0x040003D2 RID: 978
		private string[] _imageIDs;

		// Token: 0x040003D3 RID: 979
		private bool _isEnabled = true;

		// Token: 0x040003D4 RID: 980
		private HintViewModel _hint;
	}
}
