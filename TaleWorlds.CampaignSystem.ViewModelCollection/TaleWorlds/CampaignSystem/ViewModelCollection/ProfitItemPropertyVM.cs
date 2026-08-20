using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection
{
	// Token: 0x0200001C RID: 28
	public class ProfitItemPropertyVM : ViewModel
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x0000C86E File Offset: 0x0000AA6E
		public ProfitItemPropertyVM(string name, int value, ProfitItemPropertyVM.PropertyType type = ProfitItemPropertyVM.PropertyType.None, CharacterImageIdentifierVM governorVisual = null, BasicTooltipViewModel hint = null)
		{
			this.Name = name;
			this.Value = value;
			this.Type = (int)type;
			this.GovernorVisual = governorVisual;
			this.Hint = hint;
			this.RefreshValues();
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000C8A1 File Offset: 0x0000AAA1
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ColonText = GameTexts.FindText("str_colon", null).ToString();
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000C8BF File Offset: 0x0000AABF
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000C8C7 File Offset: 0x0000AAC7
		[DataSourceProperty]
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (value != this._type)
				{
					this._type = value;
					this.ShowGovernorPortrait = (this._type == 5);
					base.OnPropertyChangedWithValue(value, "Type");
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000C8F4 File Offset: 0x0000AAF4
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000C8FC File Offset: 0x0000AAFC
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000C91F File Offset: 0x0000AB1F
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000C927 File Offset: 0x0000AB27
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
					this.ValueString = this._value.ToString("+0;-#");
					base.OnPropertyChangedWithValue(value, "Value");
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000C95B File Offset: 0x0000AB5B
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000C963 File Offset: 0x0000AB63
		[DataSourceProperty]
		public string ValueString
		{
			get
			{
				return this._valueString;
			}
			private set
			{
				if (value != this._valueString)
				{
					this._valueString = value;
					base.OnPropertyChangedWithValue<string>(value, "ValueString");
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000C986 File Offset: 0x0000AB86
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000C98E File Offset: 0x0000AB8E
		[DataSourceProperty]
		public BasicTooltipViewModel Hint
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
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Hint");
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000C9AC File Offset: 0x0000ABAC
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		[DataSourceProperty]
		public string ColonText
		{
			get
			{
				return this._colonText;
			}
			set
			{
				if (value != this._colonText)
				{
					this._colonText = value;
					base.OnPropertyChangedWithValue<string>(value, "ColonText");
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000C9D7 File Offset: 0x0000ABD7
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000C9DF File Offset: 0x0000ABDF
		[DataSourceProperty]
		public CharacterImageIdentifierVM GovernorVisual
		{
			get
			{
				return this._governorVisual;
			}
			set
			{
				if (value != this._governorVisual)
				{
					this._governorVisual = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "GovernorVisual");
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000C9FD File Offset: 0x0000ABFD
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000CA05 File Offset: 0x0000AC05
		[DataSourceProperty]
		public bool ShowGovernorPortrait
		{
			get
			{
				return this._showGovernorPortrait;
			}
			private set
			{
				if (value != this._showGovernorPortrait)
				{
					this._showGovernorPortrait = value;
					base.OnPropertyChangedWithValue(value, "ShowGovernorPortrait");
				}
			}
		}

		// Token: 0x040000CC RID: 204
		private int _type;

		// Token: 0x040000CD RID: 205
		private string _name;

		// Token: 0x040000CE RID: 206
		private int _value;

		// Token: 0x040000CF RID: 207
		private string _valueString;

		// Token: 0x040000D0 RID: 208
		private BasicTooltipViewModel _hint;

		// Token: 0x040000D1 RID: 209
		private string _colonText;

		// Token: 0x040000D2 RID: 210
		private CharacterImageIdentifierVM _governorVisual;

		// Token: 0x040000D3 RID: 211
		private bool _showGovernorPortrait;

		// Token: 0x0200017F RID: 383
		public enum PropertyType
		{
			// Token: 0x04001065 RID: 4197
			None,
			// Token: 0x04001066 RID: 4198
			Tax,
			// Token: 0x04001067 RID: 4199
			Tariff,
			// Token: 0x04001068 RID: 4200
			Garrison,
			// Token: 0x04001069 RID: 4201
			Village,
			// Token: 0x0400106A RID: 4202
			Governor
		}
	}
}
