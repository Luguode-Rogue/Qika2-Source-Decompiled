using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000E9 RID: 233
	internal class OrderOfBattleFormationClassDropdownListButtonWidget : ButtonWidget
	{
		// Token: 0x06000C01 RID: 3073 RVA: 0x0002131D File Offset: 0x0001F51D
		public OrderOfBattleFormationClassDropdownListButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00021328 File Offset: 0x0001F528
		private void SetBaseBrush()
		{
			switch (this.FormationClass)
			{
			case 0:
				base.Brush = this.UnsetBrush;
				break;
			case 1:
				base.Brush = this.InfantryBrush;
				break;
			case 2:
				base.Brush = this.RangedBrush;
				break;
			case 3:
				base.Brush = this.CavalryBrush;
				break;
			case 4:
				base.Brush = this.HorseArcherBrush;
				break;
			case 5:
				base.Brush = this.InfantryAndRangedBrush;
				break;
			case 6:
				base.Brush = this.CavalryAndHorseArcherBrush;
				break;
			default:
				base.Brush = this.UnsetBrush;
				break;
			}
			this._hasBaseBrushSet = true;
			this.SetColor();
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x000213DB File Offset: 0x0001F5DB
		private void SetColor()
		{
			if (this.IsErrored)
			{
				base.Brush.Color = this.ErroredColor;
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x000213F6 File Offset: 0x0001F5F6
		// (set) Token: 0x06000C05 RID: 3077 RVA: 0x000213FE File Offset: 0x0001F5FE
		[Editor(false)]
		public int FormationClass
		{
			get
			{
				return this._formationClass;
			}
			set
			{
				if (value != this._formationClass || !this._hasBaseBrushSet)
				{
					this._formationClass = value;
					base.OnPropertyChanged(value, "FormationClass");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x0002142A File Offset: 0x0001F62A
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x00021432 File Offset: 0x0001F632
		[Editor(false)]
		public Color ErroredColor
		{
			get
			{
				return this._erroredColor;
			}
			set
			{
				if (value != this._erroredColor)
				{
					this._erroredColor = value;
					base.OnPropertyChanged(value, "ErroredColor");
				}
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x00021455 File Offset: 0x0001F655
		// (set) Token: 0x06000C09 RID: 3081 RVA: 0x0002145D File Offset: 0x0001F65D
		[Editor(false)]
		public bool IsErrored
		{
			get
			{
				return this._isErrored;
			}
			set
			{
				if (value != this._isErrored)
				{
					this._isErrored = value;
					base.OnPropertyChanged(value, "IsErrored");
					this.SetColor();
				}
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x00021481 File Offset: 0x0001F681
		// (set) Token: 0x06000C0B RID: 3083 RVA: 0x00021489 File Offset: 0x0001F689
		[Editor(false)]
		public Brush UnsetBrush
		{
			get
			{
				return this._unsetBrush;
			}
			set
			{
				if (value != this._unsetBrush)
				{
					this._unsetBrush = value;
					base.OnPropertyChanged<Brush>(value, "UnsetBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x000214AD File Offset: 0x0001F6AD
		// (set) Token: 0x06000C0D RID: 3085 RVA: 0x000214B5 File Offset: 0x0001F6B5
		[Editor(false)]
		public Brush InfantryBrush
		{
			get
			{
				return this._infantryBrush;
			}
			set
			{
				if (value != this._infantryBrush)
				{
					this._infantryBrush = value;
					base.OnPropertyChanged<Brush>(value, "InfantryBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x000214D9 File Offset: 0x0001F6D9
		// (set) Token: 0x06000C0F RID: 3087 RVA: 0x000214E1 File Offset: 0x0001F6E1
		[Editor(false)]
		public Brush RangedBrush
		{
			get
			{
				return this._rangedBrush;
			}
			set
			{
				if (value != this._rangedBrush)
				{
					this._rangedBrush = value;
					base.OnPropertyChanged<Brush>(value, "RangedBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x00021505 File Offset: 0x0001F705
		// (set) Token: 0x06000C11 RID: 3089 RVA: 0x0002150D File Offset: 0x0001F70D
		[Editor(false)]
		public Brush CavalryBrush
		{
			get
			{
				return this._cavalryBrush;
			}
			set
			{
				if (value != this._cavalryBrush)
				{
					this._cavalryBrush = value;
					base.OnPropertyChanged<Brush>(value, "CavalryBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x00021531 File Offset: 0x0001F731
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x00021539 File Offset: 0x0001F739
		[Editor(false)]
		public Brush HorseArcherBrush
		{
			get
			{
				return this._horseArcherBrush;
			}
			set
			{
				if (value != this._horseArcherBrush)
				{
					this._horseArcherBrush = value;
					base.OnPropertyChanged<Brush>(value, "HorseArcherBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x0002155D File Offset: 0x0001F75D
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x00021565 File Offset: 0x0001F765
		[Editor(false)]
		public Brush InfantryAndRangedBrush
		{
			get
			{
				return this._infantryAndRangedBrush;
			}
			set
			{
				if (value != this._infantryAndRangedBrush)
				{
					this._infantryAndRangedBrush = value;
					base.OnPropertyChanged<Brush>(value, "InfantryAndRangedBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x00021589 File Offset: 0x0001F789
		// (set) Token: 0x06000C17 RID: 3095 RVA: 0x00021591 File Offset: 0x0001F791
		[Editor(false)]
		public Brush CavalryAndHorseArcherBrush
		{
			get
			{
				return this._cavalryAndHorseArcherBrush;
			}
			set
			{
				if (value != this._cavalryAndHorseArcherBrush)
				{
					this._cavalryAndHorseArcherBrush = value;
					base.OnPropertyChanged<Brush>(value, "CavalryAndHorseArcherBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x04000569 RID: 1385
		private bool _hasBaseBrushSet;

		// Token: 0x0400056A RID: 1386
		private int _formationClass;

		// Token: 0x0400056B RID: 1387
		private Color _erroredColor;

		// Token: 0x0400056C RID: 1388
		private bool _isErrored;

		// Token: 0x0400056D RID: 1389
		private Brush _unsetBrush;

		// Token: 0x0400056E RID: 1390
		private Brush _infantryBrush;

		// Token: 0x0400056F RID: 1391
		private Brush _rangedBrush;

		// Token: 0x04000570 RID: 1392
		private Brush _cavalryBrush;

		// Token: 0x04000571 RID: 1393
		private Brush _horseArcherBrush;

		// Token: 0x04000572 RID: 1394
		private Brush _infantryAndRangedBrush;

		// Token: 0x04000573 RID: 1395
		private Brush _cavalryAndHorseArcherBrush;
	}
}
