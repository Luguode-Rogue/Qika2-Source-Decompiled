using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Inventory
{
	// Token: 0x02000096 RID: 150
	public class ItemMenuTooltipPropertyVM : TooltipProperty
	{
		// Token: 0x06000C9C RID: 3228 RVA: 0x00033866 File Offset: 0x00031A66
		public ItemMenuTooltipPropertyVM()
		{
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0003386E File Offset: 0x00031A6E
		public ItemMenuTooltipPropertyVM(string definition, string value, int textHeight, bool onlyShowWhenExtended = false, HintViewModel propertyHint = null, string modifierBonusText = null, bool isModifierBeneficial = false) : base(definition, value, textHeight, onlyShowWhenExtended, TooltipProperty.TooltipPropertyFlags.None)
		{
			this.PropertyHint = propertyHint;
			this.ModifierBonusText = modifierBonusText;
			this.HasModifierBonus = !string.IsNullOrEmpty(modifierBonusText);
			this.IsModifierBeneficial = isModifierBeneficial;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x000338A4 File Offset: 0x00031AA4
		public ItemMenuTooltipPropertyVM(string definition, Func<string> _valueFunc, int textHeight, bool onlyShowWhenExtended = false, HintViewModel propertyHint = null) : base(definition, _valueFunc, textHeight, onlyShowWhenExtended, TooltipProperty.TooltipPropertyFlags.None)
		{
			this.PropertyHint = propertyHint;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x000338BA File Offset: 0x00031ABA
		public ItemMenuTooltipPropertyVM(Func<string> _definitionFunc, Func<string> _valueFunc, int textHeight, bool onlyShowWhenExtended = false, HintViewModel propertyHint = null) : base(_definitionFunc, _valueFunc, textHeight, onlyShowWhenExtended, TooltipProperty.TooltipPropertyFlags.None)
		{
			this.PropertyHint = propertyHint;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x000338D0 File Offset: 0x00031AD0
		public ItemMenuTooltipPropertyVM(Func<string> _definitionFunc, Func<string> _valueFunc, object[] valueArgs, int textHeight, bool onlyShowWhenExtended = false, HintViewModel propertyHint = null) : base(_definitionFunc, _valueFunc, valueArgs, textHeight, onlyShowWhenExtended, TooltipProperty.TooltipPropertyFlags.None)
		{
			this.PropertyHint = propertyHint;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x000338E8 File Offset: 0x00031AE8
		public ItemMenuTooltipPropertyVM(string definition, string value, int textHeight, Color color, bool onlyShowWhenExtended = false, HintViewModel propertyHint = null, TooltipProperty.TooltipPropertyFlags propertyFlags = TooltipProperty.TooltipPropertyFlags.None, string modifierBonusText = null, bool isModifierBeneficial = false) : base(definition, value, textHeight, color, onlyShowWhenExtended, TooltipProperty.TooltipPropertyFlags.None)
		{
			this.PropertyHint = propertyHint;
			this.ModifierBonusText = modifierBonusText;
			this.HasModifierBonus = !string.IsNullOrEmpty(modifierBonusText);
			this.IsModifierBeneficial = isModifierBeneficial;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00033920 File Offset: 0x00031B20
		public ItemMenuTooltipPropertyVM(string definition, Func<string> _valueFunc, int textHeight, Color color, bool onlyShowWhenExtended = false, HintViewModel propertyHint = null) : base(definition, _valueFunc, textHeight, color, onlyShowWhenExtended, TooltipProperty.TooltipPropertyFlags.None)
		{
			this.PropertyHint = propertyHint;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00033938 File Offset: 0x00031B38
		public ItemMenuTooltipPropertyVM(Func<string> _definitionFunc, Func<string> _valueFunc, int textHeight, Color color, bool onlyShowWhenExtended = false, HintViewModel propertyHint = null) : base(_definitionFunc, _valueFunc, textHeight, color, onlyShowWhenExtended, TooltipProperty.TooltipPropertyFlags.None)
		{
			this.PropertyHint = propertyHint;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00033950 File Offset: 0x00031B50
		public ItemMenuTooltipPropertyVM(TooltipProperty property, HintViewModel propertyHint = null) : base(property)
		{
			this.PropertyHint = propertyHint;
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00033960 File Offset: 0x00031B60
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x00033968 File Offset: 0x00031B68
		[DataSourceProperty]
		public HintViewModel PropertyHint
		{
			get
			{
				return this._propertyHint;
			}
			set
			{
				if (value != this._propertyHint)
				{
					this._propertyHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "PropertyHint");
				}
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00033986 File Offset: 0x00031B86
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x0003398E File Offset: 0x00031B8E
		[DataSourceProperty]
		public bool HasModifierBonus
		{
			get
			{
				return this._hasModifierBonus;
			}
			set
			{
				if (value != this._hasModifierBonus)
				{
					this._hasModifierBonus = value;
					base.OnPropertyChangedWithValue(value, "HasModifierBonus");
				}
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x000339AC File Offset: 0x00031BAC
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x000339B4 File Offset: 0x00031BB4
		[DataSourceProperty]
		public bool IsModifierBeneficial
		{
			get
			{
				return this._isModifierBeneficial;
			}
			set
			{
				if (value != this._isModifierBeneficial)
				{
					this._isModifierBeneficial = value;
					base.OnPropertyChangedWithValue(value, "IsModifierBeneficial");
				}
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x000339D2 File Offset: 0x00031BD2
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x000339DA File Offset: 0x00031BDA
		[DataSourceProperty]
		public string ModifierBonusText
		{
			get
			{
				return this._modifierBonusText;
			}
			set
			{
				if (value != this._modifierBonusText)
				{
					this._modifierBonusText = value;
					base.OnPropertyChangedWithValue<string>(value, "ModifierBonusText");
				}
			}
		}

		// Token: 0x0400059B RID: 1435
		private HintViewModel _propertyHint;

		// Token: 0x0400059C RID: 1436
		private bool _hasModifierBonus;

		// Token: 0x0400059D RID: 1437
		private bool _isModifierBeneficial;

		// Token: 0x0400059E RID: 1438
		private string _modifierBonusText;
	}
}
