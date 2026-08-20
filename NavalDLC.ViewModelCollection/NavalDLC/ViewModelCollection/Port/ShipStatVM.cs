using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000015 RID: 21
	public class ShipStatVM : ViewModel
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x0000A9B4 File Offset: 0x00008BB4
		public ShipStatVM(string statId, TextObject name, string value, string bonusValue = "", bool isBonusBeneficial = true, Func<List<TooltipProperty>> getTooltipProperties = null)
		{
			this._nameTextObj = name;
			this.ValueText = value;
			this.BonusValueText = bonusValue;
			this.IsBonusBeneficial = isBonusBeneficial;
			this.StatId = statId;
			if (getTooltipProperties != null)
			{
				this.Tooltip = new BasicTooltipViewModel(getTooltipProperties);
			}
			else
			{
				this.Tooltip = new BasicTooltipViewModel(() => GameTexts.FindText("str_ship_stat_explanation", this.StatId).ToString());
			}
			this.RefreshValues();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000AA1C File Offset: 0x00008C1C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameTextObj.ToString();
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000AA35 File Offset: 0x00008C35
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000AA3D File Offset: 0x00008C3D
		[DataSourceProperty]
		public bool IsBonusBeneficial
		{
			get
			{
				return this._isBonusBeneficial;
			}
			set
			{
				if (value != this._isBonusBeneficial)
				{
					this._isBonusBeneficial = value;
					base.OnPropertyChangedWithValue(value, "IsBonusBeneficial");
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000AA5B File Offset: 0x00008C5B
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0000AA63 File Offset: 0x00008C63
		[DataSourceProperty]
		public string StatId
		{
			get
			{
				return this._statId;
			}
			set
			{
				if (value != this._statId)
				{
					this._statId = value;
					base.OnPropertyChangedWithValue<string>(value, "StatId");
				}
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000AA86 File Offset: 0x00008C86
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000AA8E File Offset: 0x00008C8E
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

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000AAB1 File Offset: 0x00008CB1
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000AAB9 File Offset: 0x00008CB9
		[DataSourceProperty]
		public string ValueText
		{
			get
			{
				return this._valueText;
			}
			set
			{
				if (value != this._valueText)
				{
					this._valueText = value;
					base.OnPropertyChangedWithValue<string>(value, "ValueText");
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000AADC File Offset: 0x00008CDC
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000AAE4 File Offset: 0x00008CE4
		[DataSourceProperty]
		public string BonusValueText
		{
			get
			{
				return this._bonusValueText;
			}
			set
			{
				if (value != this._bonusValueText)
				{
					this._bonusValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "BonusValueText");
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000AB07 File Offset: 0x00008D07
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000AB0F File Offset: 0x00008D0F
		[DataSourceProperty]
		public BasicTooltipViewModel Tooltip
		{
			get
			{
				return this._tooltip;
			}
			set
			{
				if (value != this._tooltip)
				{
					this._tooltip = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Tooltip");
				}
			}
		}

		// Token: 0x040000A6 RID: 166
		private readonly TextObject _nameTextObj;

		// Token: 0x040000A7 RID: 167
		private bool _isBonusBeneficial;

		// Token: 0x040000A8 RID: 168
		private string _statId;

		// Token: 0x040000A9 RID: 169
		private string _name;

		// Token: 0x040000AA RID: 170
		private string _valueText;

		// Token: 0x040000AB RID: 171
		private string _bonusValueText;

		// Token: 0x040000AC RID: 172
		private BasicTooltipViewModel _tooltip;
	}
}
