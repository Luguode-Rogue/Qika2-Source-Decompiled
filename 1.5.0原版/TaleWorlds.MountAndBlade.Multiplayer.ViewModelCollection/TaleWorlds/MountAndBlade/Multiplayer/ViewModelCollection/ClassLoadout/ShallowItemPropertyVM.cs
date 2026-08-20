using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.ClassLoadout
{
	// Token: 0x020000A9 RID: 169
	public class ShallowItemPropertyVM : ViewModel
	{
		// Token: 0x06001031 RID: 4145 RVA: 0x00032117 File Offset: 0x00030317
		public ShallowItemPropertyVM(TextObject propertyName, int permille, int value)
		{
			this._propertyName = propertyName;
			this.Permille = permille;
			this.Value = value;
			this.RefreshValues();
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0003213A File Offset: 0x0003033A
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.NameText = this._propertyName.ToString();
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x00032153 File Offset: 0x00030353
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x0003215B File Offset: 0x0003035B
		[DataSourceProperty]
		public int Value
		{
			get
			{
				return this._value;
			}
			set
			{
				if (value != this._value)
				{
					this._value = value;
					base.OnPropertyChangedWithValue(value, "Value");
				}
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x00032179 File Offset: 0x00030379
		// (set) Token: 0x06001036 RID: 4150 RVA: 0x00032181 File Offset: 0x00030381
		[DataSourceProperty]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				if (value != this._nameText)
				{
					this._nameText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameText");
				}
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x000321A4 File Offset: 0x000303A4
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x000321AC File Offset: 0x000303AC
		[DataSourceProperty]
		public int Permille
		{
			get
			{
				return this._permille;
			}
			set
			{
				if (value != this._permille)
				{
					this._permille = value;
					base.OnPropertyChangedWithValue(value, "Permille");
				}
			}
		}

		// Token: 0x0400078B RID: 1931
		private readonly TextObject _propertyName;

		// Token: 0x0400078C RID: 1932
		private string _nameText;

		// Token: 0x0400078D RID: 1933
		private int _permille;

		// Token: 0x0400078E RID: 1934
		private int _value;
	}
}
