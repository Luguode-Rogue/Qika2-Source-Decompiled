using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000EC RID: 236
	public class OrderOfBattleFormationFilterVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000C23 RID: 3107 RVA: 0x00021698 File Offset: 0x0001F898
		public OrderOfBattleFormationFilterVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x000216A4 File Offset: 0x0001F8A4
		private void SetBaseBrush()
		{
			switch (this.FormationFilter)
			{
			case 0:
				base.Brush = this.UnsetBrush;
				break;
			case 1:
				base.Brush = this.ShieldBrush;
				break;
			case 2:
				base.Brush = this.SpearBrush;
				break;
			case 3:
				base.Brush = this.ThrownBrush;
				break;
			case 4:
				base.Brush = this.HeavyBrush;
				break;
			case 5:
				base.Brush = this.HighTierBrush;
				break;
			case 6:
				base.Brush = this.LowTierBrush;
				break;
			default:
				base.Brush = this.UnsetBrush;
				break;
			}
			this._hasBaseBrushSet = true;
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00021751 File Offset: 0x0001F951
		// (set) Token: 0x06000C26 RID: 3110 RVA: 0x00021759 File Offset: 0x0001F959
		[Editor(false)]
		public int FormationFilter
		{
			get
			{
				return this._formationFilter;
			}
			set
			{
				if (value != this._formationFilter || !this._hasBaseBrushSet)
				{
					this._formationFilter = value;
					base.OnPropertyChanged(value, "FormationFilter");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x00021785 File Offset: 0x0001F985
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0002178D File Offset: 0x0001F98D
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

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x000217B1 File Offset: 0x0001F9B1
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x000217B9 File Offset: 0x0001F9B9
		[Editor(false)]
		public Brush SpearBrush
		{
			get
			{
				return this._spearBrush;
			}
			set
			{
				if (value != this._spearBrush)
				{
					this._spearBrush = value;
					base.OnPropertyChanged<Brush>(value, "SpearBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x000217DD File Offset: 0x0001F9DD
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x000217E5 File Offset: 0x0001F9E5
		[Editor(false)]
		public Brush ShieldBrush
		{
			get
			{
				return this._shieldBrush;
			}
			set
			{
				if (value != this._shieldBrush)
				{
					this._shieldBrush = value;
					base.OnPropertyChanged<Brush>(value, "ShieldBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00021809 File Offset: 0x0001FA09
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x00021811 File Offset: 0x0001FA11
		[Editor(false)]
		public Brush ThrownBrush
		{
			get
			{
				return this._thrownBrush;
			}
			set
			{
				if (value != this._thrownBrush)
				{
					this._thrownBrush = value;
					base.OnPropertyChanged<Brush>(value, "ThrownBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x00021835 File Offset: 0x0001FA35
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x0002183D File Offset: 0x0001FA3D
		[Editor(false)]
		public Brush HeavyBrush
		{
			get
			{
				return this._heavyBrush;
			}
			set
			{
				if (value != this._heavyBrush)
				{
					this._heavyBrush = value;
					base.OnPropertyChanged<Brush>(value, "HeavyBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x00021861 File Offset: 0x0001FA61
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x00021869 File Offset: 0x0001FA69
		[Editor(false)]
		public Brush HighTierBrush
		{
			get
			{
				return this._highTierBrush;
			}
			set
			{
				if (value != this._highTierBrush)
				{
					this._highTierBrush = value;
					base.OnPropertyChanged<Brush>(value, "HighTierBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x0002188D File Offset: 0x0001FA8D
		// (set) Token: 0x06000C34 RID: 3124 RVA: 0x00021895 File Offset: 0x0001FA95
		[Editor(false)]
		public Brush LowTierBrush
		{
			get
			{
				return this._lowTierBrush;
			}
			set
			{
				if (value != this._lowTierBrush)
				{
					this._lowTierBrush = value;
					base.OnPropertyChanged<Brush>(value, "LowTierBrush");
					this.SetBaseBrush();
				}
			}
		}

		// Token: 0x04000579 RID: 1401
		private bool _hasBaseBrushSet;

		// Token: 0x0400057A RID: 1402
		private int _formationFilter;

		// Token: 0x0400057B RID: 1403
		private Brush _unsetBrush;

		// Token: 0x0400057C RID: 1404
		private Brush _spearBrush;

		// Token: 0x0400057D RID: 1405
		private Brush _shieldBrush;

		// Token: 0x0400057E RID: 1406
		private Brush _thrownBrush;

		// Token: 0x0400057F RID: 1407
		private Brush _heavyBrush;

		// Token: 0x04000580 RID: 1408
		private Brush _highTierBrush;

		// Token: 0x04000581 RID: 1409
		private Brush _lowTierBrush;
	}
}
