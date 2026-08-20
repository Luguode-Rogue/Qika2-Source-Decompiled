using System;
using TaleWorlds.Engine.Options;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x0200006C RID: 108
	public class ExposureOptionVM : ViewModel
	{
		// Token: 0x06000855 RID: 2133 RVA: 0x0001C5D9 File Offset: 0x0001A7D9
		public ExposureOptionVM(Action<bool> onClose = null)
		{
			this._onClose = onClose;
			this.InitialValue = 0f;
			this.Value = this.InitialValue;
			this.RefreshValues();
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0001C608 File Offset: 0x0001A808
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = Module.CurrentModule.GlobalTextManager.FindText("str_exposure_option_title", null).ToString();
			TextObject textObject = Module.CurrentModule.GlobalTextManager.FindText("str_exposure_option_explainer", null);
			textObject.SetTextVariable("newline", "\n");
			this.ExplanationText = textObject.ToString();
			this.CancelText = new TextObject("{=3CpNUnVl}Cancel", null).ToString();
			this.AcceptText = new TextObject("{=Y94H6XnK}Accept", null).ToString();
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0001C69A File Offset: 0x0001A89A
		public void ExecuteConfirm()
		{
			this.InitialValue = this.Value;
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.ExposureCompensation, this.Value);
			Action<bool> onClose = this._onClose;
			if (onClose != null)
			{
				onClose(true);
			}
			this.Visible = false;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0001C6CE File Offset: 0x0001A8CE
		public void ExecuteCancel()
		{
			this.Value = this.InitialValue;
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.ExposureCompensation, this.InitialValue);
			this.Visible = false;
			Action<bool> onClose = this._onClose;
			if (onClose == null)
			{
				return;
			}
			onClose(false);
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x0001C701 File Offset: 0x0001A901
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x0001C709 File Offset: 0x0001A909
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				if (value != this._titleText)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0001C72C File Offset: 0x0001A92C
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x0001C734 File Offset: 0x0001A934
		[DataSourceProperty]
		public string ExplanationText
		{
			get
			{
				return this._explanationText;
			}
			set
			{
				if (value != this._explanationText)
				{
					this._explanationText = value;
					base.OnPropertyChangedWithValue<string>(value, "ExplanationText");
				}
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x0001C757 File Offset: 0x0001A957
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x0001C75F File Offset: 0x0001A95F
		[DataSourceProperty]
		public string CancelText
		{
			get
			{
				return this._cancelText;
			}
			set
			{
				if (value != this._cancelText)
				{
					this._cancelText = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelText");
				}
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x0001C782 File Offset: 0x0001A982
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x0001C78A File Offset: 0x0001A98A
		[DataSourceProperty]
		public string AcceptText
		{
			get
			{
				return this._acceptText;
			}
			set
			{
				if (value != this._acceptText)
				{
					this._acceptText = value;
					base.OnPropertyChangedWithValue<string>(value, "AcceptText");
				}
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x0001C7AD File Offset: 0x0001A9AD
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x0001C7B5 File Offset: 0x0001A9B5
		public float Value
		{
			get
			{
				return this._value;
			}
			set
			{
				if (this._value != value)
				{
					this._value = value;
					base.OnPropertyChangedWithValue(value, "Value");
					NativeOptions.SetConfig(NativeOptions.NativeOptionsType.ExposureCompensation, this.Value);
				}
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0001C7E0 File Offset: 0x0001A9E0
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x0001C7E8 File Offset: 0x0001A9E8
		public float InitialValue
		{
			get
			{
				return this._initialValue;
			}
			set
			{
				if (this._initialValue != value)
				{
					this._initialValue = value;
					base.OnPropertyChangedWithValue(value, "InitialValue");
				}
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0001C806 File Offset: 0x0001AA06
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x0001C80E File Offset: 0x0001AA0E
		public bool Visible
		{
			get
			{
				return this._visible;
			}
			set
			{
				if (this._visible != value)
				{
					this._visible = value;
					base.OnPropertyChangedWithValue(value, "Visible");
					if (value)
					{
						this.Value = NativeOptions.GetConfig(NativeOptions.NativeOptionsType.ExposureCompensation);
					}
				}
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0001C83D File Offset: 0x0001AA3D
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0001C84C File Offset: 0x0001AA4C
		public void SetConfirmInputKey(HotKey hotkey)
		{
			this.ConfirmInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0001C85B File Offset: 0x0001AA5B
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x0001C863 File Offset: 0x0001AA63
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0001C881 File Offset: 0x0001AA81
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x0001C889 File Offset: 0x0001AA89
		[DataSourceProperty]
		public InputKeyItemVM ConfirmInputKey
		{
			get
			{
				return this._confirmInputKey;
			}
			set
			{
				if (value != this._confirmInputKey)
				{
					this._confirmInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ConfirmInputKey");
				}
			}
		}

		// Token: 0x040003C1 RID: 961
		private readonly Action<bool> _onClose;

		// Token: 0x040003C2 RID: 962
		private string _titleText;

		// Token: 0x040003C3 RID: 963
		private string _explanationText;

		// Token: 0x040003C4 RID: 964
		private string _cancelText;

		// Token: 0x040003C5 RID: 965
		private string _acceptText;

		// Token: 0x040003C6 RID: 966
		private float _initialValue;

		// Token: 0x040003C7 RID: 967
		private float _value;

		// Token: 0x040003C8 RID: 968
		private bool _visible;

		// Token: 0x040003C9 RID: 969
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x040003CA RID: 970
		private InputKeyItemVM _confirmInputKey;
	}
}
