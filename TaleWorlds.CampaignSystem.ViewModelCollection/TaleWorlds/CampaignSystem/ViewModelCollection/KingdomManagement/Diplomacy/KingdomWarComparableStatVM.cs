using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Diplomacy
{
	// Token: 0x02000077 RID: 119
	public class KingdomWarComparableStatVM : ViewModel
	{
		// Token: 0x06000969 RID: 2409 RVA: 0x0002A0D4 File Offset: 0x000282D4
		public KingdomWarComparableStatVM(int faction1Stat, int faction2Stat, TextObject name, string faction1Color, string faction2Color, int defaultRange, BasicTooltipViewModel faction1Hint = null, BasicTooltipViewModel faction2Hint = null)
		{
			int num = MathF.Max(MathF.Max(faction1Stat, faction2Stat), defaultRange);
			if (num == 0)
			{
				num = 1;
			}
			this.Faction1Color = faction1Color;
			this.Faction2Color = faction2Color;
			this.Faction1Value = faction1Stat;
			this.Faction2Value = faction2Stat;
			this._defaultRange = defaultRange;
			this.Faction1Percentage = MathF.Round((float)faction1Stat / (float)num * 100f);
			this.Faction2Percentage = MathF.Round((float)faction2Stat / (float)num * 100f);
			this._nameObj = name;
			this.Faction1Hint = faction1Hint;
			this.Faction2Hint = faction2Hint;
			this.RefreshValues();
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002A16A File Offset: 0x0002836A
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameObj.ToString();
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0002A183 File Offset: 0x00028383
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x0002A18B File Offset: 0x0002838B
		[DataSourceProperty]
		public BasicTooltipViewModel Faction1Hint
		{
			get
			{
				return this._faction1Hint;
			}
			set
			{
				if (value != this._faction1Hint)
				{
					this._faction1Hint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Faction1Hint");
				}
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x0002A1A9 File Offset: 0x000283A9
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x0002A1B1 File Offset: 0x000283B1
		[DataSourceProperty]
		public BasicTooltipViewModel Faction2Hint
		{
			get
			{
				return this._faction2Hint;
			}
			set
			{
				if (value != this._faction2Hint)
				{
					this._faction2Hint = value;
					base.OnPropertyChangedWithValue<BasicTooltipViewModel>(value, "Faction2Hint");
				}
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x0002A1CF File Offset: 0x000283CF
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x0002A1D7 File Offset: 0x000283D7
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

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0002A1FA File Offset: 0x000283FA
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x0002A202 File Offset: 0x00028402
		[DataSourceProperty]
		public string Faction1Color
		{
			get
			{
				return this._faction1Color;
			}
			set
			{
				if (value != this._faction1Color)
				{
					this._faction1Color = value;
					base.OnPropertyChangedWithValue<string>(value, "Faction1Color");
				}
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x0002A225 File Offset: 0x00028425
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x0002A22D File Offset: 0x0002842D
		[DataSourceProperty]
		public string Faction2Color
		{
			get
			{
				return this._faction2Color;
			}
			set
			{
				if (value != this._faction2Color)
				{
					this._faction2Color = value;
					base.OnPropertyChangedWithValue<string>(value, "Faction2Color");
				}
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x0002A250 File Offset: 0x00028450
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x0002A258 File Offset: 0x00028458
		[DataSourceProperty]
		public int Faction1Percentage
		{
			get
			{
				return this._faction1Percentage;
			}
			set
			{
				if (value != this._faction1Percentage)
				{
					this._faction1Percentage = value;
					base.OnPropertyChangedWithValue(value, "Faction1Percentage");
				}
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x0002A276 File Offset: 0x00028476
		// (set) Token: 0x06000978 RID: 2424 RVA: 0x0002A27E File Offset: 0x0002847E
		[DataSourceProperty]
		public int Faction1Value
		{
			get
			{
				return this._faction1Value;
			}
			set
			{
				if (value != this._faction1Value)
				{
					this._faction1Value = value;
					base.OnPropertyChangedWithValue(value, "Faction1Value");
				}
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x0002A29C File Offset: 0x0002849C
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x0002A2A4 File Offset: 0x000284A4
		[DataSourceProperty]
		public int Faction2Percentage
		{
			get
			{
				return this._faction2Percentage;
			}
			set
			{
				if (value != this._faction2Percentage)
				{
					this._faction2Percentage = value;
					base.OnPropertyChangedWithValue(value, "Faction2Percentage");
				}
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x0002A2C2 File Offset: 0x000284C2
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x0002A2CA File Offset: 0x000284CA
		[DataSourceProperty]
		public int Faction2Value
		{
			get
			{
				return this._faction2Value;
			}
			set
			{
				if (value != this._faction2Value)
				{
					this._faction2Value = value;
					base.OnPropertyChangedWithValue(value, "Faction2Value");
				}
			}
		}

		// Token: 0x04000415 RID: 1045
		private TextObject _nameObj;

		// Token: 0x04000416 RID: 1046
		private int _defaultRange;

		// Token: 0x04000417 RID: 1047
		private BasicTooltipViewModel _faction1Hint;

		// Token: 0x04000418 RID: 1048
		private BasicTooltipViewModel _faction2Hint;

		// Token: 0x04000419 RID: 1049
		private string _name;

		// Token: 0x0400041A RID: 1050
		private string _faction1Color;

		// Token: 0x0400041B RID: 1051
		private string _faction2Color;

		// Token: 0x0400041C RID: 1052
		private int _faction1Percentage;

		// Token: 0x0400041D RID: 1053
		private int _faction1Value;

		// Token: 0x0400041E RID: 1054
		private int _faction2Percentage;

		// Token: 0x0400041F RID: 1055
		private int _faction2Value;
	}
}
