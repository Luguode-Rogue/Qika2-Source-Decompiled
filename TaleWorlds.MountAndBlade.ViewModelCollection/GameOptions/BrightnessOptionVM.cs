using System;
using TaleWorlds.Engine.Options;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x0200006B RID: 107
	public class BrightnessOptionVM : ViewModel
	{
		// Token: 0x06000834 RID: 2100 RVA: 0x0001C14D File Offset: 0x0001A34D
		public BrightnessOptionVM(Action<bool> onClose = null)
		{
			this._onClose = onClose;
			this.RefreshOptionValues();
			this.RefreshValues();
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0001C168 File Offset: 0x0001A368
		private void RefreshOptionValues()
		{
			this.InitialValue = 50;
			this.InitialValue1 = NativeOptions.GetConfig(NativeOptions.NativeOptionsType.BrightnessMax);
			this.InitialValue2 = NativeOptions.GetConfig(NativeOptions.NativeOptionsType.BrightnessMin);
			if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.BrightnessCalibrated) < 2f)
			{
				this.Value1 = 0;
				this.Value2 = 0;
				return;
			}
			this.Value1 = MathF.Round((this.InitialValue1 - 1f) / 0.003f) - 2;
			this.Value2 = MathF.Round(this.InitialValue2 / 0.003f) + 2;
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0001C1EC File Offset: 0x0001A3EC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = Module.CurrentModule.GlobalTextManager.FindText("str_brightness_option_title", null).ToString();
			TextObject textObject = Module.CurrentModule.GlobalTextManager.FindText("str_brightness_option_explainer", null);
			textObject.SetTextVariable("newline", "\n");
			this.ExplanationText = textObject.ToString();
			this.CancelText = new TextObject("{=3CpNUnVl}Cancel", null).ToString();
			this.AcceptText = new TextObject("{=Y94H6XnK}Accept", null).ToString();
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0001C280 File Offset: 0x0001A480
		public void ExecuteConfirm()
		{
			this.InitialValue = this.Value;
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.Brightness, (float)this.Value);
			float num = (float)(this.Value1 + 2) * 0.003f + 1f;
			float num2 = (float)(this.Value2 - 2) * 0.003f;
			this.InitialValue1 = num;
			this.InitialValue2 = num2;
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.BrightnessMax, num);
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.BrightnessMin, num2);
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.BrightnessCalibrated, 4f);
			Action<bool> onClose = this._onClose;
			if (onClose != null)
			{
				onClose(true);
			}
			this.Visible = false;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0001C310 File Offset: 0x0001A510
		public void ExecuteCancel()
		{
			this.Value = this.InitialValue;
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.Brightness, (float)this.InitialValue);
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.BrightnessMax, this.InitialValue1);
			NativeOptions.SetConfig(NativeOptions.NativeOptionsType.BrightnessMin, this.InitialValue2);
			this.Visible = false;
			Action<bool> onClose = this._onClose;
			if (onClose == null)
			{
				return;
			}
			onClose(false);
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x0001C369 File Offset: 0x0001A569
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x0001C371 File Offset: 0x0001A571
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

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x0001C394 File Offset: 0x0001A594
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x0001C39C File Offset: 0x0001A59C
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0001C3BF File Offset: 0x0001A5BF
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x0001C3C7 File Offset: 0x0001A5C7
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

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x0001C3EA File Offset: 0x0001A5EA
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x0001C3F2 File Offset: 0x0001A5F2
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

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0001C415 File Offset: 0x0001A615
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x0001C41D File Offset: 0x0001A61D
		public int Value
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
				}
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0001C43B File Offset: 0x0001A63B
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x0001C443 File Offset: 0x0001A643
		public int InitialValue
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

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0001C461 File Offset: 0x0001A661
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x0001C469 File Offset: 0x0001A669
		public float InitialValue1
		{
			get
			{
				return this._initialValue1;
			}
			set
			{
				if (this._initialValue1 != value)
				{
					this._initialValue1 = value;
					base.OnPropertyChangedWithValue(value, "InitialValue1");
				}
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x0001C487 File Offset: 0x0001A687
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x0001C48F File Offset: 0x0001A68F
		public float InitialValue2
		{
			get
			{
				return this._initialValue2;
			}
			set
			{
				if (this._initialValue2 != value)
				{
					this._initialValue2 = value;
					base.OnPropertyChangedWithValue(value, "InitialValue2");
				}
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0001C4AD File Offset: 0x0001A6AD
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x0001C4B8 File Offset: 0x0001A6B8
		public int Value1
		{
			get
			{
				return this._value1;
			}
			set
			{
				if (this._value1 != value)
				{
					float value2 = (float)(value + 2) * 0.003f + 1f;
					NativeOptions.SetConfig(NativeOptions.NativeOptionsType.BrightnessMax, value2);
					this._value1 = value;
					base.OnPropertyChangedWithValue(value, "Value1");
				}
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x0001C4FA File Offset: 0x0001A6FA
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x0001C504 File Offset: 0x0001A704
		public int Value2
		{
			get
			{
				return this._value2;
			}
			set
			{
				if (this._value2 != value)
				{
					float value2 = (float)(value - 2) * 0.003f;
					NativeOptions.SetConfig(NativeOptions.NativeOptionsType.BrightnessMin, value2);
					this._value2 = value;
					base.OnPropertyChangedWithValue(value, "Value2");
				}
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x0001C540 File Offset: 0x0001A740
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x0001C548 File Offset: 0x0001A748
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
						this.RefreshOptionValues();
					}
				}
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0001C56F File Offset: 0x0001A76F
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0001C57E File Offset: 0x0001A77E
		public void SetConfirmInputKey(HotKey hotkey)
		{
			this.ConfirmInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x0001C58D File Offset: 0x0001A78D
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x0001C595 File Offset: 0x0001A795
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

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0001C5B3 File Offset: 0x0001A7B3
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x0001C5BB File Offset: 0x0001A7BB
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

		// Token: 0x040003B3 RID: 947
		private readonly Action<bool> _onClose;

		// Token: 0x040003B4 RID: 948
		private string _titleText;

		// Token: 0x040003B5 RID: 949
		private string _explanationText;

		// Token: 0x040003B6 RID: 950
		private string _cancelText;

		// Token: 0x040003B7 RID: 951
		private string _acceptText;

		// Token: 0x040003B8 RID: 952
		private int _initialValue;

		// Token: 0x040003B9 RID: 953
		private float _initialValue1;

		// Token: 0x040003BA RID: 954
		private float _initialValue2;

		// Token: 0x040003BB RID: 955
		private int _value;

		// Token: 0x040003BC RID: 956
		private int _value1;

		// Token: 0x040003BD RID: 957
		private int _value2;

		// Token: 0x040003BE RID: 958
		private bool _visible;

		// Token: 0x040003BF RID: 959
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x040003C0 RID: 960
		private InputKeyItemVM _confirmInputKey;
	}
}
