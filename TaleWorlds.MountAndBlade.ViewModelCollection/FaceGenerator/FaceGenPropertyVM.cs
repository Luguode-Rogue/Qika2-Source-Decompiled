using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.FaceGenerator
{
	// Token: 0x0200007D RID: 125
	public class FaceGenPropertyVM : ViewModel
	{
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x000219EA File Offset: 0x0001FBEA
		public int KeyTimePoint { get; }

		// Token: 0x060009BF RID: 2495 RVA: 0x000219F4 File Offset: 0x0001FBF4
		public FaceGenPropertyVM(int keyNo, double min, double max, TextObject name, int keyTimePoint, int tabId, double value, float initialValue, Action<int, float, bool, bool> updateFace, Action addCommand, Action resetSliderPrevValuesCommand, bool isEnabled = true, bool isDiscrete = false, bool addCommandOnValueChange = true)
		{
			this._calledFromInit = true;
			this._updateFace = updateFace;
			this._addCommand = addCommand;
			this._nameObj = name;
			this._resetSliderPrevValuesCommand = resetSliderPrevValuesCommand;
			this.KeyNo = keyNo;
			this.Min = (float)min;
			this.Max = (float)max;
			this.KeyTimePoint = keyTimePoint;
			this.TabID = tabId;
			this._initialValue = initialValue;
			this.Value = (float)value;
			this.PrevValue = -1.0;
			this.IsEnabled = isEnabled;
			this.IsDiscrete = isDiscrete;
			this._calledFromInit = false;
			this._addCommandOnValueChange = addCommandOnValueChange;
			this.RefreshValues();
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00021AB7 File Offset: 0x0001FCB7
		public void Reset()
		{
			this._updateOnValueChange = false;
			this.Value = this._initialValue;
			this._updateOnValueChange = true;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00021AD4 File Offset: 0x0001FCD4
		public void Randomize()
		{
			this._updateOnValueChange = false;
			float num = 0.5f * (MBRandom.RandomFloat + MBRandom.RandomFloat);
			this.Value = num * (this.Max - this.Min) + this.Min;
			this._updateOnValueChange = true;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00021B1D File Offset: 0x0001FD1D
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameObj.ToString();
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00021B36 File Offset: 0x0001FD36
		public void AddCommand()
		{
			this._addCommand();
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00021B43 File Offset: 0x0001FD43
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00021B4B File Offset: 0x0001FD4B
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

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00021B69 File Offset: 0x0001FD69
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00021B71 File Offset: 0x0001FD71
		[DataSourceProperty]
		public int TabID
		{
			get
			{
				return this._tabID;
			}
			set
			{
				if (value != this._tabID)
				{
					this._tabID = value;
					base.OnPropertyChangedWithValue(value, "TabID");
				}
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00021B8F File Offset: 0x0001FD8F
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00021B97 File Offset: 0x0001FD97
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

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00021BB5 File Offset: 0x0001FDB5
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x00021BC0 File Offset: 0x0001FDC0
		[DataSourceProperty]
		public float Value
		{
			get
			{
				return this._value;
			}
			set
			{
				if (MathF.Abs(value - this._value) > 0.01f)
				{
					if (!this._calledFromInit && this.PrevValue < 0.0 && this._updateOnValueChange && this._addCommandOnValueChange)
					{
						this._addCommand();
					}
					this._resetSliderPrevValuesCommand();
					if (this.KeyNo >= 0)
					{
						this.PrevValue = (double)this._value;
					}
					this._value = value;
					base.OnPropertyChangedWithValue(value, "Value");
					Action<int, float, bool, bool> updateFace = this._updateFace;
					if (updateFace == null)
					{
						return;
					}
					updateFace(this.KeyNo, value, this._calledFromInit, this._updateOnValueChange);
				}
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00021C6F File Offset: 0x0001FE6F
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x00021C77 File Offset: 0x0001FE77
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

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00021C9A File Offset: 0x0001FE9A
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x00021CA2 File Offset: 0x0001FEA2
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

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00021CC0 File Offset: 0x0001FEC0
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00021CC8 File Offset: 0x0001FEC8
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

		// Token: 0x0400045B RID: 1115
		public int KeyNo;

		// Token: 0x0400045C RID: 1116
		public double PrevValue = -1.0;

		// Token: 0x0400045D RID: 1117
		private bool _updateOnValueChange = true;

		// Token: 0x0400045E RID: 1118
		private readonly TextObject _nameObj;

		// Token: 0x0400045F RID: 1119
		private readonly Action<int, float, bool, bool> _updateFace;

		// Token: 0x04000460 RID: 1120
		private readonly Action _resetSliderPrevValuesCommand;

		// Token: 0x04000461 RID: 1121
		private readonly Action _addCommand;

		// Token: 0x04000462 RID: 1122
		private readonly bool _addCommandOnValueChange;

		// Token: 0x04000463 RID: 1123
		private readonly bool _calledFromInit;

		// Token: 0x04000464 RID: 1124
		private readonly float _initialValue;

		// Token: 0x04000465 RID: 1125
		private int _tabID = -1;

		// Token: 0x04000466 RID: 1126
		private string _name;

		// Token: 0x04000467 RID: 1127
		private float _value;

		// Token: 0x04000468 RID: 1128
		private float _max;

		// Token: 0x04000469 RID: 1129
		private float _min;

		// Token: 0x0400046A RID: 1130
		private bool _isEnabled;

		// Token: 0x0400046B RID: 1131
		private bool _isDiscrete;
	}
}
