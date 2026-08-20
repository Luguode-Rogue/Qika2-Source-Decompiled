using System;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Party
{
	// Token: 0x02000028 RID: 40
	public class PartyCompositionVM : ViewModel
	{
		// Token: 0x0600032C RID: 812 RVA: 0x000165DC File Offset: 0x000147DC
		public PartyCompositionVM()
		{
			this.InfantryHint = new HintViewModel(new TextObject("{=1Bm1Wk1v}Infantry", null), null);
			this.RangedHint = new HintViewModel(new TextObject("{=bIiBytSB}Archers", null), null);
			this.CavalryHint = new HintViewModel(new TextObject("{=YVGtcLHF}Cavalry", null), null);
			this.HorseArcherHint = new HintViewModel(new TextObject("{=I1CMeL9R}Mounted Archers", null), null);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0001664C File Offset: 0x0001484C
		public void OnTroopRemoved(FormationClass formationClass, int count)
		{
			if (this.IsInfantry(formationClass))
			{
				this.InfantryCount -= count;
			}
			if (this.IsRanged(formationClass))
			{
				this.RangedCount -= count;
			}
			if (this.IsCavalry(formationClass))
			{
				this.CavalryCount -= count;
			}
			if (this.IsHorseArcher(formationClass))
			{
				this.HorseArcherCount -= count;
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000166B8 File Offset: 0x000148B8
		public void OnTroopAdded(FormationClass formationClass, int count)
		{
			if (this.IsInfantry(formationClass))
			{
				this.InfantryCount += count;
			}
			if (this.IsRanged(formationClass))
			{
				this.RangedCount += count;
			}
			if (this.IsCavalry(formationClass))
			{
				this.CavalryCount += count;
			}
			if (this.IsHorseArcher(formationClass))
			{
				this.HorseArcherCount += count;
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00016724 File Offset: 0x00014924
		public void RefreshCounts(MBBindingList<PartyCharacterVM> list)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				TroopRosterElement troop = list[i].Troop;
				FormationClass defaultFormationClass = list[i].Troop.Character.DefaultFormationClass;
				if (this.IsInfantry(defaultFormationClass))
				{
					num += troop.Number;
				}
				if (this.IsRanged(defaultFormationClass))
				{
					num2 += troop.Number;
				}
				if (this.IsCavalry(defaultFormationClass))
				{
					num3 += troop.Number;
				}
				if (this.IsHorseArcher(defaultFormationClass))
				{
					num4 += troop.Number;
				}
			}
			this.InfantryCount = num;
			this.RangedCount = num2;
			this.CavalryCount = num3;
			this.HorseArcherCount = num4;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x000167E5 File Offset: 0x000149E5
		private bool IsInfantry(FormationClass formationClass)
		{
			return formationClass == FormationClass.Infantry || formationClass == FormationClass.HeavyInfantry || formationClass == FormationClass.NumberOfDefaultFormations;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x000167F4 File Offset: 0x000149F4
		private bool IsRanged(FormationClass formationClass)
		{
			return formationClass == FormationClass.Ranged;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000167FA File Offset: 0x000149FA
		private bool IsCavalry(FormationClass formationClass)
		{
			return formationClass == FormationClass.Cavalry || formationClass == FormationClass.LightCavalry || formationClass == FormationClass.HeavyCavalry;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001680A File Offset: 0x00014A0A
		private bool IsHorseArcher(FormationClass formationClass)
		{
			return formationClass == FormationClass.HorseArcher;
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00016810 File Offset: 0x00014A10
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00016818 File Offset: 0x00014A18
		[DataSourceProperty]
		public int InfantryCount
		{
			get
			{
				return this._infantryCount;
			}
			set
			{
				if (value != this._infantryCount)
				{
					this._infantryCount = value;
					base.OnPropertyChangedWithValue(value, "InfantryCount");
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00016836 File Offset: 0x00014A36
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0001683E File Offset: 0x00014A3E
		[DataSourceProperty]
		public int RangedCount
		{
			get
			{
				return this._rangedCount;
			}
			set
			{
				if (value != this._rangedCount)
				{
					this._rangedCount = value;
					base.OnPropertyChangedWithValue(value, "RangedCount");
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0001685C File Offset: 0x00014A5C
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00016864 File Offset: 0x00014A64
		[DataSourceProperty]
		public int CavalryCount
		{
			get
			{
				return this._cavalryCount;
			}
			set
			{
				if (value != this._cavalryCount)
				{
					this._cavalryCount = value;
					base.OnPropertyChangedWithValue(value, "CavalryCount");
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00016882 File Offset: 0x00014A82
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0001688A File Offset: 0x00014A8A
		[DataSourceProperty]
		public int HorseArcherCount
		{
			get
			{
				return this._horseArcherCount;
			}
			set
			{
				if (value != this._horseArcherCount)
				{
					this._horseArcherCount = value;
					base.OnPropertyChangedWithValue(value, "HorseArcherCount");
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600033C RID: 828 RVA: 0x000168A8 File Offset: 0x00014AA8
		// (set) Token: 0x0600033D RID: 829 RVA: 0x000168B0 File Offset: 0x00014AB0
		[DataSourceProperty]
		public HintViewModel InfantryHint
		{
			get
			{
				return this._infantryHint;
			}
			set
			{
				if (value != this._infantryHint)
				{
					this._infantryHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "InfantryHint");
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000168CE File Offset: 0x00014ACE
		// (set) Token: 0x0600033F RID: 831 RVA: 0x000168D6 File Offset: 0x00014AD6
		[DataSourceProperty]
		public HintViewModel RangedHint
		{
			get
			{
				return this._rangedHint;
			}
			set
			{
				if (value != this._rangedHint)
				{
					this._rangedHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "RangedHint");
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000340 RID: 832 RVA: 0x000168F4 File Offset: 0x00014AF4
		// (set) Token: 0x06000341 RID: 833 RVA: 0x000168FC File Offset: 0x00014AFC
		[DataSourceProperty]
		public HintViewModel CavalryHint
		{
			get
			{
				return this._cavalryHint;
			}
			set
			{
				if (value != this._cavalryHint)
				{
					this._cavalryHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CavalryHint");
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0001691A File Offset: 0x00014B1A
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00016922 File Offset: 0x00014B22
		[DataSourceProperty]
		public HintViewModel HorseArcherHint
		{
			get
			{
				return this._horseArcherHint;
			}
			set
			{
				if (value != this._horseArcherHint)
				{
					this._horseArcherHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "HorseArcherHint");
				}
			}
		}

		// Token: 0x0400016C RID: 364
		private int _infantryCount;

		// Token: 0x0400016D RID: 365
		private int _rangedCount;

		// Token: 0x0400016E RID: 366
		private int _cavalryCount;

		// Token: 0x0400016F RID: 367
		private int _horseArcherCount;

		// Token: 0x04000170 RID: 368
		private HintViewModel _infantryHint;

		// Token: 0x04000171 RID: 369
		private HintViewModel _rangedHint;

		// Token: 0x04000172 RID: 370
		private HintViewModel _cavalryHint;

		// Token: 0x04000173 RID: 371
		private HintViewModel _horseArcherHint;
	}
}
