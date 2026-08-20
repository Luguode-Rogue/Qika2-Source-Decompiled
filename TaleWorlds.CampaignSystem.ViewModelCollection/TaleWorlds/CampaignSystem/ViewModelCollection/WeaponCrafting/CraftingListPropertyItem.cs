using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting
{
	// Token: 0x02000100 RID: 256
	public class CraftingListPropertyItem : ViewModel
	{
		// Token: 0x060016C7 RID: 5831 RVA: 0x00058CB0 File Offset: 0x00056EB0
		public CraftingListPropertyItem(TextObject description, float maxValue, float value, float targetValue, CraftingTemplate.CraftingStatTypes propertyType, bool isAlternativeUsageProperty = false)
		{
			this.Description = description;
			this.PropertyMaxValue = maxValue;
			this.PropertyValue = value;
			this.TargetValue = targetValue;
			this.IsAlternativeUsageProperty = isAlternativeUsageProperty;
			this.Type = propertyType;
			this.RefreshValues();
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x00058D04 File Offset: 0x00056F04
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.HasValidTarget = (this.TargetValue > float.Epsilon);
			this.HasValidValue = (this.PropertyValue > float.Epsilon);
			TextObject description = this.Description;
			this.PropertyLbl = ((description != null) ? description.ToString() : null);
			this.IsExceedingBeneficial = this.CheckIfExceedingIsBeneficial();
			this.SeparatorText = new TextObject("{=dB6cFDmz}/", null).ToString();
			this.PropertyValueText = CampaignUIHelper.GetFormattedItemPropertyText(this.PropertyValue, this.GetIsTypeRequireInteger(this.Type));
			if (this.HasValidTarget)
			{
				this.TargetValueText = CampaignUIHelper.GetFormattedItemPropertyText(this.TargetValue, this.GetIsTypeRequireInteger(this.Type));
			}
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x00058DB9 File Offset: 0x00056FB9
		private bool CheckIfExceedingIsBeneficial()
		{
			return this.Type > CraftingTemplate.CraftingStatTypes.Weight;
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x00058DC4 File Offset: 0x00056FC4
		private bool GetIsTypeRequireInteger(CraftingTemplate.CraftingStatTypes type)
		{
			return type == CraftingTemplate.CraftingStatTypes.StackAmount;
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x00058DCB File Offset: 0x00056FCB
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x00058DD3 File Offset: 0x00056FD3
		[DataSourceProperty]
		public bool IsValidForUsage
		{
			get
			{
				return this._showStats;
			}
			set
			{
				if (value != this._showStats)
				{
					this._showStats = value;
					base.OnPropertyChangedWithValue(value, "IsValidForUsage");
				}
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x00058DF1 File Offset: 0x00056FF1
		// (set) Token: 0x060016CE RID: 5838 RVA: 0x00058DF9 File Offset: 0x00056FF9
		[DataSourceProperty]
		public bool IsExceedingBeneficial
		{
			get
			{
				return this._isExceedingBeneficial;
			}
			set
			{
				if (value != this._isExceedingBeneficial)
				{
					this._isExceedingBeneficial = value;
					base.OnPropertyChangedWithValue(value, "IsExceedingBeneficial");
				}
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x00058E17 File Offset: 0x00057017
		// (set) Token: 0x060016D0 RID: 5840 RVA: 0x00058E1F File Offset: 0x0005701F
		[DataSourceProperty]
		public bool HasValidTarget
		{
			get
			{
				return this._hasValidTarget;
			}
			set
			{
				if (value != this._hasValidTarget)
				{
					this._hasValidTarget = value;
					base.OnPropertyChangedWithValue(value, "HasValidTarget");
				}
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00058E3D File Offset: 0x0005703D
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x00058E45 File Offset: 0x00057045
		[DataSourceProperty]
		public bool HasValidValue
		{
			get
			{
				return this._hasValidValue;
			}
			set
			{
				if (value != this._hasValidValue)
				{
					this._hasValidValue = value;
					base.OnPropertyChangedWithValue(value, "HasValidValue");
				}
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x00058E63 File Offset: 0x00057063
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x00058E6B File Offset: 0x0005706B
		[DataSourceProperty]
		public float TargetValue
		{
			get
			{
				return this._targetValue;
			}
			set
			{
				if (value != this._targetValue)
				{
					this._targetValue = value;
					base.OnPropertyChangedWithValue(value, "TargetValue");
				}
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00058E89 File Offset: 0x00057089
		// (set) Token: 0x060016D6 RID: 5846 RVA: 0x00058E91 File Offset: 0x00057091
		[DataSourceProperty]
		public string TargetValueText
		{
			get
			{
				return this._targetValueText;
			}
			set
			{
				if (value != this._targetValueText)
				{
					this._targetValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "TargetValueText");
				}
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x00058EB4 File Offset: 0x000570B4
		// (set) Token: 0x060016D8 RID: 5848 RVA: 0x00058EBC File Offset: 0x000570BC
		[DataSourceProperty]
		public bool IsAlternativeUsageProperty
		{
			get
			{
				return this._isAlternativeUsageProperty;
			}
			set
			{
				if (this._isAlternativeUsageProperty != value)
				{
					this._isAlternativeUsageProperty = value;
					base.OnPropertyChangedWithValue(value, "IsAlternativeUsageProperty");
				}
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x00058EDA File Offset: 0x000570DA
		// (set) Token: 0x060016DA RID: 5850 RVA: 0x00058EE2 File Offset: 0x000570E2
		[DataSourceProperty]
		public string PropertyLbl
		{
			get
			{
				return this._propertyLbl;
			}
			set
			{
				if (value != this._propertyLbl)
				{
					this._propertyLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "PropertyLbl");
				}
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x00058F05 File Offset: 0x00057105
		// (set) Token: 0x060016DC RID: 5852 RVA: 0x00058F0D File Offset: 0x0005710D
		[DataSourceProperty]
		public float PropertyValue
		{
			get
			{
				return this._propertyValue;
			}
			set
			{
				if (value == 0f || value != this._propertyValue)
				{
					this._propertyValue = value;
					base.OnPropertyChangedWithValue(value, "PropertyValue");
				}
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x00058F33 File Offset: 0x00057133
		// (set) Token: 0x060016DE RID: 5854 RVA: 0x00058F3B File Offset: 0x0005713B
		[DataSourceProperty]
		public float PropertyMaxValue
		{
			get
			{
				return this._propertyMaxValue;
			}
			set
			{
				if (value != this._propertyMaxValue)
				{
					this._propertyMaxValue = value;
					base.OnPropertyChangedWithValue(value, "PropertyMaxValue");
				}
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x00058F59 File Offset: 0x00057159
		// (set) Token: 0x060016E0 RID: 5856 RVA: 0x00058F61 File Offset: 0x00057161
		[DataSourceProperty]
		public string PropertyValueText
		{
			get
			{
				return this._propertyValueText;
			}
			set
			{
				if (this._propertyValueText != value)
				{
					this._propertyValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "PropertyValueText");
				}
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x00058F84 File Offset: 0x00057184
		// (set) Token: 0x060016E2 RID: 5858 RVA: 0x00058F8C File Offset: 0x0005718C
		[DataSourceProperty]
		public string SeparatorText
		{
			get
			{
				return this._separatorText;
			}
			set
			{
				if (value != this._separatorText)
				{
					this._separatorText = value;
					base.OnPropertyChangedWithValue<string>(value, "SeparatorText");
				}
			}
		}

		// Token: 0x04000A5C RID: 2652
		public readonly TextObject Description;

		// Token: 0x04000A5D RID: 2653
		public readonly CraftingTemplate.CraftingStatTypes Type;

		// Token: 0x04000A5E RID: 2654
		private bool _showStats;

		// Token: 0x04000A5F RID: 2655
		private bool _isExceedingBeneficial;

		// Token: 0x04000A60 RID: 2656
		private bool _hasValidTarget;

		// Token: 0x04000A61 RID: 2657
		private bool _hasValidValue;

		// Token: 0x04000A62 RID: 2658
		private float _targetValue;

		// Token: 0x04000A63 RID: 2659
		private string _targetValueText;

		// Token: 0x04000A64 RID: 2660
		private string _propertyLbl;

		// Token: 0x04000A65 RID: 2661
		private float _propertyValue;

		// Token: 0x04000A66 RID: 2662
		private float _propertyMaxValue = -1f;

		// Token: 0x04000A67 RID: 2663
		private string _propertyValueText;

		// Token: 0x04000A68 RID: 2664
		public bool _isAlternativeUsageProperty;

		// Token: 0x04000A69 RID: 2665
		private string _separatorText;
	}
}
