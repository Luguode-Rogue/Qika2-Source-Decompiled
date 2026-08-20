using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement
{
	// Token: 0x0200012B RID: 299
	public class ClanFinanceIncomeItemBaseVM : ViewModel
	{
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x00064FB0 File Offset: 0x000631B0
		// (set) Token: 0x06001AD0 RID: 6864 RVA: 0x00064FB8 File Offset: 0x000631B8
		public IncomeTypes IncomeTypeAsEnum
		{
			get
			{
				return this._incomeTypeAsEnum;
			}
			protected set
			{
				if (value != this._incomeTypeAsEnum)
				{
					this._incomeTypeAsEnum = value;
					this.IncomeType = (int)value;
				}
			}
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00064FD1 File Offset: 0x000631D1
		protected ClanFinanceIncomeItemBaseVM(Action<ClanFinanceIncomeItemBaseVM> onSelection, Action onRefresh)
		{
			this._onSelection = onSelection;
			this._onRefresh = onRefresh;
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00064FF2 File Offset: 0x000631F2
		protected virtual void PopulateStatsList()
		{
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x00064FF4 File Offset: 0x000631F4
		protected virtual void PopulateActionList()
		{
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x00064FF6 File Offset: 0x000631F6
		public void OnIncomeSelection()
		{
			this._onSelection(this);
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00065004 File Offset: 0x00063204
		protected string DetermineIncomeText(int incomeAmount)
		{
			if (incomeAmount == 0)
			{
				return GameTexts.FindText("str_clan_finance_value_zero", null).ToString();
			}
			GameTexts.SetVariable("IS_POSITIVE", (this.Income > 0) ? 1 : 0);
			GameTexts.SetVariable("NUMBER", MathF.Abs(this.Income));
			return GameTexts.FindText("str_clan_finance_value", null).ToString();
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x00065061 File Offset: 0x00063261
		// (set) Token: 0x06001AD7 RID: 6871 RVA: 0x00065069 File Offset: 0x00063269
		[DataSourceProperty]
		public MBBindingList<SelectableItemPropertyVM> ItemProperties
		{
			get
			{
				return this._itemProperties;
			}
			set
			{
				if (value != this._itemProperties)
				{
					this._itemProperties = value;
					base.OnPropertyChangedWithValue<MBBindingList<SelectableItemPropertyVM>>(value, "ItemProperties");
				}
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x00065087 File Offset: 0x00063287
		// (set) Token: 0x06001AD9 RID: 6873 RVA: 0x0006508F File Offset: 0x0006328F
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

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06001ADA RID: 6874 RVA: 0x000650B2 File Offset: 0x000632B2
		// (set) Token: 0x06001ADB RID: 6875 RVA: 0x000650BA File Offset: 0x000632BA
		[DataSourceProperty]
		public string Location
		{
			get
			{
				return this._location;
			}
			set
			{
				if (value != this._location)
				{
					this._location = value;
					base.OnPropertyChangedWithValue<string>(value, "Location");
				}
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x000650DD File Offset: 0x000632DD
		// (set) Token: 0x06001ADD RID: 6877 RVA: 0x000650E5 File Offset: 0x000632E5
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x00065103 File Offset: 0x00063303
		// (set) Token: 0x06001ADF RID: 6879 RVA: 0x0006510B File Offset: 0x0006330B
		[DataSourceProperty]
		public string IncomeValueText
		{
			get
			{
				return this._incomeValueText;
			}
			set
			{
				if (value != this._incomeValueText)
				{
					this._incomeValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "IncomeValueText");
				}
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x0006512E File Offset: 0x0006332E
		// (set) Token: 0x06001AE1 RID: 6881 RVA: 0x00065136 File Offset: 0x00063336
		[DataSourceProperty]
		public string ImageName
		{
			get
			{
				return this._imageName;
			}
			set
			{
				if (value != this._imageName)
				{
					this._imageName = value;
					base.OnPropertyChangedWithValue<string>(value, "ImageName");
				}
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x00065159 File Offset: 0x00063359
		// (set) Token: 0x06001AE3 RID: 6883 RVA: 0x00065161 File Offset: 0x00063361
		[DataSourceProperty]
		public int Income
		{
			get
			{
				return this._income;
			}
			set
			{
				if (value != this._income)
				{
					this._income = value;
					base.OnPropertyChangedWithValue(value, "Income");
				}
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x0006517F File Offset: 0x0006337F
		// (set) Token: 0x06001AE5 RID: 6885 RVA: 0x00065187 File Offset: 0x00063387
		[DataSourceProperty]
		public ImageIdentifierVM Visual
		{
			get
			{
				return this._visual;
			}
			set
			{
				if (value != this._visual)
				{
					this._visual = value;
					base.OnPropertyChangedWithValue<ImageIdentifierVM>(value, "Visual");
				}
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x000651A5 File Offset: 0x000633A5
		// (set) Token: 0x06001AE7 RID: 6887 RVA: 0x000651AD File Offset: 0x000633AD
		[DataSourceProperty]
		public int IncomeType
		{
			get
			{
				return this._incomeType;
			}
			set
			{
				if (value != this._incomeType)
				{
					this._incomeType = value;
					base.OnPropertyChangedWithValue(value, "IncomeType");
				}
			}
		}

		// Token: 0x04000C70 RID: 3184
		protected Action _onRefresh;

		// Token: 0x04000C71 RID: 3185
		protected Action<ClanFinanceIncomeItemBaseVM> _onSelection;

		// Token: 0x04000C72 RID: 3186
		protected IncomeTypes _incomeTypeAsEnum;

		// Token: 0x04000C73 RID: 3187
		private int _incomeType;

		// Token: 0x04000C74 RID: 3188
		private string _name;

		// Token: 0x04000C75 RID: 3189
		private string _location;

		// Token: 0x04000C76 RID: 3190
		private string _incomeValueText;

		// Token: 0x04000C77 RID: 3191
		private string _imageName;

		// Token: 0x04000C78 RID: 3192
		private int _income;

		// Token: 0x04000C79 RID: 3193
		private bool _isSelected;

		// Token: 0x04000C7A RID: 3194
		private ImageIdentifierVM _visual;

		// Token: 0x04000C7B RID: 3195
		private MBBindingList<SelectableItemPropertyVM> _itemProperties = new MBBindingList<SelectableItemPropertyVM>();
	}
}
