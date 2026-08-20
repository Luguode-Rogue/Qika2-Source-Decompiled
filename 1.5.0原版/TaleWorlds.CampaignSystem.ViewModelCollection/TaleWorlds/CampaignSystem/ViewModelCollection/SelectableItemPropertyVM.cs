using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection
{
	// Token: 0x0200001E RID: 30
	public class SelectableItemPropertyVM : ViewModel
	{
		// Token: 0x060001CA RID: 458 RVA: 0x0000CA66 File Offset: 0x0000AC66
		public SelectableItemPropertyVM(string name, string value, bool isWarning = false, BasicTooltipViewModel hint = null)
		{
			this.Name = name;
			this.Value = value;
			this.Hint = hint;
			this.Type = 0;
			this.IsWarning = isWarning;
			this.RefreshValues();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000CA98 File Offset: 0x0000AC98
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ColonText = GameTexts.FindText("str_colon", null).ToString();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000CAB6 File Offset: 0x0000ACB6
		private void ExecuteLink(string link)
		{
			Campaign.Current.EncyclopediaManager.GoToLink(link);
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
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
					base.OnPropertyChangedWithValue(value, "Type");
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000CAEE File Offset: 0x0000ACEE
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000CAF6 File Offset: 0x0000ACF6
		[DataSourceProperty]
		public bool IsWarning
		{
			get
			{
				return this._isWarning;
			}
			set
			{
				if (value != this._isWarning)
				{
					this._isWarning = value;
					base.OnPropertyChangedWithValue(value, "IsWarning");
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000CB14 File Offset: 0x0000AD14
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000CB1C File Offset: 0x0000AD1C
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000CB3F File Offset: 0x0000AD3F
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000CB47 File Offset: 0x0000AD47
		[DataSourceProperty]
		public string Value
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
					base.OnPropertyChangedWithValue<string>(value, "Value");
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000CB6A File Offset: 0x0000AD6A
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000CB72 File Offset: 0x0000AD72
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000CB90 File Offset: 0x0000AD90
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000CB98 File Offset: 0x0000AD98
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

		// Token: 0x040000D5 RID: 213
		private int _type;

		// Token: 0x040000D6 RID: 214
		private bool _isWarning;

		// Token: 0x040000D7 RID: 215
		private string _name;

		// Token: 0x040000D8 RID: 216
		private string _value;

		// Token: 0x040000D9 RID: 217
		private BasicTooltipViewModel _hint;

		// Token: 0x040000DA RID: 218
		private string _colonText;

		// Token: 0x02000180 RID: 384
		public enum PropertyType
		{
			// Token: 0x0400106C RID: 4204
			None,
			// Token: 0x0400106D RID: 4205
			Wall,
			// Token: 0x0400106E RID: 4206
			Garrison,
			// Token: 0x0400106F RID: 4207
			Militia,
			// Token: 0x04001070 RID: 4208
			Prosperity,
			// Token: 0x04001071 RID: 4209
			Food,
			// Token: 0x04001072 RID: 4210
			Loyalty,
			// Token: 0x04001073 RID: 4211
			Security,
			// Token: 0x04001074 RID: 4212
			Shipyard,
			// Token: 0x04001075 RID: 4213
			Patrol,
			// Token: 0x04001076 RID: 4214
			CoastalPatrol
		}
	}
}
