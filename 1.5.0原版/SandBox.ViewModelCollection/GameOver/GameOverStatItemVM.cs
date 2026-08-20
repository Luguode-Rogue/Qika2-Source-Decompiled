using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.GameOver
{
	// Token: 0x02000058 RID: 88
	public class GameOverStatItemVM : ViewModel
	{
		// Token: 0x06000585 RID: 1413 RVA: 0x00014DBF File Offset: 0x00012FBF
		public GameOverStatItemVM(StatItem item)
		{
			this._item = item;
			this.RefreshValues();
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00014DD4 File Offset: 0x00012FD4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.DefinitionText = GameTexts.FindText("str_game_over_stat_item", this._item.ID).ToString();
			this.ValueText = this._item.Value;
			this.StatTypeAsString = Enum.GetName(typeof(StatItem.StatType), this._item.Type);
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00014E3D File Offset: 0x0001303D
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00014E45 File Offset: 0x00013045
		[DataSourceProperty]
		public string DefinitionText
		{
			get
			{
				return this._definitionText;
			}
			set
			{
				if (value != this._definitionText)
				{
					this._definitionText = value;
					base.OnPropertyChangedWithValue<string>(value, "DefinitionText");
				}
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00014E68 File Offset: 0x00013068
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00014E70 File Offset: 0x00013070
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

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00014E93 File Offset: 0x00013093
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x00014E9B File Offset: 0x0001309B
		[DataSourceProperty]
		public string StatTypeAsString
		{
			get
			{
				return this._statTypeAsString;
			}
			set
			{
				if (value != this._statTypeAsString)
				{
					this._statTypeAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "StatTypeAsString");
				}
			}
		}

		// Token: 0x040002C3 RID: 707
		private readonly StatItem _item;

		// Token: 0x040002C4 RID: 708
		private string _definitionText;

		// Token: 0x040002C5 RID: 709
		private string _valueText;

		// Token: 0x040002C6 RID: 710
		private string _statTypeAsString;
	}
}
