using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.EscapeMenu
{
	// Token: 0x02000155 RID: 341
	public class EscapeMenuButtonWidget : ButtonWidget
	{
		// Token: 0x06001242 RID: 4674 RVA: 0x0003286B File Offset: 0x00030A6B
		public EscapeMenuButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x00032874 File Offset: 0x00030A74
		private void PositiveBehavioredStateUpdated()
		{
			if (this.IsPositiveBehaviored)
			{
				base.Brush = this.PositiveBehaviorBrush;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x0003288A File Offset: 0x00030A8A
		// (set) Token: 0x06001245 RID: 4677 RVA: 0x00032892 File Offset: 0x00030A92
		[Editor(false)]
		public bool IsPositiveBehaviored
		{
			get
			{
				return this._isPositiveBehaviored;
			}
			set
			{
				if (this._isPositiveBehaviored != value)
				{
					this._isPositiveBehaviored = value;
					base.OnPropertyChanged(value, "IsPositiveBehaviored");
					this.PositiveBehavioredStateUpdated();
				}
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x000328B6 File Offset: 0x00030AB6
		// (set) Token: 0x06001247 RID: 4679 RVA: 0x000328BE File Offset: 0x00030ABE
		[Editor(false)]
		public Brush PositiveBehaviorBrush
		{
			get
			{
				return this._positiveBehaviorBrush;
			}
			set
			{
				if (this._positiveBehaviorBrush != value)
				{
					this._positiveBehaviorBrush = value;
					base.OnPropertyChanged<Brush>(value, "PositiveBehaviorBrush");
				}
			}
		}

		// Token: 0x04000850 RID: 2128
		private bool _isPositiveBehaviored;

		// Token: 0x04000851 RID: 2129
		private Brush _positiveBehaviorBrush;
	}
}
