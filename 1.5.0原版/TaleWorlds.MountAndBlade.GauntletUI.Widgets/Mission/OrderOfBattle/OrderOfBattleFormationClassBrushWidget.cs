using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000E8 RID: 232
	public class OrderOfBattleFormationClassBrushWidget : BrushWidget
	{
		// Token: 0x06000BEA RID: 3050 RVA: 0x00021085 File Offset: 0x0001F285
		public OrderOfBattleFormationClassBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00021090 File Offset: 0x0001F290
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

		// Token: 0x06000BEC RID: 3052 RVA: 0x00021143 File Offset: 0x0001F343
		private void SetColor()
		{
			if (this.IsErrored)
			{
				base.Brush.Color = this.ErroredColor;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x0002115E File Offset: 0x0001F35E
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x00021166 File Offset: 0x0001F366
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

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x00021192 File Offset: 0x0001F392
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x0002119A File Offset: 0x0001F39A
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

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x000211BD File Offset: 0x0001F3BD
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x000211C5 File Offset: 0x0001F3C5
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

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x000211E9 File Offset: 0x0001F3E9
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x000211F1 File Offset: 0x0001F3F1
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

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00021215 File Offset: 0x0001F415
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x0002121D File Offset: 0x0001F41D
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

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00021241 File Offset: 0x0001F441
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00021249 File Offset: 0x0001F449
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

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0002126D File Offset: 0x0001F46D
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x00021275 File Offset: 0x0001F475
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

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00021299 File Offset: 0x0001F499
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x000212A1 File Offset: 0x0001F4A1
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

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x000212C5 File Offset: 0x0001F4C5
		// (set) Token: 0x06000BFE RID: 3070 RVA: 0x000212CD File Offset: 0x0001F4CD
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

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x000212F1 File Offset: 0x0001F4F1
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x000212F9 File Offset: 0x0001F4F9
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

		// Token: 0x0400055E RID: 1374
		private bool _hasBaseBrushSet;

		// Token: 0x0400055F RID: 1375
		private int _formationClass;

		// Token: 0x04000560 RID: 1376
		private Color _erroredColor;

		// Token: 0x04000561 RID: 1377
		private bool _isErrored;

		// Token: 0x04000562 RID: 1378
		private Brush _unsetBrush;

		// Token: 0x04000563 RID: 1379
		private Brush _infantryBrush;

		// Token: 0x04000564 RID: 1380
		private Brush _rangedBrush;

		// Token: 0x04000565 RID: 1381
		private Brush _cavalryBrush;

		// Token: 0x04000566 RID: 1382
		private Brush _horseArcherBrush;

		// Token: 0x04000567 RID: 1383
		private Brush _infantryAndRangedBrush;

		// Token: 0x04000568 RID: 1384
		private Brush _cavalryAndHorseArcherBrush;
	}
}
