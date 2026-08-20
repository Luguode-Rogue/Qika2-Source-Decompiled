using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000EB RID: 235
	public class OrderOfBattleFormationClassLockBrushWidget : BrushWidget
	{
		// Token: 0x06000C1B RID: 3099 RVA: 0x000215E4 File Offset: 0x0001F7E4
		public OrderOfBattleFormationClassLockBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000215ED File Offset: 0x0001F7ED
		private void OnLockStateSet()
		{
			if (this.IsLocked)
			{
				base.Brush = this.LockedBrush;
			}
			else
			{
				base.Brush = this.UnlockedBrush;
			}
			this._isInitialStateSet = true;
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00021618 File Offset: 0x0001F818
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x00021620 File Offset: 0x0001F820
		[Editor(false)]
		public bool IsLocked
		{
			get
			{
				return this._isLocked;
			}
			set
			{
				if (value != this._isLocked || !this._isInitialStateSet)
				{
					this._isLocked = value;
					base.OnPropertyChanged(value, "IsLocked");
					this.OnLockStateSet();
				}
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0002164C File Offset: 0x0001F84C
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x00021654 File Offset: 0x0001F854
		[Editor(false)]
		public Brush LockedBrush
		{
			get
			{
				return this._lockedBrush;
			}
			set
			{
				if (value != this._lockedBrush)
				{
					this._lockedBrush = value;
					base.OnPropertyChanged<Brush>(value, "LockedBrush");
				}
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00021672 File Offset: 0x0001F872
		// (set) Token: 0x06000C22 RID: 3106 RVA: 0x0002167A File Offset: 0x0001F87A
		[Editor(false)]
		public Brush UnlockedBrush
		{
			get
			{
				return this._unlockedBrush;
			}
			set
			{
				if (value != this._unlockedBrush)
				{
					this._unlockedBrush = value;
					base.OnPropertyChanged<Brush>(value, "UnlockedBrush");
				}
			}
		}

		// Token: 0x04000575 RID: 1397
		private bool _isInitialStateSet;

		// Token: 0x04000576 RID: 1398
		private bool _isLocked;

		// Token: 0x04000577 RID: 1399
		private Brush _lockedBrush;

		// Token: 0x04000578 RID: 1400
		private Brush _unlockedBrush;
	}
}
